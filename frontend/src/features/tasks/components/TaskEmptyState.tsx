export function TaskEmptyState({ filter }: { filter: string }) {
  return <p className="empty-state">No {filter === 'all' ? '' : filter} tasks yet.</p>;
}
