import { useState } from 'react';
import { useAuth } from '../../auth/useAuth';
import { Layout } from '../../shared/components/Layout';
import { TaskFilters } from './components/TaskFilters';
import { TaskForm } from './components/TaskForm';
import { TaskList } from './components/TaskList';
import { useTaskMutations } from './hooks/useTaskMutations';
import { useTasks } from './hooks/useTasks';
import type { Task, TaskFilter, UpdateTaskInput } from './types/task.types';

export function TasksPage() {
  const { user, signOut } = useAuth();
  const [filter, setFilter] = useState<TaskFilter>('all');
  const [busyId, setBusyId] = useState<string>();
  const tasksQuery = useTasks(filter);
  const { create, update, remove } = useTaskMutations();

  async function runForTask(task: Task, action: () => Promise<unknown>) {
    setBusyId(task.id);
    try { await action(); } finally { setBusyId(undefined); }
  }

  return (
    <Layout>
      <header className="page-header"><div><h1>My tasks</h1><p>Signed in as {user?.userName}</p></div><button type="button" onClick={signOut}>Sign out</button></header>
      <TaskForm isBusy={create.isPending} onSubmit={async (input) => { await create.mutateAsync(input); }} />
      <TaskFilters value={filter} onChange={setFilter} />
      {tasksQuery.isLoading && <p>Loading tasks…</p>}
      {tasksQuery.isError && <p className="error-message" role="alert">Unable to load tasks. Please try again.</p>}
      {tasksQuery.data && <TaskList filter={filter} tasks={tasksQuery.data} busyId={busyId} onUpdate={(task, input: UpdateTaskInput) => runForTask(task, () => update.mutateAsync({ id: task.id, input }))} onDelete={(task) => runForTask(task, () => remove.mutateAsync(task.id))} />}
    </Layout>
  );
}
