using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using RestSharpSpecFlowLab3.Models;
using System.Net;
using TechTalk.SpecFlow;

namespace RestSharpSpecFlowLab3.Steps
{
    [Binding]
    public class RestfulBookerSteps
    {
        private RestClient _client;
        private RestResponse _lastResponse;
        private int _bookingId;
        private string _token;

        [Given(@"the Restful Booker API is available")]
        public void GivenTheRestfulBookerAPIIsAvailable()
        {
            _client = new RestClient("https://restful-booker.herokuapp.com");
        }

        [When(@"I create a new booking for ""(.*)"" ""(.*)"" with price (.*) and needs ""(.*)""")]
        public void WhenICreateANewBooking(string firstName, string lastName, int price, string needs)
        {
            var booking = new Booking
            {
                Firstname = firstName,
                Lastname = lastName,
                Totalprice = price,
                Depositpaid = true,
                Bookingdates = new BookingDates { Checkin = "2026-12-10", Checkout = "2026-12-15" },
                Additionalneeds = needs
            };

            var request = new RestRequest("/booking", Method.Post);
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Content-Type", "application/json");
            request.AddStringBody(JsonConvert.SerializeObject(booking), DataFormat.Json);

            _lastResponse = _client.Execute(request);
            if (_lastResponse.StatusCode == HttpStatusCode.OK && _lastResponse.Content != null)
            {
                var created = JsonConvert.DeserializeObject<CreatedBookingResponse>(_lastResponse.Content);
                _bookingId = created.BookingId;
            }
        }

        [Then(@"the response status code should be (.*)")]
        public void ThenTheResponseStatusCodeShouldBe(int expectedCode)
        {
            Assert.That((int)_lastResponse.StatusCode, Is.EqualTo(expectedCode),
                $"Expected status {expectedCode}, got {(int)_lastResponse.StatusCode}. Body: {_lastResponse.Content}");
        }

        [Then(@"the created booking should have firstname ""(.*)"" and lastname ""(.*)""")]
        public void ThenTheCreatedBookingShouldHaveFirstnameAndLastname(string firstName, string lastName)
        {
            var created = JsonConvert.DeserializeObject<CreatedBookingResponse>(_lastResponse.Content);
            Assert.That(_bookingId, Is.GreaterThan(0));
            Assert.That(created.Booking.Firstname, Is.EqualTo(firstName));
            Assert.That(created.Booking.Lastname, Is.EqualTo(lastName));
        }

        [When(@"I retrieve the created booking by ID")]
        public void WhenIRetrieveTheCreatedBookingByID()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            _lastResponse = _client.Execute(request);
        }

        [Then(@"the retrieved booking firstname should be ""(.*)""")]
        public void ThenTheRetrievedBookingFirstnameShouldBe(string expectedFirstName)
        {
            var booking = JsonConvert.DeserializeObject<Booking>(_lastResponse.Content);
            Assert.That(booking.Firstname, Is.EqualTo(expectedFirstName));
        }

        [When(@"I authenticate as admin and update the booking firstname to ""(.*)"" and price to (.*)")]
        public void WhenIAuthenticateAsAdminAndUpdateTheBooking(string newFirstName, int newPrice)
        {
            // 1. Отримання токена авторизації
            var authRequest = new RestRequest("/auth", Method.Post);
            authRequest.AddHeader("Content-Type", "application/json");
            authRequest.AddStringBody(JsonConvert.SerializeObject(new AuthRequest
            {
                Username = "admin",
                Password = "password123"
            }), DataFormat.Json);

            var authResponse = _client.Execute(authRequest);
            _token = JsonConvert.DeserializeObject<AuthResponse>(authResponse.Content).Token;

            // 2. Оновлення бронювання (PUT)
            var updatedBooking = new Booking
            {
                Firstname = newFirstName,
                Lastname = "Yarema",
                Totalprice = newPrice,
                Depositpaid = true,
                Bookingdates = new BookingDates { Checkin = "2026-12-10", Checkout = "2026-12-15" },
                Additionalneeds = "Breakfast"
            };

            var putRequest = new RestRequest($"/booking/{_bookingId}", Method.Put);
            putRequest.AddHeader("Content-Type", "application/json");
            putRequest.AddHeader("Accept", "application/json");
            putRequest.AddHeader("Cookie", $"token={_token}");
            putRequest.AddStringBody(JsonConvert.SerializeObject(updatedBooking), DataFormat.Json);

            _lastResponse = _client.Execute(putRequest);
        }

        [Then(@"the updated booking firstname should be ""(.*)"" and price (.*)")]
        public void ThenTheUpdatedBookingFirstnameShouldBeAndPrice(string expectedName, int expectedPrice)
        {
            var booking = JsonConvert.DeserializeObject<Booking>(_lastResponse.Content);
            Assert.That(booking.Firstname, Is.EqualTo(expectedName));
            Assert.That(booking.Totalprice, Is.EqualTo(expectedPrice));
        }

        [When(@"I delete the created booking")]
        public void WhenIDeleteTheCreatedBooking()
        {
            var deleteRequest = new RestRequest($"/booking/{_bookingId}", Method.Delete);
            deleteRequest.AddHeader("Content-Type", "application/json");
            deleteRequest.AddHeader("Cookie", $"token={_token}");
            _lastResponse = _client.Execute(deleteRequest);
        }

        [Then(@"the delete response status code should be (.*)")]
        public void ThenTheDeleteResponseStatusCodeShouldBe(int expectedCode)
        {
            Assert.That((int)_lastResponse.StatusCode, Is.EqualTo(expectedCode));
        }

        [When(@"I try to retrieve the deleted booking by ID")]
        public void WhenITryToRetrieveTheDeletedBookingByID()
        {
            var request = new RestRequest($"/booking/{_bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            _lastResponse = _client.Execute(request);
        }
    }
}