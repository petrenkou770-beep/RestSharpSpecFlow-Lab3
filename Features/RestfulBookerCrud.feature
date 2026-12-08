Feature: Restful Booker CRUD API Testing
	As a QA Engineer
	I want to test Create, Read, Update and Delete operations on Restful Booker API
	So that I can verify API reliability

Scenario: Full CRUD lifecycle for a booking
	Given the Restful Booker API is available
	When I create a new booking for "Marta" "Yarema" with price 150 and needs "Breakfast"
	Then the response status code should be 200
	And the created booking should have firstname "Marta" and lastname "Yarema"
	When I retrieve the created booking by ID
	Then the response status code should be 200
	And the retrieved booking firstname should be "Marta"
	When I authenticate as admin and update the booking firstname to "Marta-Updated" and price to 200
	Then the response status code should be 200
	And the updated booking firstname should be "Marta-Updated" and price 200
	When I delete the created booking
	Then the delete response status code should be 201
	When I try to retrieve the deleted booking by ID
	Then the response status code should be 404