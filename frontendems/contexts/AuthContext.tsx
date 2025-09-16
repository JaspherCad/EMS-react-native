import React, { createContext, useContext, useState, useEffect, ReactNode, useRef } from 'react';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { login, sendHeartbeat, getActiveUsers, logoutSession } from '@/apiCalls/api';
import { jwtDecode } from "jwt-decode";
import { AxiosResponse } from 'axios';
import signalRService from '@/services/SignalRService';


type AuthState = {
  id: string;
  username: string;
  signedIn: boolean;
};

type ActiveUser = {
  userId: string;
  email: string;
  fullName: string;
  status?: string;
  loginTime: string;
  lastActivity: string;
  deviceInfo?: string;
  minutesActive: number;
  roles?: string[];
};

type AuthContextType = {
  authState: AuthState;
  activeUsers: ActiveUser[];
  userCount: number;
  isSignalRConnected: boolean;
  signalRConnectionState: string;
  loginUser: (Email: string, Password: string) => Promise<AxiosResponse | undefined>;
  logoutUser: () => Promise<void>;
  refreshActiveUsers: () => Promise<void>;
  updateUserStatus: (status: 'Active' | 'Idle' | 'Busy') => Promise<void>;
};



export const AuthContext = createContext<AuthContextType>({
  authState: { id: "", username: "", signedIn: false },
  activeUsers: [],
  userCount: 0,
  isSignalRConnected: false,
  signalRConnectionState: 'Disconnected',
  loginUser: async () => undefined,
  logoutUser: async () => {},
  refreshActiveUsers: async () => {},
  updateUserStatus: async () => {}
});

//later in actual screens we do
//   const { signIn } = React.useContext(AuthContext);





// create context
// create provider who return the created context with {children} and value={{}}



