
using System.Diagnostics;
using BPCalculator.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPCalculator.Tests
{
    [TestClass]
    public class ErrorModelTests
    {
        private readonly ILogger<ErrorModel> _logger =
            LoggerFactory.Create(builder => { }).CreateLogger<ErrorModel>();

        [TestMethod]
        public void OnGet_SetsRequestIdFromHttpContext_WhenNoActivityExists()
        {
            Activity.Current = null;

            var model = new ErrorModel(_logger);
            var context = new DefaultHttpContext();
            context.TraceIdentifier = "TestRequest123";
            model.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
            {
                HttpContext = context
            };

            model.OnGet();

            Assert.AreEqual("TestRequest123", model.RequestId);
            Assert.IsTrue(model.ShowRequestId);
        }

        [TestMethod]
        public void OnGet_UsesActivityId_WhenActivityExists()
        {
            using var activity = new Activity("TestActivity");
            activity.Start();

            var model = new ErrorModel(_logger);
            var context = new DefaultHttpContext();
            context.TraceIdentifier = "FallbackRequest123";
            model.PageContext = new Microsoft.AspNetCore.Mvc.RazorPages.PageContext
            {
                HttpContext = context
            };

            model.OnGet();

            Assert.AreEqual(activity.Id, model.RequestId);
            Assert.IsTrue(model.ShowRequestId);

            activity.Stop();
        }

        [TestMethod]
        public void ShowRequestId_ReturnsFalse_WhenRequestIdIsNull()
        {
            var model = new ErrorModel(_logger);

            Assert.IsFalse(model.ShowRequestId);
        }

        [TestMethod]
        public void ShowRequestId_ReturnsFalse_WhenRequestIdIsEmpty()
        {
            var model = new ErrorModel(_logger)
            {
                RequestId = ""
            };

            Assert.IsFalse(model.ShowRequestId);
        }

        [TestMethod]
        public void ShowRequestId_ReturnsTrue_WhenRequestIdExists()
        {
            var model = new ErrorModel(_logger)
            {
                RequestId = "TestRequest123"
            };

            Assert.IsTrue(model.ShowRequestId);
        }
    }
}
