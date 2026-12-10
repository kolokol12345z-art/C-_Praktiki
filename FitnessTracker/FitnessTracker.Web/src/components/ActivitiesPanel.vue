<script setup>
import { computed, onMounted, ref, watch } from 'vue';
import { activitiesApi } from '../api/activitiesApi';
import { exercisesApi } from '../api/exercisesApi';
import { currentMonthIso, formatDate, todayIso } from '../utils/format';
import ActivityForm from './ActivityForm.vue';
import DayStickerBadge from './DayStickerBadge.vue';
import ErrorBanner from './ErrorBanner.vue';

const activities = ref([]);
const activeExercises = ref([]);
const summary = ref(null);
const errorMessage = ref('');
const editing = ref(null);
const formKey = ref(0);

// Режим списка: all (за все время), day (за выбранный день), month (за месяц).
const mode = ref('all');
const selectedDate = ref(todayIso());
const selectedMonth = ref(currentMonthIso());

const totalMinutes = computed(() => {
  return activities.value.reduce((sum, activity) => sum + activity.minutes, 0);
});

function buildPeriod() {
  if (mode.value === 'day') {
    return { date: selectedDate.value };
  }

  if (mode.value === 'month') {
    const [year, month] = selectedMonth.value.split('-');
    return { year: Number(year), month: Number(month) };
  }

  return {};
}

async function loadActivities() {
  const isPeriodEmpty = (mode.value === 'day' && !selectedDate.value)
    || (mode.value === 'month' && !selectedMonth.value);

  if (isPeriodEmpty) {
    activities.value = [];
    return;
  }

  activities.value = await activitiesApi.getList(buildPeriod());
}

async function loadSummary() {
  if (!selectedDate.value) {
    summary.value = null;
    return;
  }

  summary.value = await activitiesApi.getDaySummary(selectedDate.value);
}

async function loadExercises() {
  activeExercises.value = await exercisesApi.getAll({ isActive: true });
}

async function reload() {
  try {
    await Promise.all([loadActivities(), loadSummary(), loadExercises()]);
    errorMessage.value = '';
  } catch (error) {
    errorMessage.value = error.message;
  }
}

function startEdit(activity) {
  editing.value = activity;
}

function cancelEdit() {
  editing.value = null;
  formKey.value += 1;
}

async function saveActivity(payload) {
  try {
    if (editing.value === null) {
      await activitiesApi.create(payload);
    } else {
      await activitiesApi.update(editing.value.id, payload);
    }

    editing.value = null;
    formKey.value += 1;

    // Стикер показывает день, который только что изменили.
    const isDateChanged = selectedDate.value !== payload.date;
    selectedDate.value = payload.date;

    if (!isDateChanged) {
      await reload();
    }
  } catch (error) {
    errorMessage.value = error.message;
  }
}

async function remove(activity) {
  if (!confirm(`Удалить активность «${activity.exerciseName}» от ${formatDate(activity.date)}?`)) {
    return;
  }

  try {
    await activitiesApi.remove(activity.id);

    if (editing.value && editing.value.id === activity.id) {
      cancelEdit();
    }

    await reload();
  } catch (error) {
    errorMessage.value = error.message;
  }
}

watch([mode, selectedDate, selectedMonth], reload);

onMounted(reload);
</script>

<template>
  <section class="panel">
    <h2>Активности</h2>

    <ErrorBanner :message="errorMessage" @close="errorMessage = ''" />
    <button v-if="errorMessage" type="button" class="button button--secondary" @click="reload">Повторить загрузку</button>

    <div class="toolbar">
      <label>
        Выбранный день
        <input v-model="selectedDate" type="date" />
      </label>
      <DayStickerBadge :summary="summary" />
    </div>

    <ActivityForm
      :key="formKey"
      :activity="editing"
      :exercises="activeExercises"
      :default-date="selectedDate"
      @save="saveActivity"
      @cancel="cancelEdit"
    />

    <div class="toolbar">
      <span>Показать:</span>
      <label class="radio">
        <input v-model="mode" type="radio" value="all" />
        За все время
      </label>
      <label class="radio">
        <input v-model="mode" type="radio" value="day" />
        За выбранный день
      </label>
      <label class="radio">
        <input v-model="mode" type="radio" value="month" />
        За месяц
      </label>
      <input v-if="mode === 'month'" v-model="selectedMonth" type="month" />
    </div>

    <div v-if="activities.length" class="table-wrapper">
      <table class="table">
        <thead>
          <tr>
            <th>Дата</th>
            <th>Упражнение</th>
            <th>Минут</th>
            <th>Примечания</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="activity in activities" :key="activity.id">
            <td>{{ formatDate(activity.date) }}</td>
            <td>
              {{ activity.exerciseName }}
              <span v-if="!activity.isExerciseEditable" class="badge badge--off">неактивно</span>
            </td>
            <td>{{ activity.minutes }}</td>
            <td>{{ activity.notes }}</td>
            <td class="table__actions">
              <button type="button" class="button button--small" @click="startEdit(activity)">Изменить</button>
              <button type="button" class="button button--small button--danger" @click="remove(activity)">
                Удалить
              </button>
            </td>
          </tr>
        </tbody>
        <tfoot>
          <tr>
            <td colspan="2">Всего в списке</td>
            <td colspan="3">{{ totalMinutes }} мин</td>
          </tr>
        </tfoot>
      </table>
    </div>

    <p v-else class="muted">За выбранный период активностей нет.</p>
  </section>
</template>
