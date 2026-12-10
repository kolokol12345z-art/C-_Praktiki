<script setup>
defineProps({
  message: { type: String, default: '' }
});

const emit = defineEmits(['close']);
</script>

<template>
  <div v-if="message" class="error-banner" role="alert">
    <span>{{ message }}</span>
    <button type="button" class="link-button" @click="emit('close')">Закрыть</button>
  </div>
</template>
