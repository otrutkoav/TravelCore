#requires -Version 7.4
param([string]$PostgresBin = 'C:\Program Files\PostgreSQL\18\bin')

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path "$PSScriptRoot/../..").Path
$base = 'https://localhost:17439'
$redirect = "$base/swagger/oauth2-redirect.html"
$temp = Join-Path ([IO.Path]::GetTempPath()) ("identity-test-" + [guid]::NewGuid().ToString('N'))
$started = $false
$app = $null
$original = @{}
function Set-TestVariable($name, $value) {
    $original[$name] = [Environment]::GetEnvironmentVariable($name)
    [Environment]::SetEnvironmentVariable($name, $value)
}

function Get-ManagementToken($username, $password) {
    $verifier = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
    $digest = [Security.Cryptography.SHA256]::HashData([Text.Encoding]::ASCII.GetBytes($verifier))
    $challenge = [Convert]::ToBase64String($digest).TrimEnd('=').Replace('+','-').Replace('/','_')
    $url = "$base/connect/authorize?client_id=admin-ui&response_type=code&scope=openid%20offline_access%20tourcore.admin%20identity.manage&redirect_uri=$redirect&code_challenge=$challenge&code_challenge_method=S256&prompt=login"
    $page = Invoke-WebRequest $url -SessionVariable session -SkipCertificateCheck
    $form = @{username=$username; password=$password}
    foreach ($field in @('returnUrl','__RequestVerificationToken')) {
        $value = [regex]::Match($page.Content,'name="'+$field+'"[^>]+value="([^"]+)"').Groups[1].Value
        if (!$value) { throw "Missing $field" }
        $form[$field] = [Net.WebUtility]::HtmlDecode($value)
    }
    $options = @{WebSession=$session; SkipCertificateCheck=$true; MaximumRedirection=0; ErrorAction='SilentlyContinue'; SkipHttpErrorCheck=$true}
    $submit = Invoke-WebRequest "$base/account/login" -Method Post -Body $form @options
    if ($submit.StatusCode -ne 302) { throw "Login failed $($submit.StatusCode)" }
    $response = Invoke-WebRequest "$base$($submit.Headers.Location[0])" @options
    $code = [Web.HttpUtility]::ParseQueryString(([uri]$response.Headers.Location[0]).Query)['code']
    if (!$code) { throw 'No code' }
    $exchange = @{grant_type='authorization_code';client_id='admin-ui';code=$code;redirect_uri=$redirect;code_verifier=$verifier}
    $tokens = Invoke-RestMethod "$base/connect/token" -Method Post -Body $exchange -SkipCertificateCheck
    if (!$tokens.access_token) { throw 'Missing access token' }
    $payload = $tokens.id_token.Split('.')[1].Replace('-','+').Replace('_','/')
    $claims = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($payload.PadRight([Math]::Ceiling($payload.Length / 4) * 4, '='))) | ConvertFrom-Json
    if ($claims.name -cne $username) { throw 'Identity mismatch' }
    if (!$tokens.refresh_token) { throw 'Missing refresh token' }
    $refresh = @{client_id='admin-ui';grant_type='refresh_token';refresh_token=$tokens.refresh_token}
    $renewed = Invoke-RestMethod "$base/connect/token" -Method Post -Body $refresh -SkipCertificateCheck
    if (!$renewed.refresh_token -or $renewed.refresh_token -eq $tokens.refresh_token) { throw 'Expected refresh rotation' }
    $script:lastRefresh = $renewed.refresh_token
    $script:lastIdentity = $tokens.id_token
    $script:lastSession = $session
    return $renewed.access_token
}

function Invoke-AccountCheck($method, $path, $token, $expected, $body) {
    $argsMap = @{Method=$method; SkipCertificateCheck=$true; SkipHttpErrorCheck=$true}
    if ($token) { $argsMap.Headers = @{Authorization="Bearer $token"} }
    if ($body) {
        $argsMap.Body = $body | ConvertTo-Json
        $argsMap.ContentType = 'application/json'
    }
    $response = Invoke-WebRequest "$base/api/v1/$path" @argsMap
    Write-Host "$method $path $($response.StatusCode)"
    if ($response.StatusCode -ne $expected) { throw "Expected $expected" }
    if ($response.Content) { return ($response.Content | ConvertFrom-Json) }
}

