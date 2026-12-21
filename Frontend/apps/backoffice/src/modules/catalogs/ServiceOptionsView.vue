<script setup lang="ts">
import OptionFields from './OptionFields.vue'
import InsuranceCoverageFields from './InsuranceCoverageFields.vue'
import { newValue, useServiceOptions } from './useServiceOptions'

const { typeId, itemId, title, definition, archived, active, selected, variants, page, total, disabled,
    busy, error, notice, load, save, change, describe, show, coverageVariant, saveCoverage } = useServiceOptions()

function reload() {
    if (!definition.value || window.confirm('Загрузить данные заново? Несохранённые изменения будут потеряны.')) load()
}
</script>

<template>
    <RouterLink :to="itemId ? '/catalog/service-items/' + typeId : '/catalog/service-types'">
        ← {{ itemId ? 'Услуги класса' : 'Классы услуг' }}
    </RouterLink>
    <div class="page-heading">
        <div>
            <p class="eyebrow">{{ itemId ? 'Варианты услуги' : 'Параметры класса' }}</p>
            <h1>{{ title }}</h1>
        </div>
        <button class="secondary" :disabled="busy" @click="reload">Обновить</button>
    </div>
    <p v-if="busy" role="status">Загрузка…</p>
    <p v-if="error" class="error-box" role="alert">{{ error }}</p>
    <p v-if="notice" role="status">{{ notice }}</p>
    <fieldset v-if="definition" class="options" :disabled="busy">
        <form v-if="!itemId" @submit.prevent="save">
            <p class="muted">Коды уникальны в своём списке. После сохранения меняйте названия или отправляйте записи в архив.</p>
            <section v-for="(p, index) in definition.Parameters" :key="p.Id || -index" class="panel">
                <h3>Параметр {{ index + 1 }}</h3>
                <div class="fields">
                    <OptionFields :entry="p" @remove="definition.Parameters.splice(index, 1)" />
                    <label><input v-model="p.IsRequired" type="checkbox" /> Обязательный</label>
                </div>
                <h4>Значения</h4>
                <div v-for="(value, i) in p.Values" :key="value.Id || -i" class="fields">
                    <OptionFields :entry="value" @remove="p.Values.splice(i, 1)" />
                </div>
                <button type="button" class="secondary" @click="p.Values.push(newValue(p.Values.length))">Добавить значение</button>
            </section>
            <div class="fields">
                <button type="button" class="secondary"
                    @click="definition.Parameters.push({ ...newValue(definition.Parameters.length), IsRequired: false, Values: [] })">
                    Добавить параметр
                </button>
                <button class="primary">Сохранить</button>
            </div>
        </form>
        <InsuranceCoverageFields v-else-if="coverageVariant" :key="coverageVariant.Id"
            :variant="coverageVariant" :label="describe(coverageVariant)"
            :readonly="archived || coverageVariant.IsDisabled" :busy="busy"
            @close="coverageVariant = undefined" @save="saveCoverage" />
        <template v-else>
            <p v-if="archived">Услуга в архиве.</p>
            <form v-else class="fields" @submit.prevent="change()">
                <label v-for="p in active" :key="p.Id">
                    {{ p.Name }} {{ p.IsRequired ? '*' : '' }}
                    <select v-model="selected[p.Id]" :required="p.IsRequired">
                        <option value="">Без значения</option>
                        <option v-for="v in p.Values.filter(v => !v.IsDisabled)" :key="v.Id" :value="v.Id">{{ v.Name }}</option>
                    </select>
                </label>
                <button class="primary">{{ active.length ? 'Найти или создать вариант' : 'Найти или создать базовый вариант' }}</button>
            </form>
            <div class="panel">
                <label>Состояние
                    <select :value="disabled" @change="show(1, ($event.target as HTMLSelectElement).value)">
                        <option value="">Все</option>
                        <option value="false">Действующие</option>
                        <option value="true">Архив</option>
                    </select>
                </label>
                <div class="table-wrap">
                    <table>
                        <thead><tr><th>ID</th><th>Вариант</th><th v-if="typeId === 6">Покрытие</th><th>Состояние</th><th>Действие</th></tr></thead>
                        <tbody>
                            <tr v-for="v in variants" :key="v.Id">
                                <td>{{ v.Id }}</td>
                                <td>{{ describe(v) }}</td>
                                <td v-if="typeId === 6">
                                    <button v-if="v.Coverage || !(archived || v.IsDisabled)" class="secondary"
                                        @click="coverageVariant = v">{{ v.Coverage?.Program ?? 'Задать покрытие' }}</button>
                                    <span v-else>Не задано</span>
                                </td>
                                <td>{{ v.IsDisabled ? 'В архиве' : 'Действует' }}</td>
                                <td><button class="secondary" :disabled="archived && v.IsDisabled" @click="change(v)">
                                    {{ v.IsDisabled ? 'Восстановить' : 'В архив' }}
                                </button></td>
                            </tr>
                            <tr v-if="!variants.length"><td :colspan="typeId === 6 ? 5 : 4">Нет вариантов.</td></tr>
                        </tbody>
                    </table>
                </div>
                <div class="pager">
                    <span>Всего {{ total }}</span>
                    <button class="secondary" :disabled="page <= 1" @click="show(page - 1)">Назад</button>
                    <button class="secondary" :disabled="page * 20 >= total" @click="show(page + 1)">Далее</button>
                </div>
            </div>
        </template>
    </fieldset>
</template>

<style scoped>
.options { border: 0; padding: 0; margin: 0; min-width: 0; }
.panel { padding: 18px; margin-bottom: 16px; }
.fields { display: flex; flex-wrap: wrap; align-items: end; gap: 12px; margin: 12px 0; }
.fields :deep(input:not([type=checkbox])), select { display: block; margin-top: 5px; max-width: 100%; }
.fields :deep(input[type=number]) { width: 90px; }
</style>
