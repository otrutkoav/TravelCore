<script setup lang="ts">
import {computed,ref} from 'vue'
import type {LookupItem} from '@/api/contracts'
import {useDismissiblePopover} from '@/composables/useDismissiblePopover'

const props=defineProps<{modelValue:number[];items:LookupItem[];disabled?:boolean}>()
const emit=defineEmits<{(e:'update:modelValue',value:number[]):void}>()
const root=ref<HTMLElement|null>(null),open=ref(false),query=ref(''),activeRootId=ref<number|null>(null)
const roots=computed(()=>props.items.filter(item=>!item.ParentId||!props.items.some(parent=>parent.Id===item.ParentId)))
const activeRoot=computed(()=>roots.value.find(item=>item.Id===activeRootId.value))
const activeBranch=computed(()=>activeRoot.value?branch(activeRoot.value.Id):[])
const filteredRoots=computed(()=>filter(roots.value))
const filteredBranch=computed(()=>filter(activeBranch.value.filter(item=>item.Id!==activeRootId.value)))
const selectedRoots=computed(()=>roots.value.filter(rootItem=>branch(rootItem.Id).some(item=>props.modelValue.includes(item.Id))))
const allActiveSelected=computed(()=>activeBranch.value.length>0&&activeBranch.value.every(item=>props.modelValue.includes(item.Id)))
const summary=computed(()=>{if(!props.modelValue.length)return 'Все типы';const visible=selectedRoots.value.slice(0,2).map(selectionLabel).join('; ');const remaining=selectedRoots.value.length-2;return remaining>0?`${visible}; +${remaining}`:visible||`Выбрано: ${props.modelValue.length}`})

function children(parentId:number){return props.items.filter(item=>item.ParentId===parentId)}
function branch(rootId:number){const result:LookupItem[]=[];const visit=(id:number)=>{const item=props.items.find(value=>value.Id===id);if(!item||result.some(value=>value.Id===id))return;result.push(item);children(id).forEach(child=>visit(child.Id))};visit(rootId);return result}
function depth(item:LookupItem){let result=0,current=item;while(current.ParentId){const parent=props.items.find(value=>value.Id===current.ParentId);if(!parent)break;result++;current=parent}return result}
function filter(items:LookupItem[]){const value=query.value.trim().toLocaleLowerCase('ru');return value?items.filter(item=>item.Name.toLocaleLowerCase('ru').includes(value)):items}
function selectedInBranch(rootId:number){return branch(rootId).filter(item=>props.modelValue.includes(item.Id))}
function selectionLabel(rootItem:LookupItem){const values=selectedInBranch(rootItem.Id),whole=branch(rootItem.Id);if(values.length===whole.length)return `${rootItem.Name}: все`;const names=values.filter(item=>item.Id!==rootItem.Id).map(item=>item.Name);if(!names.length&&values.some(item=>item.Id===rootItem.Id))return rootItem.Name;const visible=names.slice(0,2).join(', ');return `${rootItem.Name}: ${visible}${names.length>2?` +${names.length-2}`:''}`}
function chooseRoot(id:number){const values=branch(id).map(item=>item.Id);if(!values.some(value=>props.modelValue.includes(value)))emit('update:modelValue',[...new Set([...props.modelValue,...values])]);activeRootId.value=id;query.value=''}
function removeRoot(id:number){const ids=new Set(branch(id).map(item=>item.Id));emit('update:modelValue',props.modelValue.filter(value=>!ids.has(value)));if(activeRootId.value===id)showRoots()}
function selectAll(){const ids=activeBranch.value.map(item=>item.Id);emit('update:modelValue',[...new Set([...props.modelValue,...ids])])}
function toggleType(id:number){emit('update:modelValue',props.modelValue.includes(id)?props.modelValue.filter(value=>value!==id):[...props.modelValue,id])}
function clearAll(){emit('update:modelValue',[]);showRoots()}
function showRoots(){activeRootId.value=null;query.value=''}
function toggleOpen(){open.value=!open.value;showRoots()}
function close(){open.value=false;showRoots()}
useDismissiblePopover(root,open,close)
</script>

<template><div ref="root" class="multi tour-type-select" :class="{disabled}"><button type="button" class="multi-trigger" :disabled="disabled" :title="summary" @click="toggleOpen"><span>{{summary}}</span><b>⌄</b></button><div v-if="open" class="multi-menu tour-type-menu"><div class="destination-selections"><span v-for="rootType in selectedRoots" :key="rootType.Id" class="destination-selection" :class="{active:activeRootId===rootType.Id}"><button type="button" class="destination-selection-label" @click="chooseRoot(rootType.Id)">{{selectionLabel(rootType)}}</button><button type="button" class="destination-selection-remove" :aria-label="`Удалить ${rootType.Name}`" @click="removeRoot(rootType.Id)">×</button></span></div><div class="multi-search"><input v-model="query" :placeholder="activeRoot?'Найти подтип':'Найти тип тура'"></div><template v-if="!activeRoot"><button type="button" class="all-option" @click="clearAll">✓ Все типы</button><div class="destination-caption">Выберите группу, чтобы настроить подтипы</div><div class="multi-options destination-options"><button v-for="rootType in filteredRoots" :key="rootType.Id" type="button" :class="{selected:selectedInBranch(rootType.Id).length>0}" @click="chooseRoot(rootType.Id)">{{rootType.Name}}<small v-if="selectedInBranch(rootType.Id).length">{{selectionLabel(rootType).replace(`${rootType.Name}: `,'')}}</small></button><p v-if="!filteredRoots.length">Ничего не найдено</p></div></template><template v-else><button type="button" class="back-to-countries" @click="showRoots">← К группам типов</button><div class="active-country-title">{{activeRoot.Name}}</div><div class="multi-options destination-options"><label class="destination-all"><input type="checkbox" :checked="allActiveSelected" @change="selectAll"><span>Все подтипы</span></label><label v-for="type in filteredBranch" :key="type.Id" :style="{paddingLeft:`${8+(depth(type)-1)*16}px`}"><input type="checkbox" :checked="modelValue.includes(type.Id)" @change="toggleType(type.Id)"><span>{{type.Name}}</span></label><p v-if="!filteredBranch.length">У этой группы нет подтипов</p></div></template></div></div></template>
