
@users
Feature: User endpoints

  @smoke
  Scenario: Filter users whose hair colour is red
    When I request users with red hair
    Then the API response status should be 200
    And every returned user should have red hair
    And exactly 25 users should be returned

  Scenario: Add a user with personal and address details
    When I add a user with the following details
      | Field     | ExpectedValue  |
      | firstName | Taylor         |
      | lastName  | Morgan         |
      | age       | 29             |
      | gender    | female         |
      | hairColor | Red            |
      | hairType  | Curly          |
      | city      | London         |
      | country   | United Kingdom |
    Then the API response status should be 201
    And the created user response should contain the submitted details
