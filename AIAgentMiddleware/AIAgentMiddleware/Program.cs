IChatClient chatClient = new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.2");

PersonTools personTools = new PersonTools();

AIAgent agent = chatClient.AsAIAgent(instructions: "You know people and can change colors of the Console ('change_console_color')",
    tools:
    [
        AIFunctionFactory.Create(personTools.GetPersons,"","Get all the persons you know"),
        AIFunctionFactory.Create(personTools.GetPerson, "get_person", "Get a specific person by name"),
        AIFunctionFactory.Create(PersonTools.ChangeConsoleColor, "change_console_color", "Change the color of the console")
    ]).AsBuilder().Use(MiddlewareComp.Middleware).Build();

AgentSession session = await agent.CreateSessionAsync();

Console.OutputEncoding = Encoding.UTF8;
while(true)
{
    Console.Write("> ");
    string input = Console.ReadLine() ?? "";
    AgentResponse response = await agent.RunAsync(input, session);
    {
        Console.WriteLine(response);
    }

    Output.Separator();
}