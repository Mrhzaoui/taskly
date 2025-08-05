# Taskly - Task Management App

A modern, responsive React TypeScript application for task management that integrates with a backend API.

![Taskly Demo](https://via.placeholder.com/800x400/3B82F6/FFFFFF?text=Taskly+Task+Management+App)

##  Features

- ***  Full CRUD Operations**: Create, read, update, and delete tasks
- *** Task Completion**: Mark tasks as complete/incomplete with visual feedback
- *** Search & Filter**: Search tasks by title/description and filter by status
- ***  Responsive Design**: Works seamlessly on desktop, tablet, and mobile
- *** Real-time Statistics**: Live task counters (total, pending, completed)
- *** Modern UI**: Clean interface built with Tailwind CSS and Lucide icons
- *** Fast Performance**: Built with Vite for optimal development and build experience
- *** Type Safety**: Full TypeScript implementation with proper interfaces

## Technology Stack

- **Frontend**: React 18 + TypeScript
- **Build Tool**: Vite
- **Styling**: Tailwind CSS
- **Icons**: Lucide React
- **HTTP Client**: Fetch API
- **Development**: ESLint for code quality

## Prerequisites

- Node.js (version 18.19.1 or higher recommended)
- npm or yarn
- Backend API server running on `localhost:8080`

## Getting Started

### 1. Clone the repository

```bash
git clone <repository-url>
cd taskly
```

### 2. Install dependencies

```bash
npm install
```

### 3. Start the development server

```bash
npm run dev
```

The application will be available at `http://localhost:5173`

### 4. Build for production

```bash
npm run build
```

### 5. Preview production build

```bash
npm run preview
```

## API Integration

The app integrates with the following REST API endpoints:

### Health Check
- `GET /health` - Check API server status

### Tasks
- `GET /api/Tasks` - Retrieve all tasks
- `POST /api/Tasks` - Create a new task
- `GET /api/Tasks/{id}` - Get a specific task by ID
- `PUT /api/Tasks/{id}` - Update an existing task
- `DELETE /api/Tasks/{id}` - Delete a task

### Task Object Structure

```typescript
interface Task {
  id: string;
  title: string;
  description: string;
  isCompleted: boolean;
  completedAt: string | null;
  createdAt: string;
  updatedAt: string | null;
}
```

##  Project Structure

```
src/
├── components/           # React components
│   ├── TaskCard.tsx     # Individual task display and editing
│   ├── TaskForm.tsx     # New task creation form
│   ├── LoadingSpinner.tsx # Loading state component
│   └── ErrorMessage.tsx # Error display component
├── services/            # API service layer
│   └── taskService.ts   # HTTP client for task operations
├── types/               # TypeScript type definitions
│   └── task.ts          # Task-related interfaces
├── App.tsx              # Main application component
├── App.css              # Custom styles
├── index.css            # Global styles and Tailwind imports
└── main.tsx             # Application entry point
```

## Key Components

### TaskCard
- Displays individual tasks with title, description, and metadata
- Inline editing for task title and description
- Toggle completion status
- Delete functionality with confirmation
- Responsive design with mobile-friendly controls

### TaskForm
- Collapsible form for creating new tasks
- Real-time validation
- Loading states during submission
- Clean, accessible form design

### App (Main Component)
- Centralized state management
- Search and filtering logic
- Error handling and loading states
- API integration and data flow

##  UI/UX Features

- **Responsive Design**: Mobile-first approach with breakpoints for all screen sizes
- **Loading States**: Smooth loading animations and skeleton screens
- **Error Handling**: User-friendly error messages with retry options
- **Visual Feedback**: Clear indicators for task completion and actions
- **Accessibility**: Semantic HTML and keyboard navigation support
- **Modern Design**: Clean, minimalist interface with consistent spacing and typography

## Configuration

### Environment Variables

The app uses a hardcoded API base URL (`http://localhost:8080`). To customize this, modify the `API_BASE_URL` constant in `src/services/taskService.ts`.

### Tailwind CSS

Tailwind CSS is configured in `tailwind.config.js` with custom theme extensions and responsive breakpoints.

## Troubleshooting

### Common Issues

1. **API Connection Failed**
   - Ensure the backend server is running on `localhost:8080`
   - Check if CORS is properly configured on the backend
   - Verify the API endpoints match the expected structure

2. **Build Errors**
   - Ensure all dependencies are installed: `npm install`
   - Clear node_modules and reinstall if needed: `rm -rf node_modules package-lock.json && npm install`

3. **TypeScript Errors**
   - Ensure all types are properly imported and defined
   - Check for any missing type definitions

## 📱 Mobile Experience

The app is fully responsive and optimized for mobile devices:
- Touch-friendly interface elements
- Optimized spacing and typography for mobile screens
- Swipe gestures support (where applicable)
- Fast loading and smooth animations

##  Performance Optimizations

- **Code Splitting**: Automatic code splitting with Vite
- **Tree Shaking**: Unused code elimination
- **Asset Optimization**: Optimized images and fonts
- **Caching**: Browser caching strategies for production builds

##  Future Enhancements

- [ ] Drag and drop task reordering
- [ ] Task categories and tags
- [ ] Due dates and reminders
- [ ] Dark mode support
- [ ] Offline functionality with service workers
- [ ] Task export/import functionality
- [ ] Collaborative features

##  Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature-name`
3. Commit your changes: `git commit -am 'Add some feature'`
4. Push to the branch: `git push origin feature-name`
5. Submit a pull request

##  License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

##  Acknowledgments

- [React](https://reactjs.org/) - UI library
- [Vite](https://vitejs.dev/) - Build tool
- [Tailwind CSS](https://tailwindcss.com/) - CSS framework
- [Lucide](https://lucide.dev/) - Icon library
- [TypeScript](https://www.typescriptlang.org/) - Type safety

---

**Built with using React + TypeScript + Vite**
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      // Other configs...
      // Enable lint rules for React
      reactX.configs['recommended-typescript'],
      // Enable lint rules for React DOM
      reactDom.configs.recommended,
    ],
    languageOptions: {
      parserOptions: {
        project: ['./tsconfig.node.json', './tsconfig.app.json'],
        tsconfigRootDir: import.meta.dirname,
      },
      // other options...
    },
  },
])
```
