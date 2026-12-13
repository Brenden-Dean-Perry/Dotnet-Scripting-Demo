#! File based reactor app example in C#. Mixing WinUI and .NET scripting features in a single file.
#:property OutputType=WinExe
#:property TargetFramework=net11.0-windows10.0.22621.0
#:property UseWinUI=true
#:property WindowsPackageType=None
#:property WindowsAppSDKSelfContained=true
#:package Microsoft.UI.Reactor@0.1.0-preview.18
#:property AllowUnsafeBlocks=true
#:include ./Utilities/MathHelper.cs

using Microsoft.UI.Reactor;
using Microsoft.UI.Reactor.Core;
using Microsoft.UI.Xaml;
using static Microsoft.UI.Reactor.Factories;
using Scripts;

/// Register the WinUI app entry point and run the CounterApp component.
ReactorApp.Run<CounterApp>("Mini WinUI Demo", width: 400, height: 300);

/// <summary>
///Displays a counter with a numeric input and a computed result.
/// </summary>
/// <remarks>The result is the counter value plus the parsed input; invalid input is treated as zero.</remarks>
class CounterApp : Component
{ 
    /// <inheritdoc/>
    public override Element Render()
    {
        // Use state hooks to manage the counter, input text, and computed result.
        var (clicks, setClicks) = UseState(0);
        var (input, setInput) = UseState(string.Empty);
        var (result, setResult) = UseState(0);

        // Create a local function to handle the compute button click, which parses the input and updates the result.
        void HandleCompute() => setResult(ParseAndAdd(clicks, input));

        // Render the UI elements in a vertical stack, centered horizontally and vertically.
        return VStack(12,
                Heading("Counter App")
                    .HAlign(HorizontalAlignment.Center),
                TextBlock($"Count: {clicks}")
                    .HAlign(HorizontalAlignment.Center),
                Button("Add", () => setClicks(clicks + 1))
                    .HAlign(HorizontalAlignment.Center),
                TextBox(input, text => setInput(text))
                    .AutomationName("Number to add")
                    .PlaceholderText("Enter a number")
                    .Width(160)
                    .HAlign(HorizontalAlignment.Center),
                Button("Compute", HandleCompute)
                    .HAlign(HorizontalAlignment.Center),
                TextBlock($"Result: {result}")
                    .HAlign(HorizontalAlignment.Center)
            )
            .HAlign(HorizontalAlignment.Center)
            .VAlign(VerticalAlignment.Center);
    }

    /// <summary>
    ///Parses an integer from the specified input and adds it to the base count.
    /// </summary>
    /// <remarks>Returns zero for the parsed value when rawInput is not a valid integer.</remarks>
    /// <param name="baseCount">The integer value to which the parsed input is added.</param>
    /// <param name="rawInput">The text to parse as an integer.</param>
    /// <returns>The sum of the base count and the parsed integer, or the base count when parsing fails.</returns>
    private static int ParseAndAdd(int baseCount, string rawInput)
    {
        int value = int.TryParse(rawInput, out var parsed) ? parsed : 0;
        return MathHelper.Add(baseCount, value);
    }
}
