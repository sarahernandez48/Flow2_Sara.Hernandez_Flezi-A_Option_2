import { useQuery } from '@tanstack/react-query';
import { useAuth } from '../../../auth/useAuth';
import { getTasks } from '../api/tasksApi';
import type { TaskFilter } from '../types/task.types';

export const tasksQueryKey = (userId: string, filter: TaskFilter) => ['tasks', userId, filter] as const;

export function useTasks(filter: TaskFilter) {
  const { user } = useAuth();
  const status = filter === 'all' ? undefined : filter;

  return useQuery({
    queryKey: tasksQueryKey(user!.userId, filter),
    queryFn: () => getTasks(user!.accessToken, status),
    enabled: Boolean(user),
  });
}
