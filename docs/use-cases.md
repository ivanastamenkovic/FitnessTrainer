# Use Case Specification

## Common Use Cases

### UC-001 Login to the System

**Actor:** User (Client, Trainer, or Administrator)

**Description:** User login by entering a username and password.

**Preconditions:** The user has an account on the platform. No user is currently logged in on the given device/session.

**Postconditions:** The user can use the system functions corresponding to their role.

**Basic flow:**
1. The user enters their username and password on the login page.
2. The user confirms the input.
3. The system verifies the correctness of the username and password.
4. The system displays the home page tailored to the user's role (Client / Trainer / Administrator).
5. The use case ends.

**Alternative flow A: Incorrect username or password**
1. The system notifies the user that the entered data is invalid.
2. The user acknowledges the notification.
3. The system displays the login form again.
4. The use case ends.

### UC-002 Logout from the System

**Actor:** User

**Preconditions:** The user is logged into the system.

**Postconditions:** The user's session is closed; the user must log in again to continue working.

**Basic flow:**
1. The user activates the logout option.
2. The system closes the user's session and displays the login page.
3. The use case ends.

## Use Cases - Administrator

### A-001 Trainer Registration

**Actor:** Administrator

**Description:** The administrator enters data about a new trainer, thereby granting them access to the platform.

**Preconditions:** The trainer holds an appropriate work license (verified outside the system).

**Postconditions:** A trainer account is created; the trainer can log into the system.

**Basic flow:**
1. The administrator selects the option to add a new trainer.
2. The administrator enters the trainer's data: username, password, first name, last name, date of birth, gender, specialty, license, and biography.
3. The administrator confirms the input.
4. The system checks whether all required fields are filled in and correctly formatted.
5. The system creates the trainer account.
6. The use case ends.

**Alternative flow A: Incomplete or invalid data**
1. The system notifies the administrator which field is missing or invalid.
2. The administrator corrects the data.
3. Returns to step 4 of the basic flow.

### A-002 Registration of Gym Equipment

**Actor:** Administrator

**Description:** Entry of a new piece of gym equipment into the shared list.

**Postconditions:** The trainer can use the equipment when creating a workout.

**Basic flow:**
1. The administrator selects the option to add equipment.
2. The administrator enters the name of the equipment.
3. The system checks that equipment with the same name does not already exist.
4. The system adds the equipment to the list of available equipment.
5. The use case ends.

**Alternative flow A: Equipment already exists**
1. The system notifies the administrator that equipment with the given name already exists.
2. The administrator changes the name or cancels the entry.
3. Returns to step 3 of the basic flow.

### A-003 Registration of Exercise Props

**Actor:** Administrator

**Description:** Analogous to SSC-A2, but for props that clients may own at home.

**Postconditions:** The trainer can use the equipment when creating a workout. The client selects props from the list when filling out their profile and sending a request to a trainer.

**Basic flow:**
1. The administrator selects the option to add a prop.
2. The administrator enters the name of the prop.
3. The system checks that a prop with the same name does not already exist.
4. The system adds the prop to the list of available props.
5. The use case ends.

**Alternative flow A: Prop already exists**
4. The system notifies the administrator that a prop with the given name already exists.
5. The administrator changes the name or cancels the entry.
6. Returns to step 3 of the basic flow.

### A-004 View List of Trainers

**Actor:** Administrator

**Description:** Display of all registered trainers, sorted by the average rating they receive from clients.

**Basic flow:**
1. The administrator opens the trainer list view.
2. The system calculates the average rating of each trainer based on the ratings assigned by clients.
3. The system displays the list of trainers sorted in descending order by average rating.
4. The use case ends.

**Alternative flow A: Trainer has no ratings yet**
1. The system displays the trainer in the list without a calculated rating, instead of omitting them.

### A-005 View Earnings Report

**Actor:** Administrator

**Description:** The administrator selects a period and a report type and obtains data on the platform's earnings.

**Preconditions:** Financial data exists for the requested period.

**Basic flow:**
1. The administrator selects the report type: monthly, quarterly, or annual.
2. The administrator selects a specific period (year).
3. The system calculates the total earnings for the given period.
4. The system displays the report.
5. The use case ends.

