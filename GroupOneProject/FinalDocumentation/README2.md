## Project overview

Campus Achievement System is a C# application for UNC Charlotte students and campus organizations. Students sign up for events, track participation, and redeem rewards. Organization members manage events and record attendance.

## Setup and usage

- [Installation and startup instructions](../../README.md#run-the-dashboard-locally)
- Configuration and how to use the app — TBD

## Team contributions

| Team member | Main contributions |
|---|---|
| Eric Tang | TBD |
| Ryan Lake | TBD |
| Ryan Kane | TBD |
| Evan Barber | TBD |

## Individual use cases

Each use case needs a short description covering its purpose, initiating actor or event, and expected outcome. Link the description, supporting CRC cards, and UML sequence diagram below. A description can live alongside its sequence diagram.

| Team member | Use case | Description | CRC cards | Sequence diagram |
|---|---|---|---|---|
| Eric Tang | Register Student Account | TBD | TBD | TBD |
| Eric Tang | Student Event Signup | TBD | TBD | TBD |
| Eric Tang | View Event Activities | TBD | TBD | TBD |
| Eric Tang | Display Student Stats | TBD | TBD | TBD |
| Ryan Lake | Register Organization Member Account | TBD | TBD | TBD |
| Ryan Lake | Confirm second use case | TBD | TBD | TBD |
| Ryan Lake | Event Creation | TBD | TBD | TBD |
| Ryan Lake | Activity Creation | TBD | TBD | TBD |
| Ryan Kane | Manage Rewards Catalog | Allows organization administrators to add new rewards with a name, point cost, and starting quantity, adjust the stock of existing rewards, and remove rewards from the catalog. | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/RyanKaneCRC.drawio.pdf) | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/RyanKaneCRC.drawio.pdf) |
| Ryan Kane | View Rewards Catalog | Allows users to browse available campus rewards and view their point costs and remaining quantities. Students can claim eligible rewards, while organization administrators have access to reward management controls. | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/RyanKaneCRC.drawio.pdf) | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/RyanKaneCRC.drawio.pdf) |
| Ryan Kane | Claim Reward | Allows students to redeem a reward using their accumulated points. The system verifies sufficient points and stock, sends a confirmation email, and then deducts the reward quantity and student points. | ](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/RyanKaneCRC.drawio.pdf) | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/ClaimingAReward.png) |
| Ryan Kane | View Organizations | Allows students and organization members to browse a directory of campus organizations and view their associated upcoming and ongoing events. | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/Test2MemoCRC.drawio.pdf) | [Link](https://github.com/RyanLake1/GroupOneProject/blob/master/GroupOneProject/FinalDocumentation/RyanKane/ViewAllOrganizations.png) |
| Evan Barber | View Event Calendar | TBD | TBD | TBD |
| Evan Barber | Participation Record Creation | TBD | TBD | TBD |
| Evan Barber | View Event Summary | TBD | TBD | TBD |
| Evan Barber | Login System | TBD | TBD | TBD |

## Design patterns

| Owner | Pattern | Category | Use case | How we used it |
|---|---|---|---|---|
| Eric Tang | Chain of Responsibility | Behavioral | Register Student Account | TBD |
| Ryan Lake | Builder | Creational | Activity Creation | TBD |
| Ryan Kane | Mediator | Behavioral | Claim Reward | The RewardClaimCoordinator acts as a central mediator that coordinates interactions between the RewardService, StudentService, RewardFulfiller, and EmailService during the reward-claim process. This centralizes the redemption workflow and prevents these components from needing to communicate directly with one another. |
| Evan Barber | Mediator | Behavioral | Participation Record Creation | TBD |

## Shared team deliverables

- Comprehensive UML class diagram — TBD
- Team photo — TBD
- GIF demonstrations of key workflows — TBD

## Before submitting

- [ ] All 16 use cases are implemented and linked to their design documents.
- [ ] The shared class diagram matches the final code.
- [ ] Professor Thayer and the TA can access the repository.
- [ ] Everyone submits the same GitHub repo URL in Canvas.
