# Test 3 Memo

## Design Pattern Integration Reflection

### Evan Barber

#### Design-Pattern Selection and Justification

I selected the Mediator pattern (Behavioral category) to support my individually owned use case, Participation Record Creation.

In our system, completing a check-in requires executing a multi step sequence validating the student, creating and saving a `ParticipationRecord`, 

and updating the student's point balance. If `Program.cs` managed this sequence directly It would have too many responsibilities. 

As our system grows, this coupling makes code fragile, violates the Single Responsibility Principle (SRP), and makes rollback coordination difficult if point allocation fails after record creation.

The Mediator pattern `RecordParticipation` resolves this by acting as a central coordinator. The mediator receives `IParticipationService`, `IStudentService`, and `IEventManager` via constructor Dependency Injection. 

It instantiates a `ParticipationRecord` entity in memory, delegates storage to `IParticipationService`, credits points via `IStudentService`, and executes a compensating rollback if point allocation fails. 

This keeps our domain services completely decoupled, satisfies SRP and the Dependency Inversion Principle (DIP), and provides a clean, testable transaction flow

### Eric Tang

#### Design-Pattern Selection and Justification

I selected the Chain of Responsibility pattern from the behavioral category
for the Register Student Account use case, GitHub Issue #13. Registration
requires several checks before an account can be created: a positive student
ID, a nonblank name, a valid university email, and no duplicate ID or email.
As registration requirements evolve, placing every check in one method
could make that method harder to maintain.

`StudentRegistrationService` connects the handlers and sends each request
to the first handler. Each validation handler either rejects the request
or forwards it to its successor. After all checks pass,
`CreateStudentHandler` creates a student with zero points and stores it
through `IStudentService`. The demonstration runs from
`UseCaseDemonstration.cs`.

This design gives each handler a focused responsibility and allows
individual rules to change without rewriting the console interaction.
The tradeoff is additional classes and the need to configure the chain
in the correct order. A single method would be simpler if the rules
remained permanently small and fixed. Accounts currently remain in
memory for the application session.

### Ryan Kane

#### Design-Pattern Selection and Justification

I Selected the Mediator design pattern to support the student claiming a reward use-case. This selection was motivated by the design problem
of having multiple classes required to complete the claiming process. These classes would become tightly coupled in the workflow without the use 
of a mediator class to coordinate their responsibilities. The RewardClaimCoordinator takes on the role of the mediator for this use-case where it
is responsible for directing the workflow and making sure all processes will complete in unison. For example, if a student does not have the required points,
the reward is out of stock, or the email cannot be sent to the student, then the entire operation should be cancelled. 

**Important** View dependency section of README.md to install dependencies related to sending emails

### Ryan Lake

#### Design-Pattern Selection and Justification

I selected the Builder design pattern (creational category). It supports the Activity Creation use case. The problem 
that motivated it was that the current class's constructor is already pretty lengthy, with some required input and some
optional. It is also likely to only grow more in the future, making the creation of an Activity very difficult and
unwieldy. 

The builder pattern separates the construction of an Activity into parts, with the required inputs being in 
ActivityBuilder's constructor and the optional inputs being given through additional builder methods. This allows class
creation to be separated into chunks and more usable for the client, as well as making development easier by separating
optional inputs and allowing for earlier validation. Having an activity builder interface also allows for separate 
activity builders to be created and used in the future with different behavior, such as having additional rules for an 
Activity name or location, without editing the Activity class.