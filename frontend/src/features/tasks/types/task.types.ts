export type TaskStatus = 'open' | 'done';

export type Task = {
  id: string;
  title: string;
  description: string | null;
  status: TaskStatus;
  createdAt: string;
  updatedAt: string;
};

export type CreateTaskInput = { title: string; description?: string };
export type UpdateTaskInput = { title: string; description?: string; status: TaskStatus };
export type TaskFilter = 'all' | TaskStatus;
