# Functional and Non-Functional Requirements

## Functional Requirements

1. The system must support an administrator account with predefined system access rights.
2. The system must allow registered users (administrator, trainer, client) to log in using a username or email address and password.
3. The system must prevent unauthenticated users from accessing system functionalities.
4. The system must allow logged-in users to log out of the system.
5. The system must allow the administrator to register trainers by entering personal data and professional information.
6. The system must validate the data entered during trainer registration.
7. The system must reject trainer registration if required data is invalid or not entered.
8. The system must allow the administrator to register gym equipment.
9. The system must allow the administrator to register exercise props.
10. The system must allow the administrator to view the list of trainers sorted by average client rating.
11. The system must allow the administrator to view earnings reports on a monthly, quarterly, and annual basis.
12. The system must allow the trainer to view requests received from clients.
13. The system must allow the trainer to accept or reject a client's request.
14. The system must allow the trainer to create exercises by entering a name, description, and a video of correct exercise execution.
15. The system must allow linking an exercise to a piece of gym equipment or an exercise prop.
16. The system must allow the trainer to create workouts (lists of exercises) by selecting previously created exercises.
17. The system must allow the trainer to define the number of repetitions, number of sets, and approximate duration for each exercise in a workout.
18. The system must allow the trainer to assign a workout to a client.
19. The system must allow the trainer to view the ratings and comments clients left for workouts and exercises.
20. The system must allow a client to independently register by entering a username and password.
21. The system must validate the data entered during client registration.
22. The system must reject client registration if required data is invalid or not entered.
23. The system must reject client registration if the person attempts to register with a username that already exists.
24. The system must allow the client to enter and edit personal profile data, including first name, last name, date of birth, gender, height, weight, body measurements, and description of health issues.
25. The system must allow the client to define the desired number of workouts per week.
26. The system must allow the client to choose the type of training (at the gym or at home).
27. The system must allow the client to select props they own if they choose to exercise at home.
28. The system must allow the client to send a request for cooperation to a selected trainer.
29. The system must ensure that the client has at least 2-3 active workouts assigned at all times.
30. The system must allow the client to view assigned workouts and their associated exercises.
31. The system must allow the client to mark a workout as completed.
32. The system must allow the client to record the date on which a completed workout was performed.
33. The system must allow the client to rate individual exercises and entire workouts on a scale of 1 to 5, with an optional text comment.
34. The system must allow the client to rate the trainer on a scale of 1 to 5.
35. The system must enable the exchange of messages between trainers and clients via an internal chat system.
36. The system must allow the user to view the history of exchanged messages (reading).
37. The system must allow the user to send a new message, either as a reply within an existing conversation or as the start of a new conversation.

## Non-Functional Requirements

1. The user interface must be intuitive and understandable to users without prior technical knowledge.
2. The system must respond to standard user requests within a reasonable time frame.
3. User passwords must be stored in encrypted (hashed) form.
4. Access to data must be restricted based on the user's role.
5. Client health data is considered sensitive and must be accessible only to the currently responsible trainer and the system administration.
6. The system must store user and workout data in a manner that prevents data loss in the event of an application malfunction.
7. The system should be accessible via a web browser on various devices (desktop and mobile).
8. The system should be available to users 24/7, with minimal planned downtime for maintenance.
9. The system must support a growing number of registered trainers and clients without significant performance degradation.
10. The system's code should be organized in a modular way to facilitate future enhancements and the addition of new functionalities.
