<script setup lang="ts">
import {computed} from 'vue'
import MultiSelect from './MultiSelect.vue'
import DestinationSelect from './DestinationSelect.vue'
import TourTypeSelect from './TourTypeSelect.vue'
import DateSelect from './DateSelect.vue'
import DurationSelect from './DurationSelect.vue'
import TouristSelect from './TouristSelect.vue'
import type {LookupItem} from '@/api/contracts'

const props=defineProps<{departureCities:LookupItem[];countries:LookupItem[];destinationCities:LookupItem[];tourTypes:LookupItem[];tours:LookupItem[];availableStartDates?:string[];minStartDate?:string;maxStartDates?:number;durationOptions?:number[];maxAdults?:number;maxChildren?:number;minChildAge?:number;maxChildAge?:number;defaultChildAge?:number;loading:boolean;searching:boolean}>()
const emit=defineEmits<{(e:'search'):void}>()
const departureCityIds=defineModel<number[]>('departureCityIds',{required:true}),withoutRoute=defineModel<boolean>('withoutRoute',{required:true})
const destinationCountryIds=defineModel<number[]>('destinationCountryIds',{required:true}),destinationCityIds=defineModel<number[]>('destinationCityIds',{required:true})
const tourTypeIds=defineModel<number[]>('tourTypeIds',{required:true}),tourIds=defineModel<number[]>('tourIds',{required:true}),startDates=defineModel<string[]>('startDates',{required:true})
const durationFrom=defineModel<number>('durationFrom',{required:true}),durationTo=defineModel<number>('durationTo',{required:true}),adults=defineModel<number>('adults',{required:true}),children=defineModel<number[]>('children',{required:true})
const withoutTransferId=-1
const departureOptions=computed<LookupItem[]>(()=>[{Id:withoutTransferId,Name:'Без переезда'},...props.departureCities])
const departureSelection=computed({get:()=>withoutRoute.value?[withoutTransferId,...departureCityIds.value]:departureCityIds.value,set:(value:number[])=>{withoutRoute.value=value.includes(withoutTransferId);departureCityIds.value=value.filter(id=>id!==withoutTransferId)}})
</script>
<template><form class="search-panel compact-search-panel" @submit.prevent="emit('search')"><div class="primary-search-row"><label class="field search-control"><span>Откуда</span><MultiSelect v-model="departureSelection" :items="departureOptions" placeholder="Выберите город" :show-all-option="false" :disabled="loading"/></label><label class="field search-control"><span>Куда</span><DestinationSelect v-model:country-ids="destinationCountryIds" v-model:city-ids="destinationCityIds" :countries="countries" :cities="destinationCities" :disabled="loading"/></label><label class="field search-control"><span>Тип тура</span><TourTypeSelect v-model="tourTypeIds" :items="tourTypes" :disabled="loading"/></label><label class="field search-control"><span>Тур</span><MultiSelect v-model="tourIds" :items="tours" placeholder="Найти тур" all-label="Все туры" :disabled="loading"/></label><div class="field search-control"><span>Когда</span><DateSelect v-model="startDates" :disabled="loading" :available-dates="availableStartDates" :min-date="minStartDate" :max-selection="maxStartDates"/></div><div class="search-control"><DurationSelect v-model:from="durationFrom" v-model:to="durationTo" :options="durationOptions"/></div><div class="field search-control"><span>Туристы</span><TouristSelect v-model:adults="adults" v-model:children="children" :max-adults="maxAdults" :max-children="maxChildren" :min-child-age="minChildAge" :max-child-age="maxChildAge" :default-child-age="defaultChildAge"/></div><button class="primary-button compact-search-button" :disabled="searching||loading" :aria-label="searching?'Выполняется поиск':'Найти туры'">{{searching?'…':'⌕'}}</button></div></form></template>
<style scoped>
.compact-search-panel{padding:14px 16px;border-radius:12px;overflow:visible}.primary-search-row{display:grid;grid-template-columns:minmax(145px,.9fr) minmax(175px,1.05fr) minmax(130px,.78fr) minmax(155px,.92fr) minmax(145px,.8fr) minmax(220px,1.05fr) minmax(180px,1fr) 52px;gap:8px;align-items:end}.search-control{min-width:0}.search-control>span{font-size:10px;text-transform:uppercase;letter-spacing:.05em;color:#73827c}.compact-search-button{width:52px;height:42px;min-width:0;padding:0;font-size:27px;line-height:1}@media(max-width:1350px){.primary-search-row{grid-template-columns:repeat(4,minmax(0,1fr))}.compact-search-button{width:100%}}@media(max-width:760px){.compact-search-panel{padding:12px}.primary-search-row{grid-template-columns:1fr}.compact-search-button{height:46px}}
</style>
