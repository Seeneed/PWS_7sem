package main

import (
	"bytes"
	"encoding/json"
	"fmt"
	"net/http"
)

type RPCRequest struct {
	Jsonrpc string      `json:"jsonrpc"`
	Method  string      `json:"method"`
	Params  interface{} `json:"params"`
	ID      interface{} `json:"id,omitempty"`
}

type RPCResponse struct {
	Jsonrpc string          `json:"jsonrpc"`
	Result  json.RawMessage `json:"result,omitempty"`
	Error   json.RawMessage `json:"error,omitempty"`
	ID      interface{}     `json:"id"`
}

func sendRequest(url string, payload interface{}) {
	body, _ := json.Marshal(payload)
	resp, err := http.Post(url, "application/json", bytes.NewBuffer(body))
	if err != nil {
		fmt.Printf("HTTP Error: %v\n", err)
		return
	}
	defer resp.Body.Close()

	var buf bytes.Buffer
	buf.ReadFrom(resp.Body)
	fmt.Println("Response:", buf.String())
}

func main() {
	url := "http://localhost:5018/rpc"

	fmt.Println("=== sum ===")
	reqSum := RPCRequest{
		Jsonrpc: "2.0",
		Method:  "sum",
		Params:  []float64{10, 20},
		ID:      1,
	}
	sendRequest(url, reqSum)

	fmt.Println("\n=== sub ===")
	reqSub := RPCRequest{
		Jsonrpc: "2.0",
		Method:  "sub",
		Params:  map[string]float64{"x": 15.5, "y": 5.5},
		ID:      2,
	}
	sendRequest(url, reqSub)

	fmt.Println("\n=== div ===")
	reqDiv := RPCRequest{
		Jsonrpc: "2.0",
		Method:  "div",
		Params:  []float64{10, 0},
		ID:      3,
	}
	sendRequest(url, reqDiv)

	fmt.Println("\n=== fact ===")
	reqFact := RPCRequest{
		Jsonrpc: "2.0",
		Method:  "fact",
		Params:  map[string]int{"x": 5},
		ID:      4,
	}
	sendRequest(url, reqFact)

	fmt.Println("\n=== fact ===")
	reqFactOverflow := RPCRequest{
		Jsonrpc: "2.0",
		Method:  "fact",
		Params:  []int{50},
		ID:      5,
	}
	sendRequest(url, reqFactOverflow)

	fmt.Println("\n=== batch ===")
	batchReq := []RPCRequest{
		{Jsonrpc: "2.0", Method: "mul", Params: []float64{3, 4}, ID: 6},
		{Jsonrpc: "2.0", Method: "fact", Params: []int{4}, ID: 7},
		{Jsonrpc: "2.0", Method: "div", Params: map[string]float64{"x": 100, "y": 4}, ID: 8},
	}
	sendRequest(url, batchReq)
}
