
using BPCalculator.Pages;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPCalculator.Tests
{
    [TestClass]
    public class BloodPressureModelTests
    {
        [TestMethod]
        public void OnGet_SetsDefaultBloodPressureValues()
        {
            // Arrange
            var model = new BloodPressureModel();

            // Act
            model.OnGet();

            // Assert
            Assert.AreEqual(100, model.BP.Systolic);
            Assert.AreEqual(60, model.BP.Diastolic);
        }

        [TestMethod]
        public void OnPost_ReturnsPage_WhenSystolicIsGreaterThanDiastolic()
        {
            // Arrange
            var model = new BloodPressureModel
            {
                BP = new BPCalculator.BloodPressure
                {
                    Systolic = 120,
                    Diastolic = 80
                }
            };

            // Act
            var result = model.OnPost();

            // Assert
            Assert.IsInstanceOfType<PageResult>(result);
            Assert.IsTrue(model.ModelState.IsValid);
        }

        [TestMethod]
        public void OnPost_AddsError_WhenSystolicEqualsDiastolic()
        {
            // Arrange
            var model = new BloodPressureModel
            {
                BP = new BPCalculator.BloodPressure
                {
                    Systolic = 80,
                    Diastolic = 80
                }
            };

            // Act
            var result = model.OnPost();

            // Assert
            Assert.IsInstanceOfType<PageResult>(result);
            Assert.IsFalse(model.ModelState.IsValid);
            var modelStateEntry = model.ModelState[string.Empty];

            Assert.IsNotNull(modelStateEntry);
            Assert.IsTrue(modelStateEntry.Errors.Count > 0);

            Assert.AreEqual(
                "Systolic must be greater than Diastolic",
                modelStateEntry.Errors[0].ErrorMessage);
        }

        [TestMethod]
        public void OnPost_AddsError_WhenSystolicIsLessThanDiastolic()
        {
            // Arrange
            var model = new BloodPressureModel
            {
                BP = new BPCalculator.BloodPressure
                {
                    Systolic = 70,
                    Diastolic = 90
                }
            };

            // Act
            var result = model.OnPost();

            // Assert
            Assert.IsInstanceOfType<PageResult>(result);
            Assert.IsFalse(model.ModelState.IsValid);
            var modelStateEntry = model.ModelState[string.Empty];

            Assert.IsNotNull(modelStateEntry);
            Assert.IsTrue(modelStateEntry.Errors.Count > 0);

            Assert.AreEqual(
                "Systolic must be greater than Diastolic",
                modelStateEntry.Errors[0].ErrorMessage);
        }
    }
}
