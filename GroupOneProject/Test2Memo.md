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