// auth provider will encapsulate the main app... THIS IS WHAT WE EXPORT ON MAIN APP!!
export function AuthProvider({ children }: { children: ReactNode }) {
  //state
  const [authState, setAuthState] = useState({ id: "", username: "", signedIn: false });
  const [activeUsers, setActiveUsers] = useState<ActiveUser[]>([]);
  const [userCount, setUserCount] = useState(0);
  const [isSignalRConnected, setIsSignalRConnected] = useState(false);
  const [signalRConnectionState, setSignalRConnectionState] = useState('Disconnected');
  const [currentUserEmail, setCurrentUserEmail] = useState('');
  const [currentUserMobilePhone, setCurrentUserMobilePhone] = useState("000-000-0000");
  const [currentUserId, setCurrentUserId] = useState('Guest User');
  const [currentUserRole, setCurrentUserRole] = useState('guest');
  
  const connectionCheckIntervalRef = useRef<number | null>(null);

  //use usestate to check the authState on startup of app
  useEffect(() => {
    const checkAuthState = async () => {
      const token = await AsyncStorage.getItem('authToken');
      if (token) {
        // If token exists, decode it and set auth state
        const decodedToken = jwtDecode(token);
        console.log("Decoded token:", decodedToken);


        setAuthState({
          id: (decodedToken as any)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || "Guest User", // Use standard 'sub' claim for user ID
          username: (decodedToken as any)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] || "",
          signedIn: true // Critical fix!
        });

        setCurrentUserEmail((decodedToken as any)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] || "");
        setCurrentUserId((decodedToken as any)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || "Guest User");
        setCurrentUserMobilePhone((decodedToken as any)["http://schzemas.xmlsoap.org/ws/2005/05/identity/claims/mobilephone"] || "000-000-0000");
        setCurrentUserRole((decodedToken as any)["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || "guest");
      }
    };
    checkAuthState();
  }, []);

  const loginUser = async (Email: string, Password: string) => {
    // Perform login logic here
    try {
      // api call
      console.log("Attempting login with:", Email, Password);
      const response = await login({ Email, Password });
      console.log("Login response status:", response);
      // if success, set auth state


      if (response.status === 200 || response.status === 201) {
        const decodedToken = jwtDecode(response.data.token);
        console.log("Decoded token:", decodedToken);

        setAuthState({
          id: (decodedToken as any)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || "Guest User", // Use standard 'sub' claim for user ID
          username: (decodedToken as any)["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress"] || "",
          signedIn: true // Critical fix!
        });

        // also SET the async storage for jwt token
        await AsyncStorage.setItem('authToken', response.data.token);
        //          so behind the scene in apicall.ts we have interceptor.request to use JWT
      }
      return response;
    } catch (error: any) {
      console.error(error?.message ? String(error?.message) : "Unknown error");
      if (error.response && error.response.data) {
        // This is your structured error response from the backend
        console.error("Login failed:", error.response.data.message);
        console.error("Errors:", error.response.data.errors);
        throw error;
        
      } else {
        // Network or other error
        console.error("Network error:", error.message);
        throw error;
      }
    }
  }

  // Setup SignalR event handlers
  const setupSignalRHandlers = () => {
    signalRService.onUserConnected = (user) => {
      console.log('SignalR: User connected', user);
      // The user list will be updated via GetConnectedUsers call
    };

    signalRService.onUserDisconnected = (user) => {
      console.log('SignalR: User disconnected', user);
      // The user list will be updated via GetConnectedUsers call
    };

    signalRService.onUserStatusChanged = (user) => {
      console.log('SignalR: User status changed', user);
      // Update the specific user in the list
      setActiveUsers(prev => 
        prev.map(u => u.userId === user.UserId 
          ? { ...u, status: user.Status || 'Active' }
          : u
        )
      );
    };

    signalRService.onUserCountUpdated = (data) => {
      console.log('SignalR: User count updated', data);
      setUserCount(data.count);
    };

    signalRService.onConnectedUsersList = (users) => {
      console.log('SignalR: Connected users list', users);
      const mappedUsers = users.map((user: any) => ({
        userId: user.UserId,
        email: user.Email,
        fullName: user.FullName,
        status: user.Status || 'Active',
        loginTime: user.LoginTime,
        lastActivity: user.LastActivity,
        roles: user.Roles || [],
        minutesActive: Math.floor((new Date().getTime() - new Date(user.LoginTime).getTime()) / 60000)
      }));
      setActiveUsers(mappedUsers);
      setUserCount(mappedUsers.length);
    };
  };

  // Connect to SignalR
  const connectSignalR = async () => {
    try {
      setupSignalRHandlers();
      const success = await signalRService.connect();
      setIsSignalRConnected(success);
      setSignalRConnectionState(signalRService.getConnectionState());
      
      if (success) {
        // Get initial connected users list
        await signalRService.getConnectedUsers();
      }
      
      return success;
    } catch (error) {
      console.error('Failed to connect to SignalR:', error);
      return false;
    }
  };

  // Disconnect from SignalR
  const disconnectSignalR = async () => {
    await signalRService.disconnect();
    setIsSignalRConnected(false);
    setSignalRConnectionState('Disconnected');
    setActiveUsers([]);
    setUserCount(0);
  };

  // Monitor connection state
  const startConnectionStateMonitoring = () => {
    if (connectionCheckIntervalRef.current) return;
    
    connectionCheckIntervalRef.current = setInterval(() => {
      const isConnected = signalRService.isConnected();
      const state = signalRService.getConnectionState();
      
      setIsSignalRConnected(isConnected);
      setSignalRConnectionState(state);
      
      // If connected, periodically refresh users list
      if (isConnected) {
        signalRService.getConnectedUsers();
      }
    }, 10000); // Check every 10 seconds
  };

  // Stop connection monitoring
  const stopConnectionStateMonitoring = () => {
    if (connectionCheckIntervalRef.current) {
      clearInterval(connectionCheckIntervalRef.current);
      connectionCheckIntervalRef.current = null;
    }
  };

  // Refresh active users list
  const refreshActiveUsers = async () => {
    if (signalRService.isConnected()) {
      await signalRService.getConnectedUsers();
    }
  };

  // Update user status
  const updateUserStatus = async (status: 'Active' | 'Idle' | 'Busy') => {
    if (signalRService.isConnected()) {
      await signalRService.updateStatus(status);
    }
  };

  // Logout user
  const logoutUser = async () => {
    try {
      // Call backend logout endpoint
      await logoutSession();
    } catch (error) {
      console.error('Logout error:', error);
    } finally {
      // Clean up local state regardless of backend response
      setAuthState({ id: "", username: "", signedIn: false });
      await AsyncStorage.removeItem('authToken');
      await disconnectSignalR();
      stopConnectionStateMonitoring();
    }
  };

  // Update login function to start SignalR connection
  const loginUserWithSignalR = async (Email: string, Password: string) => {
    const response = await loginUser(Email, Password);
    
    if (response?.status === 200 || response?.status === 201) {
      // Start SignalR connection
      const connected = await connectSignalR();
      if (connected) {
        startConnectionStateMonitoring();
      }
    }
    
    return response;
  };

  // Cleanup on unmount
  useEffect(() => {
    return () => {
      disconnectSignalR();
      stopConnectionStateMonitoring();
    };
  }, []);

  // Check if user is already logged in and start SignalR connection
  useEffect(() => {
    if (authState.signedIn) {
      connectSignalR().then(connected => {
        if (connected) {
          startConnectionStateMonitoring();
        }
      });
    } else {
      disconnectSignalR();
      stopConnectionStateMonitoring();
    }
  }, [authState.signedIn]);


  //value to be used
  const valueToBeSent = {
    authState,
    activeUsers,
    userCount,
    isSignalRConnected,
    signalRConnectionState,
    loginUser: loginUserWithSignalR,
    logoutUser,
    refreshActiveUsers,
    updateUserStatus
  };

  return (
    <AuthContext.Provider value={valueToBeSent}>
      {children}
    </AuthContext.Provider>
  )
}

