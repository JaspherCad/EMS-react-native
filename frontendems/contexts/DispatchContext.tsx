import React, { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { fetchAllEmsBase } from '@/apiCalls/api';

// Define TypeScript interfaces based on C# EmsBaseInfo
export interface UserInfo {
  id: string;
  email: string;
  fullName: string;
}

export interface DispatchSummary {
  id: number;
  creationTime: string;
  status: number;
  statusUpdatedAt: string | null;
  severity: string;
  condition: string;
  patientName: string;
  hospitalName: string;
  emsBaseName: string;
  dispatcherName: string;
  whoDispatched: UserInfo;
  estimatedTotalTimeMin: number;
}

export interface EmsBaseInfo {
  baseId: number;
  baseName: string;
  coords: [number, number];
  distanceKm: number;
  timeMin: number;
  isRoadDistance: boolean;
  drivers?: UserInfo[];
  dispatches?: DispatchSummary[];
}

// Context type definition
interface DispatchContextType {
  // State
  emsBases: EmsBaseInfo[];
  isLoading: boolean;
  error: string | null;
  lastUpdated: string | null;
  
  // Counter demo state
  count: number;
  
  // Actions
  refreshEmsData: () => Promise<void>;
  incrementCount: () => void;
  decrementCount: () => void;
  resetCount: () => void;
  
  // Helper functions
  getTotalDrivers: () => number;
  getTotalDispatches: () => number;
  getActiveDispatches: () => DispatchSummary[];
  getCompletedDispatches: () => DispatchSummary[];
  getEmsBaseById: (baseId: number) => EmsBaseInfo | undefined;
  getDriversByBaseId: (baseId: number) => UserInfo[];
  getDispatchesByBaseId: (baseId: number) => DispatchSummary[];
  getDriverById: (driverId: string) => { driver: UserInfo; baseId: number } | undefined;
}

// Create context
export const DispatchContext = createContext<DispatchContextType | undefined>(undefined);

// Custom hook to use the context
export const useDispatch = () => {
  const context = useContext(DispatchContext);
  if (context === undefined) {
    throw new Error('useDispatch must be used within a DispatchProvider');
  }
  return context;
};

// Context Provider Component
export function DispatchProvider({ children }: { children: ReactNode }) {
  // State management
  const [emsBases, setEmsBases] = useState<EmsBaseInfo[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [lastUpdated, setLastUpdated] = useState<string | null>(null);
  
  // Counter demo state
  const [count, setCount] = useState<number>(0);

  // Fetch EMS bases data
  const fetchEmsData = async (): Promise<void> => {
    setIsLoading(true);
    setError(null);
    
    try {
      console.log('🚑 Fetching EMS base data...');
      const response = await fetchAllEmsBase();
      
      if (response && Array.isArray(response)) {
        setEmsBases(response);
        setLastUpdated(new Date().toISOString());
        console.log('✅ EMS Data loaded:', response.length, 'bases');
        
        // Log summary info
        const totalDrivers = response.reduce((sum, base) => sum + (base.drivers?.length || 0), 0);
        const totalDispatches = response.reduce((sum, base) => sum + (base.dispatches?.length || 0), 0);
        console.log(`📊 Summary: ${totalDrivers} drivers, ${totalDispatches} dispatches across ${response.length} bases`);
      } else {
        throw new Error('Invalid response format');
      }
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : 'Failed to fetch EMS data';
      console.error('❌ Error fetching EMS data:', errorMessage);
      setError(errorMessage);
    } finally {
      setIsLoading(false);
    }
  };

  // Counter functions
  const incrementCount = () => setCount(prev => prev + 1);
  const decrementCount = () => setCount(prev => prev - 1);
  const resetCount = () => setCount(0);

  // Helper functions
  const getTotalDrivers = (): number => {
    return emsBases.reduce((total, base) => total + (base.drivers?.length || 0), 0);
  };

  const getTotalDispatches = (): number => {
    return emsBases.reduce((total, base) => total + (base.dispatches?.length || 0), 0);
  };

  const getActiveDispatches = (): DispatchSummary[] => {
    return emsBases.flatMap(base => 
      base.dispatches?.filter(dispatch => dispatch.status !== 4) || [] // Assuming 4 is completed status
    );
  };

  const getCompletedDispatches = (): DispatchSummary[] => {
    return emsBases.flatMap(base => 
      base.dispatches?.filter(dispatch => dispatch.status === 4) || []
    );
  };

  const getEmsBaseById = (baseId: number): EmsBaseInfo | undefined => {
    return emsBases.find(base => base.baseId === baseId);
  };

  const getDriversByBaseId = (baseId: number): UserInfo[] => {
    const base = getEmsBaseById(baseId);
    return base?.drivers || [];
  };

  const getDispatchesByBaseId = (baseId: number): DispatchSummary[] => {
    const base = getEmsBaseById(baseId);
    return base?.dispatches || [];
  };

  const getDriverById = (driverId: string): { driver: UserInfo; baseId: number } | undefined => {
    for (const base of emsBases) {
      const driver = base.drivers?.find(d => d.id === driverId);
      if (driver) {
        return { driver, baseId: base.baseId };
      }
    }
    return undefined;
  };

  // Auto-refresh every 30 seconds
  useEffect(() => {
    fetchEmsData(); // Initial load
    
    const interval = setInterval(() => {
      fetchEmsData();
    }, 30000); // 30 seconds

    return () => clearInterval(interval);
  }, []);

  // Context value
  const contextValue: DispatchContextType = {
    // State
    emsBases,
    isLoading,
    error,
    lastUpdated,
    count,
    
    // Actions
    refreshEmsData: fetchEmsData,
    incrementCount,
    decrementCount,
    resetCount,
    
    // Helper functions
    getTotalDrivers,
    getTotalDispatches,
    getActiveDispatches,
    getCompletedDispatches,
    getEmsBaseById,
    getDriversByBaseId,
    getDispatchesByBaseId,
    getDriverById,
  };

  return (
    <DispatchContext.Provider value={contextValue}>
      {children}
    </DispatchContext.Provider>
  );
}


