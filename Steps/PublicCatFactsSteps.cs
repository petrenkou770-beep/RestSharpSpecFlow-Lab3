using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;

namespace RestSharpSpecFlowLab3.Steps
{
    [Binding]
    public class PublicCatFactsSteps
    {
        private RestClient _client;
        private RestResponse _response;

        [Given(@"the Cat Facts API client is initialized")]
        public void GivenTheCatFactsAPIClientIsInitialized()
        {
            _client = new RestClient("https://catfact.ninja");
        }

        [When(@"I send a GET request to ""(.*)""")]
        public void WhenISendAGETRequestTo(string endpoint)
        {
            var request = new RestRequest(endpoint, Method.Get);
            request.AddHeader("Accept", "application/json");
            _response = _client.Execute(request);
        }

        [When(@"I send a GET request to ""(.*)"" with limit (.*)")]
        public void WhenISendAGETRequestToWithLimit(string endpoint, int limit)
        {
            var request = new RestRequest(endpoint, Method.Get);
            request.AddQueryParameter("limit", limit);
            request.AddHeader("Accept", "application/json");
            _response = _client.Execute(request);
        }

        [Then(@"the public API response status code should be (.*)")]
        public void ThenThePublicAPIResponseStatusCodeShouldBe(int expectedStatus)
        {
            Assert.That((int)_response.StatusCode, Is.EqualTo(expectedStatus));
        }

        [Then(@"the response should contain a non-empty cat fact matching its length")]
        public void ThenTheResponseShouldContainANonEmptyCatFactMatchingItsLength()
        {
            var json = JObject.Parse(_response.Content);
            string fact = json["fact"]?.ToString();
            int length = json["length"]?.Value<int>() ?? 0;

            Assert.That(fact, Is.Not.Null.And.Not.Empty);
            Assert.That(fact.Length, Is.EqualTo(length));
        }

        [Then(@"the response should return (.*) cat breeds")]
        public void ThenTheResponseShouldReturnCatBreeds(int expectedCount)
        {
            var json = JObject.Parse(_response.Content);
            var data = json["data"] as JArray;

            Assert.That(data, Is.Not.Null);
            Assert.That(data.Count, Is.EqualTo(expectedCount));
        }
    }
}