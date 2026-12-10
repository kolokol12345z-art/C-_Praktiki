import { buildQuery, request } from './http';

export const programsApi = {
  getAll(isActive) {
    return request(`/api/programs${buildQuery({ isActive })}`);
  },

  create(program) {
    return request('/api/programs', { method: 'POST', body: JSON.stringify(program) });
  },

  update(id, program) {
    return request(`/api/programs/${id}`, { method: 'PUT', body: JSON.stringify(program) });
  },

  remove(id) {
    return request(`/api/programs/${id}`, { method: 'DELETE' });
  }
};
