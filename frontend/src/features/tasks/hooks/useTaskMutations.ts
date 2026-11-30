import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useAuth } from '../../../auth/useAuth';
import { createTask, deleteTask, updateTask } from '../api/tasksApi';
import { tasksQueryKey } from './useTasks';
import type { CreateTaskInput, TaskFilter, UpdateTaskInput } from '../types/task.types';

export function useTaskMutations() {
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const invalidateTasks = () => queryClient.invalidateQueries({ queryKey: ['tasks'] });

  const create = useMutation({
    mutationFn: (input: CreateTaskInput) => createTask(user!.accessToken, input),
    onSuccess: invalidateTasks,
  });
  const update = useMutation({
    mutationFn: ({ id, input }: { id: string; input: UpdateTaskInput }) => updateTask(user!.accessToken, id, input),
    onSuccess: invalidateTasks,
  });
  const remove = useMutation({
    mutationFn: (id: string) => deleteTask(user!.accessToken, id),
    onSuccess: invalidateTasks,
  });

  void tasksQueryKey;
  void queryClient;
  return { create, update, remove };
}
