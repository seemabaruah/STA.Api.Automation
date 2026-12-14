# STA API Automation Framework

## Overview

A C# API automation framework developed to test authentication, user, product and cart endpoints using the [DummyJSON public API](https://dummyjson.com/).

The framework uses NUnit for test execution and assertions, Reqnroll for writing scenarios in Gherkin, and .NET's `HttpClient` for sending API requests. `System.Text.Json` is used for JSON serialisation and response handling.

The framework follows a layered structure that separates HTTP communication, endpoint operations, request models and test validation. This improves maintainability, readability and reusability as additional scenarios are introduced.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Development and test runtime |
| NUnit 4 | Test execution and assertions |
| Reqnroll 3.3.4 | BDD support and Gherkin scenarios |
| HttpClient | Sending HTTP requests |
| System.Text.Json / JsonNode | JSON serialisation and response handling |
| GitHub Actions | Continuous integration and automated test execution |

## Test Coverage

The framework currently covers nine scenarios across four areas of the API.

### Authentication

- Authenticate using valid credentials and capture the access token.
- Retrieve the authenticated user's details and validate their ID, first name and last name.

### User Endpoints

- Filter users by hair colour (`Red`) and verify that all returned users match the requested value.
- Validate the returned user count against an independently defined expected count.
- Create a user with personal details, hair information and address information, including coordinates.
- Verify that the response contains the submitted user details.

### Product Endpoints

- Search for `iPhone 13 Pro` and validate its price against the configured expected value.
- Retrieve only the fifteenth product using `limit=1&skip=14` and validate its ID, title and price.
- Update product 121 using a PATCH request and verify the updated title in the response.

### Cart Endpoints

- Create a cart containing five configured products.
- Verify the returned product IDs, product count, quantities, total quantity and cart user ID.
- Validate individual discounted line totals, the original cart total and the discounted total.
- Calculate and validate the overall discount percentage.
- Delete a configured cart and verify its ID, deletion status and deletion timestamp.

### Cart Discount Calculation

The overall discount percentage is calculated using:

`((total - discountedTotal) / total) * 100`

The calculation uses the original cart total and the discounted cart total returned by the API.

For the configured test data:

- Original cart total: 66.95
- Discounted cart total: 58.00
- Overall discount: approximately 13.37%

The overall percentage represents the effective discount across the entire cart. It is not calculated by adding the individual product discount percentages together.

The framework also validates the discounted product amounts against the expected calculation, taking into account the API's whole-number rounding behaviour.

## Framework Structure

The project is organised into the following main components:

| Component | Responsibility |
|---|---|
| `Features` | Contains the Gherkin feature files describing the API scenarios. |
| `StepDefinitions` | Connects Gherkin steps to test execution and assertions. |
| `Services` | Contains the API operations for authentication, users, products and carts. |
| `Models` | Defines strongly typed request models used to send data to the API. |
| `Support` | Holds shared configuration and scenario-related keys. |
| `ApiClient` | Handles HTTP requests, authentication headers, JSON serialisation and response parsing. |

### Design and Implementation

**Shared API client**

A common `ApiClient` handles GET, POST, PATCH and DELETE requests. It configures common request headers, supports bearer-token authentication and provides a consistent approach to processing API responses.

The client also provides diagnostic information for network failures and invalid JSON responses, including the HTTP method, endpoint and relevant status information.

HTTP error responses are returned as `ApiResponse` objects when their response bodies contain valid JSON. This allows the test steps to validate HTTP status codes and response payloads rather than treating every non-success status as an exception.

**Service layer**

Separate services handle authentication, user, product and cart operations. This keeps endpoint-specific communication logic out of the step definitions and makes the API operations easier to understand and reuse.

**Strongly typed request models**

Request models are used for operations such as creating users, updating products and creating carts. They make the expected request structure explicit and help ensure that JSON property names match the API's expected format.

**Scenario-level data sharing**

