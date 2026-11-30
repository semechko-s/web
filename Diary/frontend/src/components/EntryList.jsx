import React from 'react';

const dateFormat = new Intl.DateTimeFormat('ru-RU', { dateStyle: 'long', timeStyle: 'short' });

export default function EntryList({ entries, busy, onEdit, onDelete }) {
  return (
    <>
      {entries.map(entry => (
      <article className="panel" key={entry.id}>
            <time dateTime={entry.createdAt}>{dateFormat.format(new Date(entry.createdAt))}</time>
            <h3>{entry.title}</h3>
            <p className="entry-content">{entry.content}</p>
            <div className="actions">
              <button className="secondary" disabled={busy} onClick={() => onEdit(entry)}>Редактировать</button>
              <button className="danger" disabled={busy} onClick={() => onDelete(entry.id)}>Удалить</button>
            </div>
      </article>
      ))}
    </>
  );
}
