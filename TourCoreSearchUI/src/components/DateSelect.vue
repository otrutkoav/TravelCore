<script setup lang="ts">
import {computed,ref} from 'vue'
import {useDismissiblePopover} from '@/composables/useDismissiblePopover'

interface CalendarDay{key:string;day:number;current:boolean;disabled:boolean}
const props=withDefaults(defineProps<{modelValue:string[];disabled?:boolean;availableDates?:string[];minDate?:string;maxSelection?:number}>(),{availableDates:()=>[],maxSelection:31})
const emit=defineEmits<{(e:'update:modelValue',value:string[]):void}>()
const root=ref<HTMLElement|null>(null),open=ref(false),draft=ref<string[]>([]),anchor=ref<string|null>(null)
const now=new Date(),today=key(now),viewMonth=ref(new Date(now.getFullYear(),now.getMonth(),1))
const effectiveMinDate=computed(()=>props.minDate??today),availableSet=computed(()=>new Set(props.availableDates))
const selected=computed(()=>new Set(draft.value))
const summary=computed(()=>{if(!props.modelValue.length)return 'Выберите даты';const values=[...props.modelValue].sort().map(shortDate);const visible=values.slice(0,2).join(', ');return values.length>2?`${visible}, +${values.length-2}`:visible})
const secondMonth=computed(()=>addMonths(viewMonth.value,1))

function key(value:Date){return `${value.getFullYear()}-${String(value.getMonth()+1).padStart(2,'0')}-${String(value.getDate()).padStart(2,'0')}`}
function parse(value:string){const parts=value.split('-');return new Date(Number(parts[0]!),Number(parts[1]!)-1,Number(parts[2]!))}
function addMonths(value:Date,amount:number){return new Date(value.getFullYear(),value.getMonth()+amount,1)}
function monthTitle(value:Date){return new Intl.DateTimeFormat('ru-RU',{month:'long',year:'numeric'}).format(value).replace(/^./,letter=>letter.toUpperCase())}
function shortDate(value:string){return new Intl.DateTimeFormat('ru-RU',{day:'2-digit',month:'short'}).format(parse(value)).replace('.','.')}
function isAvailable(value:string){return value>=effectiveMinDate.value&&(!availableSet.value.size||availableSet.value.has(value))}
function days(month:Date){const first=new Date(month.getFullYear(),month.getMonth(),1),start=(first.getDay()+6)%7,result:CalendarDay[]=[];for(let index=0;index<42;index++){const date=new Date(first.getFullYear(),first.getMonth(),index-start+1),value=key(date);result.push({key:value,day:date.getDate(),current:date.getMonth()===month.getMonth(),disabled:!isAvailable(value)})}return result}
function range(from:string,to:string){const start=parse(from),end=parse(to),direction=start<=end?1:-1,result:string[]=[];for(const current=new Date(start);direction>0?current<=end:current>=end;current.setDate(current.getDate()+direction)){const value=key(current);if(isAvailable(value))result.push(value);if(result.length===props.maxSelection)break}return result.sort()}
function choose(day:CalendarDay,event:MouseEvent){if(day.disabled||!day.current)return;if(event.ctrlKey||event.metaKey){draft.value=selected.value.has(day.key)?draft.value.filter(value=>value!==day.key):[...draft.value,day.key].sort().slice(0,props.maxSelection);anchor.value=null;return}if(!anchor.value){draft.value=[day.key];anchor.value=day.key;return}draft.value=range(anchor.value,day.key);anchor.value=null}
function remove(value:string){draft.value=draft.value.filter(item=>item!==value);if(anchor.value===value)anchor.value=null}
function toggleOpen(){if(open.value){close();return}draft.value=[...props.modelValue];anchor.value=null;const first=[...draft.value].sort()[0];if(first){const date=parse(first);viewMonth.value=new Date(date.getFullYear(),date.getMonth(),1)}open.value=true}
function apply(){emit('update:modelValue',[...new Set(draft.value)].sort().slice(0,props.maxSelection));close()}
function reset(){draft.value=[];anchor.value=null}
function close(){open.value=false;anchor.value=null}
useDismissiblePopover(root,open,close)
</script>

<template><div ref="root" class="date-select"><button type="button" class="date-trigger" :disabled="disabled" :title="summary" @click="toggleOpen"><span>{{summary}}</span><b>▣</b></button><div v-if="open" class="date-menu"><div class="date-selection-row"><strong>Выберите даты начала тура</strong><div class="date-chips"><span v-for="value in draft" :key="value">{{shortDate(value)}}<button type="button" :aria-label="`Удалить ${shortDate(value)}`" @click="remove(value)">×</button></span></div></div><div class="calendar-navigation"><button type="button" aria-label="Предыдущий месяц" @click="viewMonth=addMonths(viewMonth,-1)">‹</button><button type="button" aria-label="Следующий месяц" @click="viewMonth=addMonths(viewMonth,1)">›</button></div><div class="calendars"><div v-for="month in [viewMonth,secondMonth]" :key="month.toISOString()" class="calendar"><h4>{{monthTitle(month)}}</h4><div class="weekdays"><span v-for="name in ['Пн','Вт','Ср','Чт','Пт','Сб','Вс']" :key="name">{{name}}</span></div><div class="calendar-days"><button v-for="day in days(month)" :key="day.key" type="button" :disabled="day.disabled||!day.current" :class="{selected:selected.has(day.key),outside:!day.current,anchor:anchor===day.key}" @click="choose(day,$event)">{{day.day}}</button></div></div></div><div class="calendar-footer"><small>* Для выбора отдельных дат удерживайте Ctrl</small><div><button type="button" class="secondary-button" @click="reset">Сбросить</button><button type="button" class="primary-button" :disabled="!draft.length" @click="apply">Применить</button></div></div></div></div></template>
