# Test_API

A reusable .NET API testing example using SpecFlow and NUnit.

The tests use BDD-style Given/When/Then scenarios with data-driven boundary-value cases. Requirements are clarified first, thresholds are partitioned, and values just below, at, and above each boundary are tested through the controller with dependencies stubbed. Assertions focus on observable API behavior rather than implementation details.

## Run tests

```bash
dotnet test Test_API.sln
```
