using Grpc.Core;
using gRPCServer01;

namespace gRPCServer01.Services
{
    public class CalculatorService : gRPCServer01.CalculatorService.CalculatorServiceBase
    {
        public override Task<BinaryResponse> Sum(BinaryRequest request, ServerCallContext context)
        {
            return Task.FromResult(new BinaryResponse { Result = request.X + request.Y });
        }

        public override Task<BinaryResponse> Sub(BinaryRequest request, ServerCallContext context)
        {
            return Task.FromResult(new BinaryResponse { Result = request.X - request.Y });
        }

        public override Task<BinaryResponse> Mul(BinaryRequest request, ServerCallContext context)
        {
            return Task.FromResult(new BinaryResponse { Result = request.X * request.Y });
        }

        public override Task<BinaryResponse> Div(BinaryRequest request, ServerCallContext context)
        {
            if (request.Y == 0)
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Division by zero is not allowed"));
            }
            return Task.FromResult(new BinaryResponse { Result = request.X / request.Y });
        }

        public override Task<FactResponse> Fact(FactRequest request, ServerCallContext context)
        {
            if (request.X < 0)
            {
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Factorial of negative number is not allowed"));
            }

            long result = 1;
            for (int i = 2; i <= request.X; i++)
            {
                try
                {
                    result = checked(result * i);
                }
                catch (OverflowException)
                {
                    throw new RpcException(new Status(StatusCode.OutOfRange, "Factorial result exceeds Int32 capacity"));
                }
            }

            return Task.FromResult(new FactResponse { Result = (int)result });
        }
    }
}