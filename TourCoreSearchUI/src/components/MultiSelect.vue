<script setup lang="ts">
import {computed,ref} from 'vue'
import type {LookupItem} from '@/api/contracts'
import {useDismissiblePopover} from '@/composables/useDismissiblePopover'
const props=withDefaults(defineProps<{modelValue:number[];items:LookupItem[];placeholder:string;allLabel?:string;disabled?:boolean;allowEmpty?:boolean;showAllOption?:boolean}>(),{allLabel:'Все',disabled:false,allowEmpty:true,showAllOption:true})
const emit=defineEmits<{(e:'update:modelValue',value:number[]):void}>()
const root=ref<HTMLElement|null>(null),open=ref(false),query=ref('')
const selected=computed(()=>new Set(props.modelValue))
const selectedItems=computed(()=>props.modelValue.map(id=>props.items.find(item=>item.Id===id)).filter((item):item is LookupItem=>Boolean(item)))
const filtered=computed(()=>{const q=query.value.trim().toLocaleLowerCase('ru');return q?props.items.filter(x=>`${x.Name} ${x.Code??''}`.toLocaleLowerCase('ru').includes(q)):props.items})
const label=computed(()=>{if(!selectedItems.value.length)return props.allowEmpty&&props.showAllOption?props.allLabel:props.placeholder;const visible=selectedItems.value.slice(0,2).map(item=>item.Name).join(', ');const remaining=selectedItems.value.length-2;return remaining>0?`${visible}, +${remaining}`:visible})
function toggle(id:number){const next=selected.value.has(id)?props.modelValue.filter(x=>x!==id):[...props.modelValue,id];if(!props.allowEmpty&&!next.length)return;emit('update:modelValue',next)}
function clear(){emit('update:modelValue',[]);query.value=''}
useDismissiblePopover(root,open)
</script>
<template><div ref="root" class="multi" :class="{disabled}"><button type="button" class="multi-trigger" :disabled="disabled" @click="open=!open"><span>{{label||placeholder}}</span><b>⌄</b></button><div v-if="open" class="multi-menu"><div class="multi-search"><span v-for="item in selectedItems" :key="item.Id" class="selected-chip">{{item.Name}}<button type="button" :aria-label="`Удалить ${item.Name}`" @click="toggle(item.Id)">×</button></span><input v-model="query" :placeholder="selectedItems.length?'Добавить…':placeholder"></div><button v-if="allowEmpty&&showAllOption" type="button" class="all-option" @click="clear">✓ {{allLabel}}</button><div class="multi-options"><label v-for="item in filtered" :key="item.Id"><input type="checkbox" :checked="selected.has(item.Id)" @change="toggle(item.Id)"><span>{{item.Name}}</span><small v-if="item.Code">{{item.Code}}</small></label><p v-if="!filtered.length">Ничего не найдено</p></div></div></div></template>
