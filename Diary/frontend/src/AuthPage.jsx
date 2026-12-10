import React, { useState } from 'react';
import { authRequest } from './api/diaryApi.js';

export default function AuthPage({ onLogin, message }) {
  const [register, setRegister] = useState(false);
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [username, setUsername] = useState('');
  const [error, setError] = useState('');
  const [notice, setNotice] = useState(message);
  const [busy, setBusy] = useState(false);

  function switchMode(nextMode, nextNotice = '') {
    setRegister(nextMode);
    setPassword('');
    setError('');
    setNotice(nextNotice);
  }

  async function submit(event) {
    event.preventDefault();
    setBusy(true);
    setError('');
    setNotice('');
    try {
      if (register) {
        await authRequest('register', { email, password, username });
        switchMode(false, 'Аккаунт создан. Войдите в дневник.');
      } else {
        const { token } = await authRequest('login', { email, password });
        onLogin(token);
      }
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <main>
      <h1>Личный дневник</h1>
      <form className="panel" onSubmit={submit}>
        <h2>{register ? 'Регистрация' : 'Вход'}</h2>
        {notice && <p role="status">{notice}</p>}
        <fieldset disabled={busy}>
          {register && (
            <label>
              Имя пользователя
              <input autoComplete="nickname" required minLength={2} maxLength={80}
                value={username} onChange={event => setUsername(event.target.value)} />
            </label>
          )}
          <label>
            Email
            <input type="email" autoComplete="username" required maxLength={254}
              value={email} onChange={event => setEmail(event.target.value)} />
          </label>
          <label>
            Пароль
            <input type="password" autoComplete={register ? 'new-password' : 'current-password'}
              required minLength={register ? 8 : undefined} maxLength={128}
              value={password} onChange={event => setPassword(event.target.value)} />
          </label>
          <div className="actions">
            <button type="submit">{register ? 'Создать аккаунт' : 'Войти'}</button>
            <button type="button" className="secondary" onClick={() => switchMode(!register)}>
              {register ? 'Ко входу' : 'Зарегистрироваться'}
            </button>
          </div>
        </fieldset>
        {error && <p className="error" role="alert">{error}</p>}
      </form>
    </main>
  );
}
