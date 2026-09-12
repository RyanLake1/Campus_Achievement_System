# Test 1 Memo

## Complete Noun and Noun-Phrase Inventory:
- Campus Achievement System
- Students
- On-campus activities
- Activities
- Campus organizations
- Student Participation
- Achievements
- Point value
- Events
- Campus-related rewards
- Campus

## Combined:
- Campus Achievement System
- Students
- On-campus activities / Activities
- Events
- Student Participation
- Campus organizations
- Achievements
- Point value
- Campus-related rewards (rewards)
- Campus

## Keep as a class:
- Student : Needed for storing individual student data and tracking amount of points accumulated.
- Event : Needs to be kept as a class as it will house a list of activities present at the event. Will house data such as location, active/upcoming, associated org, etc.
- Activity : Needs to be kept as class to store descriptions of activity and points reward.
- Student Participation : Needs to be kept as a class to associate the Student and Activity classes.
- Reward : Kept as a class to store data such as points required, available, etc.
- Achievement : Will reward points for completing certain amount of activities, or other tasks not necesarrily related to a specific event. Needs to be kept as a class to store data such as description, points reward, etc.
- Organization : Needs to be kept as a class to store information such as description of org, important org personnel, and contact informaition.

## Reclassify as an attribute:
- Point value: Does not need to fleshed out as a class as it does not contain any behaviors to be implemented. Will be reclassified as an attribute of Activity class.

## Remove with reasoning:
- Campus Achievement System : Does not need to be a class, this is more the title of the entire project. Could be synonomous with system?
- Campus : Does not need to be a class as there is only one instance of the Campus and all events are tied to the sole UNCC campus.

## Selected Domain Objects and CRC Cards
 - Student, Activity, Event
 - Test1Memo_CRC_Card_Handout.drawio

## Class Invariants and Enforcement
 - Student : 
   - Must have a non-null and non-empty StudentId
   - non-null and non-empty Name
   - non-null and non-empty Name that ends with @charlotte.edu
   - points assigned to 0 in constructor
   - Student constructor will enforce the invariants
 - Activity :
   - Must have non-null and non-empty description
   - EventId must be unique and non-null
   - Activity() constructor will enforce invariants
 - Event : 
   - Must have non-null unique id
   - non-null, non-empty eventName
   - Invariants will be enforced by Event() constructor

## CRUD Service and Service Invariants
 - studentId's must be unique to each student object.
 - _student must not be directly returned from GetAllStudents()
 - when identifier is not found, service throws KeyNotFound exception

## UML Class Diagram
 -Test1Memo_UML_Handout.drawio 

## Program.cs Demonstration Results
=== CREATE ===
Two students were added.

=== READ ONE ===
ID: 1001
Name: Eric Tang
Email: eric.tang@uncc.edu
Points: 0

=== READ ALL ===
1001 - Eric Tang - Points: 0
1002 - Ryan Lake - Points: 0

=== UPDATE ===
Eric Tang now has 25 points.

=== DELETE ===
Student 1002 was removed.
Remaining students:
1001 - Eric Tang - Points: 25

=== REJECTED DOMAIN OPERATION ===
Rejected: Points must be greater than zero. (Parameter 'points')
Student 1001 still has 25 points.


