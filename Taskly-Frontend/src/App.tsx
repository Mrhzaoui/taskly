import { useState, useEffect } from 'react';
import { CheckSquare, Filter, Search } from 'lucide-react';
import { TaskService } from './services/taskService';
import { TaskCard } from './components/TaskCard';
import { TaskForm } from './components/TaskForm';
import { LoadingSpinner } from './components/LoadingSpinner';
import { ErrorMessage } from './components/ErrorMessage';
import type { Task } from './types/task';
import './App.css';

type FilterType = 'all' | 'pending' | 'completed';

function App() {
  const [tasks, setTasks] = useState<Task[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [filter, setFilter] = useState<FilterType>('all');
  const [searchTerm, setSearchTerm] = useState('');
  const [isCreating, setIsCreating] = useState(false);

  // Load tasks on component mount
  useEffect(() => {
    loadTasks();
  }, []);

  const loadTasks = async () => {
    try {
      setLoading(true);
      setError(null);
      const fetchedTasks = await TaskService.getAllTasks();
      setTasks(fetchedTasks);
    } catch (err) {
      setError('Failed to load tasks. Please check if the server is running on localhost:8080.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTask = async (title: string, description: string) => {
    try {
      setIsCreating(true);
      const newTask = await TaskService.createTask({ title, description });
      setTasks(prev => [newTask, ...prev]);
    } catch (err) {
      setError('Failed to create task. Please try again.');
    } finally {
      setIsCreating(false);
    }
  };

  const handleUpdateTask = async (id: string, updates: { title?: string; description?: string; isCompleted?: boolean }) => {
    try {
      if (updates.isCompleted !== undefined) {
        // Handle completion toggle separately
        const updatedTask = await TaskService.toggleTaskCompletion(id, updates.isCompleted);
        setTasks(prev => prev.map(task => 
          task.id === id ? updatedTask : task
        ));
      } else if (updates.title !== undefined || updates.description !== undefined) {
        // Handle content updates
        const currentTask = tasks.find(t => t.id === id);
        if (!currentTask) return;
        
        const updatePayload = {
          title: updates.title !== undefined ? updates.title : currentTask.title,
          description: updates.description !== undefined ? updates.description : currentTask.description,
        };
        
        const updatedTask = await TaskService.updateTask(id, updatePayload);
        setTasks(prev => prev.map(task => 
          task.id === id ? updatedTask : task
        ));
      }
    } catch (err) {
      setError('Failed to update task. Please try again.');
    }
  };

  const handleDeleteTask = async (id: string) => {
    if (!window.confirm('Are you sure you want to delete this task?')) {
      return;
    }

    try {
      await TaskService.deleteTask(id);
      setTasks(prev => prev.filter(task => task.id !== id));
    } catch (err) {
      setError('Failed to delete task. Please try again.');
    }
  };

  // Filter and search tasks
  const filteredTasks = tasks
    .filter(task => {
      if (filter === 'pending') return !task.isCompleted;
      if (filter === 'completed') return task.isCompleted;
      return true;
    })
    .filter(task => 
      task.title.toLowerCase().includes(searchTerm.toLowerCase()) ||
      task.description.toLowerCase().includes(searchTerm.toLowerCase())
    );

  const taskStats = {
    total: tasks.length,
    completed: tasks.filter(task => task.isCompleted).length,
    pending: tasks.filter(task => !task.isCompleted).length,
  };

  if (loading) {
    return (
      <div className="min-h-screen bg-gray-50 flex items-center justify-center">
        <LoadingSpinner size="lg" text="Loading your tasks..." />
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white shadow-sm border-b border-gray-200">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
          <div className="flex items-center justify-between">
            <div className="flex items-center space-x-3">
              <CheckSquare className="text-blue-600" size={32} />
              <h1 className="text-3xl font-bold text-gray-900">Taskly</h1>
            </div>
            <div className="flex items-center space-x-6 text-sm text-gray-600">
              <span className="bg-blue-100 text-blue-800 px-3 py-1 rounded-full">
                Total: {taskStats.total}
              </span>
              <span className="bg-yellow-100 text-yellow-800 px-3 py-1 rounded-full">
                Pending: {taskStats.pending}
              </span>
              <span className="bg-green-100 text-green-800 px-3 py-1 rounded-full">
                Completed: {taskStats.completed}
              </span>
            </div>
          </div>
        </div>
      </header>

      <main className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {error && (
          <div className="mb-6">
            <ErrorMessage message={error} onRetry={loadTasks} />
          </div>
        )}

        {/* Search and Filter */}
        <div className="mb-8 space-y-4 sm:space-y-0 sm:flex sm:items-center sm:justify-between">
          <div className="relative flex-1 max-w-md">
            <Search className="absolute left-3 top-1/2 transform -translate-y-1/2 text-gray-400" size={20} />
            <input
              type="text"
              placeholder="Search tasks..."
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              className="w-full pl-10 pr-4 py-2 border border-gray-300 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            />
          </div>

          <div className="flex items-center space-x-2">
            <Filter size={20} className="text-gray-500" />
            <select
              value={filter}
              onChange={(e) => setFilter(e.target.value as FilterType)}
              className="border border-gray-300 rounded-lg px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent"
            >
              <option value="all">All Tasks</option>
              <option value="pending">Pending</option>
              <option value="completed">Completed</option>
            </select>
          </div>
        </div>

        {/* Task Form */}
        <div className="mb-8">
          <TaskForm onSubmit={handleCreateTask} isLoading={isCreating} />
        </div>

        {/* Tasks List */}
        {filteredTasks.length === 0 ? (
          <div className="text-center py-12">
            <CheckSquare className="mx-auto text-gray-400 mb-4" size={48} />
            <h3 className="text-lg font-medium text-gray-900 mb-2">
              {searchTerm ? 'No tasks found' : tasks.length === 0 ? 'No tasks yet' : 'No tasks match your filter'}
            </h3>
            <p className="text-gray-600">
              {searchTerm 
                ? 'Try adjusting your search terms' 
                : tasks.length === 0 
                  ? 'Create your first task to get started!' 
                  : 'Try changing your filter or search criteria'
              }
            </p>
          </div>
        ) : (
          <div className="grid gap-4 md:gap-6">
            {filteredTasks.map(task => (
              <TaskCard
                key={task.id}
                task={task}
                onUpdate={handleUpdateTask}
                onDelete={handleDeleteTask}
              />
            ))}
          </div>
        )}
      </main>

      {/* Footer */}
      <footer className="bg-white border-t border-gray-200 mt-12">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
          <div className="text-center text-gray-600">
            <p>Taskly - A simple and elegant task management app</p>
            <p className="text-sm mt-1">API: localhost:8080 | Built with React & TypeScript</p>
          </div>
        </div>
      </footer>
    </div>
  );
}

export default App;
