<script setup>
import { shallowRef } from 'vue';
import ActivitiesPanel from './components/ActivitiesPanel.vue';
import ExercisesPanel from './components/ExercisesPanel.vue';
import ProgramsPanel from './components/ProgramsPanel.vue';

const tabs = [
  { id: 'activities', title: 'Активности', component: ActivitiesPanel },
  { id: 'exercises', title: 'Упражнения', component: ExercisesPanel },
  { id: 'programs', title: 'Программы', component: ProgramsPanel }
];

const activeTab = shallowRef(tabs[0]);
</script>

<template>
  <div class="app">
    <header class="app__header">
      <h1>Учет тренировок</h1>
      <nav class="tabs">
        <button
          v-for="tab in tabs"
          :key="tab.id"
          type="button"
          class="tabs__item"
          :class="{ 'tabs__item--active': tab.id === activeTab.id }"
          @click="activeTab = tab"
        >
          {{ tab.title }}
        </button>
      </nav>
    </header>

    <main>
      <component :is="activeTab.component" :key="activeTab.id" />
    </main>
  </div>
</template>
