import { createApp } from 'vue';
import App from './App.vue';
import { enableStartupRetry } from './api/http';
import './styles.css';

enableStartupRetry();

createApp(App).mount('#app');