Reqnroll's `ScenarioContext` is used to share response data and status codes between steps within a scenario. This allows subsequent validation steps to access the API response without repeating the request.

**Configuration-driven test data**

The `appsettings.json` file holds the base URL, demonstration credentials and configurable expected values, including product and cart test data.

Separating configuration from test logic makes it easier to maintain the test environment and update expected values when required.

## Technology Decisions

### Why HttpClient?

The framework uses .NET's built-in `HttpClient` for API communication.

The coding challenge permits different .NET HTTP client libraries, including HttpClient, RestSharp and Playwright.NET. HttpClient was selected because:

- It is built into the .NET platform.
- It supports the HTTP methods required by the scenarios.
- It integrates directly with .NET JSON serialisation.
- It avoids introducing an additional HTTP client dependency.
- It provides sufficient functionality for the API-only scope of this challenge.

Playwright.NET is a capable option for API testing through its APIRequestContext. However, UI automation was not part of this challenge, so introducing Playwright solely for HTTP requests was not necessary.

### Why Reqnroll and NUnit?

Reqnroll was selected to support BDD using Gherkin syntax. This allows test scenarios to be expressed in a business-readable format, separating the description of expected behaviour from the underlying implementation.

NUnit provides the test execution and assertion capabilities, including grouped assertions for validating multiple response properties.

### JSON Handling

`System.Text.Json` is used to serialise request models and process JSON responses. `JsonNode` provides flexibility when accessing response properties without requiring a separate response model for every endpoint.

## Continuous Integration

GitHub Actions is configured to execute the automated test suite when changes are pushed to the `main` branch or when a pull request targets `main`.

The workflow performs the following steps:

1. Checks out the repository.
2. Sets up the .NET 10 SDK.
3. Restores project dependencies.
4. Builds the project.
5. Executes the automated tests.
6. Uploads the test results as a TRX artifact.

The workflow provides automated build and test verification and helps identify regressions before changes are merged.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Git
- Visual Studio Code or another compatible C# development environment

### Clone the repository

```bash
git clone https://github.com/seemabaruah/STA.Api.Automation.git
cd STA.Api.Automation
```

### Restore dependencies

```bash
dotnet restore
```

### Build the project

```bash
dotnet build
```

### Run the automated tests

```bash
dotnet test
```

## Configuration

The `appsettings.json` file contains the configuration and test data used by the scenarios, including:

- DummyJSON base URL and demonstration login credentials.
- Expected iPhone 13 Pro price.
- Product ID used for the PATCH scenario.
- Expected ID, title and price of the fifteenth product.
- Cart user ID, cart ID and configured product IDs.

Some scenario-specific test values, such as the user creation details and expected red-haired user count, are currently defined in the step definitions.

Expected values should be reviewed against the relevant API dataset when the external service or its underlying data changes.

The credentials included in this project are for the DummyJSON demonstration environment. Private credentials or other sensitive information should not be committed to a public repository.

## DummyJSON API Behaviour and Limitations

DummyJSON simulates certain write operations, including user creation, product updates, cart creation and cart deletion. Although the API returns responses for these operations, the changes are not permanently saved to the underlying dataset.

For this reason, the tests validate the HTTP status codes and response payloads returned by the API rather than expecting subsequent GET requests to reflect the simulated changes.

The framework also depends on the externally hosted DummyJSON service. Test execution therefore requires network connectivity and the availability of the API.

Expected product prices, product details and filtered user counts may need updating if the underlying dataset changes.

The current cart creation scenario uses five configured products with a quantity of one each. Quantity validation is implemented, but additional test coverage with quantities greater than one would further strengthen the discount calculation validation.

## AI Usage Disclosure

AI tools were used during development to support technical research, explore implementation approaches, assist with code drafting and improve documentation.

I reviewed the implementation and take responsibility for the final code, testing approach and design decisions. I am responsible for understanding the framework and being able to explain its implementation and behaviour.