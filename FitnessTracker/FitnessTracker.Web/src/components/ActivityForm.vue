<script setup>
import { computed, reactive, watch } from 'vue';

const props = defineProps({
  // Редактируемая активность или null при создании новой.
  activity: { type: Object, default: null },
  // Активные упражнения, которые можно выбрать.
  exercises: { type: Array, required: true },
  defaultDate: { type: String, required: true }
});

const emit = defineEmits(['save', 'cancel']);

const form = reactive({ exerciseId: '', date: props.defaultDate, minutes: 30, notes: '' });

const isEditing = computed(() => props.activity !== null);

// Если упражнение стало неактивным, менять его в активности нельзя.
const isExerciseLocked = computed(() => isEditing.value && !props.activity.isExerciseEditable);

const exerciseOptions = computed(() => {
  if (isExerciseLocked.value) {
    return [{ id: props.activity.exerciseId, name: props.activity.exerciseName }];
  }

  return props.exercises;
});

function fillForm() {
  if (props.activity) {
    form.exerciseId = props.activity.exerciseId;
    form.date = props.activity.date;
    form.minutes = props.activity.minutes;
    form.notes = props.activity.notes;
    return;
  }

  form.exerciseId = props.exercises.length ? props.exercises[0].id : '';
  form.date = props.defaultDate;
  form.minutes = 30;
  form.notes = '';
}

function submit() {
  emit('save', {
    exerciseId: Number(form.exerciseId),
    date: form.date,
    minutes: Number(form.minutes),
    notes: form.notes
  });
}

watch(() => props.activity, fillForm, { immediate: true });

// Список упражнений загружается асинхронно, поэтому выбираем первое, когда он придет.
watch(
  () => props.exercises,
  () => {
    if (!isEditing.value && form.exerciseId === '') {
      fillForm();
    }
  }
);

watch(
  () => props.defaultDate,
  (newDate) => {
    if (!isEditing.value) {
      form.date = newDate;
    }
  }
);
</script>

<template>
  <form class="form" @submit.prevent="submit">
    <h3>{{ isEditing ? 'Изменение активности' : 'Новая активность' }}</h3>

    <label>
      Упражнение
      <select v-model.number="form.exerciseId" required :disabled="isExerciseLocked">
        <option v-for="exercise in exerciseOptions" :key="exercise.id" :value="exercise.id">
          {{ exercise.name }}
        </option>
      </select>
      <small v-if="!exerciseOptions.length" class="muted">Нет активных упражнений. Добавьте упражнение на соответствующей вкладке.</small>
      <small v-if="isExerciseLocked" class="muted">Упражнение неактивно, его нельзя изменить.</small>
    </label>

    <label>
      Дата
      <input v-model="form.date" type="date" required />
    </label>

    <label>
      Минут (от 1 до 1440)
      <input v-model.number="form.minutes" type="number" min="1" max="1440" step="1" required />
    </label>

    <label>
      Примечания
      <input v-model="form.notes" maxlength="500" placeholder="Самочувствие хорошее, вес 50 кг" />
    </label>

    <div class="form__actions">
      <button type="submit" class="button" :disabled="!form.exerciseId">{{ isEditing ? 'Сохранить' : 'Добавить' }}</button>
      <button v-if="isEditing" type="button" class="button button--secondary" @click="emit('cancel')">
        Отмена
      </button>
    </div>
  </form>
</template>
