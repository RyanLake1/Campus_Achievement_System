## Project overview

Campus Achievement System is a C# application for UNC Charlotte students and campus organizations. Students sign up for events, track participation, and redeem rewards. Organization members manage events and record attendance.

## Setup and usage

- [Installation and startup instructions](../../README.md#run-the-dashboard-locally)
- Configuration and how to use the app — TBD

### Demo accounts

Start the app locally and enter one of these seeded accounts on the sign-in page.

| Account                  | Email                      | Password      |
|--------------------------|----------------------------|---------------|
| John Smith (student)     | `john@example.com`         | Leave blank   |
| Jane Doe (student)       | `jane@example.com`         | Leave blank   |
| UNCC Volunteers admin    | `alex@charlotte.edu`       | `sire7302617` |
| Career Development admin | `career.admin@example.com` | `rays3234198` |
| Chess Club admin         | `checkmate@example.com`    | `mood9169859` |
| Code Eight admin         | `programming@example.com`  | `scan8453630` |


## Team contributions

| Team member | Main contributions |
| --- | --- |
| Eric Tang   | Built the campus rewards dashboard, connected it to the backend. Added the event calendar to the dashboard. Implemented student registration using Chain of Responsibility and added event signup with duplicate preventation. Added admin sign-in, and one command setup and startup. Reformatted presentation poseter to fit in a vertical layout. |

## Individual use cases

Each use case needs a short description covering its purpose, initiating actor or event, and expected outcome. Link the description, supporting CRC cards, and UML sequence diagram below. A description can live alongside its sequence diagram.


| Team member | Use case                             | Description                                                                                                                                                                                                            |
|-------------|--------------------------------------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Eric Tang   | Register Student Account             | A new student submits their student ID, full name, and UNCC email. The system validates the information, checks for duplicates, and creates the account.                                                               |
| Eric Tang   | Student Event Signup                 | A signed-in student signs up for an event. The system adds them to the event roster and prevents duplicate signups.                                                                                                    |
| Eric Tang   | View Event Activities                | A signed-in student opens an event to view its activities, including their descriptions, point values, and scheduled times when available.                                                                             |
| Eric Tang   | Display Student Stats                | A signed-in student opens the dashboard to see their points valalnce and totals events for event signups, completed activies, and attended events.                                                                     |
| Ryan Lake   | Register Organization Member Account | In sequence diagram                                                                                                                                                                                                    |
| Ryan Lake   | Display Student Participation Records              | In sequence diagram                                                                                                                                                                                                    |
| Ryan Lake   | Event Creation                       | In sequence diagram                                                                                                                                                                                                    |
| Ryan Lake   | Activity Creation                    | In sequence diagram                                                                                                                                                                                                    |
| Ryan Kane   | Manage Rewards Catalog               | Allows organization administrators to add new rewards with a name, point cost, and starting quantity, adjust the stock of existing rewards, and remove rewards from the catalog.                                       |
| Ryan Kane   | View Rewards Catalog                 | Allows users to browse available campus rewards and view their point costs and remaining quantities. Students can claim eligible rewards, while organization administrators have access to reward management controls. |
| Ryan Kane   | Claim Reward                         | Allows students to redeem a reward using their accumulated points. The system verifies sufficient points and stock, sends a confirmation email, and then deducts the reward quantity and student points.               |
| Ryan Kane   | View Organizations                   | Allows students and organization members to browse a directory of campus organizations and view their associated upcoming and ongoing events.                                                                          |
| Evan Barber | View Event Calendar                  | Allows student to view a calendar with events listed on each date. After logging in an being redirected to the dashboard click the Calendar on the leftside panel.                                                                                                                                                                                                                 |
| Evan Barber | Participation Record Creation        | If you are an org member account, click on manage event either from the dashboard or UNCC Volenteers event and then click Record attendace on an activity entry.                                                                                                                                                                                                            |
| Evan Barber | View Event Summary                   | If you are an org member account, click on manage event either from the dashboard or UNCC Volenteers event.                                                                                                                                                                                                                   |
| Evan Barber | Login System                         | This is the first page you are met with if not logged in, enter a credential from the list above.                                                                                                                                                                                                                   |

## Design patterns

| Owner       | Pattern                 | Category   | Use case                      | How we used it                                                                                                                                                                                                                                                                                                                  |
|-------------|-------------------------|------------|-------------------------------|---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| Eric Tang   | Chain of Responsibility | Behavioral | Register Student Account      | `StudentRegistrationService` passes each request through a chain of handlers that validate the student ID, name, and UNC Charlotte email, then check for duplicate IDs or emails. A failed check stops the chain. If all checks pass, the final handler creates and saves the student account. |
| Ryan Lake   | Builder                 | Creational | Activity Creation             | TBD                                                                                                                                                                                                                                                                                                                             |
| Ryan Kane   | Mediator                | Behavioral | Claim Reward                  | The RewardClaimCoordinator acts as a central mediator that coordinates interactions between the RewardService, StudentService, RewardFulfiller, and EmailService during the reward-claim process. This centralizes the redemption workflow and prevents these components from needing to communicate directly with one another. |
| Evan Barber | Mediator                | Behavioral | Participation Record Creation | The system that handles the sequence of adding a participation record, evaluating activity rules and adding points to students accounts.                                                                                                                                                                                                                                                                                                                                                                                                                     |

## Shared team deliverables

- Comprehensive CRC cards — TBD
- Comprehensive UML class diagram — TBD
- Team photo — Group1Photojpeg.jpg
- GIF demonstrations of key workflows — G1gifDemo.gif

## Before submitting

- [x] All 16 use cases are implemented and linked to their design documents.
- [x] The shared class diagram matches the final code.
- [x] Professor Thayer and the TA can access the repository.
- [x] Everyone submits the same GitHub repo URL in Canvas.
