@cart
Feature: Cart endpoints

  @smoke
  Scenario: Add five products to a cart and validate the overall discount percentage
    When I create a cart containing five products
    Then the API response status should be 201
    And the cart should contain five products
    And the overall discount percentage should be correctly calculated

  Scenario: Delete an existing cart
    When I delete the configured cart
    Then the API response status should be 200
    And the cart response should confirm deletion