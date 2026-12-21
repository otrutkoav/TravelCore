<script setup lang="ts">
import { computed } from 'vue'
import { navigation } from '@/app/navigation'
import RemoteLookup from '@/components/RemoteLookup.vue'
import RemoteMultiLookup from '@/components/RemoteMultiLookup.vue'
import { fieldLabel, lookupFor } from './catalogSchemas'
import PartnerFields from './PartnerFields.vue'
import { partnerRoles, roleNames } from './partnerRoles'
import ServiceTypeFields from './ServiceTypeFields.vue'
import ServiceItemFields from './ServiceItemFields.vue'
import { routeModeLabel } from './serviceTypeModes'
import { useCatalog } from './useCatalog'

const {
    resource, schema, items, page, total, loading, error, filters, sortBy, sortDirection,
    editorOpen, editingId, editingRecord, form, saving, conflict, fieldErrors, load, openEdit, openCreate,
    close, save, sortKey, toggleSort, roleCodes, serviceClass, catalogs,
    startHotelIds, transportIds, isExcursion, isVisa, calendar, visaName, countryIds,
} = useCatalog()

function confirmRemoval() {
    if (window.confirm('Удалить запись «' + form.Name + '»?')) void save(true)
}

function reloadRecord() {
    if (window.confirm('Загрузить текущую запись? Ваши изменения будут потеряны.'))
        void openEdit({ Id: editingId.value })
}

