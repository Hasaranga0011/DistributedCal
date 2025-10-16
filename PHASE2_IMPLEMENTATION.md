# Phase 2 Implementation - Complete Guide

## ?? What Has Been Implemented

### 1. Two-Phase Commit (2PC)
Distributed transaction protocol ensuring atomic operations across multiple servers.

### 2. Gossip Protocol  
Peer-to-peer clock synchronization for eventual consistency.

---

## ?? Files Created

1. **`CalculatorServer/Services/TransactionManager.cs`** - Transaction state management
2. **`CalculatorServer/Services/GossipService.cs`** - Gossip protocol implementation
3. **`CalculatorClient/TwoPhaseCommitClient.cs`** - Client-side 2PC coordinator

## ?? Files Modified

1. **`CalculatorServer/Protos/calculator.proto`** - Added 2PC and Gossip messages
2. **`CalculatorServer/Services/CalculatorService.cs`** - Added RPC methods
3. **`CalculatorServer/Program.cs`** - Registered new services
4. **`CalculatorClient/Program.cs`** - Added 2PC demo mode

---

## ?? How to Run

### Start Servers
```bash
dotnet run --project CalculatorServer/CalculatorServer.csproj
```

You'll see:
```
Starting three Calculator servers on ports 5101, 5102, and 5103...
Features: Two-Phase Commit & Gossip Protocol enabled
Server S1 started on port 5101
Server S2 started on port 5102
Server S3 started on port 5103
[Gossip] Started gossiping for node S1
[Gossip] Started gossiping for node S2
[Gossip] Started gossiping for node S3
```

### Start Client
```bash
dotnet run --project CalculatorClient/CalculatorClient.csproj
```

---

## ?? Two-Phase Commit Demo

### Step 1: Select Mode
```
=== Distributed Calculator Client ===
Select server port (e.g., 5101, 5102, 5103): 
5101
Select mode:
1. Regular Operations
2. Two-Phase Commit Demo
Choice (1 or 2): 2
```

### Step 2: Run Transaction
```
=== Two-Phase Commit Demo ===
Number (or blank to exit): 5
Operation (square/cube/multiply): square

[2PC] Starting transaction abc-123...
[2PC] Operation: square, Number: 5
[2PC] Phase 1: PREPARE
[2PC] Prepare response: CanCommit=True
[2PC] Vector clock after prepare: S1:5, C5101:3
[2PC] Phase 2: COMMIT
[2PC] Commit response: Committed=True
[2PC] Result: 25
[2PC] Vector clock after commit: S1:6, C5101:3
[2PC] ? Transaction COMMITTED successfully

? Final Result: 25
---
```

### Failed Transaction Example
```
Number: -5
Operation: square

[2PC] Phase 1: PREPARE
[2PC] Prepare response: CanCommit=False
[2PC] Error: Simulated failure during prepare
[2PC] Phase 2: ABORT (prepare failed)
[2PC] Transaction ABORTED: True

? Transaction Failed
```

---

## ?? Gossip Protocol in Action

Watch server console logs (every 10 seconds):

```
[Gossip] S1 gossiping to S2...
[Gossip] Sending clock from S1: S1:5, C5101:3

[Gossip] S2 received gossip from S1
[Gossip] Their clock: S1:5, C5101:3
[Gossip] My clock before: S2:2
[Gossip] My clock after merge: S1:5, S2:2, C5101:3
```

---

## ?? Key Concepts

### Two-Phase Commit Flow
```
Phase 1: PREPARE
- Client asks server: "Can you commit?"
- Server validates and responds YES/NO

Phase 2: COMMIT or ABORT
- If YES: Execute transaction
- If NO: Rollback/Abort
```

### Gossip Protocol Flow
```
Every 10 seconds:
S1 ? picks random server (S2)
S1 ? sends its vector clock to S2
S2 ? merges S1's clock with its own
Result: Eventually all servers converge
```

---

## ?? Testing Scenarios

### Test 1: Normal 2PC
```
Input: 7 ? square
Expected: Result = 49, transaction committed
```

### Test 2: Failed 2PC
```
Input: -5 ? square (negative triggers failure)
Expected: Transaction aborted
```

### Test 3: Random Failure
```
Input: 10 ? square
Expected: 10% chance of failure
```

### Test 4: Gossip Convergence
1. Start all servers
2. Connect to S1, do operations
3. Wait 30 seconds
4. Observe server logs - clocks merge
5. All servers have similar clocks

---

## ?? Architecture

```
CLIENT                  SERVER S1              SERVER S2              SERVER S3
  |                        |                      |                      |
  |--PREPARE(tx_id)------->|                      |                      |
  |<--CanCommit=YES--------|                      |                      |
  |--COMMIT(tx_id)-------->|                      |                      |
  |<--Result=25------------|                      |                      |
  |                        |                      |                      |
  |                    [Gossip Timer]             |                      |
  |                        |--GossipSync--------->|                      |
  |                        |<--Clock--------------|                      |
  |                        |                  [Merge]                    |
  |                        |                      |--GossipSync--------->|
  |                        |                      |<--Clock--------------|
```

---

## ? Success Indicators

### Two-Phase Commit Working
```
? [2PC] Transaction COMMITTED successfully
```

### Gossip Working
```
? [Gossip] My clock after merge: S1:5, S2:2, C5101:3
```

### Vector Clocks Working
```
? Client clock after: S1:6, C5101:3
```

---

## ?? What You Learned

### Two-Phase Commit
- Distributed transaction coordination
- Atomic commits across nodes
- Failure handling with rollback

### Gossip Protocol
- Peer-to-peer information spreading
- Eventual consistency
- Decentralized synchronization

---

## ?? Next Steps

1. Test with multiple clients
2. Observe gossip convergence
3. Simulate failures (stop servers)
4. Experiment with different operations
5. Try multi-server transactions

**Congratulations! Phase 2 is complete!** ??
