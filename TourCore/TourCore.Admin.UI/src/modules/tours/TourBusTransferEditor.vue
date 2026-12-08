<script setup lang="ts">
import { computed,onMounted,reactive,ref } from 'vue'
import type { TourBusTransferDto,TourServiceDto } from '@/api/contracts'
import { tourBusTransferApi } from '@/api/resources'
import RemoteMultiLookup from '@/components/RemoteMultiLookup.vue'

const props=defineProps<{tourId:number;tourRevision:number;service:TourServiceDto}>(),emit=defineEmits<{close:[];saved:[]}>()
const form=reactive<TourBusTransferDto>({DepartureCountryIds:[],DepartureCityIds:[],ArrivalCountryIds:[],ArrivalCityIds:[],BusTransferIds:[],BoardingPointIds:[],TransportIds:[],DepartureTimeFrom:'00:00',DepartureTimeTo:'23:59',ArrivalTimeFrom:'00:00',ArrivalTimeTo:'23:59'})
const error=ref(''),loading=ref(true),saving=ref(false)
const routeSelected=computed(()=>form.DepartureCityIds.length>0&&form.ArrivalCityIds.length>0)
const transferFilters=computed(()=>({CityFromId:form.DepartureCityIds,CityToId:form.ArrivalCityIds}))
function time(value:string|undefined){const match=String(value??'').match(/(?:T|^)(\d{2}:\d{2})(?::\d{2})?/);return match?.[1]??'00:00'}
function command():TourBusTransferDto{return{...form,DepartureTimeFrom:`${form.DepartureTimeFrom}:00`,DepartureTimeTo:`${form.DepartureTimeTo}:00`,ArrivalTimeFrom:`${form.ArrivalTimeFrom}:00`,ArrivalTimeTo:`${form.ArrivalTimeTo}:00`}}
function validate(){
 const required:Array<[number[],string]>=[[form.DepartureCountryIds,'Выберите страну отправления.'],[form.DepartureCityIds,'Выберите город отправления.'],[form.ArrivalCountryIds,'Выберите страну прибытия.'],[form.ArrivalCityIds,'Выберите город прибытия.'],[form.BusTransferIds,'Выберите автобусный переезд.']]
 const missing=required.find(([values])=>!values.length);if(missing)return missing[1]
 if(form.DepartureTimeFrom>form.DepartureTimeTo)return 'Начало времени отправления не может быть позже окончания.'
 if(form.ArrivalTimeFrom>form.ArrivalTimeTo)return 'Начало времени прибытия не может быть позже окончания.'
 return ''
}
async function load(){error.value='';try{const data=await tourBusTransferApi.get(props.tourId,props.service.Id);Object.assign(form,data,{DepartureTimeFrom:time(data.DepartureTimeFrom),DepartureTimeTo:time(data.DepartureTimeTo),ArrivalTimeFrom:time(data.ArrivalTimeFrom),ArrivalTimeTo:time(data.ArrivalTimeTo)})}catch(e){error.value=e instanceof Error?e.message:'Ошибка загрузки автобусного переезда'}finally{loading.value=false}}
async function save(){const validation=validate();if(validation){error.value=validation;return}saving.value=true;error.value='';try{const data=await tourBusTransferApi.replace(props.tourId,props.service.Id,command(),props.tourRevision);Object.assign(form,data,{DepartureTimeFrom:time(data.DepartureTimeFrom),DepartureTimeTo:time(data.DepartureTimeTo),ArrivalTimeFrom:time(data.ArrivalTimeFrom),ArrivalTimeTo:time(data.ArrivalTimeTo)});emit('saved')}catch(e){error.value=e instanceof Error?e.message:'Ошибка сохранения автобусного переезда'}finally{saving.value=false}}
onMounted(load)
</script>