const title = computed(() => {
    if (calendar.value) return 'Календарь подачи · ' + visaName.value
    if (resource.value === 'service-items') return serviceClass.value?.Name ?? 'Услуги'
    for (const group of navigation) {
        const item = group.children?.find(child => child.to === '/catalog/' + resource.value)
        if (item) return item.label
    }
    return 'Справочник'
})
const columns=computed(()=>{if(schema.value?.columns)return schema.value.columns;const preferred=['Id','Code','Name','NameEn','CountryId','CityId','Status','SortOrder'];const keys=Object.keys(items.value[0]??{});return [...preferred.filter(x=>keys.includes(x)),...keys.filter(x=>!preferred.includes(x))].slice(0,8)})
function display(value:unknown){if(value==null)return '—';if(typeof value==='boolean')return value?'Да':'Нет';if(Array.isArray(value))return value.length?value.join(', '):'—';if(typeof value==='object')return JSON.stringify(value);return String(value)}
function formLookup(name:string){return lookupFor(name,(schema.value?.fields??[]).map(x=>x.name))}
function filterLookup(name:string){return lookupFor(name,(schema.value?.filters??[]).map(x=>x.name))}
</script>
<template>
 <section :key="serviceClass?.Id ?? (calendar ? visaName : resource)">
  <RouterLink v-if="calendar" to="/catalog/service-items/5">← К визам</RouterLink>
  <div class="page-heading">
    <div><p class="eyebrow">Справочник</p><h2>{{title}}</h2>
        <p v-if="isVisa">Укажите страну назначения. <RouterLink to="/catalog/visa-documents">Визовые документы по странам →</RouterLink></p>
        <p v-else-if="calendar">Выберите город подачи и дату приезда. Укажите последний день приёма документов с учётом выходных.</p>
        <p v-else-if="resource === 'visa-documents'">Выберите страну в фильтре, чтобы увидеть её перечень документов.</p>
        <p v-else-if="serviceClass?.Id === 6">Программу, риски и страховую сумму укажите в покрытии варианта.</p>
        <p v-else-if="serviceClass">Услуги этого класса. Для создания достаточно названия.</p>
        <p v-else-if="isExcursion">Место встречи, время проведения, транспорт и отели выезда.</p>
        <p v-else-if="resource === 'service-types'">Справочники пользовательских классов появятся в меню «Транспорт и услуги».</p>
        <p v-else>Создание, редактирование, фильтрация и сортировка.</p>
    </div>
    <button class="primary" :disabled="(resource === 'service-items' && !serviceClass) || (calendar && !visaName)" @click="openCreate">Добавить</button>
  </div>
  <div v-if="error && !editorOpen" class="error-box">{{error}}
    <button class="secondary" @click="resource === 'service-items' && !serviceClass ? catalogs.refresh() : load()">Повторить</button>
  </div>
  <div v-if="resource === 'service-types' && catalogs.error" class="error-box">
    Не удалось обновить меню услуг. <button class="secondary" @click="catalogs.refresh()">Повторить</button>
  </div>
  <div class="panel">
   <form v-if="schema?.filters.length" class="catalog-filters" @submit.prevent="page=1;load()">
    <div v-for="field in schema.filters" :key="field.name" class="field"><label>{{field.label}}</label>
     <select v-if="field.name === 'RoleCode'" v-model="filters.RoleCode">
        <option value="">Все</option>
        <option v-for="role in partnerRoles" :key="role.code" :value="role.code">{{ role.label }}</option>
     </select>
     <RemoteLookup v-else-if="filterLookup(field.name)" v-model="filters[field.name]" :endpoint="filterLookup(field.name)!.endpoint" :value-key="filterLookup(field.name)!.valueKey" :dependency-value="filterLookup(field.name)!.dependsOn?filters[filterLookup(field.name)!.dependsOn!]:null" :filter-name="filterLookup(field.name)!.filterName" /><select v-else-if="field.kind==='boolean'" v-model="filters[field.name]"><option value="">Все</option><option value="true">Да</option><option value="false">Нет</option></select><input v-else v-model="filters[field.name]" :type="field.kind==='number'?'number':field.kind==='date'?'date':'text'" /></div>
    <button class="secondary">Применить</button>
   </form>
   <div class="table-wrap"><table><thead><tr><th v-for="column in columns" :key="column" :class="{ sortable: !['RoleCodes', 'CountryNames'].includes(column) }" @click="toggleSort(column)">{{fieldLabel(column)}} <span v-if="sortBy===sortKey(column)">{{sortDirection===0?'↑':'↓'}}</span></th></tr></thead><tbody>
   <tr v-if="loading"><td :colspan="columns.length||1">Загрузка…</td></tr><tr v-else-if="!items.length"><td :colspan="columns.length||1" class="muted">Нет данных.</td></tr>
   <tr v-for="(item,index) in items" :key="String(item.Id??index)" class="editable-row" @click="openEdit(item)">
      <td v-for="column in columns" :key="column">
        {{ column === 'RoleCodes' ? roleNames(item[column]) : column === 'RoutePointMode' ? routeModeLabel(item[column]) : display(item[column]) }}
        <RouterLink
            v-if="resource === 'service-types' && column === 'Name' && catalogs.classes.some(entry => entry.Id === item.Id)"
            :to="'/catalog/service-items/' + item.Id"
            class="service-link"
            @click.stop
        >Услуги →</RouterLink>
        <RouterLink
            v-if="resource === 'service-types' && column === 'Name' && catalogs.classes.some(entry => entry.Id === item.Id)"
            :to="'/catalog/service-types/' + item.Id + '/parameters'"
            class="service-link"
            @click.stop
        >Параметры →</RouterLink>
        <RouterLink
            v-if="serviceClass && column === 'Name'"
            :to="'/catalog/service-items/' + serviceClass.Id + '/variants/' + item.Id"
            class="service-link"
            @click.stop
        >{{ serviceClass.Id === 6 ? 'Варианты и покрытие →' : 'Варианты →' }}</RouterLink>
        <RouterLink v-if="isVisa && column === 'Name'" :to="'/catalog/visa-deadlines/' + item.Id"
            class="service-link" @click.stop>Календарь подачи →</RouterLink>
      </td>
   </tr>
  </tbody></table></div><div class="pager"><span class="muted">Всего: {{total}}</span><div><button class="secondary" :disabled="page<=1" @click="page--;load()">Назад</button> <button class="secondary" :disabled="page*20>=total" @click="page++;load()">Далее</button></div></div></div>
  <div v-if="editorOpen" class="modal-backdrop" @click.self="close()"><form class="catalog-editor" @submit.prevent="save()"><div class="editor-header"><div><p class="eyebrow">{{editingId?'Редактирование':'Создание'}}</p><h2>{{title}}</h2></div><button type="button" class="secondary" @click="close()">Закрыть</button></div>
  <div v-if="error" role="alert" class="error-box">
    {{ error }}
    <button v-if="conflict" type="button" class="secondary" @click="reloadRecord">Загрузить актуальную запись</button>
  </div>
  <ServiceTypeFields
      v-if="resource === 'service-types'"
      :record="editingRecord"
      :form="form"
      :errors="fieldErrors"
      :saving="saving"
  />
  <ServiceItemFields
      v-else-if="resource === 'service-items' || isExcursion"
      :excursion="isExcursion"
      :visa="isVisa"
      v-model:start-hotel-ids="startHotelIds"
      v-model:transport-ids="transportIds"
      :form="form"
      :errors="fieldErrors"
      :saving="saving"
  />
  <PartnerFields
      v-else-if="resource === 'partners' || resource === 'partner-groups'"
      v-model:roles="roleCodes"
      :id="editingId"
      :group="resource === 'partner-groups'"
      :form="form"
      :errors="fieldErrors"
      :saving="saving"
  />
  <div v-else class="form-grid">
   <div v-if="resource === 'visa-documents'" class="field wide">
      <label>Страны назначения</label>
      <RemoteMultiLookup v-model="countryIds" endpoint="/api/v1/geography/countries" placeholder="Выберите страны" />
      <small v-for="message in fieldErrors.CountryIds" :key="message" role="alert">{{ message }}</small>
   </div>
   <div v-for="field in schema?.fields" :key="field.name" class="field" :class="{wide:field.kind==='textarea'}"><label>{{field.label}}</label><RemoteLookup v-if="formLookup(field.name)" v-model="form[field.name]" :endpoint="formLookup(field.name)!.endpoint" :value-key="formLookup(field.name)!.valueKey" :dependency-value="formLookup(field.name)!.dependsOn?form[formLookup(field.name)!.dependsOn!]:null" :filter-name="formLookup(field.name)!.filterName" :nullable="field.nullable" /><input v-else-if="field.kind==='boolean'" type="checkbox" :checked="Boolean(form[field.name])" @change="form[field.name]=($event.target as HTMLInputElement).checked" /><textarea v-else-if="field.kind==='textarea'" :value="String(form[field.name]??'')" @input="form[field.name]=($event.target as HTMLTextAreaElement).value"></textarea><input v-else :value="String(form[field.name]??'')" :type="field.kind==='number'?'number':field.kind==='date'?'date':field.kind==='time'?'time':'text'" @input="form[field.name]=($event.target as HTMLInputElement).value" />
      <small v-for="message in fieldErrors[field.name]" :key="message" role="alert">{{ message }}</small>
   </div>
  </div>
  <div class="actions">
    <button v-if="editingId && schema?.removable" type="button" class="secondary" :disabled="saving" @click="confirmRemoval">Удалить</button>
    <button class="primary" :disabled="saving || (isExcursion && !form.CityId)">{{saving?'Сохранение…':'Сохранить'}}</button></div></form></div>
 </section>
</template>
<style scoped>
.service-link { margin-left: 12px; white-space: nowrap; text-decoration: underline; }
.catalog-filters{position:relative;z-index:10;display:grid;grid-template-columns:repeat(auto-fit,minmax(210px,1fr));align-items:end;gap:14px;padding:18px;border-bottom:1px solid var(--border);overflow:visible;background:#fff;border-radius:10px 10px 0 0}
.catalog-filters .field{min-width:0}.catalog-filters>.secondary{height:42px;justify-self:start}.sortable{cursor:pointer;white-space:nowrap}.editable-row{cursor:pointer}.editable-row:hover{background:#eff5f2}.modal-backdrop{position:fixed;z-index:30;inset:0;background:#172a2499;padding:30px;overflow:auto}.catalog-editor{max-width:900px;margin:auto;background:#fff;border-radius:12px;padding:24px}.editor-header{display:flex;align-items:start;justify-content:space-between;margin-bottom:20px}.editor-header h2{margin:4px 0}
@media(max-width:700px){.catalog-filters{grid-template-columns:1fr}.catalog-filters>.secondary{width:100%}}
</style>
