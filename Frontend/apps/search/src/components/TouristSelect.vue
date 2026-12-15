<script setup lang="ts">
import {computed,ref} from 'vue'
import {useDismissiblePopover} from '@/composables/useDismissiblePopover'

const props=withDefaults(defineProps<{adults:number;children:number[];maxAdults?:number;maxChildren?:number;minChildAge?:number;maxChildAge?:number;defaultChildAge?:number}>(),{maxAdults:20,maxChildren:10,minChildAge:0,maxChildAge:17,defaultChildAge:2})
const emit=defineEmits<{(e:'update:adults',value:number):void;(e:'update:children',value:number[]):void}>()
const root=ref<HTMLElement|null>(null),open=ref(false)
const summary=computed(()=>`Взрослые ${props.adults}${props.children.length?`, дети ${props.children.length} (${props.children.join(', ')})`:''}`)
function changeAdults(delta:number){emit('update:adults',Math.min(props.maxAdults,Math.max(1,props.adults+delta)))}
function changeChildren(delta:number){if(delta>0&&props.children.length<props.maxChildren)emit('update:children',[...props.children,props.defaultChildAge]);else if(delta<0&&props.children.length)emit('update:children',props.children.slice(0,-1))}
function changeAge(index:number,delta:number){const values=[...props.children];values[index]=Math.min(props.maxChildAge,Math.max(props.minChildAge,(values[index]??props.defaultChildAge)+delta));emit('update:children',values)}
function close(){open.value=false}
useDismissiblePopover(root,open,close)
</script>

<template><div ref="root" class="tourists-control"><button type="button" class="tourists-trigger" :title="summary" @click="open=!open"><b>{{summary}}</b><em>⌄</em></button><div v-if="open" class="tourists-popover"><div class="tourist-counter"><strong>Взрослые</strong><div><button type="button" :disabled="adults<=1" aria-label="Уменьшить количество взрослых" @click="changeAdults(-1)">−</button><span>{{adults}}</span><button type="button" :disabled="adults>=maxAdults" aria-label="Увеличить количество взрослых" @click="changeAdults(1)">+</button></div></div><div class="tourist-counter"><strong>Дети</strong><div><button type="button" :disabled="!children.length" aria-label="Уменьшить количество детей" @click="changeChildren(-1)">−</button><span>{{children.length}}</span><button type="button" :disabled="children.length>=maxChildren" aria-label="Добавить ребёнка" @click="changeChildren(1)">+</button></div></div><div v-for="(age,index) in children" :key="index" class="tourist-counter child-age"><strong>Возраст {{index+1}}-го ребёнка</strong><div><button type="button" :disabled="age<=minChildAge" :aria-label="`Уменьшить возраст ${index+1}-го ребёнка`" @click="changeAge(index,-1)">−</button><span>{{age}}</span><button type="button" :disabled="age>=maxChildAge" :aria-label="`Увеличить возраст ${index+1}-го ребёнка`" @click="changeAge(index,1)">+</button></div></div></div></div></template>
