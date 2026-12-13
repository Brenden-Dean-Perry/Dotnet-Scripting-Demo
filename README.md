# Dotnet-Scripting-Demo
A simple demo showcasing the use of C# scripting with the .NET SDK. This repository contains a basic example of how to write and execute C# scripts, including the use of external packages and helper files.

## Getting Started
To run the scripts in this repo, you will need to install the .NET SDK. You can download it from the official [.NET website](https://dotnet.microsoft.com/download).

Then, you can run the scripts using the following command to execute the `Script.cs` script:
``` powershell
dotnet run src/Script.cs
```

## Overview of C# Scripting
In this demo, we will explore the basics of C# scripting using the .NET SDK. C# scripting allows you to write and execute C# code in a more interactive and flexible manner compared to traditional compiled applications.

Any file with a `.cs` extension can be treated as a script. You can run these scripts directly using the `dotnet run` command, as shown above.
However, file based programs should start with a shebang line to indicate that they are scripts. For example, the `Script.cs` script starts with the following line:
```csharp
#!/usr/bin/env dotnet-script
```

To include external packages in your script, you can use the `#:package` directive. For example, to include the `Humanizer` and `Newtonsoft.Json` packages, you can add the following lines at the top of your script:
```csharp
#:package Humanizer@2.14.1
#:package Newtonsoft.Json@13.0.3
```

To include other C# files in your script, you can use the `#:include` directive. For example, to include a helper file named `MathHelper.cs`, you can add the following line:
```csharp
#:include ./Utilities/MathHelper.cs
```

## Reactor Apps

Microsoft UI Reactor is a C#-first MVU wrapper over real WinUI 3 controls that eliminates XAML boilerplate, allowing developers to write UI code in a more concise and expressive manner.

Reactor Apps can be combined with C# scripting to create interactive and dynamic applications without the need for extensive boilerplate code or a full project setup. 

Reactor apps are built using the `dotnet run` command, similar to other C# scripts. However, since Reactor apps are WinUI 3 applications, you need to specify your CPU architecture when running them.

Run it from your terminal as follows:

```powershell
dotnet run MiniApp.cs -a x64
```