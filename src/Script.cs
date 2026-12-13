#! File-based programming example in C#
#:package Humanizer@2.14.1
#:package Newtonsoft.Json@13.0.3
#:include ./Utilities/MathHelper.cs

using Scripts;
using Humanizer;
using Newtonsoft.Json;
using System;

// Build a payload object with a humanized message and the current time.
var payload = new { Message = "hello_world".Humanize(), Time = DateTime.Now };

// Serialize the payload to JSON with indentation and write it to the console.
Console.WriteLine(JsonConvert.SerializeObject(payload, Formatting.Indented));

// Demonstrate the use of the MathHelper class to add two numbers.
Console.WriteLine($"Result: {MathHelper.Add(5, 7)}");