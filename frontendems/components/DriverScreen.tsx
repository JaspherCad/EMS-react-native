import React, { useEffect, useState, useContext, useCallback, useMemo, useRef } from 'react';
import { View, Text, StyleSheet, ScrollView, TouchableOpacity, Alert, RefreshControl } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { WebView } from 'react-native-webview';
import { AuthContext } from '@/contexts/AuthContext';
import { dispatchSignalRService, DispatchV2, DispatchListResponse } from '@/services/DispatchSignalRService';
import { Picker } from '@react-native-picker/picker';
import RouteContextHTML from '@/contexts/RouteContextHTML';

const getStatusColor = (status: number): string => {
  switch (status) {
    case 0: return '#6c757d'; // Created - Gray
    case 1: return '#ffc107'; // EmsDispatched - Yellow
    case 2: return '#fd7e14'; // EnRoute - Orange
    case 3: return '#20c997'; // OnScene - Teal
    case 4: return '#17a2b8'; // PatientPickedUp - Info
    case 5: return '#007bff'; // EnRouteToHospital - Blue
    case 6: return '#6f42c1'; // AtHospital - Purple
    case 7: return '#28a745'; // PatientHandedOver - Success
    case 8: return '#28a745'; // Completed - Green
    case 9: return '#dc3545'; // Cancelled - Red
    default: return '#6c757d';
  }
};

const getStatusText = (status: number): string => {
  const statusMap = [
    'Created', 'EMS Dispatched', 'En Route', 'On Scene',
    'Patient Picked Up', 'En Route to Hospital', 'At Hospital',
    'Patient Handed Over', 'Completed', 'Cancelled'
  ];
  return statusMap[status] || 'Unknown';
};

