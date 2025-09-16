# Real-Time User Activity Tracking - Usage Guide

## Overview
Your EMS dispatch system now has full real-time user activity tracking! Here's how to use it:

## 🚀 What's Been Implemented

### Backend (ASP.NET Core)
1. **UserSession Model** - Tracks user login/logout times, last activity, status, device info
2. **UserSessionService** - Manages sessions, heartbeats, active user queries
3. **UserSessionController** - API endpoints for session management
4. **Automatic Session Creation** - When users log in, sessions are automatically created

### Frontend (React Native)
1. **Enhanced AuthContext** - Now includes session tracking and active user management
2. **Automatic Heartbeat** - Sends heartbeat every 30 seconds when logged in
3. **Active Users Tracking** - Automatically refreshes active users list every minute
4. **ActiveUsersComponent** - Beautiful UI component to display active users

## 🎯 API Endpoints Available

```
POST /api/UserSession/heartbeat
GET  /api/UserSession/active-users
GET  /api/UserSession/activity-stats
GET  /api/UserSession/my-sessions
POST /api/UserSession/logout
POST /api/UserSession/cleanup-expired (Admin only)
```

## 💻 Frontend Usage

### 1. Basic Usage in Any Component
```typescript
import { useContext } from 'react';
import { AuthContext } from '@/contexts/AuthContext';

export default function MyComponent() {
  const { 
    activeUsers, 
    userCount, 
    isHeartbeatActive,
    refreshActiveUsers 
  } = useContext(AuthContext);

  return (
    <View>
      <Text>Active Users: {userCount}</Text>
      <Text>Heartbeat: {isHeartbeatActive ? '✅ Active' : '❌ Inactive'}</Text>
      
      {activeUsers.map(user => (
        <View key={user.userId}>
          <Text>{user.fullName} ({user.status})</Text>
          <Text>Roles: {user.roles.join(', ')}</Text>
        </View>
      ))}
    </View>
  );
}
```

### 2. Using the ActiveUsersComponent
```typescript
import ActiveUsersComponent from '@/components/ActiveUsersComponent';

export default function AdminDashboard() {
  return (
    <View style={{ flex: 1 }}>
      <ActiveUsersComponent />
    </View>
  );
}
```

## 🔄 How It Works

### When a User Logs In:
1. ✅ AuthService creates a UserSession record in the database
2. ✅ Frontend starts sending heartbeat every 30 seconds
3. ✅ Frontend starts refreshing active users list every minute
4. ✅ User appears in active users list immediately

### Real-Time Updates:
- **Heartbeat**: Every 30 seconds updates `LastActivity` timestamp
- **Active Users Refresh**: Every minute fetches latest active users
- **Status Tracking**: Shows Active, Idle, or Offline based on last activity
- **Role-Based Display**: Different colors for Admin, Dispatcher, EmsOperator, Driver

### When a User Logs Out:
1. ✅ Calls logout endpoint to end session in database
2. ✅ Stops heartbeat and active users refresh
3. ✅ Clears local state
4. ✅ User disappears from active users list

## 🎨 UI Features

### ActiveUsersComponent includes:
- **Real-time status indicators** (green dot for active, yellow for idle)
- **Role-based color coding** (Admin=red, Dispatcher=blue, EmsOperator=green, Driver=purple)
- **Activity statistics** (count by role type)
- **Pull-to-refresh** functionality
- **Time since last activity** display
- **Device information** when available
- **Beautiful card-based layout**

## 📊 Activity Stats

The system tracks:
- Total active users
- Active admins count
- Active dispatchers count
- Active EMS operators count
- Active drivers count

## 🔧 Configuration

### Session Timeout:
- Users are considered **inactive** after 30 minutes of no heartbeat
- Sessions are marked **expired** after 24 hours and cleaned up
- Admins can manually cleanup expired sessions

### Heartbeat Frequency:
- Frontend sends heartbeat every 30 seconds
- Active users list refreshes every minute
- Both intervals can be adjusted in AuthContext.tsx

## 🚨 Example Implementation

To see active users in your main dashboard, add this to your home screen:

```typescript
// In your main tab screen (e.g., index.tsx)
import { useContext } from 'react';
import { AuthContext } from '@/contexts/AuthContext';

export default function HomeScreen() {
  const { userCount, isHeartbeatActive } = useContext(AuthContext);
  
  return (
    <View>
      {/* Your existing content */}
      
      {/* Add this status bar */}
      <View style={styles.statusBar}>
        <Text>👥 {userCount} users online</Text>
        <Text>{isHeartbeatActive ? '🟢' : '🔴'} Connection</Text>
      </View>
      
      {/* To show full active users list */}
      <ActiveUsersComponent />
    </View>
  );
}
```

## 🎉 Benefits

1. **Real-Time Awareness** - See who's currently using the system
2. **Better Coordination** - Dispatchers can see available operators
3. **System Monitoring** - Track usage patterns and peak times
4. **Role Management** - Quickly identify who's online by role
5. **Activity Tracking** - Monitor user engagement and session duration

Your EMS dispatch system now has enterprise-level user activity tracking! 🚀