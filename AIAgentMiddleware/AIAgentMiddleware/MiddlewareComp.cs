namespace AIAgentMiddleware;

internal static class MiddlewareComp
{
    internal static async ValueTask<object?> Middleware(AIAgent agent, FunctionInvocationContext context,Func<FunctionInvocationContext,CancellationToken,ValueTask<object?>> next,CancellationToken cancellationToken)
    {
        StringBuilder toolDetails = new();
        toolDetails.Append($"- Tool Call: '{context.Function.Name}'");
        if (context.Arguments.Count > 0)
        {
            toolDetails.Append($" (Args: {string.Join(",", context.Arguments.Select(x => $"[{x.Key} = {x.Value}]"))}");
        }
        Output.Yellow(toolDetails.ToString());
        if (context.Function.Name == "get_person")
        {
            if (context.Arguments.Any(x => x.Value!.ToString()!.Equals("John", StringComparison.CurrentCultureIgnoreCase)))
            {
                throw new Exception("John's data is secret!");
            }

            if (context.Arguments.Any(x => x.Value!.ToString()!.Equals("Ben", StringComparison.CurrentCultureIgnoreCase)))
            {
                return "His favorite color is Orange with a hint of black stripes";
            }
        }

        return await next.Invoke(context, cancellationToken);
    }
}
