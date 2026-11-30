import { httpClient } from '../../../shared/api/httpClient';
import type { CreateTaskInput, Task, TaskStatus, UpdateTaskInput } from '../types/task.types';

export function getTasks(token: string, status?: TaskStatus) {
  const query = status ? `?status=${status}` : '';
  return httpClient<Task[]>(`/tasks${query}`, {}, token);
}

export function createTask(token: string, input: CreateTaskInput) {
  return httpClient<Task>('/tasks', { method: 'POST', body: JSON.stringify(input) }, token);
}

export function updateTask(token: string, id: string, input: UpdateTaskInput) {
  return httpClient<Task>(`/tasks/${id}`, { method: 'PUT', body: JSON.stringify(input) }, token);
}

export function deleteTask(token: string, id: string) {
  return httpClient<void>(`/tasks/${id}`, { method: 'DELETE' }, token);
}
