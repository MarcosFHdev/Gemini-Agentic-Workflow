using GeminiDotnet;
using GeminiDotnet.Extensions.AI;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("ADVERTENCIA: ESTE PROGRAMA NO TIENE CONTROL DE ERRORES");
Console.ForegroundColor = ConsoleColor.White;

string geminiModel = "gemini-2.5-flash";
Console.WriteLine($"Esta aplicación te permite traducir del Español al <Introduce idioma> con el modelo {geminiModel}");
Console.WriteLine("¿Que idioma quieres?");
string selectedLanguage = Console.ReadLine()!;

Console.WriteLine($"Perfecto, has escogido el idioma {selectedLanguage} ¿Es correcto? S/N");
bool rightSelected = false;
do
{
    string input = Console.ReadLine() ?? "N";
    char sORn = input.FirstOrDefault();
    if (char.ToUpper(sORn) != 'S')
    {
        Console.WriteLine("Escoge de nuevo el idioma:");
        selectedLanguage = Console.ReadLine()!;
        Console.WriteLine($"¿Es {selectedLanguage} correcto? S/N");
    }
    else
        rightSelected = true;
}
while (!rightSelected);

Console.WriteLine($"Escribe la API Key de gemini");
string apiKey = Console.ReadLine()!;
IChatClient geminiClient = new GeminiChatClient(new GeminiClientOptions
{
    ApiKey = apiKey,
    ModelId = geminiModel
});

AIAgent translatorAgent = new ChatClientAgent(geminiClient, new ChatClientAgentOptions
{
    Name = "TranslatorAgent",
    ChatOptions = new ChatOptions
    {
        Instructions = $"Eres un traductor experto que traduce el texto del español al {selectedLanguage}"
    }
});

AIAgent qualityAgent = new ChatClientAgent(geminiClient,
    new ChatClientAgentOptions
    {
        Name = "QualityAgent",
        ChatOptions = new ChatOptions
        {
            Instructions = "Eres un revisor de calidad. Revisa la traducción anterior. Si es correcta, no respondas. Si tiene errores, propón una versión mejorada."
        }
    });

AIAgent workflowAgent = AgentWorkflowBuilder.BuildSequential(translatorAgent, qualityAgent).AsAgent();
Console.WriteLine("-----------------------------------");
Console.WriteLine($"Sistema listo. Traduciendo al {selectedLanguage}");
while (true)
{
    Console.WriteLine("Escribe el texto que quieres traducir");
    string text = Console.ReadLine()!;
    Console.ForegroundColor = ConsoleColor.Green;
    AgentResponse response = await workflowAgent.RunAsync(text);
    foreach (var messageAgent in response.Messages)
    {
        if (!string.IsNullOrWhiteSpace(messageAgent.Text))
            Console.WriteLine(messageAgent);
    }
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine("Cierre o pulse Ctrl+C para terminar");
    Console.WriteLine("-----------------------------------");
}