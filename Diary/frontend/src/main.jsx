import React, { useEffect, useState } from 'react';
import { createRoot } from 'react-dom/client';
import { request } from './api/diaryApi.js';
import EntryList from './components/EntryList.jsx';
import './styles.css';

const emptyDraft = { title: '', content: '' };
function App() {
  const [entries, setEntries] = useState(null);
  const [draft, setDraft] = useState(emptyDraft);
  const [editingId, setEditingId] = useState(null);
  const [busy, setBusy] = useState(true);
    const [error, setError] = useState('');

  async function loadEntries() {
    setBusy(true);
    setError('');
    try {
      setEntries(await request());
    } catch (err) {
      setError(err.message);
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
        ? await request('', 'POST', draft)
        : await request('/' + editingId, 'PUT', draft);
      setEntries(current => editingId === null
        ? [saved, ...current]
        : current.map(entry => entry.id === saved.id ? saved : entry));
      resetForm();
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  async function deleteEntry(id) {
    if (!window.confirm('Удалить эту запись?')) return;
    setBusy(true);
    setError('');
    try {
      await request('/' + id, 'DELETE');
      setEntries(current => current.filter(entry => entry.id !== id));
      if (editingId === id) resetForm();
    } catch (err) {
      setError(err.message);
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
