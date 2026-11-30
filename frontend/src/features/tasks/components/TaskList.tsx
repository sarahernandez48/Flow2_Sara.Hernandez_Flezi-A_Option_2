import { TaskEmptyState } from './TaskEmptyState';
import { TaskItem } from './TaskItem';
import type { Task, UpdateTaskInput } from '../types/task.types';

export function TaskList({ tasks, filter, onUpdate, onDelete, busyId }: { tasks: Task[]; filter: string; onUpdate: (task: Task, input: UpdateTaskInput) => Promise<void>; onDelete: (task: Task) => Promise<void>; busyId?: string }) {
  if (!tasks.length) return <TaskEmptyState filter={filter} />;
  return <ul className="task-list">{tasks.map((task) => <TaskItem key={task.id} task={task} isBusy={busyId === task.id} onUpdate={(input) => onUpdate(task, input)} onDelete={() => onDelete(task)} />)}</ul>;
}
