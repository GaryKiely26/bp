
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using BPCalculator;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPCalculator.Tests
{
    [TestClass]
    public partial class BloodPressureIntegrationTests
    {
        [GeneratedRegex(
            "<input[^>]*name=\"__RequestVerificationToken\"[^>]*>",
        RegexOptions.IgnoreCase)]
        private static partial Regex AntiForgeryInputRegex();

        [GeneratedRegex("value=\"([^\"]+)\"")]
        private static partial Regex AntiForgeryValueRegex();

        [TestMethod]
        public async Task IndexPage_ReturnsSuccessfulResponse()
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/");

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        }

        [TestMethod]
        public async Task IndexPage_DisplaysDefaultBloodPressureValues()
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/");
            var html = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            StringAssert.Contains(html, "name=\"BP.Systolic\"");
            StringAssert.Contains(html, "name=\"BP.Diastolic\"");
            StringAssert.Contains(html, "value=\"100\"");
            StringAssert.Contains(html, "value=\"60\"");
        }

        [TestMethod]
        public async Task IndexPage_DisplaysCategory_WhenValidReadingsAreSubmitted()
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            using var response = await PostReadingsAsync(client, 110, 70);
            var html = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            StringAssert.Contains(html, "Ideal Blood Pressure");
        }

        [TestMethod]
        public async Task IndexPage_DisplaysValidationError_WhenReadingsAreEqual()
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            using var response = await PostReadingsAsync(client, 80, 80);
            var html = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            StringAssert.Contains(
                html,
                "Systolic must be greater than Diastolic");
        }

        [TestMethod]
        public async Task IndexPage_DisplaysValidationError_WhenSystolicIsLower()
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            using var response = await PostReadingsAsync(client, 70, 90);
            var html = await response.Content.ReadAsStringAsync();

            // Assert
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            StringAssert.Contains(
                html,
                "Systolic must be greater than Diastolic");
        }

        private static async Task<HttpResponseMessage> PostReadingsAsync(
            HttpClient client,
            int systolic,
            int diastolic)
        {
            // Get the page to get its anti-forgery token.
            var getResponse = await client.GetAsync("/");
            getResponse.EnsureSuccessStatusCode();

            var html = await getResponse.Content.ReadAsStringAsync();

            // Find the token in the page.
            var inputMatch = AntiForgeryInputRegex().Match(html);

            Assert.IsTrue(
                inputMatch.Success,
                "Anti-forgery token was not found on the page.");

            var valueMatch = AntiForgeryValueRegex().Match(inputMatch.Value);

            Assert.IsTrue(
                valueMatch.Success,
                "Anti-forgery token value was not found.");

            var token = WebUtility.HtmlDecode(
                valueMatch.Groups[1].Value);

            // Submit the form with the token.
            var formData = new Dictionary<string, string>
            {
                ["BP.Systolic"] = systolic.ToString(),
                ["BP.Diastolic"] = diastolic.ToString(),
                ["__RequestVerificationToken"] = token
            };

            return await client.PostAsync(
                "/",
                new FormUrlEncodedContent(formData));
        }
    }
}