Push-Location $root
try {
    dotnet build TourCoreIdentity/TourCoreIdentity.sln -m:1 --no-restore -v:q
    if ($LASTEXITCODE) { throw 'Build failed' }
    Set-TestVariable PGPASSWORD ([guid]::NewGuid().ToString('N'))
    $env:PGPASSWORD | Set-Content "$temp.pw" -Encoding ascii
    & "$PostgresBin\initdb.exe" -D $temp -U postgres --auth=scram-sha-256 --pwfile="$temp.pw" -E UTF8 --locale=C | Out-Null
    if ($LASTEXITCODE) { throw 'initdb failed' }
    & "$PostgresBin\pg_ctl.exe" -D $temp -l "$temp/pg.log" -o "-h 127.0.0.1 -p 56439" -w start
    if ($LASTEXITCODE) { throw 'Temporary PostgreSQL did not start' }
    $started = $true
    $key = [guid]::NewGuid().ToString('N')
    @(
        "CREATE ROLE tourcore_identity LOGIN PASSWORD '$key';"
        'CREATE DATABASE "TourCoreIdentityDb" OWNER tourcore_identity;'
    ) | & "$PostgresBin\psql.exe" -X -w -h 127.0.0.1 -p 56439 -U postgres -d postgres -v ON_ERROR_STOP=1
    if ($LASTEXITCODE) { throw 'Database creation failed' }
    Set-TestVariable ConnectionStrings__IdentityDb "Host=127.0.0.1;Port=56439;Database=TourCoreIdentityDb;Username=tourcore_identity;Password=$key"
    Set-TestVariable ASPNETCORE_ENVIRONMENT Development
    Set-TestVariable DOTNET_ENVIRONMENT Development
    Set-TestVariable IdentityServer__ManagementRedirectUri $redirect
    Set-TestVariable IdentityServer__AdminRedirectUri $redirect
    Set-TestVariable RateLimiting__Login__PermitLimit 50
    $pass = [guid]::NewGuid().ToString('N') + 'A1!'
    $salt = [guid]::NewGuid().ToByteArray()
    $hash = [Security.Cryptography.Rfc2898DeriveBytes]::Pbkdf2($pass,$salt,110000,[Security.Cryptography.HashAlgorithmName]::SHA256,32)
    Set-TestVariable Identity__LocalUser__PasswordHash ('pbkdf2-sha256$110000$'+[Convert]::ToBase64String($salt)+'$'+[Convert]::ToBase64String($hash))
    Set-Location "$root/TourCore"
    dotnet ef database update --project ../TourCoreIdentity/src/TourCore.Identity.Infrastructure --startup-project ../TourCoreIdentity/src/TourCore.Identity.Api --no-build
    if ($LASTEXITCODE) { throw 'Migration failed' }
    Set-Location "$root/TourCoreIdentity/src/TourCore.Identity.Api"
    $dll = 'bin/Debug/net10.0/TourCore.Identity.Api.dll'
    dotnet $dll --bootstrap --initialize-management | Out-Null
    if ($LASTEXITCODE) { throw 'Bootstrap failed' }
    $app = Start-Process dotnet -ArgumentList "$dll --urls $base" -PassThru -WindowStyle Hidden -RedirectStandardOutput "$temp/api.log" -RedirectStandardError "$temp/errors.log"
    Start-Sleep -Seconds 3
    if ($app.HasExited) { throw 'API did not start' }
    Invoke-AccountCheck GET users $null 401 | Out-Null
    $admin = Get-ManagementToken admin $pass
    $pricing = Invoke-AccountCheck POST auth/development/pricing $admin 200
    if (!$pricing.access_token -or ($pricing.roles | Where-Object { $_ -notlike 'Pricing*' })) { throw 'Pricing role leak' }
    Invoke-AccountCheck GET users $pricing.access_token 401 | Out-Null
    $revoke = @{client_id='admin-ui';token=$script:lastRefresh}
    Invoke-RestMethod "$base/connect/revoke" -Method Post -Body $revoke -SkipCertificateCheck | Out-Null
    $reuse = @{client_id='admin-ui';grant_type='refresh_token';refresh_token=$script:lastRefresh}
    $invalid = Invoke-WebRequest "$base/connect/token" -Method Post -Body $reuse -SkipCertificateCheck -SkipHttpErrorCheck
    if ($invalid.StatusCode -ne 400) { throw 'Revoked refresh token accepted' }
    $logout = "$base/connect/logout?id_token_hint=$script:lastIdentity&post_logout_redirect_uri=$redirect"
    $end = Invoke-WebRequest $logout -WebSession $script:lastSession -SkipCertificateCheck -SkipHttpErrorCheck -MaximumRedirection 0 -ErrorAction SilentlyContinue
    if ($end.StatusCode -ne 302 -or $script:lastSession.Cookies.GetCookies([uri]$base)['.AspNetCore.Identity.Application']) {
        throw 'Identity cookie not cleared'
    }
    $admin = Get-ManagementToken admin $pass
    $roles = Invoke-AccountCheck GET roles $admin 200
    if ($roles -notcontains 'IdentityAdmin') { throw 'Missing role' }
    $data = @{username='test';email='test@example.org';password=$pass;roles=@('CatalogAdmin')}
    $account = Invoke-AccountCheck POST users $admin 201 $data
    Invoke-AccountCheck POST users $admin 409 $data | Out-Null
    $list = Invoke-AccountCheck GET 'users?search=TES&role=CatalogAdmin&pageSize=1' $admin 200
    if ($list.totalCount -ne 1 -or $list.items[0].id -ne $account.id) { throw 'Filter failed' }
    $user = Get-ManagementToken test $pass
    Invoke-AccountCheck GET users $user 403 | Out-Null
    $changed = [guid]::NewGuid().ToString('N') + 'B2!'
    $change = @{currentPassword='wrong';newPassword=$changed}
    Invoke-AccountCheck POST auth/password/change $null 401 $change | Out-Null
    Invoke-AccountCheck POST auth/password/change $user 400 $change | Out-Null
    $change.currentPassword = $pass
    Invoke-AccountCheck POST auth/password/change $user 204 $change | Out-Null
    Invoke-AccountCheck GET users $user 401 | Out-Null
    $user = Get-ManagementToken test $changed
    $issue = "users/$($account.id)/password-reset"
    Invoke-AccountCheck POST $issue $user 403 @{currentPassword=$changed} | Out-Null
    Invoke-AccountCheck POST $issue $admin 400 @{currentPassword='wrong'} | Out-Null
    $recovery = Invoke-AccountCheck POST $issue $admin 200 @{currentPassword=$pass}
    if (!$recovery.code -or $recovery.expiresInSeconds -ne 900) { throw 'Incorrect recovery response' }
    $changed = [guid]::NewGuid().ToString('N') + 'C3!'
    $reset = @{username='admin';code=$recovery.code;newPassword=$changed}
    Invoke-AccountCheck POST auth/password/reset $null 400 $reset | Out-Null
    $reset.username = 'test'
    Invoke-AccountCheck POST auth/password/reset $null 204 $reset | Out-Null
    Invoke-AccountCheck POST auth/password/reset $null 400 $reset | Out-Null
    Invoke-AccountCheck GET users $user 401 | Out-Null
    $user = Get-ManagementToken test $changed
    $account = Invoke-AccountCheck GET "users/$($account.id)" $admin 200
    $path = "users/$($account.id)/access"
    $update = @{version=$account.version;isActive=$true;roles=@('Invalid')}
    Invoke-AccountCheck PUT $path $admin 400 $update | Out-Null
    $update.roles = @('IdentityAdmin')
    $promoted = Invoke-AccountCheck PUT $path $admin 200 $update
    Invoke-AccountCheck PUT $path $admin 409 $update | Out-Null
    $user = Get-ManagementToken test $changed
    Invoke-AccountCheck GET users $user 200 | Out-Null
    $update.version = $promoted.version
    $update.roles = @()
    $update.isActive = $false
    Invoke-AccountCheck PUT $path $user 409 $update | Out-Null
    Invoke-AccountCheck PUT $path $admin 200 $update | Out-Null
    Invoke-AccountCheck GET users $user 401 | Out-Null
} finally {
    if ($app -and !$app.HasExited) {
        $app.Kill()
        $app.WaitForExit()
    }
    Pop-Location
    foreach ($name in $original.Keys) {
        [Environment]::SetEnvironmentVariable($name, $original[$name])
    }
    if (Test-Path -LiteralPath "$temp.pw") { Remove-Item -LiteralPath "$temp.pw" }
    if ($started) {
        & "$PostgresBin\pg_ctl.exe" -D $temp -m fast -w stop
        if (!$LASTEXITCODE -and (Resolve-Path $temp).Path -eq $temp -and (Split-Path $temp -Leaf) -match '^identity-test-[a-f0-9]{32}$') {
            Remove-Item -LiteralPath $temp -Recurse -Force
        }
    }
}