<template>
 <div class="modal-backdrop" @click.self="emit('close')"><section class="modal">
  <div class="modal-header"><div><p class="eyebrow">Услуга {{service.Name}}</p><h2>Автобусный переезд</h2><p>Маршрут, допустимые варианты, места посадки, транспорт и интервалы времени.</p></div><button class="secondary" @click="emit('close')">Закрыть</button></div>
  <div v-if="error" class="error-box">{{error}}</div><p v-if="loading">Загрузка…</p>
  <form v-else @submit.prevent="save">
   <div class="section-card"><h3>Маршрут</h3><div class="form-grid">
    <div class="field"><label>Страны отправления *</label><RemoteMultiLookup v-model="form.DepartureCountryIds" endpoint="/api/v1/geography/countries" placeholder="Выберите страны" /></div>
    <div class="field"><label>Города отправления *</label><RemoteMultiLookup v-model="form.DepartureCityIds" endpoint="/api/v1/geography/cities" filter-name="CountryId" :dependency-value="form.DepartureCountryIds" placeholder="Выберите города" /></div>
    <div class="field"><label>Страны прибытия *</label><RemoteMultiLookup v-model="form.ArrivalCountryIds" endpoint="/api/v1/geography/countries" placeholder="Выберите страны" /></div>
    <div class="field"><label>Города прибытия *</label><RemoteMultiLookup v-model="form.ArrivalCityIds" endpoint="/api/v1/geography/cities" filter-name="CountryId" :dependency-value="form.ArrivalCountryIds" placeholder="Выберите города" /></div>
   </div></div>
   <div class="section-card"><h3>Варианты и ограничения</h3><div class="form-grid">
    <div class="field wide"><label>Автобусные переезды *</label><RemoteMultiLookup v-if="routeSelected" v-model="form.BusTransferIds" endpoint="/api/v1/bus/transfers" :filters="transferFilters" placeholder="Выберите варианты переезда" /><p v-else class="field-hint">Сначала выберите города отправления и прибытия.</p></div>
    <div class="field"><label>Места посадки</label><RemoteMultiLookup v-if="form.BusTransferIds.length" v-model="form.BoardingPointIds" endpoint="/api/v1/bus/transfer-points" filter-name="BusTransferId" :dependency-value="form.BusTransferIds" placeholder="Все точки выбранных переездов" /><p v-else class="field-hint">Сначала выберите автобусный переезд.</p></div>
    <div class="field"><label>Транспорт</label><RemoteMultiLookup v-model="form.TransportIds" endpoint="/api/v1/transportation/transports" placeholder="Без ограничений" /></div>
   </div></div>
   <div class="section-card"><h3>Допустимое время</h3><div class="time-grid">
    <div class="field"><label>Отправление с</label><input v-model="form.DepartureTimeFrom" type="time" required /></div><div class="field"><label>Отправление по</label><input v-model="form.DepartureTimeTo" type="time" required /></div>
    <div class="field"><label>Прибытие с</label><input v-model="form.ArrivalTimeFrom" type="time" required /></div><div class="field"><label>Прибытие по</label><input v-model="form.ArrivalTimeTo" type="time" required /></div>
   </div></div>
   <div class="actions"><button class="primary" :disabled="saving">{{saving?'Сохранение…':'Сохранить автобусный переезд'}}</button></div>
  </form>
 </section></div>
</template>

<style scoped>
.modal-backdrop{position:fixed;z-index:30;inset:0;background:#101a2a99;padding:30px;overflow:auto}.modal{max-width:1050px;margin:auto;background:#f8f9fb;border-radius:12px;padding:24px;box-shadow:0 20px 60px #0004}.modal-header{display:flex;align-items:flex-start;justify-content:space-between;gap:20px;margin-bottom:20px}.modal-header h2{margin:3px 0}.modal-header p{margin:0}.section-card{margin-bottom:14px;padding:18px;border:1px solid var(--border);border-radius:10px;background:#fff}.section-card h3{margin:0 0 14px;font-size:15px}.time-grid{display:grid;grid-template-columns:repeat(4,minmax(130px,1fr));gap:14px}.wide{grid-column:1/-1}@media(max-width:750px){.modal-backdrop{padding:12px}.time-grid{grid-template-columns:repeat(2,1fr)}}
.field-hint{min-height:42px;margin:0;padding:11px 12px;border:1px dashed #cbd5e1;border-radius:8px;background:#f8fafc;color:#718097;font-size:13px}
</style>
