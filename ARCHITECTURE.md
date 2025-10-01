# iPalmsAccess Platform Architecture

## 🏗️ System Architecture Overview

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                         iPalmsAccess Platform                              │
│                        Modern Microservices Architecture                    │
└─────────────────────────────────────────────────────────────────────────────┘

                                    👥 Client Layer
                               ┌─────────────────────┐
                               │     Client App      │
                               │  (Web/Mobile App)   │
                               │   User Interface    │
                               └──────────┬──────────┘
                                          │ HTTP/HTTPS
                                          ▼
                             🔄 Load Balancer/Proxy Layer
                        ┌─────────────────────────────────┐
                        │    IIS + ARR (Port 5000)       │
                        │   • Traffic Distribution        │
                        │   • SSL/TLS Termination        │
                        │   • Health Check Routing       │
                        └─────────────┬───────────────────┘
                                      │
                                      ▼
                            🚪 API Gateway Layer (Ocelot)
        ┌─────────────────────────────────────────────────────────────────────┐
        │                     API Gateway (Port 5000)                         │
        │                    Central Request Router                           │
        │                                                                     │
        │  ┌─────────────────┐              ┌─────────────────┐              │
        │  │  🔵 Blue Service │              │ 🟢 Green Service │              │
        │  │   (Port 5001)    │              │   (Port 5002)    │              │
        │  │  Active/Standby  │              │  Active/Standby  │              │
        │  └─────────────────┘              └─────────────────┘              │
        │                                                                     │
        │  Features:                                                          │
        │  • 🔀 Request Routing & Load Balancing                             │
        │  • 🔐 Authentication Gateway                                        │
        │  • 📊 API Aggregation & Composition                                │
        │  • 🚦 Rate Limiting & Throttling                                   │
        │  • 📝 Request/Response Transformation                               │
        └─────────────────┬───────────────────────────────────────────────────┘
                          │
                          ▼
                    🔌 Microservices Layer
              ┌─────────────┴─────────────┐
              │                           │
              ▼                           ▼
    ┌─────────────────────┐     ┌─────────────────────┐
    │   🔐 AuthService     │     │  🔮 Future Services  │
    │    (Port 5100)      │     │    (Port 51XX)      │
    │                     │     │                     │
    │  ┌─────────────────┐│     │  ┌─────────────────┐│
    │  │  🔵 Blue Service ││     │  │  🔵 Blue Service ││
    │  │   (Port 5003)    ││     │  │   (Port 52XX)    ││
    │  └─────────────────┘│     │  └─────────────────┘│
    │                     │     │                     │
    │  ┌─────────────────┐│     │  ┌─────────────────┐│
    │  │ 🟢 Green Service ││     │  │ 🟢 Green Service ││
    │  │   (Port 5004)    ││     │  │   (Port 53XX)    ││
    │  └─────────────────┘│     │  └─────────────────┘│
    │                     │     │                     │
    │  Services:          │     │  Future Services:   │
    │  • 👤 User Management│     │  • 📧 Notifications  │
    │  • 🔑 Authentication │     │  • 📊 Reporting      │
    │  • 🛡️ Authorization  │     │  • 📁 File Management│
    │  • 🔒 JWT Tokens     │     │  • 🔗 Integrations   │
    │  • 👥 RBAC          │     │  • 📱 Mobile APIs    │
    └─────────────────────┘     └─────────────────────┘
              │                           │
              └─────────────┬─────────────┘
                            │
                            ▼
                     🗃️ Database Layer
                  ┌─────────────────────┐
                  │   SQL Server        │
                  │  (10.99.14.89)      │
                  │                     │
                  │  Data Management:   │
                  │  • 👤 User Profiles  │
                  │  • 🔐 Authentication │
                  │  • 📊 Application Data│
                  │  • 📋 Audit Logs     │
                  │  • ⚙️ Configuration  │
                  │  • 🔄 Transaction Logs│
                  └─────────────────────┘
