
using BPCalculator.Pages;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPCalculator.Tests
{
    [TestClass]
    public class PrivacyModelTests
    {
        private readonly ILogger<PrivacyModel> _logger =
            LoggerFactory.Create(builder => { }).CreateLogger<PrivacyModel>();

        [TestMethod]
        public void OnGet_CompletesSuccessfully()
        {
            var model = new PrivacyModel(_logger);

            model.OnGet();

            Assert.IsNotNull(model);
        }
    }
}
