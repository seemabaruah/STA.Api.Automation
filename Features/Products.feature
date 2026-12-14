
@products
Feature: Product endpoints

  @smoke
  Scenario: Validate the price of iPhone 13 Pro
    When I search for the iPhone 13 Pro product
    Then the API response status should be 200
    And the iPhone 13 Pro price should match the configured expected price

  Scenario: Retrieve only the fifteenth product
    When I request only the fifteenth product
    Then the API response status should be 200
    And exactly one product should be returned with the expected ID, title and price

  Scenario: Update product 121 title using PATCH
    When I update the title of product 121
    Then the API response status should be 200
    And the product response should contain the updated title
