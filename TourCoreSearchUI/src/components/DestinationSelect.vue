<script setup lang="ts">
import {computed,ref} from 'vue'
import type {LookupItem} from '@/api/contracts'
import {useDismissiblePopover} from '@/composables/useDismissiblePopover'

const props=defineProps<{countryIds:number[];cityIds:number[];countries:LookupItem[];cities:LookupItem[];disabled?:boolean}>()
const emit=defineEmits<{(e:'update:countryIds',value:number[]):void;(e:'update:cityIds',value:number[]):void}>()
const root=ref<HTMLElement|null>(null),open=ref(false),query=ref(''),activeCountryId=ref<number|null>(null)
const activeCountry=computed(()=>props.countries.find(item=>item.Id===activeCountryId.value))
const selectedCountries=computed(()=>props.countryIds.map(id=>props.countries.find(item=>item.Id===id)).filter((item):item is LookupItem=>Boolean(item)))
const activeCities=computed(()=>props.cities.filter(item=>item.CountryId===activeCountryId.value))
const selectedActiveCityIds=computed(()=>props.cityIds.filter(id=>activeCities.value.some(city=>city.Id===id)))
const filteredCountries=computed(()=>filter(props.countries))
const filteredCities=computed(()=>filter(activeCities.value))
const summary=computed(()=>{if(!selectedCountries.value.length)return 'Куда';const visible=selectedCountries.value.slice(0,2).map(selectionLabel).join('; ');const remaining=selectedCountries.value.length-2;return remaining>0?`${visible}; +${remaining}`:visible})

function filter(items:LookupItem[]){const value=query.value.trim().toLocaleLowerCase('ru');return value?items.filter(item=>`${item.Name} ${item.Code??''}`.toLocaleLowerCase('ru').includes(value)):items}
function countryCities(countryId:number){return props.cities.filter(city=>city.CountryId===countryId&&props.cityIds.includes(city.Id))}
function selectionLabel(country:LookupItem){const cities=countryCities(country.Id);if(!cities.length)return `${country.Name}: все города`;const visible=cities.slice(0,2).map(city=>city.Name).join(', ');return `${country.Name}: ${visible}${cities.length>2?` +${cities.length-2}`:''}`}
function chooseCountry(id:number){if(!props.countryIds.includes(id))emit('update:countryIds',[...props.countryIds,id]);activeCountryId.value=id;query.value=''}
function removeCountry(id:number){emit('update:countryIds',props.countryIds.filter(value=>value!==id));emit('update:cityIds',props.cityIds.filter(cityId=>props.cities.find(city=>city.Id===cityId)?.CountryId!==id));if(activeCountryId.value===id)activeCountryId.value=null}
function selectAllCities(){emit('update:cityIds',props.cityIds.filter(id=>!activeCities.value.some(city=>city.Id===id)))}
function toggleCity(id:number){emit('update:cityIds',props.cityIds.includes(id)?props.cityIds.filter(value=>value!==id):[...props.cityIds,id])}
function showCountries(){activeCountryId.value=null;query.value=''}
function toggleOpen(){open.value=!open.value;showCountries()}
function close(){open.value=false;showCountries()}
useDismissiblePopover(root,open,close)
</script>

<template><div ref="root" class="multi destination-select" :class="{disabled}"><button type="button" class="multi-trigger" :disabled="disabled" :title="summary" @click="toggleOpen"><span>{{summary}}</span><b>⌄</b></button><div v-if="open" class="multi-menu destination-menu"><div class="destination-selections"><span v-for="country in selectedCountries" :key="country.Id" class="destination-selection" :class="{active:activeCountryId===country.Id}"><button type="button" class="destination-selection-label" @click="chooseCountry(country.Id)">{{selectionLabel(country)}}</button><button type="button" class="destination-selection-remove" :aria-label="`Удалить ${country.Name}`" @click="removeCountry(country.Id)">×</button></span></div><div class="multi-search destination-search"><input v-model="query" :placeholder="activeCountry?'Найти город':'Найти страну'"></div><template v-if="!activeCountry"><div class="destination-caption">Выберите страну, чтобы настроить города</div><div class="multi-options destination-options"><button v-for="country in filteredCountries" :key="country.Id" type="button" :class="{selected:countryIds.includes(country.Id)}" @click="chooseCountry(country.Id)">{{country.Name}}<small v-if="countryIds.includes(country.Id)">{{selectionLabel(country).replace(`${country.Name}: `,'')}}</small></button><p v-if="!filteredCountries.length">Ничего не найдено</p></div></template><template v-else><button type="button" class="back-to-countries" @click="showCountries">← К списку стран</button><div class="active-country-title">{{activeCountry.Name}}</div><div class="multi-options destination-options"><label class="destination-all"><input type="checkbox" :checked="selectedActiveCityIds.length===0" @change="selectAllCities"><span>Все города</span></label><label v-for="city in filteredCities" :key="city.Id"><input type="checkbox" :checked="cityIds.includes(city.Id)" @change="toggleCity(city.Id)"><span>{{city.Name}}</span><small v-if="city.Code">{{city.Code}}</small></label><p v-if="!filteredCities.length">Города не найдены</p></div></template></div></div></template>
