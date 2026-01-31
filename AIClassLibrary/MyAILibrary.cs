// Name: Qintian Li (Maddie)
// Course: CPS3330
// Section: 01
// Lab: Lab #2 – Create and Test a Library App

using OpenAI;
using OpenAI.Chat;

namespace AIClassLibrary
{
    public class MyAILibrary
    {
        private readonly string _apiKey;
        private const string ChatModel = "gpt-4o";

        public MyAILibrary(string apiKey)
        {
            _apiKey = apiKey;
        }

        /// <summary>
        /// Basic text generation (core method)
        /// </summary>
        public string GenerateText(string prompt)
        {
            ChatClient client = new ChatClient(model: ChatModel, apiKey: _apiKey);
            ChatCompletion completion = client.CompleteChat(prompt);
            return completion.Content[0].Text;
        }

        /// <summary>
        /// Task 5: "Creative" library function #1
        /// Generate a fun fact about any topic.
        /// </summary>
        public string FunFact(string topic)
        {
            return GenerateText(
                $"Give ONE fun fact about {topic}. " +
                "Return only 1-2 sentences, no bullet points."
            );
        }

        /// <summary>
        /// Task 5: "Creative" library function #2
        /// Summarize any text into a short version.
        /// </summary>
        public string Summarize(string text)
        {
            return GenerateText(
                "Summarize the following text in 1 sentence (plain English):\n" +
                text
            );
        }

        /// <summary>
        /// Task 5: "Creative" library function #3
        /// Create a short slogan for a product/app.
        /// </summary>
        public string Slogan(string productName)
        {
            return GenerateText(
                $"Create a catchy slogan for \"{productName}\". " +
                "Return only ONE line."
            );
        }
    }
}
