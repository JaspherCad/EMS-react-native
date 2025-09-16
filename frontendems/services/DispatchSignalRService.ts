import * as signalR from '@microsoft/signalr';
import AsyncStorage from '@react-native-async-storage/async-storage';

export type DispatchStatus = 
  | 'Created'
  | 'EmsDispatched' 
  | 'EnRoute'
  | 'OnScene'
  | 'PatientPickedUp'
  | 'EnRouteToHospital'
  | 'AtHospital'
  | 'PatientHandedOver'
  | 'Completed'
  | 'Cancelled';

export type DispatchV2 = {
  id: number;
  creationTime: string;
  status: number;
  patientName: string;
  condition: string;
  severity: string;
  userLat: number;
  userLon: number;
  hospitalLat: number;
  hospitalLon: number;
  hospitalName: string;
  hospitalLevel: string;
  distance: number;
  totalTime: number;
  prediction: boolean;
  isRecommended: boolean;
  dispatcherName: string;
  emsBaseName: string;
  statusUpdatedAt: string | null;
};

export type DispatchListResponse = {
  dispatches: DispatchV2[];
  totalCount: number;
  page: number;
  pageSize: number;
};

export type DispatchStatusUpdate = {
  dispatchId: number;
  status: DispatchStatus;
  updatedAt: string;
  updatedBy: string;
};

class DispatchSignalRService {
    private connection: signalR.HubConnection | null = null;
    private reconnectAttempts = 0;
    private maxReconnectAttempts = 5;

    // Event handlers
    public onDispatchesList: ((dispatches: DispatchListResponse) => void) | null = null;
    public onNewDispatchCreated: ((data: { dispatchId: number }) => void) | null = null;
    public onDispatchStatusUpdated: ((update: DispatchStatusUpdate) => void) | null = null;
    public onError: ((error: string) => void) | null = null;

    async connect(baseUrl: string = 'http://192.168.1.10:5194'): Promise<boolean> {
        try {
            // Get JWT token for authentication
            const token = await AsyncStorage.getItem('authToken');
            if (!token) {
                console.error('No auth token found for DispatchSignalR');
                return false;
            }

            // Create connection with JWT authentication
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl(`${baseUrl}/hubs/dispatches`, {
                    accessTokenFactory: () => token,
                    transport: signalR.HttpTransportType.WebSockets,
                    skipNegotiation: true
                })
                .withAutomaticReconnect([0, 2000, 10000, 30000])
                .configureLogging(signalR.LogLevel.Information)
                .build();

            // Set up event listeners
            this.setupEventListeners();

            // Start connection
            await this.connection.start();
            console.log('DispatchSignalR connected successfully');
            
            this.reconnectAttempts = 0;
            
            // Request initial dispatches list
            await this.getDispatches();
            
            return true;
        } catch (error) {
            console.error('DispatchSignalR connection failed:', error);
            this.reconnectAttempts++;
            
            if (this.reconnectAttempts < this.maxReconnectAttempts) {
                console.log(`DispatchSignalR reconnect attempt ${this.reconnectAttempts}/${this.maxReconnectAttempts}`);
                setTimeout(() => this.connect(baseUrl), 2000 * this.reconnectAttempts);
            }
            return false;
        }
    }

    private setupEventListeners() {
        if (!this.connection) return;

        // Handle dispatches list updates
        this.connection.on('DispatchesList', (dispatches: DispatchListResponse) => {
            console.log('DispatchSignalR: Received dispatches list', dispatches);
            if (this.onDispatchesList) {
                this.onDispatchesList(dispatches);
            }
        });

        // Handle new dispatch created
        this.connection.on('NewDispatchCreated', (data: { dispatchId: number }) => {
            console.log('DispatchSignalR: New dispatch created', data);
            if (this.onNewDispatchCreated) {
                this.onNewDispatchCreated(data);
            }
        });

        // Handle dispatch status updates
        this.connection.on('DispatchStatusUpdated', (update: DispatchStatusUpdate) => {
            console.log('DispatchSignalR: Dispatch status updated', update);
            if (this.onDispatchStatusUpdated) {
                this.onDispatchStatusUpdated(update);
            }
        });

        // Handle errors
        this.connection.on('Error', (error: string) => {
            console.error('DispatchSignalR: Error received', error);
            if (this.onError) {
                this.onError(error);
            }
        });

        // Handle connection events
        this.connection.onclose((error) => {
            console.log('DispatchSignalR connection closed:', error);
        });

        this.connection.onreconnecting((error) => {
            console.log('DispatchSignalR reconnecting:', error);
        });

        this.connection.onreconnected((connectionId) => {
            console.log('DispatchSignalR reconnected:', connectionId);
            // Refresh dispatches on reconnection
            this.getDispatches();
        });
    }

    async getDispatches(status?: number, severity?: string): Promise<boolean> {
        if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
            console.warn('DispatchSignalR not connected');
            return false;
        }

        try {
            await this.connection.invoke('GetDispatches', status, severity);
            return true;
        } catch (error) {
            console.error('Error getting dispatches:', error);
            return false;
        }
    }

    async updateDispatchStatus(dispatchId: number, status: number, notes?: string): Promise<boolean> {
        if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
            console.warn('DispatchSignalR not connected');
            return false;
        }

        try {
            await this.connection.invoke('UpdateDispatchStatus', dispatchId, status, notes);
            return true;
        } catch (error) {
            console.error('Error updating dispatch status:', error);
            return false;
        }
    }

    async disconnect() {
        if (this.connection) {
            try {
                await this.connection.stop();
                console.log('DispatchSignalR disconnected');
            } catch (error) {
                console.error('Error disconnecting DispatchSignalR:', error);
            }
            this.connection = null;
        }
    }

    isConnected(): boolean {
        return this.connection?.state === signalR.HubConnectionState.Connected;
    }

    getConnectionState(): string {
        if (!this.connection) return 'Disconnected';
        
        switch (this.connection.state) {
            case signalR.HubConnectionState.Connected: return 'Connected';
            case signalR.HubConnectionState.Connecting: return 'Connecting';
            case signalR.HubConnectionState.Reconnecting: return 'Reconnecting';
            case signalR.HubConnectionState.Disconnected: return 'Disconnected';
            case signalR.HubConnectionState.Disconnecting: return 'Disconnecting';
            default: return 'Unknown';
        }
    }
}

// Export singleton instance
export const dispatchSignalRService = new DispatchSignalRService();
export default dispatchSignalRService;