using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

var mode = args.Length is 1 ? args[0] : "";
if (mode is not ("bug" or "control"))
{
	Console.WriteLine("Usage: dotnet run -c Release -- bug|control");
	return 2;
}

var window = HeadlessApp.Start();
var page = window.Page ?? throw new InvalidOperationException("The window has no page");

Console.WriteLine("The content of every popup is one 100x20 label.");

var areAllResultsAsDescribed = true;

if (mode is "bug")
{
	// A view that is not a Popup, shown directly
	areAllResultsAsDescribed &= await Check("ContentView with Padding=10", new ContentView { Padding = 10, Content = new Label() }, new Size(140, 60), 30);
	areAllResultsAsDescribed &= await Check("ContentView with Margin=40", new ContentView { Margin = 40, Content = new Label() }, new Size(210, 130), 40);
}
else
{
	// A view without a Padding or Margin gets the defaults of a popup (15 and 30)
	areAllResultsAsDescribed &= await Check("ContentView without Padding and Margin", new ContentView { Content = new Label() }, new Size(130, 50), 30);

	// The same values as in the bug, set on a Popup
	areAllResultsAsDescribed &= await Check("Popup with Padding=10", new Popup { Padding = 10, Content = new Label() }, new Size(120, 40), 30);
	areAllResultsAsDescribed &= await Check("Popup with Margin=40", new Popup { Margin = 40, Content = new Label() }, new Size(130, 50), 40);
}

Console.WriteLine((mode, areAllResultsAsDescribed) switch
{
	("bug", true) => "BUG REPRODUCED: the Padding and the Margin of the view are applied twice.",
	("control", true) => "CONTROL OK: the defaults, and the Padding and the Margin of a Popup, are applied once.",
	_ => "UNEXPECTED RESULT"
});

return areAllResultsAsDescribed ? 0 : 1;

async Task<bool> Check(string description, View view, Size expectedSize, double expectedOuterMargin)
{
	await page.ShowPopupAsync(view, token: CancellationToken.None).WaitUntilShown(window);

	var popupPage = (ContentPage)window.Navigation.ModalStack[^1];
	var border = ((Layout)popupPage.Content).Children.OfType<Border>().Single();
	var popup = (Popup)(border.Content ?? throw new InvalidOperationException("The border has no content"));

	HeadlessApp.AttachHandlers(popup);
	var size = ((IContentView)popup).CrossPlatformMeasure(1000, 1000);

	Console.WriteLine($"{description}: popup is {size.Width}x{size.Height}, margin around the popup {border.Margin.Left}");

	await page.ClosePopupAsync();

	return size == expectedSize && border.Margin.Left == expectedOuterMargin;
}