export default function DriverScreen() {
  const { authState } = useContext(AuthContext);
  const [dispatches, setDispatches] = useState<DispatchV2[]>([]);
  const [selectedDispatch, setSelectedDispatch] = useState<DispatchV2 | null>(null);
  const [refreshing, setRefreshing] = useState(false);
  const [connectionStatus, setConnectionStatus] = useState('Disconnected');
  const [totalCount, setTotalCount] = useState(0);

  // Route fetching state
  const [routeCoordinates, setRouteCoordinates] = useState<Array<[number, number]>>([]);
  const [isLoadingRoute, setIsLoadingRoute] = useState(false);
  const [lastFetchTime, setLastFetchTime] = useState(0);
  const lastRouteCoords = useRef({
    userLat: 0,
    userLon: 0,
    hospitalLat: 0,
    hospitalLon: 0
  });

  // OpenRouteService API Key
  const ORS_KEY = "eyJvcmciOiI1YjNjZTM1OTc4NTExMTAwMDFjZjYyNDgiLCJpZCI6IjhlYmE3NGQ4NzRlYTRlMmQ4ZDEyYjQxMTk1MGIzNmIyIiwiaCI6Im11cm11cjY0In0=";

  useEffect(() => {
    connectToDispatchSignalR();
    
    return () => {
      dispatchSignalRService.disconnect();
    };
  }, []);

  const connectToDispatchSignalR = async () => {
    // Setup event handlers
    dispatchSignalRService.onDispatchesList = (data: DispatchListResponse) => {
      console.log('📋 Driver received dispatches:', data);
      setDispatches(data.dispatches || []);
      setTotalCount(data.totalCount || 0);
      
      // Auto-select first dispatch if none selected
      if (!selectedDispatch && data.dispatches && data.dispatches.length > 0) {
        setSelectedDispatch(data.dispatches[0]);
      }
    };

    dispatchSignalRService.onNewDispatchCreated = (data) => {
      console.log('🚨 Driver - New dispatch assigned:', data);
      // The dispatches list will be automatically refreshed via DispatchesList event
    };

    dispatchSignalRService.onDispatchStatusUpdated = (update) => {
      console.log('🔄 Driver - Dispatch status updated:', update);
      // The dispatches list will be automatically refreshed via DispatchesList event
    };

    dispatchSignalRService.onError = (error) => {
      console.error('❌ Driver SignalR error:', error);
      Alert.alert('Error', error);
    };

    // Connect to SignalR
    const connected = await dispatchSignalRService.connect();
    setConnectionStatus(dispatchSignalRService.getConnectionState());
    
    if (!connected) {
      Alert.alert('Connection Error', 'Failed to connect to real-time dispatch updates');
    }

    // Monitor connection state
    const interval = setInterval(() => {
      setConnectionStatus(dispatchSignalRService.getConnectionState());
    }, 5000);

    return () => clearInterval(interval);
  };

  const updateDispatchStatus = async (newStatus: number) => {
    if (!selectedDispatch) {
      Alert.alert('Error', 'No dispatch selected');
      return;
    }

    const success = await dispatchSignalRService.updateDispatchStatus(
      selectedDispatch.id, 
      newStatus, 
      `Status updated by driver ${authState.username}`
    );

    if (success) {
      Alert.alert('Success', 'Dispatch status updated successfully');
    } else {
      Alert.alert('Error', 'Failed to update dispatch status');
    }
  };

  const handleRefresh = async () => {
    setRefreshing(true);
    await dispatchSignalRService.getDispatches();
    setRefreshing(false);
  };

  // Fetch route using OpenRouteService API
  const fetchRoute = useCallback(async (dispatch: DispatchV2) => {
    const currentTime = Date.now();

    // Rate limiting to avoid 429 errors
    if (currentTime - lastFetchTime < 2000) {
      console.log('Rate limiting: skipping request (too frequent)');
      return;
    }

    if (isLoadingRoute) {
      console.log('Already loading route, skipping request');
      return;
    }

    setIsLoadingRoute(true);
    setLastFetchTime(currentTime);

    // Update the ref with current coordinates
    lastRouteCoords.current = {
      userLat: dispatch.userLat,
      userLon: dispatch.userLon,
      hospitalLat: dispatch.hospitalLat,
      hospitalLon: dispatch.hospitalLon
    };

    try {
      const body = {
        coordinates: [
          [dispatch.userLon, dispatch.userLat], // [lon, lat] user
          [dispatch.hospitalLon, dispatch.hospitalLat] // [lon, lat] hospital
        ]
      };

      const res = await fetch('https://api.openrouteservice.org/v2/directions/driving-car/geojson', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': ORS_KEY
        },
        body: JSON.stringify(body)
      });

      if (!res.ok) {
        const errorText = await res.text();
        console.error('ORS error:', errorText);

        if (res.status === 429) {
          Alert.alert(
            'Rate Limit Exceeded',
            'Too many route requests. Please wait a moment before trying again.'
          );
        } else {
          Alert.alert('Routing Error', `Failed to get route: ${res.status}`);
        }
        return;
      }

      const geo = await res.json();
      console.log('Driver route fetched for dispatch:', dispatch.id);

      if (geo.features && geo.features[0] && geo.features[0].geometry) {
        const coordinates = geo.features[0].geometry.coordinates;
        setRouteCoordinates(coordinates); // [lon, lat] pairs
        console.log('Route fetched with', coordinates.length, 'points');
      }
    } catch (error) {
      console.error('Route fetch error:', error);
      Alert.alert('Error', 'Failed to fetch route');
    } finally {
      setIsLoadingRoute(false);
    }
  }, [isLoadingRoute, lastFetchTime, ORS_KEY]);

  // Generate map HTML using RouteContextHTML when dispatch is selected
  useEffect(() => {
    if (selectedDispatch) {
      // First, fetch the route for the selected dispatch
      fetchRoute(selectedDispatch);
    }
  }, [selectedDispatch, fetchRoute]);

  // Update map HTML when route coordinates change
  const mapHTML = useMemo(() => {
    if (selectedDispatch) {
      const userCoords = {
        latitude: selectedDispatch.userLat,
        longitude: selectedDispatch.userLon
      };
      const predictedHospitalCoords = {
        latitude: selectedDispatch.hospitalLat,
        longitude: selectedDispatch.hospitalLon
      };
      return RouteContextHTML({ routeCoordinates, userCoords, predictedHospitalCoords });
    }
    return '';
  }, [selectedDispatch, routeCoordinates]);

  return (
    <SafeAreaView style={styles.container}>
      {/* Header */}
      <View style={styles.header}>
        <Text style={styles.headerTitle}>🚐 Driver Dashboard</Text>
        <View style={styles.connectionStatus}>
          <View style={[
            styles.connectionDot, 
            { backgroundColor: connectionStatus === 'Connected' ? '#28a745' : '#dc3545' }
          ]} />
          <Text style={styles.connectionText}>{connectionStatus}</Text>
        </View>
      </View>

      {/* Stats Bar */}
      <View style={styles.statsBar}>
        <Text style={styles.statsText}>🚨 Active Dispatches: {totalCount}</Text>
        <Text style={styles.statsText}>📡 Live Updates: On</Text>
      </View>

      <ScrollView 
        style={styles.scrollContainer}
        refreshControl={<RefreshControl refreshing={refreshing} onRefresh={handleRefresh} />}
      >
        {/* Dispatch Selection */}
        <View style={styles.section}>
          <Text style={styles.sectionTitle}>📋 Your Assigned Dispatches (Real-Time)</Text>
          
          {dispatches.length === 0 ? (
            <View style={styles.emptyState}>
              <Text style={styles.emptyText}>No dispatches assigned</Text>
              <TouchableOpacity style={styles.refreshButton} onPress={handleRefresh}>
                <Text style={styles.refreshButtonText}>Check for Updates</Text>
              </TouchableOpacity>
            </View>
          ) : (
            <View style={styles.pickerContainer}>
              <Picker
                selectedValue={selectedDispatch?.id || ''}
                onValueChange={(dispatchId) => {
                  const dispatch = dispatches.find(d => d.id === dispatchId);
                  setSelectedDispatch(dispatch || null);
                }}
                style={styles.picker}
              >
                <Picker.Item label="Select your dispatch..." value="" />
                {dispatches.map((dispatch) => (
                  <Picker.Item 
                    key={dispatch.id}
                    label={`#${dispatch.id} - ${dispatch.patientName} (${getStatusText(dispatch.status)})`}
                    value={dispatch.id}
                  />
                ))}
              </Picker>
            </View>
          )}
        </View>

        {/* Selected Dispatch Details */}
        {selectedDispatch && (
          <>
            <View style={styles.section}>
              <Text style={styles.sectionTitle}>🚑 Mission Details</Text>
              <View style={styles.dispatchCard}>
                <View style={styles.dispatchHeader}>
                  <Text style={styles.dispatchId}>Mission #{selectedDispatch.id}</Text>
                  <View style={[
                    styles.statusBadge, 
                    { backgroundColor: getStatusColor(selectedDispatch.status) }
                  ]}>
                    <Text style={styles.statusText}>{getStatusText(selectedDispatch.status)}</Text>
                  </View>
                </View>
                
                <View style={styles.dispatchDetails}>
                  <Text style={styles.detailText}>👤 Patient: {selectedDispatch.patientName}</Text>
                  <Text style={styles.detailText}>🏥 Destination: {selectedDispatch.hospitalName}</Text>
                  <Text style={styles.detailText}>🚨 Condition: {selectedDispatch.condition}</Text>
                  <Text style={styles.detailText}>⚠️ Priority: {selectedDispatch.severity}</Text>
                  <Text style={styles.detailText}>📍 Distance to Hospital: {selectedDispatch.distance} km</Text>
                  <Text style={styles.detailText}>⏱️ Estimated Time: {selectedDispatch.totalTime} min</Text>
                  <Text style={styles.detailText}>📞 Dispatcher: {selectedDispatch.dispatcherName}</Text>
                  <Text style={styles.detailText}>🏢 Base: {selectedDispatch.emsBaseName}</Text>
                </View>
              </View>
            </View>

            {/* Driver Status Updates */}
            <View style={styles.section}>
              <Text style={styles.sectionTitle}>🔄 Update Mission Status</Text>
              <View style={styles.statusButtons}>
                {[
                  { status: 2, label: '🚐 En Route to Patient', color: '#fd7e14' },
                  { status: 3, label: '📍 Arrived at Scene', color: '#20c997' },
                  { status: 4, label: '🚑 Patient on Board', color: '#17a2b8' },
                  { status: 5, label: '🏥 En Route to Hospital', color: '#007bff' },
                  { status: 6, label: '🏥 Arrived at Hospital', color: '#6f42c1' },
                  { status: 7, label: '✅ Patient Delivered', color: '#28a745' },
                  { status: 8, label: '🎯 Mission Complete', color: '#28a745' },
                ].map((item) => (
                  <TouchableOpacity
                    key={item.status}
                    style={[styles.statusButton, { backgroundColor: item.color }]}
                    onPress={() => updateDispatchStatus(item.status)}
                  >
                    <Text style={styles.statusButtonText}>{item.label}</Text>
                  </TouchableOpacity>
                ))}
              </View>
            </View>

            {/* Map */}
            <View style={styles.section}>
              <Text style={styles.sectionTitle}>🗺️ Navigation Route</Text>
              <View style={styles.mapContainer}>
                {mapHTML ? (
                  <WebView
                    source={{ html: mapHTML }}
                    style={styles.webView}
                    javaScriptEnabled={true}
                    domStorageEnabled={true}
                  />
                ) : (
                  <Text style={styles.loadingText}>Loading navigation...</Text>
                )}
              </View>
            </View>
          </>
        )}
      </ScrollView>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#f8f9fa',
  },
  header: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    padding: 16,
    backgroundColor: '#fff8e1',
    borderBottomWidth: 1,
    borderBottomColor: '#ffcc02',
  },
  headerTitle: {
    fontSize: 20,
    fontWeight: 'bold',
    color: '#ff8f00',
  },
  connectionStatus: {
    flexDirection: 'row',
    alignItems: 'center',
  },
  connectionDot: {
    width: 8,
    height: 8,
    borderRadius: 4,
    marginRight: 8,
  },
  connectionText: {
    fontSize: 12,
    color: '#ff8f00',
  },
  statsBar: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    padding: 12,
    backgroundColor: '#fff3e0',
  },
  statsText: {
    fontSize: 12,
    color: '#e65100',
    fontWeight: '500',
  },
  scrollContainer: {
    flex: 1,
  },
  section: {
    backgroundColor: 'white',
    margin: 8,
    borderRadius: 8,
    padding: 16,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 1 },
    shadowOpacity: 0.1,
    shadowRadius: 2,
    elevation: 2,
  },
  sectionTitle: {
    fontSize: 16,
    fontWeight: 'bold',
    color: '#343a40',
    marginBottom: 12,
  },
  emptyState: {
    alignItems: 'center',
    padding: 20,
  },
  emptyText: {
    fontSize: 14,
    color: '#6c757d',
    marginBottom: 12,
  },
  refreshButton: {
    backgroundColor: '#ff8f00',
    paddingHorizontal: 16,
    paddingVertical: 8,
    borderRadius: 4,
  },
  refreshButtonText: {
    color: 'white',
    fontWeight: '500',
  },
  pickerContainer: {
    borderWidth: 1,
    borderColor: '#ffcc02',
    borderRadius: 4,
    backgroundColor: '#fff',
  },
  picker: {
    height: 50,
  },
  dispatchCard: {
    borderWidth: 1,
    borderColor: '#ffcc02',
    borderRadius: 8,
    padding: 12,
    backgroundColor: '#fff8e1',
  },
  dispatchHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: 12,
  },
  dispatchId: {
    fontSize: 16,
    fontWeight: 'bold',
    color: '#ff8f00',
  },
  statusBadge: {
    paddingHorizontal: 8,
    paddingVertical: 4,
    borderRadius: 12,
  },
  statusText: {
    fontSize: 12,
    color: 'white',
    fontWeight: '500',
  },
  dispatchDetails: {
    gap: 6,
  },
  detailText: {
    fontSize: 14,
    color: '#e65100',
  },
  statusButtons: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    gap: 8,
  },
  statusButton: {
    paddingHorizontal: 12,
    paddingVertical: 8,
    borderRadius: 6,
    minWidth: 120,
    alignItems: 'center',
  },
  statusButtonText: {
    color: 'white',
    fontSize: 11,
    fontWeight: '500',
    textAlign: 'center',
  },
  mapContainer: {
    height: 300,
    borderRadius: 8,
    overflow: 'hidden',
    backgroundColor: '#e9ecef',
  },
  webView: {
    flex: 1,
  },
  loadingText: {
    textAlign: 'center',
    marginTop: 140,
    color: '#6c757d',
  },
});