```

## 🔄 Blue/Green Deployment Strategy

### 🎯 Deployment Flow

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                       Blue/Green Deployment Process                         │
└─────────────────────────────────────────────────────────────────────────────┘

    Step 1: Detection           Step 2: Deployment        Step 3: Health Check
   ┌─────────────────┐         ┌─────────────────┐       ┌─────────────────┐
   │  🔍 Detect       │         │  📦 Deploy to    │       │  🏥 Multi-Point  │
   │  Active Service  │   →     │  Inactive Service│  →    │  Health Check   │
   │  (Blue/Green)    │         │  (Green/Blue)    │       │  Verification   │
   └─────────────────┘         └─────────────────┘       └─────────────────┘
            │                           │                           │
            ▼                           ▼                           ▼
   ┌─────────────────┐         ┌─────────────────┐       ┌─────────────────┐
   │  Current State:  │         │  Deploy Process: │       │  Health Checks: │
   │  • Blue: Active  │         │  • Build & Compile│       │  • /health      │
   │  • Green: Standby│         │  • Copy Files    │       │  • /health/ready│
   │  • Traffic: Blue │         │  • Update Config │       │  • /health/live │
   └─────────────────┘         └─────────────────┘       └─────────────────┘

    Step 4: Switch Traffic      Step 5: Verification      Step 6: Cleanup
   ┌─────────────────┐         ┌─────────────────┐       ┌─────────────────┐
   │  🔄 Update IIS   │         │  ✅ Verify Proxy │       │  🛑 Stop Old     │
   │  Proxy Rules     │   →     │  Health & Routes │  →    │  Service Version │
   │  (Blue→Green)    │         │  Integration Test│       │  (Blue→Standby)  │
   └─────────────────┘         └─────────────────┘       └─────────────────┘
            │                           │                           │
            ▼                           ▼                           ▼
   ┌─────────────────┐         ┌─────────────────┐       ┌─────────────────┐
   │  New State:      │         │  Verification:   │       │  Final State:    │
   │  • Blue: Standby │         │  • Proxy responds│       │  • Green: Active │
   │  • Green: Active │         │  • Routes work   │       │  • Blue: Stopped │
   │  • Traffic: Green│         │  • APIs respond  │       │  • Zero Downtime │
   └─────────────────┘         └─────────────────┘       └─────────────────┘
```

### 🎁 Benefits

| Benefit | Description | Implementation |
|---------|-------------|----------------|
| ✅ **Zero Downtime** | Seamless deployments without service interruption | IIS proxy switching |
| ✅ **Instant Rollback** | Immediate revert to previous version | Switch proxy rules back |
| ✅ **Safe Testing** | Test in production environment before going live | Deploy to inactive service first |
| ✅ **Risk Mitigation** | Minimal risk to live traffic | Gradual traffic switching |
| ✅ **Parallel Environments** | Run both versions simultaneously | Blue/Green service instances |

## 📊 Port Configuration

### 🔌 Service Ports

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                             Port Allocation                                 │
└─────────────────────────────────────────────────────────────────────────────┘

    Client Entry Points              Blue Services              Green Services
   ┌─────────────────┐              ┌─────────────────┐       ┌─────────────────┐
   │  🌐 Port 5000   │              │  🔵 Port 5001    │       │  🟢 Port 5002    │
   │  Load Balancer   │              │  API Gateway     │       │  API Gateway     │
   │  (Client Access) │              │  (Blue Instance) │       │  (Green Instance)│
   └─────────────────┘              └─────────────────┘       └─────────────────┘
   
   ┌─────────────────┐              ┌─────────────────┐       ┌─────────────────┐
   │  🔐 Port 5100    │              │  🔵 Port 5003    │       │  🟢 Port 5004    │
   │  AuthService     │              │  AuthService     │       │  AuthService     │
   │  (Internal API)  │              │  (Blue Instance) │       │  (Green Instance)│
   └─────────────────┘              └─────────────────┘       └─────────────────┘

   Future Services                   Future Blue Services      Future Green Services
   ┌─────────────────┐              ┌─────────────────┐       ┌─────────────────┐
   │  🔮 Port 51XX    │              │  🔵 Port 52XX    │       │  🟢 Port 53XX    │
   │  User Service    │              │  User Service    │       │  User Service    │
   │  Report Service  │              │  Report Service  │       │  Report Service  │
   │  File Service    │              │  File Service    │       │  File Service    │
   │  (Internal APIs) │              │  (Blue Instances)│       │  (Green Instances)│
   └─────────────────┘              └─────────────────┘       └─────────────────┘
