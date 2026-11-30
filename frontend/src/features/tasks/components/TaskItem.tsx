import { useState } from 'react';
import { TaskInlineEdit } from './TaskInlineEdit';
import type { Task, UpdateTaskInput } from '../types/task.types';

export function TaskItem({ task, onUpdate, onDelete, isBusy }: { task: Task; onUpdate: (input: UpdateTaskInput) => Promise<void>; onDelete: () => Promise<void>; isBusy: boolean }) {
  const [isEditing, setIsEditing] = useState(false);

  if (isEditing) return <li className="task-item"><TaskInlineEdit task={task} isBusy={isBusy} onCancel={() => setIsEditing(false)} onSave={async (input) => { await onUpdate(input); setIsEditing(false); }} /></li>;

  return (
    <li className={`task-item ${task.status === 'done' ? 'task-done' : ''}`}>
      <div>
        <strong>{task.title}</strong>
        {task.description && <p>{task.description}</p>}
      </div>
      <div className="task-actions">
        <button type="button" disabled={isBusy} onClick={() => onUpdate({ title: task.title, description: task.description ?? undefined, status: task.status === 'open' ? 'done' : 'open' })}>{task.status === 'open' ? 'Complete' : 'Reopen'}</button>
        <button type="button" disabled={isBusy} onClick={() => setIsEditing(true)}>Edit</button>
        <button type="button" disabled={isBusy} onClick={onDelete}>Delete</button>
      </div>
    </li>
  );
}
