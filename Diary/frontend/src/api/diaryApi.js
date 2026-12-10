const API_URL = (import.meta.env.VITE_API_URL || 'http://127.0.0.1:5081/api').replace(/\/+$/, '');

async function send(path, method, body, token) {
  const response = await fetch(API_URL + path, {
    method,
    headers: {
      ...(body && { 'Content-Type': 'application/json' }),
      ...(token && { Authorization: 'Bearer ' + token }),
    },
    body: body ? JSON.stringify(body) : undefined,
  });
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    const details = Object.values(problem?.errors ?? {}).flat().join(' ');
    const error = new Error(details || problem?.message ||
      (response.status === 404 ? 'Запись не найдена.' : 'Не удалось выполнить запрос.'));
    error.status = response.status;
    throw error;
  }
  if (response.status !== 204) return await response.json();
}

export function authRequest(action, body) {
  return send('/auth/' + action, 'POST', body);
}

export function entryRequest(token, path = '', method = 'GET', body) {
  return send('/entries' + path, method, body, token);
}
