<script setup>
import { onMounted, reactive, ref } from 'vue';
import { programsApi } from '../api/programsApi';
import ErrorBanner from './ErrorBanner.vue';

const programs = ref([]);
const isLoading = ref(false);
const errorMessage = ref('');
const editingId = ref(null);
const form = reactive(createEmptyForm());

function createEmptyForm() {
  return { name: '', type: '', isActive: true };
}

async function loadPrograms() {
  isLoading.value = true;

  try {
    programs.value = await programsApi.getAll();
  } catch (error) {
    errorMessage.value = error.message;
  } finally {
    isLoading.value = false;
  }
}

function startEdit(program) {
  editingId.value = program.id;
  form.name = program.name;
  form.type = program.type;
  form.isActive = program.isActive;
}

function resetForm() {
  editingId.value = null;
  Object.assign(form, createEmptyForm());
}

async function save() {
  try {
    if (editingId.value === null) {
      await programsApi.create({ ...form });
    } else {
      await programsApi.update(editingId.value, { ...form });
    }

    resetForm();
    errorMessage.value = '';
    await loadPrograms();
  } catch (error) {
    errorMessage.value = error.message;
  }
}

async function remove(program) {
  if (!confirm(`Удалить программу «${program.name}»?`)) {
    return;
  }

  try {
    await programsApi.remove(program.id);
    if (editingId.value === program.id) resetForm();
    errorMessage.value = '';
    await loadPrograms();
  } catch (error) {
    errorMessage.value = error.message;
  }
}

onMounted(loadPrograms);
</script>

<template>
  <section class="panel">
    <h2>Тренировочные программы</h2>

    <ErrorBanner :message="errorMessage" @close="errorMessage = ''" />

    <form class="form" @submit.prevent="save">
      <h3>{{ editingId === null ? 'Новая программа' : 'Изменение программы' }}</h3>

      <label>
        Название
        <input v-model.trim="form.name" required maxlength="100" placeholder="Функциональный тренинг" />
      </label>

      <label>
        Тип
        <input v-model.trim="form.type" required maxlength="50" placeholder="Силовая, Кардио, Растяжка" />
      </label>

      <label class="checkbox">
        <input v-model="form.isActive" type="checkbox" />
        Активная
      </label>

      <div class="form__actions">
        <button type="submit" class="button">
          {{ editingId === null ? 'Добавить' : 'Сохранить' }}
        </button>
        <button v-if="editingId !== null" type="button" class="button button--secondary" @click="resetForm">
          Отмена
        </button>
      </div>
    </form>

    <p v-if="isLoading" class="muted">Загрузка...</p>

    <div v-else-if="programs.length" class="table-wrapper">
      <table class="table">
        <thead>
          <tr>
            <th>Название</th>
            <th>Тип</th>
            <th>Активная</th>
            <th></th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="program in programs" :key="program.id">
            <td>{{ program.name }}</td>
            <td>{{ program.type }}</td>
            <td>
              <span class="badge" :class="program.isActive ? 'badge--on' : 'badge--off'">
                {{ program.isActive ? 'Да' : 'Нет' }}
              </span>
            </td>
            <td class="table__actions">
              <button type="button" class="button button--small" @click="startEdit(program)">Изменить</button>
              <button type="button" class="button button--small button--danger" @click="remove(program)">
                Удалить
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <p v-else class="muted">Программ пока нет.</p>
  </section>
</template>
