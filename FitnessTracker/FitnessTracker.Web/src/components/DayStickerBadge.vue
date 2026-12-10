<script setup>
import { computed } from 'vue';
import { formatDate } from '../utils/format';

const props = defineProps({
  summary: { type: Object, default: null }
});

// Yellow, Green и Red приходят от API строкой, класс стикера берется из нее.
const colorClass = computed(() => {
  return props.summary ? `sticker--${props.summary.sticker.toLowerCase()}` : '';
});
</script>

<template>
  <div v-if="summary" class="sticker" :class="colorClass">
    <div class="sticker__minutes">{{ summary.totalMinutes }} мин</div>
    <div class="sticker__text">
      <strong>{{ formatDate(summary.date) }}</strong>
      <span>{{ summary.message }}</span>
    </div>
  </div>
</template>
