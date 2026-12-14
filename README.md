# STA API Automation Framework

## Overview

A C# API automation framework for testing authentication, user, product and cart endpoints using the [DummyJSON public API](https://dummyjson.com/).

The framework uses NUnit for test execution, Reqnroll for writing scenarios in Gherkin, and .NET's `HttpClient` for sending API requests. `System.Text.Json` is used for JSON serialisation and response handling.

The framework is structured to keep API communication, endpoint operations and test validation separate. This makes the code easier to understand, maintain and extend as new scenarios are added.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 10 | Development and test runtime |
| NUnit 4 | Test execution and assertions |
| Reqnroll 3.3.4 | BDD support and Gherkin scenarios |
| HttpClient | Sending HTTP requests |
| System.Text.Json / JsonNode | JSON serialisation and response handling |

## Test Coverage

The framework currently covers nine scenarios across four areas of the API.

### Authentication

- Authenticate using valid credentials and capture the access token.
- Retrieve the authenticated user's details and validate their ID, first name and last name.

### User Endpoints

- Filter users by hair colour (`Red`) and verify that all returned users match the requested value.
- Validate the returned user count against the API's reported total.
- Create a user with personal details, hair information and a complete address, including coordinates.
- Verify that the response contains the submitted user details.

### Product Endpoints

- Search for `iPhone 13 Pro` and validate its price against the configured expected value.
- Retrieve only the fifteenth product using `limit=1&skip=14` and validate its ID, title and price.
- Update product 121 using a PATCH request and verify the updated title in the response.

### Cart Endpoints

- Create a cart containing five configured products.
- Verify that the response contains the expected product IDs and product count.
- Validate individual discounted prices, the original cart total and the discounted total.
- Calculate the overall discount percentage.
- Delete a configured cart and verify its ID, deletion status and deletion timestamp.

The overall discount percentage is calculated using:

`((total - discountedTotal) / total) * 100`

The calculation also takes into account DummyJSON's whole-number rounding behaviour for individual discounted product prices.

## Framework Structure

The project is organised into the following main components:

| Component | Responsibility |
|---|---|
| `Features` | Contains the Gherkin feature files describing the API scenarios. |
| `StepDefinitions` | Connects Gherkin steps to the test execution and assertions. |
| `Services` | Contains the API operations for authentication, users, products and carts. |
| `Models` | Defines strongly typed request models used to send data to the API. |
| `Support` | Holds shared configuration and scenario-related keys. |
| `ApiClient` | Handles HTTP requests, JSON serialisation and response parsing. |

### Design and Implementation

**Shared API client**

A common `ApiClient` handles GET, POST, PATCH and DELETE requests. It also sets the common request headers, supports bearer-token authentication and provides a consistent way to process API responses.

This avoids duplicating HTTP communication logic across the individual services.

**Service layer**

Separate services handle authentication, user, product and cart operations. This keeps endpoint-specific logic out of the step definitions and makes the API operations easier to reuse.

**Strongly typed request models**

Request models are used for operations such as creating users, updating products and creating carts. They make the expected request structure explicit and help ensure that JSON property names match the API's expected format.

**Scenario-level data sharing**

Reqnroll's `ScenarioContext` is used to share response data and status codes between steps within a scenario. This allows subsequent validation steps to access the API response without repeating the request.

**Configuration-driven test data**

The base URL, demonstration credentials and expected values are maintained in `appsettings.json`. Keeping these values separate from the test logic makes it easier to update test data when required.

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

Expected values are kept outside the step definitions so they can be updated without changing the test implementation.

As the framework uses an externally hosted API, expected product values should be checked against the relevant API responses before execution.

The credentials included in this project are for the DummyJSON demonstration environment. Private credentials or other sensitive information should not be committed to a public repository.

## DummyJSON API Behaviour

DummyJSON simulates certain write operations, including user creation, product updates, cart creation and cart deletion. Although the API returns responses for these operations, the changes are not permanently saved to the underlying dataset.

For this reason, the tests validate the status codes and response payloads returned by the API rather than expecting subsequent GET requests to reflect the simulated changes.

Test execution also depends on network connectivity and the availability of the external DummyJSON service.

## AI Usage Disclosure

AI tools were used during development to support technical research, explore implementation approaches, assist with code drafting and improve documentation.

I reviewed the implementation and take responsibility for the final code, testing approach and design decisions. I am responsible for understanding the framework and being able to explain its implementation and behaviour.