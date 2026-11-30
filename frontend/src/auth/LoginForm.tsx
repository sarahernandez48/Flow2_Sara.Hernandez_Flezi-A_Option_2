import { useState, type FormEvent } from 'react';
import { useAuth } from './useAuth';

const users = ['alice', 'bob', 'charlie'];

export function LoginForm() {
  const { signIn } = useAuth();
  const [userName, setUserName] = useState(users[0]);
  const [error, setError] = useState<string | null>(null);
  const [isSubmitting, setIsSubmitting] = useState(false);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);
    setIsSubmitting(true);
    try {
      await signIn(userName);
    } catch {
      setError('Unable to sign in. Check that the API is running.');
    } finally {
      setIsSubmitting(false);
    }
  }

  return (
    <main className="shell narrow-shell">
      <section className="panel" aria-labelledby="login-title">
        <h1 id="login-title">Task To-Do Management</h1>
        <p>Choose a development user to continue.</p>
        <form onSubmit={handleSubmit} className="stack-form">
          <label htmlFor="user-name">User</label>
          <select id="user-name" value={userName} onChange={(event) => setUserName(event.target.value)}>
            {users.map((user) => <option key={user} value={user}>{user}</option>)}
          </select>
          <button type="submit" disabled={isSubmitting}>{isSubmitting ? 'Signing in…' : 'Sign in'}</button>
          {error && <p className="error-message" role="alert">{error}</p>}
        </form>
      </section>
    </main>
  );
}
