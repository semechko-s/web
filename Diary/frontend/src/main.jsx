import React, { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import AuthPage from './AuthPage.jsx';
import { entryRequest } from './api/diaryApi.js';
import EntryList from './components/EntryList.jsx';
import './styles.css';

const emptyDraft = { title: '', content: '' };
const tokenKey = 'diary.jwt';

function App() {
  const [token, setToken] = useState(() => localStorage.getItem(tokenKey));
  const [message, setMessage] = useState('');

  function login(nextToken) {
    localStorage.setItem(tokenKey, nextToken);
    setToken(nextToken);
  }

  function logout(notice = '') {
    if (localStorage.getItem(tokenKey) === token) localStorage.removeItem(tokenKey);
    setMessage(notice);
    setToken(current => current === token ? null : current);
  }

  return token
    ? <Diary key={token} token={token} onLogout={logout} />
    : <AuthPage onLogin={login} message={message} />;
}

function Diary({ token, onLogout }) {
  const [entries, setEntries] = useState(null);
  const [draft, setDraft] = useState(emptyDraft);
  const [editingId, setEditingId] = useState(null);
  const [busy, setBusy] = useState(true);
    const [error, setError] = useState('');

  function handleError(err) {
    if (err.status === 401) {
      onLogout('Сеанс истёк. Войдите снова.');
    } else {
      setError(err.message);
    }
  }

  async function loadEntries() {
    setBusy(true);
    setError('');
    try {
      setEntries(await entryRequest(token));
    } catch (err) {
      handleError(err);
    } finally {
      setBusy(false);
    }
  }

  useEffect(() => { loadEntries(); }, []);

  function resetForm() {
    setEditingId(null);
    setDraft(emptyDraft);
  }

  async function saveEntry(event) {
    event.preventDefault();
    setBusy(true);
    setError('');
    try {
      const saved = editingId === null
        ? await entryRequest(token, '', 'POST', draft)
        : await entryRequest(token, '/' + editingId, 'PUT', draft);
      setEntries(current => editingId === null
        ? [saved, ...current]
        : current.map(entry => entry.id === saved.id ? saved : entry));
      resetForm();
    } catch (err) {
      handleError(err);
    } finally {
      setBusy(false);
    }
  }

  async function deleteEntry(id) {
    if (!window.confirm('Удалить эту запись?')) return;
    setBusy(true);
    setError('');
    try {
      await entryRequest(token, '/' + id, 'DELETE');
      setEntries(current => current.filter(entry => entry.id !== id));
      if (editingId === id) resetForm();
    } catch (err) {
      handleError(err);
    } finally {
      setBusy(false);
    }
  }

  function editEntry(entry) {
    setDraft({ title: entry.title, content: entry.content });
    setEditingId(entry.id);
    setError('');
    document.getElementById('entry-title').focus();
  }

  return (
    <main>
      <h1>Личный дневник</h1>
      <p><button type="button" className="secondary" onClick={() => onLogout()}>Выйти</button></p>
      <form onSubmit={saveEntry} className="panel">
        <h2>{editingId === null ? 'Новая запись' : 'Редактирование записи'}</h2>
        <fieldset disabled={busy || entries === null}>
          <label htmlFor="entry-title">Заголовок</label>
          <input id="entry-title" required maxLength={120} value={draft.title}
            onChange={event => setDraft({ ...draft, title: event.target.value })} />
          <label htmlFor="entry-content">Текст</label>
          <textarea id="entry-content" required maxLength={10000} rows={5} value={draft.content}
            onChange={event => setDraft({ ...draft, content: event.target.value })} />
          <div className="actions">
            <button type="submit">{editingId === null ? 'Добавить запись' : 'Сохранить изменения'}</button>
            {editingId !== null && <button type="button" className="secondary" onClick={resetForm}>Отмена</button>}
          </div>
        </fieldset>
        {error && <p className="error" role="alert">{error}</p>}
      </form>
      <section aria-labelledby="entries-heading">
        <h2 id="entries-heading">Мои записи</h2>
        {entries === null && (busy
          ? <p role="status">Загрузка записей…</p>
          : <button className="secondary" onClick={loadEntries}>Повторить загрузку</button>)}
        {entries?.length === 0 && <p className="muted">Записей пока нет.</p>}
        {entries && <EntryList entries={entries} busy={busy} onEdit={editEntry} onDelete={deleteEntry} />}
      </section>
    </main>
  );
}

createRoot(document.getElementById('root')).render(<App />);
