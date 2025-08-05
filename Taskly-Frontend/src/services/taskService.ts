import type { Task, CreateTaskRequest, UpdateTaskRequest } from '../types/task';
import { getCompletionStatus, setTaskCompletion, removeTaskCompletion } from '../utils/localStorage';

const API_BASE_URL = 'http://localhost:8080';

export class TaskService {
  static async getAllTasks(): Promise<Task[]> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/Tasks`);
      if (!response.ok) {
        throw new Error('Failed to fetch tasks');
      }
      const tasks: Task[] = await response.json();
      
      // Merge with local completion status
      const completionStatus = getCompletionStatus();
      return tasks.map(task => ({
        ...task,
        isCompleted: completionStatus[task.id]?.isCompleted ?? task.isCompleted,
        completedAt: completionStatus[task.id]?.completedAt ?? task.completedAt,
      }));
    } catch (error) {
      console.error('Error fetching tasks:', error);
      throw error;
    }
  }

  static async getTaskById(id: string): Promise<Task> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/Tasks/${id}`);
      if (!response.ok) {
        throw new Error('Failed to fetch task');
      }
      const task: Task = await response.json();
      
      // Merge with local completion status
      const completionStatus = getCompletionStatus();
      return {
        ...task,
        isCompleted: completionStatus[task.id]?.isCompleted ?? task.isCompleted,
        completedAt: completionStatus[task.id]?.completedAt ?? task.completedAt,
      };
    } catch (error) {
      console.error('Error fetching task:', error);
      throw error;
    }
  }

  static async createTask(task: CreateTaskRequest): Promise<Task> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/Tasks`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(task),
      });
      if (!response.ok) {
        throw new Error('Failed to create task');
      }
      return await response.json();
    } catch (error) {
      console.error('Error creating task:', error);
      throw error;
    }
  }

  static async updateTask(id: string, task: UpdateTaskRequest): Promise<Task> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/Tasks/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(task),
      });
      if (!response.ok) {
        const errorText = await response.text();
        console.error('Update task error:', errorText);
        throw new Error(`Failed to update task: ${response.status}`);
      }
      return await response.json();
    } catch (error) {
      console.error('Error updating task:', error);
      throw error;
    }
  }

  static async toggleTaskCompletion(id: string, isCompleted: boolean): Promise<Task> {
    try {
      // Save completion status to localStorage immediately for persistence
      setTaskCompletion(id, isCompleted);
      
      // Get the current task first
      const currentTask = await this.getTaskById(id);
      
      // Try to update the task via API (even though completion might not persist)
      const requestBody = {
        title: currentTask.title,
        description: currentTask.description,
      };
      
      const response = await fetch(`${API_BASE_URL}/api/Tasks/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(requestBody),
      });
      
      if (!response.ok) {
        const errorText = await response.text();
        console.error('Toggle completion error:', errorText);
        throw new Error(`Failed to toggle task completion: ${response.status}`);
      }
      
      const updatedTask = await response.json();
      
      // Return task with completion status (from localStorage)
      return {
        ...updatedTask,
        isCompleted,
        completedAt: isCompleted ? new Date().toISOString() : null
      };
    } catch (error) {
      console.error('Error toggling task completion:', error);
      throw error;
    }
  }

  static async deleteTask(id: string): Promise<void> {
    try {
      const response = await fetch(`${API_BASE_URL}/api/Tasks/${id}`, {
        method: 'DELETE',
        headers: {
          'Content-Type': 'application/json',
          'Accept': 'application/json'
        }
      });
      
      if (!response.ok) {
        const errorText = await response.text();
        console.error('Delete task error:', errorText);
        throw new Error(`Failed to delete task: ${response.status}`);
      }
      
      // Remove from local completion status when deleted
      removeTaskCompletion(id);
    } catch (error) {
      console.error('Error deleting task:', error);
      throw error;
    }
  }

  static async getHealthCheck(): Promise<{ status: string }> {
    try {
      const response = await fetch(`${API_BASE_URL}/health`);
      if (!response.ok) {
        throw new Error('Health check failed');
      }
      return await response.json();
    } catch (error) {
      console.error('Error checking health:', error);
      throw error;
    }
  }
}
