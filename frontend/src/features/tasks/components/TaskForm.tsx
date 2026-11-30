import { useState, type FormEvent } from 'react';
import type { CreateTaskInput } from '../types/task.types';

export function TaskForm({ onSubmit, isBusy }: { onSubmit: (input: CreateTaskInput) => Promise<void>; isBusy: boolean }) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (!title.trim()) return;
    await onSubmit({ title: title.trim(), description: description.trim() || undefined });
    setTitle('');
    setDescription('');
  }

  return (
    <form className="task-form" onSubmit={handleSubmit}>
      <label htmlFor="new-title">New task</label>
      <input id="new-title" value={title} onChange={(event) => setTitle(event.target.value)} placeholder="Task title" required />
      <input value={description} onChange={(event) => setDescription(event.target.value)} placeholder="Description (optional)" />
      <button type="submit" disabled={isBusy || !title.trim()}>Add task</button>
    </form>
  );
}
