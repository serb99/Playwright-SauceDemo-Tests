using UIAutomation.SauceDemo.Fixtures;
using UIAutomation.SauceDemo.Tests;
using UIAutomation.SauceDemo.Models;

public class CheckOutTests : BaseTest
{
    private readonly CheckOutPage checkoutPage;
    public static IEnumerable<object[]> InvalidCheckoutData =>
        new List<object[]>
        {
            // Case 1: FirstName empty
            new object[]
            {
                new CheckOutPageModel
                {
                    FirstName = "",
                    LastName = "test",
                    ZipCode = "ZipCode"
                },
                "Error: First Name is required"
            },

            // Case 2: LastName empty
            new object[]
            {
                new CheckOutPageModel
                {
                    FirstName = "saucedemo",
                    LastName = "",
                    ZipCode = "ZipCode"
                },
                "Error: Last Name is required"
            },

            //Case 3: Zip code empty
            new object[]
            {
                new CheckOutPageModel
                {
                    FirstName = "saucedemo",
                    LastName = "test",
                    ZipCode = ""
                },
                "Error: Postal Code is required"
            }
        };

    public CheckOutTests(BrowserFixture browserFixture) : base(browserFixture)
    {
        checkoutPage = new CheckOutPage(Page);
    } 

    [Fact]
    public async Task CanFinishTheCheckout()
    {
        CheckOutPageModel validCheckOut = new();

        await LoginAsync();

        await checkoutPage.AddItemsAndGoToCheckout();
        await checkoutPage.FillInRequiredFields(validCheckOut);
        await checkoutPage.ContinueButton.ClickAsync();

        Assert.True(await checkoutPage.IsPageSubtitleVisible("Checkout: Overview"));

        TestPassed = true;
    }

    [Fact]
    public async Task CanCancelTheCheckout()
    {
        await LoginAsync();

        await checkoutPage.AddItemsAndGoToCheckout();
        await checkoutPage.CancelButton.ClickAsync();

        Assert.True(await checkoutPage.IsPageSubtitleVisible("Your Cart"));

        TestPassed = true;
    }

    [Theory]
    [MemberData(nameof(InvalidCheckoutData))]
    public async Task ErrorMessagesAreDisplayed_WhenTheRequiredFieldsAreEmpty(CheckOutPageModel model, string expectedError)
    {
        await LoginAsync();

        await checkoutPage.AddItemsAndGoToCheckout();
        await checkoutPage.FillInRequiredFields(model);
        await checkoutPage.ContinueButton.ClickAsync();
        
        Assert.Equal(expectedError, await checkoutPage.GetErrorMessage());

        TestPassed = true;
    }
}