<script setup lang="ts">
import { ref } from 'vue'
import RemoteLookup from '@/components/RemoteLookup.vue'
import type { Coverage, Variant } from './serviceOptionsApi'

const props = defineProps<{ variant: Variant, label: string, readonly: boolean, busy: boolean }>()
const emit = defineEmits<{ save: [value: Coverage], close: [] }>()
const initial = props.variant.Coverage
const program = ref(initial?.Program ?? '')
const territory = ref(initial?.Territory ?? '')
const risks = ref(initial?.Risks.join('\n') ?? '')
const amount = ref<number | ''>(initial?.InsuredAmount ?? '')
const deductible = ref<number | ''>(initial?.Deductible ?? '')
const rate = ref<number | string | null>(initial?.RateId ?? null)

function save() {
    if (props.busy || props.readonly) return
    emit('save', {
        Program: program.value.trim(),
        Territory: territory.value.trim(),
        Risks: risks.value.split('\n').map(risk => risk.trim()).filter(Boolean),
        InsuredAmount: amount.value === '' ? null : amount.value,
        Deductible: deductible.value === '' ? null : deductible.value,
        RateId: amount.value === '' && deductible.value === '' ? null : Number(rate.value) || null,
    })
}
</script>

<template>
    <form class="panel" @submit.prevent="save">
        <h3>Страховое покрытие · {{ label }}</h3>
        <p v-if="readonly" class="muted">Запись в архиве. Доступен только просмотр.</p>
        <fieldset class="form-grid" :disabled="busy || readonly">
            <label class="field">Программа *
                <input v-model="program" maxlength="200" required />
            </label>
            <label class="field">Территория действия *
                <input v-model="territory" maxlength="500" required />
            </label>
            <label class="field wide">Риски *
                <textarea v-model="risks" rows="4" required placeholder="По одному риску на строку" />
            </label>
            <label class="field">Страховая сумма
                <input v-model.number="amount" type="number" min="0.01" max="9999999999999.99" step="0.01" />
                <small>Оставьте пустой, если фиксированной суммы нет.</small>
            </label>
            <label class="field">Франшиза
                <input v-model.number="deductible" type="number" min="0" :max="amount || 9999999999999.99" step="0.01" />
                <small>Укажите 0, если франшизы нет.</small>
            </label>
            <div v-if="amount !== '' || deductible !== ''" class="field">
                <label>Валюта суммы и франшизы *</label>
                <RemoteLookup v-model="rate" endpoint="/api/v1/finance/rates" :nullable="false" />
            </div>
        </fieldset>
        <div class="actions">
            <button type="button" class="secondary" :disabled="busy" @click="emit('close')">
                {{ readonly ? 'К вариантам' : 'Отмена' }}
            </button>
            <button v-if="!readonly" class="primary" :disabled="busy">Сохранить покрытие</button>
        </div>
    </form>
</template>

<style scoped>
.panel { padding: 18px; }
fieldset { border: 0; padding: 0; margin: 16px 0; min-width: 0; }
</style>
