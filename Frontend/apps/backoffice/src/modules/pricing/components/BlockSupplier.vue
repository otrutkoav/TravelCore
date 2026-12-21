<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import SmartLookup from '@/components/SmartLookup.vue'
import { partnerEndpoint } from '../api/catalog'

defineProps<{ locked: boolean; label: string }>()
const partnerId = defineModel<number>({ required: true })
const activeSuppliers = { RoleCode: 'Supplier', IsDisabled: false }
const refresh = ref(0)

function refreshSuppliers() {
    refresh.value++
}

onMounted(() => window.addEventListener('focus', refreshSuppliers))
onUnmounted(() => window.removeEventListener('focus', refreshSuppliers))

function isSupplier(row: Record<string, unknown>) {
    return row.IsDisabled === false && Array.isArray(row.RoleCodes) && row.RoleCodes.includes('Supplier')
}
</script>

<template>
    <div class="field">
        <span>Поставщик *</span>
        <template v-if="locked">
            <strong>{{ label }}</strong>
            <small>Сменить поставщика можно только в пустом новом блоке до первой активации.</small>
        </template>
        <template v-else>
            <SmartLookup
                :key="refresh"
                :model-value="partnerId || null"
                :endpoint="partnerEndpoint"
                :filters="activeSuppliers"
                :row-filter="isSupplier"
                placeholder="Выберите поставщика"
                @update:model-value="value => partnerId = Number(value) || 0"
            />
            <small v-if="partnerId && label">{{ label }}</small>
            <RouterLink to="/catalog/partners?create=supplier" target="_blank" rel="noopener">
                Добавить поставщика
            </RouterLink>
        </template>
    </div>
</template>
