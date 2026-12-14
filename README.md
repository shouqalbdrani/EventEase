# EventEase

EventEase is a responsive event management application built with Blazor WebAssembly and .NET 10.

## Features

- Reusable Event Card components
- Two-way data binding
- Event details and navigation
- Registration form with input validation
- User session state management
- Attendance tracking
- Dynamic dashboard statistics
- Responsive green and pink user interface

## Technologies

- C#
- .NET 10
- Blazor WebAssembly
- HTML
- CSS
- Bootstrap

## Development Process

### Activity 1 – Foundational Components

Implemented reusable event cards, two-way data binding, and routing between application pages.

### Activity 2 – Debugging and Optimization

Resolved application startup issues, reviewed dependencies, and improved code organization and reliability.

### Activity 3 – Advanced Features

Implemented registration validation, session state management, attendance tracking, and a responsive user interface.

### Deployment Preparation

Removed unnecessary pages, reviewed package dependencies, and successfully generated a Release build using dotnet publish.

## AI Assistance

ChatGPT assisted with component development, debugging, routing, form validation, state management, UI customization, and deployment preparation. Microsoft Copilot was not used.

## Run Locally

Clone the repository and run:

```bash
dotnet restore
dotnet run
```

## Current Limitations

Registration and attendance data are stored in memory during the application session.
