## Project overview

Campus Achievement System is a C# application for UNC Charlotte students and campus organizations. Students sign up for events, track participation, and redeem rewards. Organization members manage events and record attendance.

## Setup and usage

- [Installation and startup instructions](../../README.md#run-the-dashboard-locally)
- Configuration and how to use the app — TBD

### Demo accounts

Start the app locally and enter one of these seeded accounts on the sign-in page.

| Account | Email | Password |
| --- | --- | --- |
| Jane Doe (student) | `jane@example.com` | Leave blank |
| UNCC Volunteers admin | `alex@charlotte.edu` | `sire7302617` |
| Career Development admin | `career.admin@example.com` | `rays3234198` |
| Chess Club admin | `checkmate@example.com` | `mood9169859` |
| Code Eight admin | `programming@example.com` | `scan8453630` |

## Team contributions

| Team member | Main contributions                                                                                                                                                                                                                                                                                                                                   |
|-------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Eric Tang   | Built the campus rewards dashboard, connected it to the backend. Added the event calendar to the dashboard. Implemented student registration using Chain of Responsibility and added event signup with duplicate preventation. Added admin sign-in, and one command setup and startup. Reformatted presentation poseter to fit in a vertical layout. |
| Ryan Lake   | TBD                                                                                                                                                                                                                                                                                                                                                  |
| Ryan Kane   | TBD                                                                                                                                                                                                                                                                                                                                                  |
| Evan Barber | TBD                                                                                                                                                                                                                                                                                                                                                  |

## Individual use cases

Each use case needs a short description covering its purpose, initiating actor or event, and expected outcome. Link the description, supporting CRC cards, and UML sequence diagram below. A description can live alongside its sequence diagram.

| Team member | Use case                             | Description                                                                                                                                                                                                            |
|-------------|--------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Eric Tang   | Register Student Account             | A new student submits their student ID, full name, and UNCC email. The system validates the information, checks for duplicates, and creates the account.                                                               |
| Eric Tang   | Student Event Signup                 | A signed-in student signs up for an event. The system adds them to the event roster and prevents duplicate signups.                                                                                                    |
| Eric Tang   | View Event Activities                | A signed-in student opens an event to view its activities, including their descriptions, point values, and scheduled times when available.                                                                             |
| Eric Tang   | Display Student Stats                | A signed-in student opens the dashboard to see their points valalnce and totals events for event signups, completed activies, and attended events.                                                                     |
| Ryan Lake   | Register Organization Member Account | In sequence diagram                                                                                                                                                                                                    |
| Ryan Lake   | Confirm second use case              | In sequence diagram                                                                                                                                                                                                    |
| Ryan Lake   | Event Creation                       | In sequence diagram                                                                                                                                                                                                    |
| Ryan Lake   | Activity Creation                    | In sequence diagram                                                                                                                                                                                                    |
| Ryan Kane   | Manage Rewards Catalog               | Allows organization administrators to add new rewards with a name, point cost, and starting quantity, adjust the stock of existing rewards, and remove rewards from the catalog.                                       |
| Ryan Kane   | View Rewards Catalog                 | Allows users to browse available campus rewards and view their point costs and remaining quantities. Students can claim eligible rewards, while organization administrators have access to reward management controls. |
| Ryan Kane   | Claim Reward                         | Allows students to redeem a reward using their accumulated points. The system verifies sufficient points and stock, sends a confirmation email, and then deducts the reward quantity and student points.               |
| Ryan Kane   | View Organizations                   | Allows students and organization members to browse a directory of campus organizations and view their associated upcoming and ongoing events.                                                                          |
| Evan Barber | View Event Calendar                  | TBD                                                                                                                                                                                                                    |
| Evan Barber | Participation Record Creation        | TBD                                                                                                                                                                                                                    |
| Evan Barber | View Event Summary                   | TBD                                                                                                                                                                                                                    |
| Evan Barber | Login System                         | TBD                                                                                                                                                                                                                    |

## Design patterns

| Owner       | Pattern                 | Category   | Use case                      | How we used it                                                                                                                                                                                                                                                                                                                  |
|-------------|-------------------------|------------|-------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Eric Tang   | Chain of Responsibility | Behavioral | Register Student Account      | TBD                                                                                                                                                                                                                                                                                                                             |
| Ryan Lake   | Builder                 | Creational | Activity Creation             | TBD                                                                                                                                                                                                                                                                                                                             |
| Ryan Kane   | Mediator                | Behavioral | Claim Reward                  | The RewardClaimCoordinator acts as a central mediator that coordinates interactions between the RewardService, StudentService, RewardFulfiller, and EmailService during the reward-claim process. This centralizes the redemption workflow and prevents these components from needing to communicate directly with one another. |
| Evan Barber | Mediator                | Behavioral | Participation Record Creation | TBD                                                                                                                                                                                                                                                                                                                             |

## Shared team deliverables

- Comprehensive UML class diagram — TBD
- Team photo — done
- GIF demonstrations of key workflows — TBD

## Before submitting

- [ ] All 16 use cases are implemented and linked to their design documents.
- [ ] The shared class diagram matches the final code.
- [ ] Professor Thayer and the TA can access the repository.
- [ ] Everyone submits the same GitHub repo URL in Canvas.
