# FitnessTrainer - Online Personal Trainer Platform

**University of Novi Sad**  
Faculty of Technical Sciences  
Department of Computing and Control Engineering  
Course: Specification of Software Systems  
Academic year: 2025/2026

**Student:** Ivana Stamenković  
**Index number:** SR-24/2024

This project implements a desktop platform that mediates between personal trainers and their clients: trainers accept clients, build exercises and trainings around available gym equipment or home props, and clients follow, complete, and rate the trainings they receive.

## Documentation

- Functional and non-functional requirements: [`docs/functional-non-functional-requirements.md`](docs/functional-non-functional-requirements.md)
- Use case descriptions: [`docs/use-cases.md`](docs/use-cases.md)
- Use case diagram: [`docs/diagrams/use-case-diagram.drawio.png`](docs/diagrams/use-case-diagram.drawio.png)
- Class diagram: [`docs/diagrams/class-diagram.drawio.png`](docs/diagrams/class-diagram.drawio.png)
- State diagram (client request lifecycle): [`docs/diagrams/state-diagram.drawio.png`](docs/diagrams/state-diagram.drawio.png)
- Activity diagram: [`docs/diagrams/activity-diagram.drawio.png`](docs/diagrams/activity-diagram.drawio.png)
- Sequence diagram: [`docs/diagrams/sequence-diagram.drawio.png`](docs/diagrams/sequence-diagram.drawio.png)

## Technologies

- Language: C# (.NET)
- UI framework: WPF (Windows Presentation Foundation)
- Data storage: JSON files (`System.Text.Json`), no external database
- Architecture: layered architecture (Models, Repositories, Helpers, Windows)

## Architecture

The project is organized in layers:

- `Models/` - data structures (`User` and its subclasses `Admin`, `Client`, `Trainer`; `Equipment`, `Prop`, `Exercise`, `Training`, `TrainingExercise`, `ClientRequest`, `ChatMessage`, `Rating`) and `Models/Enums/` (`Gender`, `RequestStatus`, `TrainerLicense`, `RatingType`, `UserRole`)
- `Repositories/` - data access layer, one repository per entity, each reading from and writing to its own JSON file under `Data/`
- `Helpers/` - cross-cutting utilities (`JsonHelper` for reading/writing JSON collections, `PathHelper` for resolving data file paths, `IdGenerator` for generating sequential IDs, `EnumHelper` for displaying enum descriptions, `CurrentUser` for tracking the logged-in user, `AppConstants` for shared constants such as the price per training)
- `Windows/` - the WPF views (XAML) and their code-behind, grouped by role (`Admin/`, `Client/`, `Trainer/`, `Shared/`)
- `Data/` - JSON files acting as the application's database (`admins.json`, `clients.json`, `trainers.json`, `equipment.json`, `props.json`, `exercises.json`, `trainings.json`, `clientRequests.json`, `chatMessages.json`)
- `App.xaml` - application entry point and shared UI resources (button styles, heading style, DataGrid header style) used across all windows for a consistent look and feel

## Data Model

- A **User** (abstract) has a username, password, name, surname, date of birth, and gender. **Admin**, **Client**, and **Trainer** all inherit from it.
- A **Client** additionally has body measurements (height, weight, waist, chest, hips, arm, thigh), a description of health issues, a desired number of trainings per week, whether they train at the gym or at home, and, if training at home, a list of props they own.
- A **Trainer** additionally has a specialty, a required license, a biography, and the list of ratings received from clients.
- An **Equipment** and a **Prop** each have a name and are usable by exercises performed at the gym or at home, respectively.
- An **Exercise** has a name, a description, a video URL, and is optionally linked to one piece of equipment and/or one prop.
- A **Training** belongs to one trainer and one client, contains a list of **TrainingExercises** (each with repetitions, sets, an estimated duration, and, once completed, a rating and comment), and is marked completed with an overall rating and comment once the client finishes it.
- A **ClientRequest** represents a client's request to train with a specific trainer, going through the states `Pending`, `Accepted`, `Rejected`, and `Completed`.
- A **ChatMessage** is exchanged between a client and a trainer once a request has been accepted.
- A **Rating** records a client's score (1-5) and comment for an exercise, a training, or a trainer (`RatingType`).

## Features

### Admin

- Register trainers, each with a name, surname, date of birth, gender, specialty, required license, and biography
- Manage (add, edit, delete) gym equipment
- Manage (add, edit, delete) home props
- View monthly, quarterly, and yearly earnings reports based on completed trainings
- View the list of trainers sorted by their average rating from clients

### Trainer

- Accept or reject client requests
- Create exercise descriptions (name, description, video URL), optionally linked to a piece of equipment or a prop
- Create trainings for a client by picking exercises from the exercise list and specifying repetitions, sets, and estimated duration for each
- Read and send chat messages to clients
- Read clients' ratings and comments on completed trainings and exercises to inform the next trainings, alongside the client's health information

### Client

- Register with a username and password
- Edit their profile: name, surname, date of birth, gender, body measurements, health issues, desired number of trainings per week, and whether they train at the gym or at home (with home props selected from the available list)
- Browse trainers and send a training request to a chosen trainer
- View their requests and collaboration status with each trainer
- View the trainings assigned by their trainer
- Rate individual exercises and the training as a whole (1-5, with an optional comment) when marking a training as completed
- Read and send chat messages to their trainer
- Rate their trainer when ending a collaboration

## Running the Application

### Prerequisites

- Visual Studio 2022 (or later) with the **.NET desktop development** workload

### Steps

1. Clone or download the repository.
2. Open `FitnessTrainer.sln` in Visual Studio.
3. Build and run the project (`F5`).

No database setup is required - the application reads and writes directly to the JSON files under `Data/`.

## Persistence

Data is stored in JSON files under `Data/`, read and written through `JsonHelper`. Every create, update, and delete operation is saved immediately, so registered users, trainers, exercises, trainings, requests, and chat messages are retained across sessions.

## Sample Accounts

For manually testing the prototype:

| Role | Username | Password |
|------|----------|----------|
| Trainer | `trainer1` | `password123` |
| Trainer | `trainer2` | `password123` |
| Client | `client1` | `password123` |
| Client | `client2` | `password123` |
| Client | `client3` | `password123` |

> There is no self-registration flow for admins - an admin account must be added directly to `Data/admins.json` (username: admin; password: admin).

## Testing

Manual testing was performed by exercising each feature through the UI: registration and login for all three roles, sending and accepting/rejecting client requests, creating exercises and trainings, completing and rating trainings and exercises, rating trainers, chatting between a client and a trainer, and reviewing earnings reports as an admin.