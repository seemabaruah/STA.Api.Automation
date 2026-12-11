# STA API Automation Framework

## Overview
A C# API automation framework for the Senior Test Analyst assessment, using NUnit, Reqnroll (Gherkin), and HttpClient against DummyJSON.

## Technology
- .NET 10
- C#
- NUnit 4
- Reqnroll 3.3.4
- HttpClient
- System.Text.Json / JsonNode

## Scenarios
1. Authenticate and receive an access token.
2. Retrieve the authenticated user and validate ID, first name and last name.
3. Filter users with red hair and validate the result count.
4. Add a user with personal, hair and complete address details.
5. Search for iPhone 13 Pro and validate its configured price.
6. Retrieve the 15th product using `limit=1&skip=14`.
7. PATCH product 121 and validate its updated title.
8. Add five products to a cart and calculate overall discount percentage as `(total - discountedTotal) / total * 100`.
9. Delete a cart and validate `isDeleted` and `deletedOn`.

## Setup
Install the .NET 10 SDK. From the project directory:

```bash
dotnet restore
dotnet build
dotnet test
```

## Configuration
Update `appsettings.json` for the assessment dataset. In particular, confirm `ExpectedIphone13ProPrice`, the expected 15th-product details, and cart IDs/product IDs against the live API before submission. Do not put private credentials in a public repository; use environment variables or local user secrets if real credentials are introduced.

## DummyJSON behaviour
DummyJSON documents that user creation, product updates, cart creation and cart deletion are simulated. The tests validate the returned response and do not assume persistent server-side changes.

## AI usage disclosure
AI tools were used as an aid for technical guidance, code drafting and documentation support. The candidate is responsible for reviewing, understanding, executing, validating and explaining the submitted implementation.
