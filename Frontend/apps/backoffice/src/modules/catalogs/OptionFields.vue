<script setup lang="ts">
import type { OptionValue } from './serviceOptionsApi'
defineProps<{ entry: OptionValue }>()
defineEmits<{ remove: [] }>()
</script>

<template>
    <label>Код<input v-model.trim="entry.Code" required maxlength="50" :readonly="!!entry.Id" /></label>
    <label>Название<input v-model.trim="entry.Name" required maxlength="200" /></label>
    <label>Название EN<input v-model.trim="entry.NameEn" maxlength="200" /></label>
    <label>Порядок<input v-model.number="entry.SortOrder" type="number" required /></label>
    <label v-if="entry.Id"><input v-model="entry.IsDisabled" type="checkbox" /> В архиве</label>
    <button v-else type="button" class="secondary" @click="$emit('remove')">Убрать</button>
</template>
