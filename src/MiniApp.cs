#! 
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

ReactorApp.Run<CounterApp>("Mini WinUI Demo", width: 400, height: 300);

class CounterApp : Component
{ 
    public override Element Render()
    {
        var (clicks, setClicks) = UseState(0);
        var (input, setInput) = UseState(string.Empty);
        var (result, setResult) = UseState(0);

        void HandleCompute() => setResult(ParseAndAdd(clicks, input));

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

    private static int ParseAndAdd(int baseCount, string rawInput)
    {
        int value = int.TryParse(rawInput, out var parsed) ? parsed : 0;
        return MathHelper.Add(baseCount, value);
    }
}
