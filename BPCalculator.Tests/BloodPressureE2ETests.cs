using Microsoft.Playwright;
using Microsoft.Playwright.MSTest;

namespace BPCalculator.Tests;

[TestClass]
[TestCategory("E2E")]
public class BloodPressureE2ETests : PageTest
{
    private static readonly string BaseUrl =
    Environment.GetEnvironmentVariable("E2E_BASE_URL")
    ?? "https://bp-calculator-gk-audec9eahreghqet.germanywestcentral-01.azurewebsites.net";

    private async Task SubmitReadingAsync(int systolic, int diastolic)
    {
        await Page.GotoAsync(BaseUrl);

        await Page.Locator("#BP_Systolic").FillAsync(systolic.ToString());
        await Page.Locator("#BP_Diastolic").FillAsync(diastolic.ToString());

        await Page.Locator("#form1 input[type='submit']").ClickAsync();
    }

    private async Task AssertResultsAsync(
        string bpCategory,
        string pulsePressure,
        string pulseCategory)
    {
        var form = Page.Locator("#form1");

        await Expect(form).ToContainTextAsync(bpCategory);
        await Expect(form).ToContainTextAsync($"{pulsePressure} mmHg");
        await Expect(form).ToContainTextAsync(pulseCategory);
    }

    [TestMethod]
    public async Task IdealReading_ShouldDisplayCorrectResults()
    {
        await SubmitReadingAsync(100, 60);

        await AssertResultsAsync(
            "Ideal Blood Pressure", "40", "Typical");
    }

    [TestMethod]
    public async Task PreHighReading_ShouldDisplayCorrectResults()
    {
        await SubmitReadingAsync(120, 70);

        await AssertResultsAsync(
            "Pre-High Blood Pressure", "50", "Widened");
    }

    [TestMethod]
    public async Task HighReading_ShouldDisplayCorrectResults()
    {
        await SubmitReadingAsync(150, 95);

        await AssertResultsAsync(
            "High Blood Pressure", "55", "Widened");
    }

    [TestMethod]
    public async Task LowReading_ShouldDisplayCorrectResults()
    {
        await SubmitReadingAsync(80, 50);

        await AssertResultsAsync(
            "Low Blood Pressure", "30", "Typical");
    }

    [TestMethod]
    public async Task MinimumValidValues_ShouldBeAccepted()
    {
        await SubmitReadingAsync(70, 40);

        await AssertResultsAsync(
            "Low Blood Pressure", "30", "Typical");
    }

    [TestMethod]
    public async Task MaximumValidValues_ShouldBeAccepted()
    {
        await SubmitReadingAsync(190, 100);

        await AssertResultsAsync(
            "High Blood Pressure", "90", "Widened");
    }

    [TestMethod]
    public async Task SystolicBelowMinimum_ShouldDisplayValidationError()
    {
        await SubmitReadingAsync(69, 50);

        await Expect(Page.Locator("#BP_Systolic-error"))
            .ToContainTextAsync("Systolic");
    }

    [TestMethod]
    public async Task DiastolicBelowMinimum_ShouldDisplayValidationError()
    {
        await SubmitReadingAsync(100, 39);

        await Expect(Page.Locator("#BP_Diastolic-error"))
            .ToContainTextAsync("Diastolic");
    }

    [TestMethod]
    public async Task SystolicAboveMaximum_ShouldDisplayValidationError()
    {
        await SubmitReadingAsync(191, 80);

        await Expect(Page.Locator("#BP_Systolic-error"))
            .ToContainTextAsync("Systolic");
    }

    [TestMethod]
    public async Task DiastolicAboveMaximum_ShouldDisplayValidationError()
    {
        await SubmitReadingAsync(120, 101);

        await Expect(Page.Locator("#BP_Diastolic-error"))
            .ToContainTextAsync("Diastolic");
    }
}