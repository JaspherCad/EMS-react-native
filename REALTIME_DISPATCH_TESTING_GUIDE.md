# Real-Time Dispatch System Testing Guide

## ✅ Implementation Status

### Backend Components (ASP.NET Core)
- **DispatchesHub.cs**: SignalR hub for real-time dispatch updates
- **DispatchService.cs**: Enhanced with SignalR broadcasting 
- **Program.cs**: Hub endpoints registered at `/hubs/dispatches`
- **Server Status**: ✅ Running on `http://0.0.0.0:5194`

### Frontend Components (React Native)
- **DispatchSignalRService.ts**: SignalR client service for dispatches
- **DispatcherScreen.tsx**: Dispatcher role component with real-time dispatch management
- **DriverScreen.tsx**: Driver role component with mission view
- **index.tsx**: Role-based conditional rendering

## 🔧 Testing Steps

### 1. Backend API Testing

#### Test SignalR Hub Connection
```http
# Test if hub is accessible
GET http://localhost:5194/hubs/dispatches
```

#### Test Dispatch CRUD with SignalR Broadcasting
```http
# Create new dispatch (triggers real-time broadcast)
POST http://localhost:5194/api/Dispatch
Content-Type: application/json
Authorization: Bearer YOUR_JWT_TOKEN

{
  "emergencyLatitude": 14.6042,
  "emergencyLongitude": 121.0022,
  "patientId": 1,
  "severity": "Critical",
  "condition": "Heart Attack",
  "hospitalId": 1
}

# Update dispatch status (triggers real-time broadcast)  
PUT http://localhost:5194/api/Dispatch/STATUS_UPDATE/{dispatchId}
Content-Type: application/json
Authorization: Bearer YOUR_JWT_TOKEN

{
  "status": "EnRoute",
  "driverCurrentLatitude": 14.6050,
  "driverCurrentLongitude": 121.0030
}
```

### 2. Frontend Testing

#### User Authentication & Role Detection
1. **Login as Dispatcher**:
   - Email: `dispatcher1@ems.com`
   - Password: `Dispatcher123!`
   - Expected: See DispatcherScreen with dispatch management

2. **Login as Driver**:
   - Email: `driver1@ems.com`  
   - Password: `Driver123!`
   - Expected: See DriverScreen with mission view

#### Real-Time Dispatch Features

**For Dispatcher Role:**
- ✅ View real-time dispatch list
- ✅ Create new dispatches (broadcasts to all connected users)
- ✅ Update dispatch status (broadcasts status changes)
- ✅ Interactive map with dispatch locations
- ✅ "Select Dispatch to Display" picker with live updates

**For Driver Role:**
- ✅ View assigned missions
- ✅ Update driver status and location
- ✅ Navigation route display
- ✅ Real-time mission updates

### 3. SignalR Connection Testing

#### Connection Events to Monitor:
```typescript
// In browser console or React Native debugger
// Check DispatchSignalRService connections:

// 1. Connection established
console.log('SignalR Connected to Dispatches Hub');

// 2. Receiving dispatch list updates
console.log('Dispatch List Updated:', dispatches);

// 3. Receiving new dispatch notifications
console.log('New Dispatch Created:', dispatch);

// 4. Receiving status updates
console.log('Dispatch Status Updated:', { dispatchId, status, location });
```

## 🧪 End-to-End Testing Scenarios

### Scenario 1: New Dispatch Creation
1. **Dispatcher** creates new dispatch via DispatcherScreen
2. **All connected users** receive real-time update
3. **Driver** sees new mission in DriverScreen
4. **Dispatch list** updates automatically in "Select Dispatch to Display"

### Scenario 2: Status Updates
1. **Driver** updates location/status in DriverScreen
2. **Dispatcher** sees real-time status change
3. **Map updates** show new driver location
4. **Status tracking** reflects current dispatch state

### Scenario 3: Multi-User Real-Time Sync
1. Open multiple browser tabs/devices
2. Login with different roles (Dispatcher/Driver)
3. Create/update dispatches from one tab
4. Verify all tabs receive instant updates

## 🔍 Debugging Tips

### Backend Debugging
```bash
# Check server logs for SignalR connections
dotnet run --verbosity detailed

# Monitor SignalR hub connections
# Look for: "OnConnectedAsync: User {userId} joined group {roleGroup}"
```

### Frontend Debugging
```typescript
// Enable SignalR detailed logging
const connection = new HubConnectionBuilder()
  .withUrl('http://localhost:5194/hubs/dispatches')
  .configureLogging(LogLevel.Debug) // Add this line
  .build();
```

### Common Issues & Solutions

1. **SignalR Connection Failed**:
   - Verify server is running on correct port
   - Check CORS policy allows frontend origin
   - Ensure JWT token is valid and included in headers

2. **Real-time Updates Not Received**:
   - Check browser network tab for WebSocket connection
   - Verify user is in correct SignalR group (Dispatcher/Driver)
   - Check console for SignalR error messages

3. **Role-based Components Not Loading**:
   - Verify JWT token contains correct role claims
   - Check AuthContext getUserRole() function
   - Ensure conditional rendering logic in index.tsx

## 📊 Expected Results

### Successful Implementation Indicators:
- ✅ SignalR connections established on login
- ✅ Real-time dispatch list updates
- ✅ Instant status change notifications
- ✅ Role-appropriate UI components rendered
- ✅ Map updates reflect real-time data
- ✅ Multi-user synchronization working

### Performance Metrics:
- Real-time update latency: < 500ms
- SignalR reconnection: Automatic on connection loss
- Memory usage: Stable during extended use
- Battery impact: Minimal for mobile devices

## 🚀 Next Steps After Testing

1. **Performance Optimization**:
   - Implement message throttling for high-frequency updates
   - Add connection pooling for multiple SignalR services
   - Optimize database queries for real-time data

2. **Enhanced Features**:
   - Add audio/visual notifications for critical dispatches
   - Implement geofencing for automatic status updates
   - Add offline support with sync on reconnection

3. **Production Deployment**:
   - Configure SignalR scaling with Redis backplane
   - Set up monitoring for SignalR connection health
   - Implement rate limiting for dispatch creation

---

**Current System Status**: 
- ✅ Backend: ASP.NET server running on port 5194
- 🔄 Frontend: Expo development server starting
- ✅ Database: Connected with 29 dispatches across 6 EMS bases
- ✅ SignalR Hubs: DispatchesHub and UserActivityHub registered

**Ready for Testing**: The complete real-time dispatch system with role-based UI is now implemented and ready for end-to-end testing!