# Test 2 Memo

## System Actors and Selected Use Cases

Organization admin - external
 - Event creation / event management

Organization member and admin - external
 - Activity creation / management

Activity manager - internal
 - Link student to activity (participationRecord)

Student - StudentDashboard - internal
 - points earned
 - past attendance / where earned points

## Use Case Specifications

### Use Case 1 - Event Creation

- Actor: Organization Admin
- Goal: Create an event for a campus organization.
- Trigger: Admin requests a new event.
- Preconditions: The organization exists, and the admin can create events.
- Primary Flow:
    1. Admin enters the event information.
    2. `UseCaseDemonstration.cs` calls `UseCases.cs`.
    3. `UseCases.cs` calls `EventService` through `IEventManager`
    4. `EventService` checks the organization and creates an `Event`.
    5. The event is saved, and the system confirms creation.
- Failure Flow: If the organization is missing or event information is invalid, the request is rejected and no event is saved.
- Postconditions: A valid event is stored for the organization.

### Use Case 2 - Activity Creation

- Actor: Organization Member/Admin
- Goal: Add an activity to an existing event.
- Trigger: Member or admin requests a new activity.
- Preconditions: The event exists, and the requester can manage its activities.
- Primary Flow:
    1. Member selects an event and enters activity information and point value.
    2. `UseCaseDemonstration.cs` calls `UseCases.cs`.
    3. `UseCases.cs` calls the activity-management operation in `EventService` through `IActivityManager`.
    4. The system creates an `Activity` and adds it to the event's activities.
    5. The system confirms creation.
- Failure Flow: If the event is missing or the activity information is invalid, no activity is added.
- Postconditions: The activity belongs to the selected event.

### Use Case 3 - Record Student Participation

- Actor: Activity Manager (internal service/client)
- Goal: Link a student to an activity using a participation record.
- Trigger: Activity Manager requests that participation be recorded.
- Preconditions: The student and activity exist.
- Primary Flow:
    1. `UseCaseDemonstration.cs` calls `UseCases.cs`.
    2. `UseCases.cs` calls `ParticipationRecordService` through `IParticipationService`
    3. The service checks the student and activity.
    4. The service creates a `ParticipationRecord` with an ID and date/time.
    5. The record is saved, and the service confirms success.
- Failure Flow: If the student or activity does not exist, or the record violates a required rule, the service rejects the request.
- Postconditions: A valid participation record is stored.

### Use Case 4 - Display Student Statistics

- Actor: Student
- Goal: View earned points and past activity attendance.
- Trigger: Student requests the dashboard.
- Preconditions: The student exists.
- Primary Flow:
  1. `UseCaseDemonstration.cs` calls `UseCases.cs` 
  2. `UseCases.cs` calls the student dashboard service through `IStudentDashboardService`.
  3. The dashboard gets the student's points and participation history.
  4. The dashboard displays the results in the console.
- Failure Flow: If the student does not exist, the system reports an error. An empty history is displayed normally.
- Postconditions: Student statistics are displayed without changing the student's data.

## Responsibility and Collaboration Traces
Use Case 1 - Event creation

Organization Admin -> UseCaseDemonstration.cs -> UseCases.cs -> IEventManager
-> EventService
-> Event

Use Case 2 - Activity creation

Organization member and admin -> UseCaseDemonstration.cs -> UseCases.cs -> IActivityManager
-> EventService
-> Event
-> ActivityRepository
-> Activity

Use Case 3 - Participation record creation

Activity Manager -> UseCaseDemonstration.cs -> UseCases.cs -> IParticipationService
-> ParticipationRecordService
-> ParticipationRecord

Use Case 4 - Display students stats

Student -> UseCaseDemonstration.cs -> UseCases.cs -> IStudentDashboardService
-> ParticipationRecordService
-> ParticipationRecord
-> Activity, Student

## SOLID Design Reflection
### S - Single Responsibility

EventService handles access to Event and access to Activity. The actors that could request a change are organization member and admin. This means it has two reasons for change and responsibilities. This is justified because activities are only able to exist within an event, and not outside of one, so there are no ways to handle activities outside of going through an Event. We handled these two responsibilities through creating two interfaces, IActivityManager and IEventManager, which EventService implements. This separates access to activities and events, even though EventService has to handle both.

ParticipationRecordService actors are students and Activity Manager. Activity manager pairs Student with an Activity. Student views their dashboard through ParticipationService as well. This gives this class two responsibilities and reasons for change, with both managing participation records and viewing a student dashboard. This is not justified, as the responsibilities could be separated into two separate service classes without harming operation capabilities or other principles. A student dashboard could also operate through calling IParticipationRecordService to get information about relevant participation information without being able to perform all CRUD functions.

### O - Open/Closed
The Open/CLosed Principle is when classes should be open for extension but closed for modification. This means that new functionality can be added without having to change existing code. In the Campus Achievement System, EventService implements the IEventManger and IActivityManager interfaces, which define operation for managing events and activities. By separating the interfaces from their implementation, the system allows us to extend functionality without changing the code that depends on those interfaces.

### L - Liskov Substitution
The Liskov Substitution Principle states that the implementation should be able to replace its interface without changing the expected behavior of the program. In the example of the Campus Achievement System, EventService implements the IEventManager and IActivityManager interfaces. These interfaces follow CRUD operations such as adding, retrieving, and removing events or activities. The EventService class follows their contracts by rejecting duplicate event IDs and throwing a KeyNotFoundException when an event cannot be found.

### I - Interface Segregation
The single client role represented by the IActivityManager interface is the creation and management of activities. The operations grouped within this interface belong together because they are all associated with CRUD operations for activities owned by an event. The single client role represented by the IEventManager is the same as the IActivityManager, but for CRUD operations on the Event repository. These methods were split into separate interfaces because certain actors can create events and activities (admins) whereas members can only create activities. The single client role represented by the IOrganizationService, IParticipationService, and IStudentService is to facilitate CRUD operations on their respective repositories. The IStudentDashboardService’s single client role is to display a student object’s dashboard containing information about their activity history and point accumulation. The ParticipationRecordService class implements the IStudentDashboardService as well as the IParticipationService because it’s responsible for storing the participation records as well as displaying all records associated with a given student.

### D - Dependency Inversion
UseCases could depend on actual services like EventService or ParticipationRecordService instead of interfaces. In order to prevent this, it relies on interfaces instead, which methods are provided through constructor injection. Because it depends on high level services like IEventManager, IActivityManager, IParticipationService, and IStudentDashboardService, each use case is only given the minimum amount of responsibility and information it needs to successfully complete its goal. This also allows switching services at runtime that implement the necessary interfaces without needing to change the client services at all.