**Alternative flow A: No data exists for the selected period**
1. The system notifies the administrator that there is no data for the given period.

## Use Cases - Client

### C-001 Account Registration

**Actor:** Client

**Description:** Independent registration of a new client on the platform.

**Postconditions:** A client account is created; the client can log in and complete their profile.

**Basic flow:**
1. The person selects the registration option.
2. The person enters a username and password.
3. The person confirms the registration.
4. The system checks that the username does not already exist.
5. The system creates the client account.
6. The use case ends.

**Alternative flow A: Username already exists**
1. The system notifies the person that the chosen username already exists.
2. The person chooses another username.
3. Returns to step 3 of the basic flow.

### C-002 Edit Profile

**Actor:** Client

**Description:** The client enters or changes their profile data needed by the trainer to design workouts.

**Basic flow:**
1. The client opens the profile editing form.
2. The client enters/changes: first name, last name, date of birth, gender, height, weight, body measurements, description of health issues, desired number of workouts per week.
3. The client chooses whether they train at the gym or at home.
4. [Alternative flow A]
5. The client confirms the changes.
6. The system saves the profile data.
7. The use case ends.

**Alternative flow A: Client chooses to train at home**
1. The system displays the list of available props (entered by the administrator).
2. The client selects the props they own at home (selection is not mandatory - they may select nothing).
3. Returns to step 5 of the basic flow.

### C-003 Browse Trainers

**Actor:** Client

**Description:** The client browses the list of available trainers in order to choose the one with whom they want to train.

**Basic flow:**
1. The client opens the trainer browsing view.
2. The system displays the list of trainers with basic data (name, specialty, average rating, biography).
3. The client can open the details of an individual trainer.
4. [Extension point: C-004 Sending a Request to a Trainer]
5. The use case ends.

### C-004 Sending a Request to a Trainer (extends SSC-K3)

**Actor:** Client

**Preconditions:** The client is viewing a trainer's details (C-003).

**Postconditions:** The request is sent to the selected trainer and awaits their acceptance/rejection (see SSC-T1).

**Basic flow:**
1. The client activates sending a request to the selected trainer.
2. The system records the request and notifies the trainer.
3. The use case ends.

**Alternative flow A: Request already exists**
1. The system notifies the client that a request has already been sent to that trainer and a response is pending.

### C-005 View Assigned Workouts

**Actor:** Client

**Description:** The client views the workouts the trainer has created for them.

**Preconditions:** The client has a trainer who has assigned them at least one workout.

**Basic flow:**
1. The client opens the view of their workouts.
2. The system displays the list of assigned workouts (completed and upcoming), including the exercises within each workout (exercise name, number of sets, number of repetitions, approximate time).
3. The client selects a specific workout to view its details.
4. [Extension point: C-006 Rating Exercises, C-007 Rating a Workout - when the client marks the workout as completed]
5. The use case ends.

### C-006 Rating Exercises

**Actor:** Client

**Description:** The client rates individual exercises within a completed workout.

**Preconditions:** The client has a completed workout.

**Basic flow:**
1. For each exercise within the workout, the client enters a rating (1-5).
2. The client may optionally enter a comment along with the exercise rating.
3. [Extension point: C-007 Rating a Workout]
4. The use case ends.

### SSC-K7 Rating a Workout

**Actor:** Client

**Description:** The client rates the workout as a whole when marking it as completed.

**Postconditions:** The date the workout was completed is recorded; based on the rating and the client's health condition, the trainer creates subsequent workouts (see T-004).

**Basic flow:**
1. [Include: C-006 Rating Exercises]
2. The client enters a rating for the workout (1-5) and an optional comment.
3. The client marks the workout as completed.
4. The system records the date the workout was completed.
5. The system saves the rating, comment, and date.
6. The use case ends.

### C-008 Rating a Trainer

**Actor:** Client

**Description:** The client rates their trainer (used for the average rating in A-005 and C-003).

**Basic flow:**
1. The client opens the trainer rating form.
2. The client enters a rating (1-5) and an optional comment.
3. The system saves the rating.
4. The use case ends.

### C-009 Accessing Chat Messages

**Actor:** Client (and analogously the Trainer - see T-005)

