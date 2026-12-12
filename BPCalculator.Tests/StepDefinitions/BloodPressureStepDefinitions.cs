using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Reqnroll;

namespace BPCalculator.Tests.StepDefinitions
{
    [Binding]
    public partial class BloodPressureStepDefinitions
    {
        private WebApplicationFactory<Program> _factory = null!;
        private HttpClient _client = null!;
        private string _responseHtml = null!;
        private int _systolic;
        private int _diastolic;

        [GeneratedRegex(
            "<input\\b(?=[^>]*\\bname=\"__RequestVerificationToken\")(?=[^>]*\\bvalue=\"([^\"]+)\")[^>]*>",
        RegexOptions.IgnoreCase)]
        private static partial Regex AntiForgeryTokenRegex();

        [BeforeScenario]
        public void BeforeScenario()
        {
            _factory = new WebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        [AfterScenario]
        public void AfterScenario()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        [Given("I enter a systolic pressure of {int}")]
        public void GivenIEnterASystolicPressureOf(int systolic)
        {
            _systolic = systolic;
        }

        [Given("I enter a diastolic pressure of {int}")]
        public void GivenIEnterADiastolicPressureOf(int diastolic)
        {
            _diastolic = diastolic;
        }

        [When("I submit the readings")]
        public async Task WhenISubmitTheReadings()
        {
            using var getResponse = await _client.GetAsync("/");
            getResponse.EnsureSuccessStatusCode();

            string pageHtml = await getResponse.Content.ReadAsStringAsync();

            var tokenMatch = AntiForgeryTokenRegex().Match(pageHtml);

            Assert.IsTrue(
                tokenMatch.Success,
                "Could not find the anti-forgery token on the page.");

            string token = WebUtility.HtmlDecode(tokenMatch.Groups[1].Value);

            var formData = new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    { "BP.Systolic", _systolic.ToString() },
                    { "BP.Diastolic", _diastolic.ToString() },
                    { "__RequestVerificationToken", token }
                });

            using var postResponse = await _client.PostAsync("/", formData);

            postResponse.EnsureSuccessStatusCode();

            _responseHtml = await postResponse.Content.ReadAsStringAsync();
        }

        [Then("the blood pressure category should be {string}")]
        public void ThenTheBloodPressureCategoryShouldBe(string expected)
        {
            Assert.IsTrue(
                _responseHtml.Contains(expected, StringComparison.OrdinalIgnoreCase),
                $"Expected blood pressure category '{expected}' was not found.");
        }

        [Then("I should see the validation message {string}")]
        public void ThenIShouldSeeTheValidationMessage(string expected)
        {
            Assert.IsTrue(
                _responseHtml.Contains(expected, StringComparison.OrdinalIgnoreCase),
                $"Expected validation message '{expected}' was not found.");
        }

        [Then("the pulse pressure should be {int} mmHg")]
        public void ThenThePulsePressureShouldBe(int expected)
        {
            Assert.IsTrue(
                _responseHtml.Contains($"{expected} mmHg", StringComparison.OrdinalIgnoreCase),
                $"Expected pulse pressure of {expected} mmHg was not found.");
        }

        [Then("the pulse pressure category should be {string}")]
        public void ThenThePulsePressureCategoryShouldBe(string expected)
        {
            Assert.IsTrue(
                _responseHtml.Contains(expected, StringComparison.OrdinalIgnoreCase),
                $"Expected pulse pressure category '{expected}' was not found.");
        }
    }
}
