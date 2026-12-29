using Grpc.Core;
using Grpc.Net.Client;
using gRPCServer01;

internal class Program
{
    private static async Task Main(string[] args)
    {
        string serverAddress = "http://localhost:5190";

        using var channel = GrpcChannel.ForAddress(serverAddress);
        var client = new CalculatorService.CalculatorServiceClient(channel);

        Console.WriteLine("=== gRPC Client Started ===");
        Console.WriteLine($"Connected to server at {serverAddress}\n");

        try
        {
            var sumRes = await client.SumAsync(new BinaryRequest { X = 'a', Y = 4 });
            Console.WriteLine($"sum = {sumRes.Result}");

            var subRes = await client.SubAsync(new BinaryRequest { X = 20.0, Y = 7.5 });
            Console.WriteLine($"sub = {subRes.Result}");

            var mulRes = await client.MulAsync(new BinaryRequest { X = 6.0, Y = 6.0 });
            Console.WriteLine($"mul = {mulRes.Result}");

            var divRes = await client.DivAsync(new BinaryRequest { X = 22.0, Y = 4.0 });
            Console.WriteLine($"div = {divRes.Result}");

            var factRes = await client.FactAsync(new FactRequest { X = 5 });
            Console.WriteLine($"fact = {factRes.Result}");

            Console.WriteLine("\n--- Testing Server Exceptions ---");

            Console.WriteLine("First Exception");
            await client.DivAsync(new BinaryRequest { X = 10.0, Y = 0.0 });
        }
        catch (RpcException ex)
        {
            Console.WriteLine($"StatusCode = {ex.StatusCode}, Message = {ex.Status.Detail}");
        }

        try
        {
            Console.WriteLine("Second Exception");
            await client.FactAsync(new FactRequest { X = 25 });
        }
        catch (RpcException ex)
        {
            Console.WriteLine($"StatusCode = {ex.StatusCode}, Message = {ex.Status.Detail}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}