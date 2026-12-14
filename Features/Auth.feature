@auth
Feature: Authentication

  @smoke
  Scenario: Login with valid credentials and receive an access token
    Given I have valid DummyJSON credentials
    When I submit the login request
    Then the API response status should be 200
    And an access token should be returned

  Scenario: Retrieve the authenticated user's identity
    Given I have authenticated successfully
    When I request the current authenticated user
    Then the API response status should be 200
    And the authenticated user should have the following details
      | Field     | ExpectedValue |
      | id        | 1             |
      | firstName | Emily         |
      | lastName  | Johnson       |