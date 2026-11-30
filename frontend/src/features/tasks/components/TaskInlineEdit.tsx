import { useState } from 'react';
import type { Task, UpdateTaskInput } from '../types/task.types';

export function TaskInlineEdit({ task, onSave, onCancel, isBusy }: { task: Task; onSave: (input: UpdateTaskInput) => Promise<void>; onCancel: () => void; isBusy: boolean }) {
  const [title, setTitle] = useState(task.title);
  const [description, setDescription] = useState(task.description ?? '');

  return (
    <div className="inline-edit">
      <input value={title} onChange={(event) => setTitle(event.target.value)} aria-label="Task title" />
      <input value={description} onChange={(event) => setDescription(event.target.value)} aria-label="Task description" />
      <button type="button" disabled={isBusy || !title.trim()} onClick={() => onSave({ title: title.trim(), description: description.trim() || undefined, status: task.status })}>Save</button>
      <button type="button" onClick={onCancel}>Cancel</button>
    </div>
  );
}
