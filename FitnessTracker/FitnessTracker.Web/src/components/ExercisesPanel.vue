<script setup>
import { onMounted, reactive, ref, watch } from 'vue';
import { exercisesApi } from '../api/exercisesApi';
import { programsApi } from '../api/programsApi';
import ErrorBanner from './ErrorBanner.vue';

const exercises = ref([]);
const programs = ref([]);
const filterProgramId = ref('');
const isLoading = ref(false);
const errorMessage = ref('');
const editingId = ref(null);
const form = reactive(createEmptyForm());

function createEmptyForm() {
  return { name: '', trainingProgramId: '', isActive: true };
}

async function loadPrograms() {
  try {
    programs.value = await programsApi.getAll();

    if (form.trainingProgramId === '' && programs.value.length) {
      form.trainingProgramId = programs.value[0].id;
    }
  } catch (error) {
    errorMessage.value = error.message;
  }
}

async function loadExercises() {
  isLoading.value = true;

  try {
    exercises.value = await exercisesApi.getAll({ programId: filterProgramId.value });
  } catch (error) {
    errorMessage.value = error.message;
  } finally {
    isLoading.value = false;
  }
}

function startEdit(exercise) {
  editingId.value = exercise.id;
  form.name = exercise.name;
  form.trainingProgramId = exercise.trainingProgramId;
  form.isActive = exercise.isActive;
}

function resetForm() {
  editingId.value = null;
  Object.assign(form, createEmptyForm());

  if (programs.value.length) {
    form.trainingProgramId = programs.value[0].id;
  }
}

async function save() {
  const payload = { ...form, trainingProgramId: Number(form.trainingProgramId) };

  try {
    if (editingId.value === null) {
      await exercisesApi.create(payload);
    } else {
      await exercisesApi.update(editingId.value, payload);
    }

    resetForm();
    errorMessage.value = '';
    await loadExercises();
  } catch (error) {
    errorMessage.value = error.message;
  }
}

async function remove(exercise) {
  if (!confirm(`Удалить упражнение «${exercise.name}»?`)) {
    return;
  }

  try {
    await exercisesApi.remove(exercise.id);
    if (editingId.value === exercise.id) resetForm();
    errorMessage.value = '';
    await loadExercises();
  } catch (error) {
    errorMessage.value = error.message;
  }
}

watch(filterProgramId, loadExercises);

onMounted(async () => {
  await loadPrograms();
  await loadExercises();
});
</script>

<template>
  <section class="panel">
    <h2>Упражнения</h2>

    <ErrorBanner :message="errorMessage" @close="errorMessage = ''" />

    <form class="form" @submit.prevent="save">
      <h3>{{ editingId === null ? 'Новое упражнение' : 'Изменение упражнения' }}</h3>

      <label>
        Название
        <input v-model.trim="form.name" required maxlength="100" placeholder="Приседания со штангой" />
      </label>

      <label>
        Программа
        <select v-model.number="form.trainingProgramId" required>
          <option v-for="program in programs" :key="program.id" :value="program.id">
            {{ program.name }}
          </option>
        </select>
        <small v-if="!programs.length" class="muted">Сначала добавьте тренировочную программу.</small>
      </label>

      <label class="checkbox">
        <input v-model="form.isActive" type="checkbox" />
        Активно
      </label>

      <div class="form__actions">
        <button type="submit" class="button" :disabled="!form.trainingProgramId">
          {{ editingId === null ? 'Добавить' : 'Сохранить' }}
        </button>
        <button v-if="editingId !== null" type="button" class="button button--secondary" @click="resetForm">
          Отмена
        </button>
      </div>
    </form>

    <div class="toolbar">
      <label>
        Фильтр по программе
        <select v-model="filterProgramId">
          <option value="">Все программы</option>
          <option v-for="program in programs" :key="program.id" :value="program.id">
            {{ program.name }}
          </option>
        </select>
      </label>
    </div>

    <p v-if="isLoading" class="muted">Загрузка...</p>

    <div v-else-if="exercises.length" class="table-wrapper">
      <table class="table">
        <thead>
          <tr>
            <th>Название</th>
            <th>Программа</th>
            <th>Активно</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="exercise in exercises" :key="exercise.id">
            <td>{{ exercise.name }}</td>
            <td>{{ exercise.trainingProgramName }}</td>
            <td>
              <span class="badge" :class="exercise.isActive ? 'badge--on' : 'badge--off'">
                {{ exercise.isActive ? 'Да' : 'Нет' }}
              </span>
            </td>
            <td class="table__actions">
              <button type="button" class="button button--small" @click="startEdit(exercise)">Изменить</button>
              <button type="button" class="button button--small button--danger" @click="remove(exercise)">
                Удалить
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <p v-else class="muted">Упражнений пока нет.</p>
  </section>
</template>
