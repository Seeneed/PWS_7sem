const path = require('path');
const grpc = require('@grpc/grpc-js');
const protoLoader = require('@grpc/proto-loader');

const PROTO_PATH = path.join(__dirname, 'protos/calculator.proto');

const packageDefinition = protoLoader.loadSync(PROTO_PATH, {
    keepCase: true,
    longs: String,
    enums: String,
    defaults: true,
    oneofs: true
});

const calculatorProto = grpc.loadPackageDefinition(packageDefinition).calculator;

function sum(call, callback) {
    const res = call.request.x + call.request.y;
    callback(null, { result: res });
}

function sub(call, callback) {
    const res = call.request.x - call.request.y;
    callback(null, { result: res });
}

function mul(call, callback) {
    const res = call.request.x * call.request.y;
    callback(null, { result: res });
}

function div(call, callback) {
    if (call.request.y === 0) {
        return callback({
            code: grpc.status.INVALID_ARGUMENT,
            details: "Division by zero is not allowed."
        });
    }
    const res = call.request.x / call.request.y;
    callback(null, { result: res });
}

function fact(call, callback) {
    const x = call.request.x;
    if (x < 0) {
        return callback({
            code: grpc.status.INVALID_ARGUMENT,
            details: "Factorial of negative number is not allowed."
        });
    }

    let result = 1;
    for (let i = 2; i <= x; i++) {
        result *= i;
        if (result > 2147483647 || result < -2147483648) {
            return callback({
                code: grpc.status.OUT_OF_RANGE,
                details: "Factorial result exceeds Int32 capacity."
            });
        }
    }
    callback(null, { result: result });
}

function main() {
    const server = new grpc.Server();
    
    server.addService(calculatorProto.CalculatorService.service, {
        Sum: sum,
        Sub: sub,
        Mul: mul,
        Div: div,
        Fact: fact
    });

    const PORT = '0.0.0.0:50052';
    server.bindAsync(PORT, grpc.ServerCredentials.createInsecure(), (err, port) => {
        if (err) {
            console.error('Failed to bind server:', err);
            return;
        }
        console.log(`Node.js gRPC Server (gRPCServer02) running on ${PORT}`);
        server.start();
    });
}

main()