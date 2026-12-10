const BASE_URL = (import.meta.env?.VITE_API_URL ?? '').replace(/\/+$/, '');

export class ApiError extends Error {
  constructor(message, status) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
  }
}

function extractMessage(data, status) {
  if (data && data.errors) {
    return Object.values(data.errors).flat().join(' ');
  }

  if (data && data.detail) {
    return data.detail;
  }

  if (data && data.title) {
    return data.title;
  }

  return `Ошибка запроса (код ${status}).`;
}

export function buildQuery(params) {
  const query = new URLSearchParams();

  for (const [key, value] of Object.entries(params)) {
    if (value !== undefined && value !== null && value !== '') {
      query.append(key, String(value));
    }
  }

  const text = query.toString();

  return text ? `?${text}` : '';
}

const retrySettings = { windowMs: 0, delayMs: 1000 };

export function enableStartupRetry(windowMs = 90000, delayMs = 1000) {
  retrySettings.windowMs = windowMs;
  retrySettings.delayMs = delayMs;
}

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms));

async function sendOnce(path, options) {
  let response;

  try {
    response = await fetch(`${BASE_URL}${path}`, {
      headers: {
        'Content-Type': 'application/json',
        Accept: 'application/json'
      },
      ...options
    });
  } catch {
    throw new ApiError('Не удалось связаться с сервером. Проверьте, что API запущен.', 0);
  }

  const text = await response.text();
  let data = null;

  if (text) {
    try {
      data = JSON.parse(text);
    } catch {
      data = null;
    }
  }

  if (!response.ok) {
    if (!data && response.status >= 500) {
      throw new ApiError('Сервер API недоступен или произошла ошибка сервера. Проверьте запуск бэкенда и базы данных.', response.status);
    }
    throw new ApiError(extractMessage(data, response.status), response.status);
  }

  if (response.status !== 204 && data === null) {
    throw new ApiError('API вернул пустой или некорректный ответ. Проверьте адрес сервера.', response.status);
  }

  return data;
}

export async function request(path, options = {}) {
  const method = (options.method ?? 'GET').toUpperCase();
  const canRetry = method === 'GET' && retrySettings.windowMs > 0;
  const deadline = Date.now() + retrySettings.windowMs;

  for (;;) {
    try {
      return await sendOnce(path, options);
    } catch (error) {
      const serverNotReady = error instanceof ApiError && (error.status === 0 || error.status >= 500);

      if (!canRetry || !serverNotReady || Date.now() >= deadline) {
        throw error;
      }

      await sleep(retrySettings.delayMs);
    }
  }
}