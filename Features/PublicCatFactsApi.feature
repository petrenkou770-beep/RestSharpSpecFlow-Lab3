Feature: Cat Facts Public API Testing
	As a QA Engineer
	I want to test endpoints of Cat Facts API from public-api-lists (Animals category)
	So that I can verify response status codes and JSON structure

Scenario: Get a random cat fact
	Given the Cat Facts API client is initialized
	When I send a GET request to "/fact"
	Then the public API response status code should be 200
	And the response should contain a non-empty cat fact matching its length

Scenario: Get a list of cat breeds with limit
	Given the Cat Facts API client is initialized
	When I send a GET request to "/breeds" with limit 5
	Then the public API response status code should be 200
	And the response should return 5 cat breeds