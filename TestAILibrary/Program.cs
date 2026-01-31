// Name: Qintian Li (Maddie)
// Course: CPS3330
// Section: 01
// Lab: Lab #2 – Create and Test a Library App

using System;
using AIClassLibrary;

class Program
{
    static void Main()
    {
        // Read API key from environment variable
        string? apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.WriteLine("ERROR: OPENAI_API_KEY environment variable is not set.");
            Console.WriteLine("Mac example:");
            Console.WriteLine("  export OPENAI_API_KEY=\"your_key_here\"");
            Console.WriteLine("  dotnet run");
            return;
        }

        var aiLib = new MyAILibrary(apiKey);

        Console.WriteLine("==============================================");
        Console.WriteLine("Lab #2 Output - Qintian Li (Maddie) - CPS3330-01");
        Console.WriteLine("==============================================\n");

        // Task 3 (kept): Text generation
        Console.WriteLine("=== Test 1: Text Generation ===");
        string story = aiLib.GenerateText("Write a 1-sentence story about a sentient robot.");
        Console.WriteLine(story);
        Console.WriteLine();

        // Task 4 (creative console app): Call your custom library functions
        Console.WriteLine("=== Test 2: Fun Fact (Library Function) ===");
        string fact = aiLib.FunFact("New Jersey");
        Console.WriteLine(fact);
        Console.WriteLine();

        Console.WriteLine("=== Test 3: Summarizer (Library Function) ===");
        string summary = aiLib.Summarize(
            "Rutgers University is a public research university in New Jersey. " +
            "It is known for strong programs and a large student population."
        );
        Console.WriteLine(summary);
        Console.WriteLine();

        Console.WriteLine("=== Test 4: Slogan Generator (Library Function) ===");
        string slogan = aiLib.Slogan("StudyBuddy AI");
        Console.WriteLine(slogan);
        Console.WriteLine();

        Console.WriteLine("---- Done ----");
    }
}

