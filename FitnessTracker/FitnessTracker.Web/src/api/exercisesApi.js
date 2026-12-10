import { buildQuery, request } from './http';

export const exercisesApi = {
  getAll({ programId, isActive } = {}) {
    return request(`/api/exercises${buildQuery({ programId, isActive })}`);
  },

  create(exercise) {
    return request('/api/exercises', { method: 'POST', body: JSON.stringify(exercise) });
  },

  update(id, exercise) {
    return request(`/api/exercises/${id}`, { method: 'PUT', body: JSON.stringify(exercise) });
  },

  remove(id) {
    return request(`/api/exercises/${id}`, { method: 'DELETE' });
  }
};
