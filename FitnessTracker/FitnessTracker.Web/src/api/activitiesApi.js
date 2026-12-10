import { buildQuery, request } from './http';

export const activitiesApi = {
  // Без параметров возвращает все активности, date выбирает день, year и month выбирают месяц.
  getList({ date, year, month } = {}) {
    return request(`/api/activities${buildQuery({ date, year, month })}`);
  },

  getDaySummary(date) {
    return request(`/api/activities/summary${buildQuery({ date })}`);
  },

  create(activity) {
    return request('/api/activities', { method: 'POST', body: JSON.stringify(activity) });
  },

  update(id, activity) {
    return request(`/api/activities/${id}`, { method: 'PUT', body: JSON.stringify(activity) });
  },

  remove(id) {
    return request(`/api/activities/${id}`, { method: 'DELETE' });
  }
};
