# Quick Start Guide - Phase 2

## ?? Implemented Features

? **Two-Phase Commit (2PC)**: Atomic distributed transactions  
? **Gossip Protocol**: Automatic clock synchronization  
? **Transaction Manager**: State management for 2PC  
? **Client Coordinator**: Two-phase workflow automation

---

## ? 3-Step Quick Start

### Step 1: Build
```bash
dotnet build
```

### Step 2: Start Servers (Terminal 1)
```bash
dotnet run --project CalculatorServer/CalculatorServer.csproj
```

### Step 3: Start Client (Terminal 2)
```bash
dotnet run --project CalculatorClient/CalculatorClient.csproj
```

---

## ?? Try It Out

### Test 1: Normal 2PC Transaction
```
Port: 5101
Mode: 2
Number: 5
Operation: square
```

**Expected Output:**
```
[2PC] Phase 1: PREPARE ?
[2PC] Phase 2: COMMIT ?
? Final Result: 25
```

### Test 2: Failed Transaction
```
Number: -5
Operation: square
```

**Expected Output:**
```
[2PC] Phase 2: ABORT (prepare failed)
? Transaction Failed
```

### Test 3: Watch Gossip
Just wait 10-30 seconds and watch the server console:
```
[Gossip] S1 gossiping to S2...
[Gossip] S2 received gossip from S1
[Gossip] My clock after merge: ...
```

---

## ?? What Changed

### New Files:
1. `TransactionManager.cs` - 2PC state management
2. `GossipService.cs` - Gossip protocol logic
3. `TwoPhaseCommitClient.cs` - Client 2PC coordinator
4. `PHASE2_IMPLEMENTATION.md` - Detailed guide

### Modified Files:
1. `calculator.proto` - Added 2PC & Gossip messages
2. `CalculatorService.cs` - Added Prepare/Commit/Abort/GossipSync
3. `Program.cs` (Server) - Registered new services
4. `Program.cs` (Client) - Added Mode 2 option
5. `README.md` - Updated with Phase 2 info

---

## ?? Key Commands

```bash
# Build
dotnet build

# Clean
dotnet clean

# Run Server
dotnet run --project CalculatorServer/CalculatorServer.csproj

# Run Client
dotnet run --project CalculatorClient/CalculatorClient.csproj
```

---

## ?? Success Checklist

- [ ] Build succeeds without errors
- [ ] 3 servers start (S1, S2, S3)
- [ ] Gossip messages appear in server console
- [ ] Client connects and shows mode selection
- [ ] Mode 2 shows Two-Phase Commit Demo
- [ ] Transaction completes successfully
- [ ] Failed transaction aborts correctly

---

## ?? More Info

- **Detailed Guide**: `PHASE2_IMPLEMENTATION.md`
- **Full README**: `README.md`

---

**You're all set! ??**
