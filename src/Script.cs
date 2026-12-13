#! File-based programming example in C#
#:package Humanizer@2.14.1
#:package Newtonsoft.Json@13.0.3
#:include ./Utilities/MathHelper.cs

using Scripts;
using Humanizer;
using Newtonsoft.Json;
using System;

var payload = new { Message = "hello_world".Humanize(), Time = DateTime.Now };
Console.WriteLine(JsonConvert.SerializeObject(payload, Formatting.Indented));
Console.WriteLine($"Result: {MathHelper.Add(5, 7)}");