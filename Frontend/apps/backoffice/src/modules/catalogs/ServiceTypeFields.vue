<script setup lang="ts">
import { computed } from 'vue'
import type { CatalogRecord } from './catalogApi'
import { routeModeLabel } from './serviceTypeModes'

const props = defineProps<{
    record?: CatalogRecord
    form: Record<string, string | number | boolean | null>
    errors: Record<string, string[]>
    saving: boolean
}>()

const system = computed(() => props.record?.IsSystem === true)
const fields = [
    { key: 'Name', label: 'Название', limit: 50 },
    { key: 'NameEn', label: 'Название на английском', limit: 50 },
    { key: 'Code', label: 'Код', limit: 10 },
]
</script>

<template>
    <fieldset class="service-fields" :disabled="saving">
        <legend>{{ system ? 'Базовый класс' : 'Пользовательский класс' }}</legend>
        <p v-if="system" class="muted">
            Можно менять названия. Код и правила работы базового класса защищены.
        </p>
        <p v-else class="muted">Для простого класса достаточно названия.</p>
        <div class="form-grid">
            <label v-for="field in fields" :key="field.key" class="field">
                <span>{{ field.label }}{{ field.key === 'Name' ? ' *' : '' }}</span>
                <input
                    v-model="form[field.key]"
                    :maxlength="field.limit"
                    :required="field.key === 'Name'"
                    :readonly="system && field.key === 'Code'"
                />
                <small v-for="message in errors[field.key]" :key="message" role="alert">{{ message }}</small>
            </label>
        </div>
        <div class="options">
            <label>
                <input v-model="form.IsDuration" type="checkbox" :disabled="system" />
                Есть продолжительность
            </label>
            <label>
                <input v-model="form.IsRoute" type="checkbox" :disabled="system" />
                Участвует в маршруте
            </label>
        </div>
        <p v-if="system && form.IsRoute" class="muted">
            Геоточки — {{ routeModeLabel(record?.RoutePointMode) }}
        </p>
        <p v-else-if="form.IsRoute" class="muted">
            Для каждой услуги этого класса нужно будет задать точки отправления и прибытия.
        </p>
        <small v-for="message in errors.RoutePointMode" :key="message" role="alert">{{ message }}</small>
    </fieldset>
</template>

<style scoped>
.service-fields { border: 0; padding: 0; margin: 0; min-width: 0; }
.service-fields legend { font-weight: 600; }
.options { display: flex; flex-wrap: wrap; gap: 12px 24px; margin: 18px 0; }
.options label { display: flex; align-items: center; gap: 8px; }
.options input { width: auto; height: auto; }
</style>
