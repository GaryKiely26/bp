Feature: Pulse Pressure Calculator
    As a user
    I want to see my pulse pressure
    So that I can understand the difference between my systolic and diastolic readings

    Scenario: Calculate pulse pressure
        Given I enter a systolic pressure of 120
        And I enter a diastolic pressure of 80
        When I submit the readings
        Then the pulse pressure should be 40 mmHg

    Scenario: Identify narrow pulse pressure
        Given I enter a systolic pressure of 120
        And I enter a diastolic pressure of 90
        When I submit the readings
        Then the pulse pressure category should be "Narrow"

    Scenario: Identify widened pulse pressure
        Given I enter a systolic pressure of 120
        And I enter a diastolic pressure of 70
        When I submit the readings
        Then the pulse pressure category should be "Widened"

    Scenario: Identify very widened pulse pressure
        Given I enter a systolic pressure of 190
        And I enter a diastolic pressure of 40
        When I submit the readings
        Then the pulse pressure category should be "Very Widened"