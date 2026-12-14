# PasswordValidator

A rule-based password validation REST API built with C# and ASP.NET Core (.NET 10). It demonstrates layered architecture, dependency injection, independent validation strategies and unit testing.

## Features

- Five independent password rules: minimum 8 characters, uppercase, lowercase, digit and one of `!@#$%`.
- Score from 0 to 100 based on the proportion of passed rules.
- FluentValidation for request validation, Swagger, logging and global exception handling.
- NUnit, Moq and FluentAssertions tests; GitHub Actions CI.

## Architecture

| Project | Responsibility |
| --- | --- |
| API | HTTP endpoints, middleware and dependency registration |
| Application | Validation orchestration, DTOs and interfaces |
| Domain | Password rules and result model |
| Infrastructure | Logging implementation |
| Tests | Rule and service tests |

New rules implement `IPasswordRule` and are registered in `Program.cs`. No database is required.

