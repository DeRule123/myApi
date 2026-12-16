# Personal API

## Overview
A personal API for managing routines, workouts, planning etc. Built with C# and Blazor, this API provides enpoints for loggin workouts, tracking workout attendance, creating to do lists, an e-diary for journaling.

## Features
 - Workout management
    - Tracking workout sessions and routines
    - Tracking attendance of workouts.
 - Routines
    - Allows for organisation of various routines such as learning schedules

- Dashboard Analytics
    - Vizualise workout frequency
    - Percentage of To Do's completed

 - Diary
     - Personal diary for jounraling

## Technology
- Backend: C# with latest .NET
- Frontend: Blazor
- Database: SQLite

## Pre-requisites
- .NET 10
- C# compatible IDE (VSCode, Visual Studio etc)
- SQLite (Included via Entity Framework)

## Getting Started
//TODO
//Info on setting it with git clone
//dotnet commands
//running the api and swagger ui

## Database Setup
The project autmatically creates the SQLite db on first run. The schema is managed through Entity Framework migrations.

## API Endpoints
### Workouts
- GET (route) - All workouts
- GET (route) - All exercises in workout w
- POST (route) - Add new workout w
- POST (route) - Add new exercise e in workout w
- PUT (route) - Move exercise e from workout wa to wb
- DEL (route) - Remove workout w


### Learning
- GET (route) - All subjects
- GET (route) - All days for studying subject s
- GET (route) - All subjects to study on day d
- POST (route) - Add new subject for day d
- POST (route) - Add new subject for days d[]
- PUT (route) - Swap subject sa for subject sb on day d
- PUT (route) - Swap day da for day db for subject s
- DEL (route) - Remove subject s

### To do list
All use route: /home/ToDos
- GET: route/all - All items
- GET: route/remaining - All remaining items
- GET: route/completed - All completed items
- POST route/add - Add new item
- PUT route/{id}/complete - Mark item with id {id} completed property to true
- PUT route/{id}/uncomplete - Mark item with id {id} completed property to false
- DEL route/{id}/finish - Delete completed item with id {id}
- DEL route/all/finish - Delete all completed

### Dashboard and Analytics
//TODO list all endpoints for the dashboard and analytics feature

### Diary
- GET (route) - All diary entries
- GET (route) - Diary entries for date d
- POST (route) - Add new entry
- DEL (route) - Remove entry

### Backend Architecture
- Controllers:

- Services:

- Data Models:

- Db context:

## Contributing
//TODO add more info here on the steps
- Fork the repository
- Create your feature branch
- Commit your changes
- Push to the branch
- Create a new pull request

## License
//TODO add info for the license

## Contact
//TODO add info for this contact section



