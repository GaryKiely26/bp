using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace BPCalculator
{
    // BP categories
    public enum BPCategory
    {
        [Display(Name="Low Blood Pressure")] Low,
        [Display(Name="Ideal Blood Pressure")]  Ideal,
        [Display(Name="Pre-High Blood Pressure")] PreHigh,
        [Display(Name ="High Blood Pressure")]  High
    };

    // Pulse pressure categories
    public enum PulsePressureCategory
    {
        [Display(Name = "Narrow")] Narrow,
        [Display(Name = "Typical")] Typical,
        [Display(Name = "Above Typical")] AboveTypical,
        [Display(Name = "Widened")] Widened,
        [Display(Name = "Very Widened")] VeryWidened
    };

    public class BloodPressure
    {
        public const int SystolicMin = 70;
        public const int SystolicMax = 190;
        public const int DiastolicMin = 40;
        public const int DiastolicMax = 100;

        [Range(SystolicMin, SystolicMax, ErrorMessage = "Invalid Systolic Value")]
        public int Systolic { get; set; }                       // mmHG

        [Range(DiastolicMin, DiastolicMax, ErrorMessage = "Invalid Diastolic Value")]
        public int Diastolic { get; set; }                      // mmHG

        // calculate BP category
        public BPCategory Category
        {
            get
            {
                BPCategory category = BPCategory.Low;

                if (Diastolic >= 60 || Systolic >= 90)
                {
                    category = BPCategory.Ideal;
                }

                if (Diastolic >= 80 || Systolic >= 120)
                {
                    category = BPCategory.PreHigh;
                }

                if (Diastolic >= 90 || Systolic >= 140)
                {
                    category = BPCategory.High;
                }

                return category;
            }
        }

        public int PulsePressure => Systolic - Diastolic;

        // calculate pulse pressure category
        public PulsePressureCategory PulseCategory
        {
            get
            {
                if (PulsePressure <= Systolic / 4.0)
                    return PulsePressureCategory.Narrow;

                if (PulsePressure <= 40)
                    return PulsePressureCategory.Typical;

                if (PulsePressure < 50)
                    return PulsePressureCategory.AboveTypical;

                if (PulsePressure <= 100)
                    return PulsePressureCategory.Widened;

                return PulsePressureCategory.VeryWidened;
            }
        }
        // Note: Information about Pulse Pressure Categories and calculation was taken from here: https://my.clevelandclinic.org/health/body/21629-pulse-pressure
    }
}
