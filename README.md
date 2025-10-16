# Distributed Calculator with gRPC, Vector Clocks, 2PC & Gossip Protocol

A comprehensive distributed calculator system demonstrating core distributed systems concepts including causality tracking, atomic transactions, eventual consistency, load balancing, detailed vector clock visualization, and **modern React web interface**.

## ? Features

### Phase 1 - Core Features ?
- **gRPC Communication**: Efficient client-server communication
- **Vector Clocks**: Causality tracking between distributed components
- **Multiple Server Instances**: Three independent servers (S1, S2, S3) on ports 5101-5103
- **Connection Limiting**: One client per server at a time
- **Error Simulation**: 10% random failures for fault tolerance testing
- **Rollback & Retry**: Automatic state recovery on failures
- **Operations**: Square, Cube, SlowMultiply

### Phase 2 - Advanced Distributed Systems ?
- **Two-Phase Commit (2PC)**: Atomic distributed transactions with Prepare ? Commit/Abort
- **Gossip Protocol**: Peer-to-peer clock synchronization for eventual consistency
- **Transaction Management**: Coordinated multi-server operations
- **Background Sync**: Servers exchange clocks every 10 seconds
- **Least Connections Load Balancing**: Automatic server selection based on load

### Phase 2+ - Visualization & Analysis ?
- **Vector Clock Table Format Demo**: Detailed step-by-step visualization of clock evolution
- **Theoretical Concepts Display**: Shows TICK, MERGE, SEND, ROLLBACK operations
- **Before/After State Tracking**: Complete clock state at each step
- **Perfect for Learning**: Matches theoretical distributed systems tables

### Phase 3 - Modern Web Interface ??
- **React Frontend**: Complete web-based interface for all features
- **REST API**: HTTP endpoints for easy integration
- **Interactive Dashboard**: Visual server selection and metrics
- **Real-time Updates**: Live vector clock and operation tracking
- **Responsive Design**: Works on desktop and mobile browsers

## ??? Project Structure

```
/
??? CalculatorServer/
?   ??? Protos/
?   ?   ??? calculator.proto          # gRPC definitions
?   ??? Services/
?   ?   ??? CalculatorService.cs      # Main service
?   ?   ??? ConnectionLimiter.cs      # Connection management
?   ?   ??? TransactionManager.cs     # 2PC logic
?   ?   ??? GossipService.cs          # Gossip protocol
?   ?   ??? LoadBalancerMetrics.cs    # Load tracking
?   ??? Models/
?   ?   ??? ApiDtos.cs                # REST API models ??
?   ??? Program.cs                    # Server setup + REST API ??
??? CalculatorClient/
?   ??? Program.cs                    # Console client
?   ??? TwoPhaseCommitClient.cs       # 2PC coordinator
?   ??? LeastConnectionsLoadBalancer.cs # Load balancer
?   ??? VectorClockTableDemo.cs       # Table demo
??? calculator-frontend/              # React web app ??
?   ??? src/
?   ?   ??? components/               # React components
?   ?   ??? services/                 # API integration
?   ?   ??? App.js                    # Main app
?   ?   ??? App.css                   # Styles
?   ??? package.json
??? Shared/
?   ??? VectorClock.cs                # Vector clock
??? README.md                         # This file
??? PHASE2_IMPLEMENTATION.md          # Phase 2 guide
??? LOAD_BALANCING_COMPLETE.md        # Load balancing guide
??? VECTOR_CLOCK_TABLE_GUIDE.md       # Table demo guide
??? REACT_FRONTEND_COMPLETE.md        # React setup guide ??
```

## ?? Quick Start

### Option 1: Console Client (Original)

#### 1. Start Servers
```bash
dotnet run --project CalculatorServer/CalculatorServer.csproj
```

#### 2. Start Console Client
```bash
dotnet run --project CalculatorClient/CalculatorClient.csproj
```

### Option 2: React Web Interface ??

#### 1. Start Servers
```bash
dotnet run --project CalculatorServer/CalculatorServer.csproj
```

#### 2. Setup React App (First Time Only)
```bash
npx create-react-app calculator-frontend
cd calculator-frontend
npm install axios
# Copy files from REACT_FRONTEND_COMPLETE.md
```

#### 3. Start React Frontend
```bash
cd calculator-frontend
npm start
```

Open browser at `http://localhost:3000`