**Description:** Viewing the history of messages exchanged with their trainer.

**Basic flow:**
1. The user opens the chat with their trainer.
2. The system displays the message history.
3. [Extension point: C-010 Sending a Message]
4. The use case ends.

### C-010 Sending a Message (extends C-009)

**Actor:** Client

**Preconditions:** The user is in a chat with their conversation partner (C-009).

**Basic flow:**
1. The user enters the message text.
2. The user confirms sending.
3. The system saves the message and displays it in the chat for both participants.
4. The use case ends.

## Use Cases - Trainer

### T-001 Reviewing Client Requests

**Actor:** Trainer

**Description:** The trainer reviews incoming client requests and accepts or rejects them.

**Basic flow:**
1. The trainer opens the list of incoming client requests.
2. The system displays the list of requests with basic client data.
3. The trainer selects a request and activates acceptance. [Alternative flow A]
4. The system establishes the trainer-client relationship.
5. The system notifies the client that the request has been accepted.
6. The use case ends.

**Alternative flow A: Trainer rejects the request**
1. The trainer activates rejection of the request.
2. The system removes the request from the list and notifies the client that the request has been rejected.
3. The use case ends.

### T-002 Creating Exercises

**Actor:** Trainer

**Description:** The trainer creates the description of an exercise, which is added to their personal list of exercises and later used when creating workouts (T-003).

**Postconditions:** A new exercise is added to that trainer's list of exercises.

**Basic flow:**
1. The trainer opens the form for creating a new exercise.
2. The trainer enters the exercise name, a note, and a video demonstrating correct execution.
3. The trainer may optionally link the exercise to a piece of gym equipment or a prop (from the list entered by the administrator). [Alternative flow A]
4. The trainer confirms the input.
5. The system checks that the required fields (name, video) are filled in.
6. The system adds the exercise to the trainer's list of exercises.
7. The use case ends.

**Alternative flow A: Exercise is not linked to equipment or a prop**
1. The trainer skips selecting equipment/a prop - the exercise is created without that link.
2. Returns to step 4 of the basic flow.

**Alternative flow B: A required field is not filled in**
1. The system notifies the trainer which field is missing.
2. The trainer completes the data.
3. Returns to step 5 of the basic flow.

### T-003 Creating a Workout for a Client

**Actor:** Trainer

**Description:** The trainer assembles a workout for a client by selecting exercises from their own list of exercises.

**Preconditions:** The client and trainer have an established relationship (the request has been accepted - T-001).

**Postconditions:** A new workout is assigned to the client.

**Basic flow:**
1. The trainer selects the client for whom they are creating the workout.
2. The trainer selects an exercise from their list of exercises and adds it to the workout.
3. For the selected exercise, the trainer enters the number of repetitions, number of sets, and approximate execution time.
4. Steps 2-3 are repeated for each exercise the trainer wants to include in the workout.
5. The trainer confirms that the workout is complete and assigns it to the client.
6. The system checks whether the client already has 2-3 upcoming workouts ready (see note below) and, if not, warns the trainer.
7. The system saves the workout and notifies the client.
8. The use case ends.

### T-004 Reviewing Client Ratings and Comments

**Actor:** Trainer

**Description:** The trainer reads the ratings and comments clients left on completed workouts, as a basis for creating subsequent workouts (see T-003).

**Basic flow:**
1. The trainer opens the ratings and comments view for a specific client.
2. The system displays the ratings and comments by workout and by individual exercise, together with the client's health condition from their profile.
3. The use case ends.

### T-005 Accessing Chat Messages

**Actor:** Trainer (and analogously the Client - see C-009)

**Description:** Viewing the history of messages exchanged with their client.

**Basic flow:**
1. The trainer opens the chat with their client.
2. The system displays the message history.
3. [Extension point: T-006 Sending a Message]
4. The use case ends.

### T-006 Sending a Message (extends T-005)

**Actor:** Trainer

**Preconditions:** The trainer is in a chat with their conversation partner (C-009).

**Basic flow:**
1. The trainer enters the message text.
2. The trainer confirms sending.
3. The system saves the message and displays it in the chat for both participants.
4. The use case ends.
