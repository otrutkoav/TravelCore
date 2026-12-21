<script setup lang="ts">
import RemoteLookup from '@/components/RemoteLookup.vue'
import SmartLookup from '@/components/SmartLookup.vue'
import { partnerRoles } from './partnerRoles'
import { usePartnerMatches } from './usePartnerMatches'

const props = defineProps<{
    form: Record<string, string | number | boolean | null>
    errors: Record<string, string[]>
    saving: boolean
    id?: number
    group: boolean
}>()
const roles = defineModel<string[]>('roles', { required: true })
const matches = usePartnerMatches(() => props.group || props.id ? '' : String(props.form.Name ?? ''))
const activeGroups = { IsDisabled: false }
</script>

<template>
    <fieldset class="partner-fields" :disabled="saving">
        <div class="form-grid">
            <label class="field">
                <span>Название *</span>
                <input v-model="form.Name" required maxlength="200" />
                <small v-for="error in errors.Name" :key="error" role="alert">{{ error }}</small>
            </label>
            <label v-if="!group" class="field">
                <span>Код</span>
                <input v-model="form.Code" maxlength="50" />
                <small v-for="error in errors.Code" :key="error" role="alert">{{ error }}</small>
            </label>
            <div v-if="matches.length" class="wide muted" role="status">
                Такое название уже встречается. Проверьте записи перед сохранением.
                <div v-for="item in matches" :key="String(item.Id)">
                    № {{ item.Id }} · {{ item.Name }} · {{ item.Code || 'Без кода' }}
                    {{ item.CityName }} {{ item.IsDisabled ? '(в архиве)' : '' }}
                </div>
            </div>
            <label v-if="!group" class="field">
                <span>Полное название</span>
                <input v-model="form.FullName" maxlength="500" />
                <small v-for="error in errors.FullName" :key="error" role="alert">{{ error }}</small>
            </label>
            <label class="field">
                <span>Название на английском</span>
                <input v-model="form.NameEn" maxlength="200" />
                <small v-for="error in errors.NameEn" :key="error" role="alert">{{ error }}</small>
            </label>
            <template v-if="!group">
                <div class="field">
                    <label>Город регистрации</label>
                    <RemoteLookup v-model="form.CityId" endpoint="/api/v1/geography/cities" />
                    <small v-for="error in errors.CityId" :key="error" role="alert">{{ error }}</small>
                </div>
                <div class="field">
                    <label>Группа</label>
                    <SmartLookup
                        :model-value="form.GroupId"
                        endpoint="/api/v1/services/partner-groups"
                        :filters="activeGroups"
                        @update:model-value="value => form.GroupId = Array.isArray(value) ? null : value"
                    />
                    <small v-for="error in errors.GroupId" :key="error" role="alert">{{ error }}</small>
                </div>
            </template>
        </div>
        <template v-if="!group">
            <div class="options">
                <strong>Роли</strong>
                <label v-for="role in partnerRoles" :key="role.code">
                    <input v-model="roles" type="checkbox" :value="role.code" />
                    {{ role.label }}
                </label>
            </div>
            <small v-for="error in errors.RoleCodes" :key="error" role="alert">{{ error }}</small>
        </template>
        <label class="options">
            <input v-model="form.IsDisabled" type="checkbox" />
            В архиве
        </label>
        <small v-if="form.IsDisabled" class="muted">
            Запись останется в справочнике и сохранит существующие связи.
        </small>
    </fieldset>
</template>

<style scoped>
.partner-fields { border: 0; padding: 0; margin: 0; min-width: 0; }
.options { display: flex; flex-wrap: wrap; align-items: center; gap: 12px; margin-top: 20px; }
.options label { display: flex; align-items: center; gap: 6px; }
.options input { width: auto; height: auto; }
</style>
