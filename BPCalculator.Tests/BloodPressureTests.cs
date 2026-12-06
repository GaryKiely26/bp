
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPCalculator.Tests
{
    [TestClass]
    public class BloodPressureTests
    {
        // Blood Pressure Category Calculation (Basic)

        [TestMethod]
        public void Category_ReturnsLow_WhenBloodPressureIsLow()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 80,
                Diastolic = 50
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(BPCategory.Low, result);
        }

        [TestMethod]
        public void Category_ReturnsIdeal_WhenBloodPressureIsIdeal()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 100,
                Diastolic = 60
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(BPCategory.Ideal, result);
        }

        [TestMethod]
        public void Category_ReturnsPreHigh_WhenSystolicReaches120()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 120,
                Diastolic = 60
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(BPCategory.PreHigh, result);
        }

        [TestMethod]
        public void Category_ReturnsPreHigh_WhenDiastolicReaches80()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 100,
                Diastolic = 80
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(BPCategory.PreHigh, result);
        }

        [TestMethod]
        public void Category_ReturnsHigh_WhenSystolicReaches140()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 140,
                Diastolic = 60
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(BPCategory.High, result);
        }

        [TestMethod]
        public void Category_ReturnsHigh_WhenDiastolicReaches90()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 100,
                Diastolic = 90
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(BPCategory.High, result);
        }

        // Systolic category boundary value analysis

        [DataTestMethod]
        [DataRow(89, BPCategory.Low)]
        [DataRow(90, BPCategory.Ideal)]
        [DataRow(91, BPCategory.Ideal)]
        [DataRow(119, BPCategory.Ideal)]
        [DataRow(120, BPCategory.PreHigh)]
        [DataRow(121, BPCategory.PreHigh)]
        [DataRow(139, BPCategory.PreHigh)]
        [DataRow(140, BPCategory.High)]
        [DataRow(141, BPCategory.High)]
        public void Category_ReturnsExpectedResult_ForSystolicBoundaries(
            int systolic, BPCategory expected)
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = 40
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(expected, result);
        }

        // Diastolic category boundary value analysis

        [DataTestMethod]
        [DataRow(89, 59, BPCategory.Low)]
        [DataRow(89, 60, BPCategory.Ideal)]
        [DataRow(89, 61, BPCategory.Ideal)]
        [DataRow(100, 79, BPCategory.Ideal)]
        [DataRow(100, 80, BPCategory.PreHigh)]
        [DataRow(100, 81, BPCategory.PreHigh)]
        [DataRow(100, 89, BPCategory.PreHigh)]
        [DataRow(100, 90, BPCategory.High)]
        [DataRow(100, 91, BPCategory.High)]
        public void Category_ReturnsExpectedResult_ForDiastolicBoundaries(
            int systolic, int diastolic, BPCategory expected)
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            // Act
            var result = bp.Category;

            // Assert
            Assert.AreEqual(expected, result);
        }


        // Input Range Validation

        [TestMethod]
        public void Validation_Succeeds_WhenBothReadingsAreWithinRange()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 100,
                Diastolic = 60
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsTrue(isValid);
        }

        // Systolic range: 70-190

        [DataTestMethod]
        [DataRow(69, false)]
        [DataRow(70, true)]
        [DataRow(71, true)]
        [DataRow(189, true)]
        [DataRow(190, true)]
        [DataRow(191, false)]
        public void Validation_ChecksSystolicRange(
            int systolic, bool expectedValid)
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = 40
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.AreEqual(expectedValid, isValid);
        }

        // Diastolic range: 40-100

        [DataTestMethod]
        [DataRow(39, false)]
        [DataRow(40, true)]
        [DataRow(41, true)]
        [DataRow(99, true)]
        [DataRow(100, true)]
        [DataRow(101, false)]
        public void Validation_ChecksDiastolicRange(
            int diastolic, bool expectedValid)
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 110,
                Diastolic = diastolic
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.AreEqual(expectedValid, isValid);
        }

        [TestMethod]
        public void Validation_Fails_WhenBothReadingsAreOutsideRange()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 200,
                Diastolic = 110
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Validation_Fails_WhenReadingsAreBothZero()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 0,
                Diastolic = 0
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsFalse(isValid);
        }

        // Edge Cases and other Validation

        [TestMethod]
        public void Validation_Fails_WhenSystolicIsIntMaxValue()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = int.MaxValue,
                Diastolic = 40
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Validation_Fails_WhenSystolicIsIntMinValue()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = int.MinValue,
                Diastolic = 40
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Validation_Fails_WhenDiastolicIsIntMaxValue()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 190,
                Diastolic = int.MaxValue
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Validation_Fails_WhenDiastolicIsIntMinValue()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 100,
                Diastolic = int.MinValue
            };

            // Act
            bool isValid = ValidateBloodPressure(bp);

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Validation_ReturnsMultipleErrors_WhenBothReadingsAreInvalid()
        {
            // Arrange
            var bp = new BloodPressure
            {
                Systolic = 50,
                Diastolic = 120
            };

            // Act
            var results = GetValidationResults(bp);

            // Assert
            Assert.AreEqual(2, results.Count);
        }

        // Helper methods for DataAnnotations validation

        private static bool ValidateBloodPressure(BloodPressure bp)
        {
            return GetValidationResults(bp).Count == 0;
        }

        private static List<ValidationResult> GetValidationResults(BloodPressure bp)
        {
            var results = new List<ValidationResult>();

            var context = new ValidationContext(bp);

            Validator.TryValidateObject(
                bp,
                context,
                results,
                validateAllProperties: true
            );

            return results;
        }

        // Tests specifically for the new feature (pulse pressure)
        [TestMethod]
        [DataRow(120, 90, PulsePressureCategory.Narrow)] // This case is for checking that the Narrow rule (Pulse pressure is a quarter of systolic) applies properly.
        [DataRow(100, 60, PulsePressureCategory.Typical)]
        [DataRow(100, 59, PulsePressureCategory.AboveTypical)]
        [DataRow(120, 70, PulsePressureCategory.Widened)]
        [DataRow(190, 40, PulsePressureCategory.VeryWidened)]
        public void PulseCategory_ReturnsExpectedCategory(
            int systolic, int diastolic, PulsePressureCategory expected)
        {
            var bp = new BloodPressure
            {
                Systolic = systolic,
                Diastolic = diastolic
            };

            Assert.AreEqual(expected, bp.PulseCategory);
        }
    }
}
