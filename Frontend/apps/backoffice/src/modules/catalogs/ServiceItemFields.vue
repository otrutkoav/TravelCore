<script setup lang="ts">
import RemoteLookup from '@/components/RemoteLookup.vue'
import RemoteMultiLookup from '@/components/RemoteMultiLookup.vue'

const startHotelIds = defineModel<number[]>('startHotelIds', { required: true })
const transportIds = defineModel<number[]>('transportIds', { required: true })

defineProps<{
    form: Record<string, string | number | boolean | null>
    errors: Record<string, string[]>
    saving: boolean
    excursion: boolean
    visa: boolean
}>()
</script>

<template>
    <fieldset class="item-fields" :disabled="saving">
        <legend>{{ visa ? 'Виза' : excursion ? 'Экскурсия' : 'Услуга' }}</legend>
        <div class="form-grid">
            <label class="field">
                <span>Название *</span>
                <input v-model="form.Name" required maxlength="200" autofocus />
            </label>
            <label class="field">
                <span>{{ excursion ? 'Код экскурсии' : 'Код в классе' }}</span>
                <input v-model="form.Code" maxlength="50" />
            </label>
            <label class="field wide">
                <span>Название на английском</span>
                <input v-model="form.NameEn" maxlength="200" />
            </label>
            <div class="field">
                <label>{{ visa ? 'Страна назначения *' : 'Страна' }}</label>
                <RemoteLookup v-model="form.CountryId" endpoint="/api/v1/geography/countries" />
            </div>
            <div v-if="!visa" class="field">
                <label>{{ excursion ? 'Город проведения *' : 'Город' }}</label>
                <RemoteLookup
                    v-model="form.CityId"
                    endpoint="/api/v1/geography/cities"
                    filter-name="CountryId"
                    :dependency-value="form.CountryId"
                />
            </div>
        </div>
        <p v-if="excursion" class="muted">Выберите город проведения. Страна определяется по городу.</p>
        <p v-else-if="!visa" class="muted">Можно указать только страну. Если выбран город, страна определяется по нему.</p>
        <div v-if="!visa" class="schedule">
            <label class="field">
                <span>Время начала</span>
                <input v-model="form.TimeFrom" type="time" step="any" :required="!!form.TimeTo" />
            </label>
            <label class="field">
                <span>Время окончания</span>
                <input v-model="form.TimeTo" type="time" step="any" :required="!!form.TimeFrom" />
            </label>
            <label class="field">
                <span>Дней до окончания</span>
                <input v-model.number="form.EndDayOffset" type="number" min="0" placeholder="0"
                    :disabled="!form.TimeFrom && !form.TimeTo" />
            </label>
        </div>
        <p v-if="!visa" class="muted">Время местное. Укажите 0 для окончания в тот же день или 1 для следующего дня.</p>
        <template v-if="excursion">
            <div class="form-grid">
                <label class="field">
                    <span>Место встречи</span>
                    <input v-model="form.MeetingPoint" maxlength="500" />
                </label>
                <label class="field">
                    <span>Место окончания</span>
                    <input v-model="form.EndPoint" maxlength="500" />
                </label>
                <div class="field">
                    <label>Транспорт</label>
                    <RemoteMultiLookup v-model="transportIds" endpoint="/api/v1/transportation/transports"
                        placeholder="Выберите виды транспорта" />
                    <label><input v-model="form.AllowsWithoutTransport" type="checkbox" /> Можно без транспорта</label>
                </div>
                <div class="field">
                    <label>Отели выезда</label>
                    <RemoteMultiLookup v-model="startHotelIds" endpoint="/api/v1/hotels"
                        placeholder="Выберите отели" />
                    <small>Оставьте пустым, если выезд из отелей не предусмотрен.</small>
                </div>
                <label class="field wide">
                    <span>Описание</span>
                    <textarea
                        :value="String(form.Description ?? '')"
                        rows="3"
                        maxlength="4000"
                        @input="form.Description = ($event.target as HTMLTextAreaElement).value"
                    ></textarea>
                </label>
            </div>
        </template>
        <label><input v-model="form.IsDisabled" type="checkbox" /> В архиве</label>
        <p v-for="(messages, field) in errors" :key="field" role="alert">{{ messages.join(' ') }}</p>
    </fieldset>
</template>

<style scoped>
.item-fields { border: 0; padding: 0; min-width: 0; }
.item-fields input[type="checkbox"] { width: auto; height: auto; }
legend { font-weight: 600; margin-bottom: 12px; }
.schedule { display: grid; grid-template-columns: repeat(auto-fit, minmax(155px, 1fr)); gap: 12px; }
[role="alert"] { color: #a22d2d; }
</style>
