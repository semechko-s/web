export async function request(path = '', method = 'GET', body) {
  const response = await fetch('/api/entries' + path, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : undefined,
    body: body ? JSON.stringify(body) : undefined,
  });
  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    const details = Object.values(problem?.errors ?? {}).flat().join(' ');
    throw new Error(details || (response.status === 404 ? 'Запись не найдена.' : 'Не удалось выполнить запрос.'));
  }
  if (response.status !== 204) return await response.json();
}