```

### 🔄 Request Flow

```
Client Request → Port 5000 (Load Balancer) → Port 5000 (API Gateway) → Port 5100 (AuthService) → Database
      ↓                ↓                           ↓                         ↓
   HTTP/HTTPS     IIS + ARR Proxy           Ocelot Routing         Internal Service Call
```

## 🛠️ Technology Stack

### 🔧 Core Components

| Layer | Technology | Purpose | Key Features |
|-------|------------|---------|--------------|
| **Frontend** | Web/Mobile Apps | User Interface | React/Angular/Mobile |
| **Load Balancer** | IIS + ARR | Traffic Distribution | SSL termination, Health checks |
| **API Gateway** | ASP.NET Core + Ocelot | Request Routing | Authentication, Rate limiting |
| **Microservices** | ASP.NET Core + EF | Business Logic | JWT auth, RBAC, Data access |
| **Database** | SQL Server | Data Persistence | User data, Application data |
| **Service Management** | NSSM | Windows Services | Service lifecycle management |
| **Deployment** | GitHub Actions | CI/CD Pipeline | Automated Blue/Green deployment |

### 🔐 Security Features

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                            Security Architecture                            │
└─────────────────────────────────────────────────────────────────────────────┘

    Authentication Flow                   Authorization Flow
   ┌─────────────────┐                 ┌─────────────────┐
   │  1. User Login   │                 │  1. Token Valid? │
   │  2. Validate     │                 │  2. Check Roles  │
   │  3. Generate JWT │                 │  3. Check Perms  │
   │  4. Return Token │                 │  4. Allow/Deny   │
   └─────────────────┘                 └─────────────────┘
```

## 🚀 Deployment Pipeline

### 📋 GitHub Actions Workflow

```yaml
Trigger: Push to service folder
   ↓
Build & Test
   ↓
Detect Active Service (Blue/Green)
   ↓
Deploy to Inactive Service
   ↓
Health Check Verification
   ↓
Switch Traffic (IIS Proxy Update)
   ↓
Verify Deployment Success
   ↓
Stop Previous Version
   ↓
Deployment Complete ✅
```

### 🏥 Health Check Endpoints

| Service | Endpoint | Purpose |
|---------|----------|---------|
| **AuthService** | `/api/auth/health` | Basic health status |
| **AuthService** | `/api/auth/health/detailed` | Detailed service metrics |
| **AuthService** | `/api/auth/health/readiness` | Deployment readiness |
| **AuthService** | `/api/auth/health/liveness` | Service liveness |
| **API Gateway** | `/health` | Gateway health |
| **API Gateway** | `/health/detailed` | Gateway detailed status |

---

## 📈 Monitoring & Observability

### 📊 Key Metrics

- **Response Times**: API endpoint performance
- **Error Rates**: 4xx/5xx error tracking
- **Database Performance**: Query execution times
- **Memory Usage**: Service resource consumption
- **CPU Usage**: System performance monitoring
- **Deployment Success Rate**: Blue/Green deployment metrics

### 🔍 Logging Strategy

- **Structured Logging**: JSON format with correlation IDs
- **Centralized Logs**: Application Insights integration
- **Error Tracking**: Exception monitoring and alerting
- **Audit Logs**: Security and compliance tracking

---

*This architecture enables zero-downtime deployments, scalable microservices, and robust security for the iPalmsAccess platform.*
