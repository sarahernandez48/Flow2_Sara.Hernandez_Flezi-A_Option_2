import { LoginForm } from './auth/LoginForm';
import { useAuth } from './auth/useAuth';
import { TasksPage } from './features/tasks/TasksPage';

function App() {
  const { user } = useAuth();

  return (
    user ? <TasksPage /> : <LoginForm />
  );
}

export default App;
