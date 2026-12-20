// See https://aka.ms/new-console-template for more information
using OpenAI.Chat;

ChatClient client = new(model: "gpt-4o-mini", apiKey: Environment.GetEnvironmentVariable("OpenAI_API_Key"));

ChatCompletion completion = client.CompleteChat("Why is the sku blue?");

Console.WriteLine($"[ASSISTANT]: {completion.Content[0].Text}");