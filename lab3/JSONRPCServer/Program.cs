using System.Text.Json;
using System.Text.Json.Nodes;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapPost("/rpc", async (HttpContext context) =>
{
    using var reader = new StreamReader(context.Request.Body);
    var body = await reader.ReadToEndAsync();

    if (string.IsNullOrWhiteSpace(body))
    {
        return Results.Json(new RpcErrorResponse("2.0", new RpcError(-32700, "Parse error"), null));
    }

    try
    {
        var jsonNode = JsonNode.Parse(body);

        if (jsonNode is JsonArray jsonArray)
        {
            var responses = new List<object>();
            foreach (var item in jsonArray)
            {
                if (item is JsonObject obj)
                {
                    var resp = ProcessRpcRequest(obj);
                    if (resp != null) responses.Add(resp);
                }
            }
            return responses.Count > 0 ? Results.Json(responses) : Results.StatusCode(204);
        }
        else if (jsonNode is JsonObject jsonObject)
        {
            var resp = ProcessRpcRequest(jsonObject);
            return resp != null ? Results.Json(resp) : Results.StatusCode(204);
        }
        else
        {
            return Results.Json(new RpcErrorResponse("2.0", new RpcError(-32600, "Invalid Request"), null));
        }
    }
    catch
    {
        return Results.Json(new RpcErrorResponse("2.0", new RpcError(-32700, "Parse error"), null));
    }
});

object? ProcessRpcRequest(JsonObject req)
{
    var jsonrpc = req["jsonrpc"]?.GetValue<string>();
    var method = req["method"]?.GetValue<string>();
    
    bool hasId = req.ContainsKey("id");
    
    object? id = hasId ? JsonSerializer.Deserialize<object>(req["id"]) : null;

    if (jsonrpc != "2.0" || string.IsNullOrEmpty(method))
    {
        if (!hasId) return null;
        return new RpcErrorResponse("2.0", new RpcError(-32600, "Invalid Request"), id);
    }

    try
    {
        double x = 0, y = 0;
        int xInt = 0;

        switch (method.ToLower())
        {
            case "sum":
                (x, y) = ExtractTwoParams(req["params"]);
                if (!hasId) return null;
                return new RpcSuccessResponse("2.0", x + y, id);

            case "sub":
                (x, y) = ExtractTwoParams(req["params"]);
                if (!hasId) return null;
                return new RpcSuccessResponse("2.0", x - y, id);

            case "mul":
                (x, y) = ExtractTwoParams(req["params"]);
                if (!hasId) return null;
                return new RpcSuccessResponse("2.0", x * y, id);

            case "div":
                (x, y) = ExtractTwoParams(req["params"]);
                if (y == 0)
                {
                    if (!hasId) return null;
                    return new RpcErrorResponse("2.0", new RpcError(-32000, "Division by zero"), id);
                }
                if (!hasId) return null;
                return new RpcSuccessResponse("2.0", x / y, id);

            case "fact":
                xInt = ExtractIntParam(req["params"]);
                if (xInt < 0)
                {
                    if (!hasId) return null;
                    return new RpcErrorResponse("2.0", new RpcError(-32000, "Factorial of negative number"), id);
                }

                long fact = 1;
                for (int i = 2; i <= xInt; i++)
                {
                    try
                    {
                        checked { fact *= i; }
                    }
                    catch (OverflowException)
                    {
                        if (!hasId) return null;
                        return new RpcErrorResponse("2.0", new RpcError(-32001, "Integer overflow"), id);
                    }
                }

                if (fact > int.MaxValue)
                {
                    if (!hasId) return null;
                    return new RpcErrorResponse("2.0", new RpcError(-32001, "Result exceeds int dimension"), id);
                }

                if (!hasId) return null;
                return new RpcSuccessResponse("2.0", (int)fact, id);

            default:
                if (!hasId) return null;
                return new RpcErrorResponse("2.0", new RpcError(-32601, "Method not found"), id);
        }
    }
    catch (Exception ex)
    {
        if (!hasId) return null;
        return new RpcErrorResponse("2.0", new RpcError(-32602, $"Invalid params: {ex.Message}"), id);
    }
}

(double, double) ExtractTwoParams(JsonNode? pNode)
{
    double x = 0, y = 0;

    if (pNode == null) return (0, 0);

    if (pNode is JsonObject obj)
    {
        var xNode = obj["x"] ?? obj["X"];
        var yNode = obj["y"] ?? obj["Y"];
        if (xNode != null) x = xNode.GetValue<double>();
        if (yNode != null) y = yNode.GetValue<double>();
    }
    else if (pNode is JsonArray arr)
    {
        if (arr.Count > 0 && arr[0] != null) x = arr[0]!.GetValue<double>();
        if (arr.Count > 1 && arr[1] != null) y = arr[1]!.GetValue<double>();
    }

    return (x, y);
}

int ExtractIntParam(JsonNode? pNode)
{
    if (pNode == null) return 0;

    if (pNode is JsonObject obj)
    {
        var xNode = obj["x"] ?? obj["X"] ?? obj["n"] ?? obj["N"];
        if (xNode != null) return xNode.GetValue<int>();
    }
    else if (pNode is JsonArray arr)
    {
        if (arr.Count > 0 && arr[0] != null) return arr[0]!.GetValue<int>();
    }
    else if (pNode is JsonValue val)
    {
        return val.GetValue<int>();
    }

    return 0;
}

app.Run();

record RpcSuccessResponse(string jsonrpc, object result, object? id);
record RpcErrorResponse(string jsonrpc, RpcError error, object? id);
record RpcError(int code, string message);