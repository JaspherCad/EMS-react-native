import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import AsyncStorage from '@react-native-async-storage/async-storage';
import { login } from '@/apiCalls/api';
import { jwtDecode } from "jwt-decode";
import { AxiosResponse } from 'axios';


type AuthState = {
  id: string;
  username: string;
  signedIn: boolean;
};

type AuthContextType = {
  authState: AuthState;
  loginUser: (Email: string, Password: string) => Promise<AxiosResponse | undefined>;
};



export const AuthContext = createContext<AuthContextType>({
  authState: { id: "", username: "", signedIn: false },
  loginUser: async () => undefined
});

//later in actual screens we do
//   const { signIn } = React.useContext(AuthContext);





// create context
// create provider who return the created context with {children} and value={{}}



// auth provider will encapsulate the main app... THIS IS WHAT WE EXPORT ON MAIN APP!!
export function AuthProvider({ children }: { children: ReactNode }) {
  //state
  const [authState, setAuthState] = useState({ id: "", username: "", signedIn: false });
  const [currentUserEmail, setCurrentUserEmail] = useState('');
  const [currentUserMobilePhone, setCurrentUserMobilePhone] = useState("000-000-0000");
  const [currentUserId, setCurrentUserId] = useState('Guest User');
  const [currentUserRole, setCurrentUserRole] = useState('guest');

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


  //value to be used

  const valueToBeSent = {
    authState,
    
    loginUser
  };

  return (
    <AuthContext.Provider value={valueToBeSent}>
      {children}
    </AuthContext.Provider>
  )
}

