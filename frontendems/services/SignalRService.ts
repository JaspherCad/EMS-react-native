import * as signalR from '@microsoft/signalr';
import AsyncStorage from '@react-native-async-storage/async-storage';

class SignalRService {
    private connection: signalR.HubConnection | null = null;
    private reconnectAttempts = 0;
    private maxReconnectAttempts = 5;

    // Event handlers
    public onUserConnected: ((user: any) => void) | null = null;
    public onUserDisconnected: ((user: any) => void) | null = null;
    public onUserStatusChanged: ((user: any) => void) | null = null;
    public onUserCountUpdated: ((data: { count: number; timestamp: string }) => void) | null = null;
    public onConnectedUsersList: ((users: any[]) => void) | null = null;

    async connect(baseUrl: string = 'http://192.168.1.10:5194'): Promise<boolean> {
        try {
            // Get JWT token for authentication
            const token = await AsyncStorage.getItem('authToken');
            if (!token) {
                console.error('No auth token found');
                return false;
            }

            // Create connection with JWT authentication
            this.connection = new signalR.HubConnectionBuilder()
                .withUrl(`${baseUrl}/hubs/useractivity`, {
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
            console.log('SignalR connected successfully');
            
            this.reconnectAttempts = 0;
            return true;
        } catch (error) {
            console.error('SignalR connection failed:', error);
            this.reconnectAttempts++;
            
            if (this.reconnectAttempts < this.maxReconnectAttempts) {
                console.log(`Reconnect attempt ${this.reconnectAttempts}/${this.maxReconnectAttempts}`);
                setTimeout(() => this.connect(baseUrl), 2000 * this.reconnectAttempts);
            }
            return false;
        }
    }

    private setupEventListeners() {
        if (!this.connection) return;

        // Handle user connected
        this.connection.on('UserConnected', (user) => {
            console.log('User connected:', user);
            if (this.onUserConnected) {
                this.onUserConnected(user);
            }
        });

        // Handle user disconnected
        this.connection.on('UserDisconnected', (user) => {
            console.log('User disconnected:', user);
            if (this.onUserDisconnected) {
                this.onUserDisconnected(user);
            }
        });

        // Handle user status changes
        this.connection.on('UserStatusChanged', (user) => {
            console.log('User status changed:', user);
            if (this.onUserStatusChanged) {
                this.onUserStatusChanged(user);
            }
        });

        // Handle user count updates
        this.connection.on('UserCountUpdated', (data) => {
            console.log('User count updated:', data);
            if (this.onUserCountUpdated) {
                this.onUserCountUpdated(data);
            }
        });

        // Handle connected users list
        this.connection.on('ConnectedUsersList', (users) => {
            console.log('Connected users list:', users);
            if (this.onConnectedUsersList) {
                this.onConnectedUsersList(users);
            }
        });

        // Handle connection events
        this.connection.onclose((error) => {
            console.log('SignalR connection closed:', error);
        });

        this.connection.onreconnecting((error) => {
            console.log('SignalR reconnecting:', error);
        });

        this.connection.onreconnected((connectionId) => {
            console.log('SignalR reconnected:', connectionId);
        });
    }

    async updateStatus(status: 'Active' | 'Idle' | 'Busy') {
        if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
            console.warn('SignalR not connected');
            return false;
        }

        try {
            await this.connection.invoke('UpdateStatus', status);
            return true;
        } catch (error) {
            console.error('Error updating status:', error);
            return false;
        }
    }

    async getConnectedUsers() {
        if (!this.connection || this.connection.state !== signalR.HubConnectionState.Connected) {
            console.warn('SignalR not connected');
            return false;
        }

        try {
            await this.connection.invoke('GetConnectedUsers');
            return true;
        } catch (error) {
            console.error('Error getting connected users:', error);
            return false;
        }
    }

    async disconnect() {
        if (this.connection) {
            try {
                await this.connection.stop();
                console.log('SignalR disconnected');
            } catch (error) {
                console.error('Error disconnecting SignalR:', error);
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
export const signalRService = new SignalRService();
export default signalRService;