import type { TaskFilter } from '../types/task.types';

export function TaskFilters({ value, onChange }: { value: TaskFilter; onChange: (value: TaskFilter) => void }) {
  return (
    <div className="filters" aria-label="Task filters">
      {(['all', 'open', 'done'] as const).map((filter) => (
        <button key={filter} type="button" className={value === filter ? 'filter-active' : ''} onClick={() => onChange(filter)}>
          {filter[0].toUpperCase() + filter.slice(1)}
        </button>
      ))}
    </div>
  );
}
