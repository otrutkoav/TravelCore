<script setup lang="ts">
import SmartLookup from './SmartLookup.vue'
withDefaults(defineProps<{modelValue:number[];endpoint:string;filterName?:string;dependencyValue?:number|number[]|null;filters?:Record<string,number|number[]|null|undefined>;allowedValues?:number[];rowFilter?:(row:Record<string,unknown>)=>boolean;placeholder?:string}>(),{})
const emit=defineEmits<{'update:modelValue':[value:number[]]}>()
</script>
<template><SmartLookup multiple :model-value="modelValue" :endpoint="endpoint" :filter-name="filterName" :dependency-value="dependencyValue" :filters="filters" :allowed-values="allowedValues" :row-filter="rowFilter" :placeholder="placeholder" @update:model-value="value=>emit('update:modelValue',Array.isArray(value)?value.map(Number):[])" /></template>
