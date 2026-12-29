package main

import (
	"context"
	"fmt"
	"log"
	"time"

	pb "gRPCClient02/proto"

	"google.golang.org/grpc"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/credentials/insecure"
	"google.golang.org/grpc/status"
)

func main() {
	serverAddress := "localhost:50052"

	conn, err := grpc.Dial(serverAddress, grpc.WithTransportCredentials(insecure.NewCredentials()))
	if err != nil {
		log.Fatalf("did not connect: %v", err)
	}
	defer conn.Close()

	client := pb.NewCalculatorServiceClient(conn)
	ctx, cancel := context.WithTimeout(context.Background(), time.Second*10)
	defer cancel()

	fmt.Printf("=== Go gRPC Client (gRPCClient02) Connected to %s ===\n\n", serverAddress)

	if r, err := client.Sum(ctx, &pb.BinaryRequest{X: 10.5, Y: 4.5}); err == nil {
		fmt.Printf("sum = %f\n", r.Result)
	} else {
		log.Printf("Sum error: %v", err)
	}

	if r, err := client.Sub(ctx, &pb.BinaryRequest{X: 20, Y: 7.5}); err == nil {
		fmt.Printf("sub = %f\n", r.Result)
	}

	if r, err := client.Mul(ctx, &pb.BinaryRequest{X: 5, Y: 6}); err == nil {
		fmt.Printf("mul = %f\n", r.Result)
	}

	if r, err := client.Div(ctx, &pb.BinaryRequest{X: 15, Y: 3}); err == nil {
		fmt.Printf("div = %f\n", r.Result)
	}

	if r, err := client.Fact(ctx, &pb.FactRequest{X: 6}); err == nil {
		fmt.Printf("fact = %d\n", r.Result)
	}

	fmt.Println("\n--- Testing Exceptions ---")

	_, err = client.Div(ctx, &pb.BinaryRequest{X: 10, Y: 0})
	if err != nil {
		st, ok := status.FromError(err)
		if ok && st.Code() == codes.InvalidArgument {
			fmt.Printf("First Exception: Code = %s, Message = %s\n", st.Code(), st.Message())
		} else {
			log.Printf("Unexpected error: %v", err)
		}
	}

	_, err = client.Fact(ctx, &pb.FactRequest{X: 25})
	if err != nil {
		st, ok := status.FromError(err)
		if ok && st.Code() == codes.OutOfRange {
			fmt.Printf("Second Exception: Code = %s, Message = %s\n", st.Code(), st.Message())
		} else {
			log.Printf("Unexpected error: %v", err)
		}
	}
}
