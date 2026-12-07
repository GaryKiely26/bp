Feature: Blood Pressure Calculator
    As a user
    I want to enter blood pressure readings
    So that I can see my blood pressure category and pulse pressure

    Scenario: Calculate ideal blood pressure
        Given I enter a systolic pressure of 100
        And I enter a diastolic pressure of 60
        When I submit the readings
        Then the blood pressure category should be "Ideal Blood Pressure"

    Scenario: Reject invalid blood pressure readings
        Given I enter a systolic pressure of 80
        And I enter a diastolic pressure of 80
        When I submit the readings
        Then I should see the validation message "Systolic must be greater than Diastolic"

    Scenario: Calculate typical pulse pressure
        Given I enter a systolic pressure of 100
        And I enter a diastolic pressure of 60
        When I submit the readings
        Then the pulse pressure should be 40 mmHg
        And the pulse pressure category should be "Typical"