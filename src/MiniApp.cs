#:property OutputType=WinExe
#:property TargetFramework=net11.0-windows10.0.22621.0
#:property UseWinUI=true
#:property WindowsPackageType=None
#:property WindowsAppSDKSelfContained=true
#:package Microsoft.UI.Reactor@0.1.0-preview.18

using Microsoft.UI.Reactor;
using Microsoft.UI.Reactor.Core;
using Microsoft.UI.Xaml;
using static Microsoft.UI.Reactor.Factories;

ReactorApp.Run<CounterApp>("Mini WinUI Demo", width: 400, height: 300);

class CounterApp : Component
{
    public override Element Render()
    {
        var (clicks, setClicks) = UseState(0);

        return VStack(12,
            Heading("Counter App")
                .HAlign(HorizontalAlignment.Center),
            TextBlock($"Count: {clicks}")
                .HAlign(HorizontalAlignment.Center),
            Button("Add", () => setClicks(clicks + 1))
                .HAlign(HorizontalAlignment.Center)
        )
        .HAlign(HorizontalAlignment.Center)
        .VAlign(VerticalAlignment.Center);
    }
}
