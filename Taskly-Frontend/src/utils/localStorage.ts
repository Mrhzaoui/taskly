

const COMPLETION_STORAGE_KEY = 'taskly_completed_tasks';

export interface CompletionStatus {
  [taskId: string]: {
    isCompleted: boolean;
    completedAt: string | null;
  };
}

export const getCompletionStatus = (): CompletionStatus => {
  try {
    const stored = localStorage.getItem(COMPLETION_STORAGE_KEY);
    return stored ? JSON.parse(stored) : {};
  } catch (error) {
    console.error('Error reading completion status from localStorage:', error);
    return {};
  }
};

export const setTaskCompletion = (taskId: string, isCompleted: boolean): void => {
  try {
    const currentStatus = getCompletionStatus();
    currentStatus[taskId] = {
      isCompleted,
      completedAt: isCompleted ? new Date().toISOString() : null,
    };
    localStorage.setItem(COMPLETION_STORAGE_KEY, JSON.stringify(currentStatus));
  } catch (error) {
    console.error('Error saving completion status to localStorage:', error);
  }
};

export const removeTaskCompletion = (taskId: string): void => {
  try {
    const currentStatus = getCompletionStatus();
    delete currentStatus[taskId];
    localStorage.setItem(COMPLETION_STORAGE_KEY, JSON.stringify(currentStatus));
  } catch (error) {
    console.error('Error removing completion status from localStorage:', error);
  }
};

export const clearAllCompletionStatus = (): void => {
  try {
    localStorage.removeItem(COMPLETION_STORAGE_KEY);
  } catch (error) {
    console.error('Error clearing completion status from localStorage:', error);
  }
};
