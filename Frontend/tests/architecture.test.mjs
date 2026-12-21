import assert from 'node:assert/strict'
import { readdirSync, readFileSync } from 'node:fs'
import { createRequire } from 'node:module'
import { join, posix, resolve, sep } from 'node:path'
import test from 'node:test'

// Each application installs its own compiler versions.
const require = createRequire(resolve('package.json'))
const ts = require('typescript')
const { parse } = require('vue/compiler-sfc')
const app = require('./package.json').name
const router = app === '@tourcore/backoffice' ? 'app/router.ts' : 'router.ts'

// Existing bridges for tours. Remove each exception when its last consumer moves.
const pricingBridges = new Map([
  ['api/contracts.ts', 'modules/pricing/api/contracts'],
  ['api/pricing.ts', 'modules/pricing/api/pricing'],
])

function checkImport(file, specifier) {
  if (specifier === 'oidc-client-ts' && (app !== '@tourcore/backoffice' || file !== 'api/identity.ts')) {
    return 'OIDC belongs to the Back Office session adapter'
  }
  if (/^@tourcore\/(backoffice|search)(\/|$)/.test(specifier)) {
    return 'Use application-local imports instead of importing an application package'
  }
  if (!specifier.startsWith('.') && !specifier.startsWith('/') && !specifier.startsWith('@/')) {
    return
  }
  const target = specifier.startsWith('@/')
    ? posix.normalize(specifier.slice(2))
    : posix.join(posix.dirname(file), specifier)
  if (target === '..' || target.startsWith('../') || specifier.startsWith('/')) {
    return 'Source imports must stay inside the application src directory'
  }
  const [layer, feature] = target.split('/')
  if (layer === 'modules' && file !== router && !file.startsWith(`modules/${feature}/`)) {
    if (app !== '@tourcore/backoffice' || pricingBridges.get(file) !== target) {
      return 'Only the router and the owning module can import module internals'
    }
  }
  if (layer === 'views' && file !== router && !file.startsWith('views/')) {
    return 'Only the router and views can import screens'
  }
  if (file.startsWith('api/') && ['app', 'layouts', 'components', 'stores'].includes(layer)) {
    return 'API adapters cannot depend on UI or stores'
  }
}

function scripts(file) {
  const source = readFileSync(join('src', file), 'utf8')
  if (!file.endsWith('.vue')) {
    return [source]
  }
  const { descriptor, errors } = parse(source, { filename: file })
  assert.deepEqual(errors, [], file)
  return [descriptor.script, descriptor.scriptSetup].filter(Boolean).map(block =>
    block.src ? `import ${JSON.stringify(block.src)}` : block.content
  )
}

test(`${app} respects frontend import boundaries`, () => {
  const files = readdirSync('src', { recursive: true })
    .filter(file => /\.(ts|vue)$/.test(file))
    .map(file => file.split(sep).join('/'))
  assert.ok(files.includes(router), 'Run from the application directory')
  const violations = []
  for (const file of files) {
    for (const source of scripts(file)) {
      for (const entry of ts.preProcessFile(source, true, true).importedFiles) {
        const reason = checkImport(file, entry.fileName)
        if (reason) {
          violations.push(`${file} -> ${entry.fileName}: ${reason}`)
        }
      }
    }
  }
  assert.deepEqual(violations, [])
})

test('Reject cross-app and reverse dependencies through aliases and relative paths', () => {
  assert.ok(checkImport('api/http.ts', '../../../search/src/api/http'))
  assert.ok(checkImport('api/http.ts', '@tourcore/backoffice/src/api/http'))
  assert.ok(checkImport('components/Picker.vue', '@/modules/tours/form'))
  assert.ok(checkImport('modules/auth/Login.vue', '../tours/form'))
  assert.ok(checkImport('api/contracts.ts', '../components/Picker.vue'))
  assert.ok(checkImport('components/Picker.vue', 'oidc-client-ts'))
  assert.equal(checkImport('modules/tours/Editor.vue', './api/tours'), undefined)
  assert.equal(checkImport(router, '@/modules/tours/Editor.vue'), undefined)
})
