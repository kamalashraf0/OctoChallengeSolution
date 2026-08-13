# Octo Education - Program Designer API

This is the backend implementation for the Program Designer Coding Challenge. It evaluates tree structures, enforces directed graph ordering, and detects prerequisite reachability (deadlocks via choice groups).

## How to Run (Under 5 Minutes)

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Set `OctoChallenge` as the startup project and press F5 to run.
4. I have included an `OctoChallenge.http` file in the project. You can open this file in Visual Studio and click "Send Request" to test the POST, GET, and Validate endpoints instantly without needing Postman.

No database setup is required. The API uses an in-memory `ConcurrentDictionary` to store programs, ensuring immediate startup.

## Running Tests
Run `dotnet test` from the root directory or use the Visual Studio Test Explorer. The test suite covers all four required edge cases:
- Complete Computer Science valid scenario
- Self-reference rejection
- Direct Cycle / "Appears Later" rejection
- Unreachable choice-path Warning detection

## Data Model Decisions
I utilized the **Composite Design Pattern** representing both Groups and Steps as a base `Node`. 
To support polymorphic arrays in JSON (a single array holding both Steps and Groups), I used `.NET`'s `[JsonPolymorphic]` and `[JsonDerivedType]` attributes. 

*Example JSON payload:*
```json
{
  "type": "group",
  "id": "root-cs",
  "groupType": "in-order",
  "children": [
    {
      "type": "step",
      "id": "intro",
      "prerequisiteId": "missing-item" 
    }
  ]
}