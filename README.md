# Comp Sci Scheduler

## Project Description:
    Computer Science Students and Teachers to login and add, modify event schedule.

## Teamwork Agreements
    o What will you do to ensure your code is readable? For example, will you share your code frequently
    with your partners?

        - We will firstly have a lot of commits with their respective explanations about what was changed.
        - We will each create a git branch on our names.
            -- It allows division of responsibility.
            -- If one doesn't understand what was done, they will know who to contact.
            -- Minimizes problems with merges.

    o What procedure will you put in place to ensure committed code is functional?
        - We will make unit tests for the procedures; having passed, it can be committed.

    o How do you plan to test your code?
        - Every different procedure will have a test case.
        - Input validation.
        - Error handling.

    o How do you plan to divide the work?
        - We will see what's the most confortable part for every one and divide equally.

    o How will you ensure that your application is robust and does not fail due to user errors?
        - Data validation.
        - Input validation.
        - Unit Tests.
        - Limit user interaction with ASCII.

    o How will you ensure you have stand alone classes can be tested?
        - Also, unit tests.

    o Are there any other guidelines or expectations that you would like to ask of one another?
        - Negative.

## Group-Specific Feature(s)
    o Improve scheduking efficiency
    o Eliminate scheduling conflicts (double booking)
    o To ensure the code is readable, add comments for each class and method, commit share code frequently.
    o Reminders could be set to notify within a time range. Check-in feature, and count total days of check-in of a month.
    o Events categorization, filter and recommendation.



## Design:
    o User is an abstract base class for client and staff with common properties like Userid, name, role. Users have common methods but can
    be implemented differently.
    o Event is the core of the design, it's a scheduled event that interact with users, reminders and other features.
    o CheckIn class is added for one checkin record, an Event can have a list of checkins and reminders.