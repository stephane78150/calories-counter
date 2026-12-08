Feature: Sign in to the calorie counter

  Scenario: Signing in with the right password opens the day page
    Given I open the sign-in page
    When I enter the password "local-test-only"
    And I sign in
    Then I see the navigation links "Journée" and "Historique"

  Scenario: A wrong password shows an error and keeps the user on the sign-in page
    Given I open the sign-in page
    When I enter the password "not-the-password"
    And I sign in
    Then I see the error "Mot de passe incorrect."
    And I am on the sign-in page

  Scenario: Signing out returns to the sign-in page
    Given I am signed in
    When I sign out
    Then I am on the sign-in page

  Scenario: Reloading the page keeps the user signed in
    Given I am signed in
    When I reload the page
    Then I see the navigation links "Journée" and "Historique"

  Scenario: An expired session sends the user back to the sign-in page
    Given I am signed in
    When my session expires
    And I reload the page
    Then I am on the sign-in page

  Scenario: Opening the application while signed out shows the sign-in page
    Given I am not signed in
    When I open the application
    Then I am on the sign-in page
