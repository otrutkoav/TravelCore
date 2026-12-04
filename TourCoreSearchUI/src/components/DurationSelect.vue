<script setup lang="ts">
const props=withDefaults(defineProps<{from:number;to:number;options?:number[]}>(),{options:()=>Array.from({length:60},(_,index)=>index+1)})
const emit=defineEmits<{(e:'update:from',value:number):void;(e:'update:to',value:number):void}>()
function updateFrom(value:string){const next=Number(value);emit('update:from',next);if(next>props.to)emit('update:to',next)}
function updateTo(value:string){const next=Number(value);emit('update:to',next);if(next<props.from)emit('update:from',next)}
</script>
<template><div class="duration-control"><label><span>от</span><select :value="from" aria-label="Минимальное количество ночей" @change="updateFrom(($event.target as HTMLSelectElement).value)"><option v-for="value in options" :key="value" :value="value">{{value}}</option></select></label><label><span>до</span><select :value="to" aria-label="Максимальное количество ночей" @change="updateTo(($event.target as HTMLSelectElement).value)"><option v-for="value in options" :key="value" :value="value">{{value}}</option></select></label><strong>ночей<br>в отеле</strong></div></template>
<style scoped>
.duration-control{height:42px;display:flex;align-items:center;gap:6px;white-space:nowrap}.duration-control label{display:flex;align-items:center;gap:5px;color:#73827c;font-size:11px;font-weight:700}.duration-control select{width:55px;height:42px;border:1px solid #cbd7d2;border-radius:7px;background:#fff;padding:0 7px;color:var(--ink);outline:none}.duration-control select:focus{border-color:var(--green);box-shadow:0 0 0 3px rgba(29,128,97,.1)}.duration-control strong{flex:0 0 52px;font-size:10px;line-height:11px;color:#73827c;text-transform:uppercase}
</style>