---

## ?? Operation Modes

### Console Client Modes:
```
1. Regular Operations         ? Basic calculator
2. Two-Phase Commit Demo      ? Distributed transactions
3. Show Server Metrics        ? Load statistics
4. Vector Clock Table Demo    ? Detailed clock visualization
```

### React Web Interface Modes: ??
- **Regular Operations**: Interactive calculator with real-time vector clock updates
- **Two-Phase Commit**: Visual transaction log with prepare/commit/abort phases
- **Vector Clock Table**: Dynamic table showing clock evolution step-by-step
- **Server Metrics**: Live dashboard with auto-refresh, connection counts, health status

---

## ?? Key Concepts Demonstrated

### Vector Clocks
- **TICK**: Increment own counter on local events
- **MERGE**: Take max() of each component when receiving messages
- **SEND**: Attach current clock to outgoing messages
- **ROLLBACK**: Restore previous state on failures

### Two-Phase Commit
- **Phase 1 (Prepare)**: Validate if operation can succeed
- **Phase 2 (Commit/Abort)**: Execute or rollback
- **Use Case**: Bank transactions, distributed databases
- **Guarantee**: All-or-nothing atomicity

### Gossip Protocol
- **Mechanism**: Periodic peer-to-peer clock exchange
- **Frequency**: Every 10 seconds
- **Use Case**: Distributed caches, service discovery
- **Guarantee**: Eventual consistency

### Load Balancing
- **Strategy**: Least Connections
- **Selection**: Route to server with fewest active clients
- **Health Checks**: Real-time server availability
- **Failover**: Automatic routing to healthy servers

---

## ?? Documentation

- **README.md** (this file): Project overview
- **PHASE2_IMPLEMENTATION.md**: Detailed 2PC & Gossip guide
- **LOAD_BALANCING_COMPLETE.md**: Load balancing implementation
- **VECTOR_CLOCK_TABLE_GUIDE.md**: Table format demo guide
- **REACT_FRONTEND_COMPLETE.md**: Complete React setup guide ??

---

## ?? Testing Scenarios

### Test Vector Clock Evolution (Mode 4 / React Table View)
```
Input: 5 ? square ? 3 ? cube
Output: Complete tables showing clock evolution
```

### Test Load Balancing (React Auto-Select)
```
Click "Auto (Load Balancing)" ? "Select Best Server"
Automatically connects to server with least connections
```

### Test 2PC Transaction (Console Mode 2 / React 2PC View)
```
Input: 7 ? square
Output: Prepare ? Commit ? Result=49
```

### Test React Real-time Metrics
```
Open React app ? Click "Server Metrics"
Watch auto-refresh every 5 seconds
```

---

## ??? Technologies

- **.NET 9**: Backend server framework
- **gRPC** (Grpc.AspNetCore 2.71.0): High-performance RPC
- **Protocol Buffers**: Efficient serialization
- **C# 13.0**: Server and console client
- **React 18**: Modern web frontend ??
- **Axios**: HTTP client for API calls ??
- **CSS3**: Responsive styling ??

---

## ?? Learning Outcomes

After completing this project, you understand:
- ? Distributed transaction coordination (2PC)
- ? Eventual consistency (Gossip)
- ? Causality tracking (Vector Clocks)
- ? Load balancing algorithms (Least Connections)
- ? Fault tolerance (Rollback & Retry)
- ? gRPC service design
- ? Vector clock visualization
- ? **REST API design** ??
- ? **React frontend development** ??
- ? **Full-stack distributed systems** ??

---

## ?? Perfect for Demonstrations

### Console Client
- ?? Assignment demonstrations
- ?? Understanding theory
- ????? Teaching concepts
- ?? Matching theoretical tables

### React Web Interface ??
- ?? Professional presentations
- ?? Accessible from any browser
- ?? Visual dashboards
- ?? Modern, interactive UI
- ?? Multi-user demonstrations

---

## ?? Future Enhancements

- [ ] Leader Election (Raft)
- [ ] CAP Theorem demonstration
- [ ] Lamport Clocks
- [ ] Enhanced web dashboard with charts
- [ ] Network partition simulation
- [ ] Mobile app (React Native)

---

## ?? License

Educational project for distributed systems learning.

---

**Built with ?? for learning distributed systems concepts**

?? **Complete Distributed System with Console & Web Interface!**
