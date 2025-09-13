import { StyleSheet, TouchableOpacity, Alert, View, Text, Button, Dimensions, ScrollView, RefreshControl, ActivityIndicator } from 'react-native';
import { WebView } from 'react-native-webview';
import { useEffect, useState, useMemo, useRef, useCallback } from 'react';
import { useLocalSearchParams } from 'expo-router';
import { useDispatch } from '../../contexts/DispatchContext';
import { getAllDispatchV2 } from '@/apiCalls/api';
import { Picker } from '@react-native-picker/picker';

// Define the dispatch type based on the API response
type DispatchV2 = {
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

//since we're not going to use gitignore for simplicity:
// use this API KEY: 


  // #info: Summary of ORS + Leaflet works here.
  // 1: on Mount: useEffect calls fetchRoute()
  //      where: fetchRoute builds a body [long,lat] => to be send 
  //      to API of openRouteService. read docu above. it contains PATIENT loc and HOSPITAL loc
  //      
  // 2: after fetching: setRouteCoordinates() with the returned coordinates. (what returns? the lists of coords... madami siyang points) 


  // 3: now we have routeCoordinates: we will use this to plot "POLYLINE" in leaflet

  // 4: [userCoordinates, hospitalCoordinates, routeCoordinates].
  // 4: [marker for user, marker for hospital, the route line.]

  // 5: create map HTML content with Leaflet. that's it. (BUGGED ANG NATIVE)

  // #end-info



  export default function HomeScreen() {
    const params = useLocalSearchParams();

    // Check if we have prediction data from the predict screen
    const hasPredictionData = params.prediction === 'true';

    // IF predictionData from predict.tsx exist, USE IT. else otherwise use default coordinates
    const [userCoords, setUserCoords] = useState({
      latitude: hasPredictionData ? parseFloat(params.userLat as string) : 14.65,
      longitude: hasPredictionData ? parseFloat(params.userLon as string) : 121.10
    });

    const [predictedHospitalCoords, setPredictedHospitalCoords] = useState({
      latitude: hasPredictionData ? parseFloat(params.hospitalLat as string) : 14.6361025,
      longitude: hasPredictionData ? parseFloat(params.hospitalLon as string) : 121.0984445
    });


    // to be set on fetchRoute()...
    const [routeCoordinates, setRouteCoordinates] = useState<Array<[number, number]>>([]);
    const [isLoadingRoute, setIsLoadingRoute] = useState(false);
    const [lastFetchTime, setLastFetchTime] = useState(0);

    // Track last coordinates used for route fetching to prevent infinite loops
    const lastRouteCoords = useRef({
      userLat: 0,
      userLon: 0,
      hospitalLat: 0,
      hospitalLon: 0
    });

    // New state for dispatch management
    const [allDispatches, setAllDispatches] = useState<DispatchV2[]>([]);
    const [selectedDispatchId, setSelectedDispatchId] = useState<number | null>(null);
    const [isLoadingDispatches, setIsLoadingDispatches] = useState(false);
    const [dispatchError, setDispatchError] = useState<string | null>(null);
    const [useDispatchData, setUseDispatchData] = useState(true); // Toggle between prediction data and dispatch data - DEFAULT TO DISPATCH DATA
    const [isInfoMinimized, setIsInfoMinimized] = useState(false); // State to control minimized info panel






    // use the additional prediction info for display. sayang
    const [predictionInfo, setPredictionInfo] = useState<{
      hospitalName?: string;
      hospitalLevel?: string;
      distance?: string;
      totalTime?: string;
    }>({});


    // Use the context to get shared state and functions
    const {
      emsBases,
      isLoading: emsLoading,
      error: emsError,
      count,
      incrementCount,
      decrementCount,
      resetCount,
      refreshEmsData,
      getTotalDrivers,
      getTotalDispatches,
      getActiveDispatches,
    } = useDispatch();

    //since we're not going to use gitignore for simplicity:
    // use this API KEY: 
    const ORS_KEY = "eyJvcmciOiI1YjNjZTM1OTc4NTExMTAwMDFjZjYyNDgiLCJpZCI6IjhlYmE3NGQ4NzRlYTRlMmQ4ZDEyYjQxMTk1MGIzNmIyIiwiaCI6Im11cm11cjY0In0=";

    // Function to fetch all dispatches
    const fetchAllDispatches = useCallback(async () => {
      setIsLoadingDispatches(true);
      setDispatchError(null);
      
      try {
        const response = await getAllDispatchV2();
        if (response && response.dispatches) {
          setAllDispatches(response.dispatches);
          // Auto-select the most recent dispatch if none is selected and we have dispatches
          if (!selectedDispatchId && response.dispatches.length > 0) {
            setSelectedDispatchId(response.dispatches[0].id);
          }
        }
      } catch (error) {
        console.error('Error fetching dispatches:', error);
        setDispatchError('Failed to load dispatches');
      } finally {
        setIsLoadingDispatches(false);
      }
    }, [selectedDispatchId]);

    // Fetch dispatches on component mount
    useEffect(() => {
      fetchAllDispatches();
    }, [fetchAllDispatches]);




    // Update prediction info and coordinates when params change OR when selected dispatch changes
    useEffect(() => {
      if (hasPredictionData && !useDispatchData) {
        // Use prediction data from params
        setPredictionInfo({
          hospitalName: params.hospitalName as string,
          hospitalLevel: params.hospitalLevel as string,
          distance: params.distance as string,
          totalTime: params.totalTime as string,
        });

        setUserCoords({
          latitude: parseFloat(params.userLat as string),
          longitude: parseFloat(params.userLon as string)
        });

        setPredictedHospitalCoords({
          latitude: parseFloat(params.hospitalLat as string),
          longitude: parseFloat(params.hospitalLon as string)
        });
      } else if (useDispatchData && selectedDispatchId && allDispatches.length > 0) {
        // Use selected dispatch data
        const selectedDispatch = allDispatches.find(d => d.id === selectedDispatchId);
        if (selectedDispatch) {
          setPredictionInfo({
            hospitalName: selectedDispatch.hospitalName,
            hospitalLevel: selectedDispatch.hospitalLevel,
            distance: selectedDispatch.distance.toString(),
            totalTime: selectedDispatch.totalTime.toString(),
          });

          setUserCoords({
            latitude: selectedDispatch.userLat,
            longitude: selectedDispatch.userLon
          });

          setPredictedHospitalCoords({
            latitude: selectedDispatch.hospitalLat,
            longitude: selectedDispatch.hospitalLon
          });
        }
      } else if (useDispatchData && allDispatches.length > 0 && !selectedDispatchId) {
        // Auto-select first dispatch if in dispatch mode but no dispatch selected
        setSelectedDispatchId(allDispatches[0].id);
      }
    }, [
      params.userLat, params.userLon, params.hospitalLat, params.hospitalLon, 
      params.hospitalName, params.hospitalLevel, params.distance, params.totalTime, 
      hasPredictionData, useDispatchData, selectedDispatchId, allDispatches
    ]);











    // #info: GOAL?? get the routeCoordinates (THE LINE IN MAP). thats all.
    const fetchRoute = useCallback(async () => {


      /*
      pseudocode:
          USE the coordinates of userCoords && predictedHospitalCoords.
          send it as (BODY) request to that api...
  
          The openrouteservice will automatically compute the route.
  
          for example openrouteservice returns 66 coordinates. the leaflet will map it. 
          
          #thats all
  
      */


      const currentTime = Date.now();
      // #error: 429 -> too many request. SOLUTION: debounce + memoization.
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
        userLat: userCoords.latitude,
        userLon: userCoords.longitude,
        hospitalLat: predictedHospitalCoords.latitude,
        hospitalLon: predictedHospitalCoords.longitude
      };

      try {


        //call api PREDICT after filling the PREDICT FORM (predict.tsx) to get predictedHospitalCoords (which will be used as polyline line).


        const body = {
          coordinates: [
            [userCoords.longitude, userCoords.latitude], // [lon, lat] user
            [predictedHospitalCoords.longitude, predictedHospitalCoords.latitude] // [lon, lat] hospital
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
          // #r
          return;
        }

        const geo = await res.json();
        console.log(geo)


        // ai generated idk. basta
        if (geo.features && geo.features[0] && geo.features[0].geometry) {

          const coordinates = geo.features[0].geometry.coordinates;


          setRouteCoordinates(coordinates); //this are [lon, lat] pairs

          //#note: THESE ARE LARGE NUMBERS. why? this is the step by step route.
          //#note: basically the leaflet will loop this. kinda
          console.log('Route fetched with', coordinates.length, 'points');
        }
      } catch (error) {
        console.error('Route fetch error:', error);
        Alert.alert('Error', 'Failed to fetch route');
      } finally {
        setIsLoadingRoute(false);
      }
    }, [userCoords.latitude, userCoords.longitude, predictedHospitalCoords.latitude, predictedHospitalCoords.longitude, isLoadingRoute, lastFetchTime]);









    // if read top to bottom, at this point we now have routeCoordinates to polyline the map... aka the direction of line










    // #warning: LEARN MEMOIZED FOR THIS PART

    // memoized to prevent error 429. (too many request)
    const mapHTML = useMemo(() => {
      const routeCoordinatesString = JSON.stringify(routeCoordinates.map(coord => [coord[1], coord[0]])); // Convert to [lat, lon] for Leaflet
      console.log('Generating map HTML with', routeCoordinates.length, 'route points');

      return `
    <!DOCTYPE html>
    <html>


    <head>
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
        <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
        <style>
            body { margin: 0; padding: 0; }
            #map { height: 100vh; width: 100vw; }
        </style>
    </head>


    <body>
        <div id="map"></div>
        <script>
            const map = L.map('map').setView([${userCoords.latitude}, ${userCoords.longitude}], 13);
            
            L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
                attribution: '© OpenStreetMap contributors'
            }).addTo(map);
            
            // User marker
            L.marker([${userCoords.latitude}, ${userCoords.longitude}])
                .addTo(map)
                .bindPopup('Your Location')
                .openPopup();
            
            // Hospital marker
            L.marker([${predictedHospitalCoords.latitude}, ${predictedHospitalCoords.longitude}])
                .addTo(map)
                .bindPopup('Hospital');
            
            // Route polyline
            const routeCoords = ${routeCoordinatesString};
            if (routeCoords.length > 0) {
                L.polyline(routeCoords, {color: '#ff0000ff', weight: 4}).addTo(map);
                
                // Fit map to show all points
                const group = new L.featureGroup([
                    L.marker([${userCoords.latitude}, ${userCoords.longitude}]),
                    L.marker([${predictedHospitalCoords.latitude}, ${predictedHospitalCoords.longitude}]),
                    L.polyline(routeCoords)
                ]);
                map.fitBounds(group.getBounds().pad(0.1));
            }
        </script>
    </body>
    </html>
    `;
    }, [userCoords.latitude, userCoords.longitude, predictedHospitalCoords.latitude, predictedHospitalCoords.longitude, routeCoordinates]);
    // Only fetch route on initial load or when coordinates change significantly



    useEffect(() => {
      // Check if coordinates have changed significantly since last route fetch
      const hasSignificantChange =
        routeCoordinates.length === 0 ||
        Math.abs(userCoords.latitude - lastRouteCoords.current.userLat) > 0.001 ||
        Math.abs(userCoords.longitude - lastRouteCoords.current.userLon) > 0.001 ||
        Math.abs(predictedHospitalCoords.latitude - lastRouteCoords.current.hospitalLat) > 0.001 ||
        Math.abs(predictedHospitalCoords.longitude - lastRouteCoords.current.hospitalLon) > 0.001;

      if (hasSignificantChange && !isLoadingRoute) {
        const timeoutId = setTimeout(() => {
          console.log('Triggering route fetch due to coordinate change');
          fetchRoute();
        }, 1000); // Wait 1 second after coordinates change before fetching route

        return () => clearTimeout(timeoutId);
      }
    }, [userCoords.latitude, userCoords.longitude, predictedHospitalCoords.latitude, predictedHospitalCoords.longitude, isLoadingRoute, fetchRoute]);

    return (
      <ScrollView
        style={{ flex: 1 }}
        refreshControl={
          <RefreshControl refreshing={emsLoading || isLoadingDispatches} onRefresh={() => {
            refreshEmsData();
            fetchAllDispatches();
          }} />
        }
      >
        {/* Dispatch Selection Section */}
        <View style={styles.dispatchSelectionContainer}>
          <Text style={styles.dispatchSelectionTitle}>📋 Dispatch Selection</Text>
          
          {/* Toggle between prediction data and dispatch data */}
          <View style={styles.toggleContainer}>
            <TouchableOpacity 
              style={[styles.toggleButton, !useDispatchData && styles.activeToggle]}
              onPress={() => setUseDispatchData(false)}
            >
              <Text style={[styles.toggleText, !useDispatchData && styles.activeToggleText]}>
                Prediction Data
              </Text>
            </TouchableOpacity>
            <TouchableOpacity 
              style={[styles.toggleButton, useDispatchData && styles.activeToggle]}
              onPress={() => setUseDispatchData(true)}
            >
              <Text style={[styles.toggleText, useDispatchData && styles.activeToggleText]}>
                📋 Dispatch History
              </Text>
            </TouchableOpacity>
          </View>

          {/* Dispatch picker - only show when using dispatch data */}
          {useDispatchData && (
            <View style={styles.dispatchPickerContainer}>
              {isLoadingDispatches ? (
                <Text style={styles.loadingText}>Loading dispatches...</Text>
              ) : dispatchError ? (
                <View style={styles.errorContainer}>
                  <Text style={styles.errorText}>{dispatchError}</Text>
                  <TouchableOpacity style={styles.retryButton} onPress={fetchAllDispatches}>
                    <Text style={styles.retryButtonText}>Retry</Text>
                  </TouchableOpacity>
                </View>
              ) : allDispatches.length > 0 ? (
                <>
                  <Text style={styles.pickerLabel}>Select Dispatch to Display:</Text>
                  <View style={styles.pickerContainer}>
                    <Picker
                      selectedValue={selectedDispatchId}
                      onValueChange={(itemValue) => setSelectedDispatchId(itemValue)}
                      style={styles.picker}
                    >
                      {allDispatches.map((dispatch) => (
                        <Picker.Item
                          key={dispatch.id}
                          label={`#${dispatch.id} - ${dispatch.hospitalName} (${new Date(dispatch.creationTime).toLocaleDateString()})`}
                          value={dispatch.id}
                        />
                      ))}
                    </Picker>
                  </View>
                  
                  {/* Display selected dispatch details */}
                  {selectedDispatchId && (() => {
                    const selectedDispatch = allDispatches.find(d => d.id === selectedDispatchId);
                    return selectedDispatch ? (
                      <View style={styles.selectedDispatchInfo}>
                        <Text style={styles.selectedDispatchTitle}>Selected Dispatch Details:</Text>
                        <Text style={styles.dispatchInfoText}>ID: #{selectedDispatch.id}</Text>
                        <Text style={styles.dispatchInfoText}>Patient: {selectedDispatch.patientName || 'Unknown'}</Text>
                        <Text style={styles.dispatchInfoText}>Condition: {selectedDispatch.condition}</Text>
                        <Text style={styles.dispatchInfoText}>Severity: {selectedDispatch.severity}</Text>
                        <Text style={styles.dispatchInfoText}>Dispatcher: {selectedDispatch.dispatcherName}</Text>
                        <Text style={styles.dispatchInfoText}>EMS Base: {selectedDispatch.emsBaseName}</Text>
                        <Text style={styles.dispatchInfoText}>Created: {new Date(selectedDispatch.creationTime).toLocaleString()}</Text>
                      </View>
                    ) : null;
                  })()}
                </>
              ) : (
                <Text style={styles.noDispatchesText}>No dispatches found</Text>
              )}
            </View>
          )}
        </View>

        {/* Counter Demo - Shared State */}
        <View style={styles.counterContainer}>
          <Text style={styles.counterTitle}>📊 Shared Counter Demo</Text>
          <View style={styles.counterControls}>
            <TouchableOpacity style={styles.counterButton} onPress={decrementCount}>
              <Text style={styles.counterButtonText}>-</Text>
            </TouchableOpacity>
            <Text style={styles.counterValue}>{count}</Text>
            <TouchableOpacity style={styles.counterButton} onPress={incrementCount}>
              <Text style={styles.counterButtonText}>+</Text>
            </TouchableOpacity>
            <TouchableOpacity style={styles.resetButton} onPress={resetCount}>
              <Text style={styles.resetButtonText}>Reset</Text>
            </TouchableOpacity>
          </View>
          <Text style={styles.counterDescription}>
            This counter is shared across all tabs! Try switching to Predict tab.
          </Text>
        </View>

        {/* EMS Summary Stats */}
        <View style={styles.statsContainer}>
          <Text style={styles.statsTitle}>🚑 EMS System Overview</Text>
          {emsError ? (
            <View style={styles.errorContainer}>
              <Text style={styles.errorText}>Error: {emsError}</Text>
              <TouchableOpacity onPress={refreshEmsData} style={styles.retryButton}>
                <Text style={styles.retryButtonText}>Retry</Text>
              </TouchableOpacity>
            </View>
          ) : (
            <View style={styles.statsGrid}>
              <View style={styles.statCard}>
                <Text style={styles.statNumber}>{emsBases.length}</Text>
                <Text style={styles.statLabel}>EMS Bases</Text>
              </View>
              <View style={styles.statCard}>
                <Text style={styles.statNumber}>{getTotalDrivers()}</Text>
                <Text style={styles.statLabel}>Total Drivers</Text>
              </View>
              <View style={styles.statCard}>
                <Text style={styles.statNumber}>{getTotalDispatches()}</Text>
                <Text style={styles.statLabel}>Dispatches</Text>
              </View>
              <View style={styles.statCard}>
                <Text style={styles.statNumber}>{getActiveDispatches().length}</Text>
                <Text style={styles.statLabel}>Active</Text>
              </View>
            </View>
          )}
        </View>

        {/* EMS Bases List (Top 3) */}
        <View style={styles.emsBasesContainer}>
          <Text style={styles.emsBasesTitle}>📍 Recent EMS Bases</Text>
          {emsLoading ? (
            <ActivityIndicator size="large" color="#0a7ea4" style={styles.loader} />
          ) : (
            emsBases.slice(0, 3).map((base) => (
              <View key={base.baseId} style={styles.baseCard}>
                <Text style={styles.baseName}>{base.baseName}</Text>
                <View style={styles.baseStats}>
                  <Text style={styles.baseStatText}>
                    👥 {base.drivers?.length || 0} drivers
                  </Text>
                  <Text style={styles.baseStatText}>
                    📋 {base.dispatches?.length || 0} dispatches
                  </Text>
                </View>
                <Text style={styles.baseCoords}>
                  📍 {base.coords[0].toFixed(4)}, {base.coords[1].toFixed(4)}
                </Text>
              </View>
            ))
          )}
          {emsBases.length > 3 && (
            <Text style={styles.moreBasesText}>
              ...and {emsBases.length - 3} more bases available
            </Text>
          )}
        </View>

        {/* Map Section */}
        <View style={styles.mapSection}>
          <Text style={styles.mapTitle}>🗺️ Route Visualization</Text>
          <View style={styles.mapContainer}>
            <WebView
              style={{ flex: 1, minHeight: 300 }}
              source={{ html: mapHTML }}
              javaScriptEnabled={true}
              domStorageEnabled={true}
            />
          </View>
        </View>

        {/* the additional info. from /predict or selected dispatch */}
        {(hasPredictionData || (useDispatchData && selectedDispatchId)) && (
          <View style={[styles.predictionInfo, isInfoMinimized && styles.predictionInfoMinimized]}>
            <View style={styles.predictionHeader}>
              <Text style={styles.predictionTitle}>
                {useDispatchData ? '📋 Selected Dispatch Info' : '🎯 Prediction Results'}
              </Text>
              <TouchableOpacity 
                style={styles.minimizeButton} 
                onPress={() => setIsInfoMinimized(!isInfoMinimized)}
              >
                <Text style={styles.minimizeButtonText}>
                  {isInfoMinimized ? '▲' : '▼'}
                </Text>
              </TouchableOpacity>
            </View>
            {!isInfoMinimized && (
              <View style={styles.predictionContent}>
                <Text style={styles.predictionText}>
                  <Text style={styles.predictionLabel}>Hospital: </Text>
                  {predictionInfo.hospitalName}
                </Text>
                <Text style={styles.predictionText}>
                  <Text style={styles.predictionLabel}>Level: </Text>
                  {predictionInfo.hospitalLevel}
                </Text>
                <Text style={styles.predictionText}>
                  <Text style={styles.predictionLabel}>Distance: </Text>
                  {parseFloat(predictionInfo.distance || '0').toFixed(2)} km
                </Text>
                <Text style={styles.predictionText}>
                  <Text style={styles.predictionLabel}>Est. Time: </Text>
                  {parseFloat(predictionInfo.totalTime || '0').toFixed(1)} mins
                </Text>
                {useDispatchData && selectedDispatchId && (() => {
                  const selectedDispatch = allDispatches.find(d => d.id === selectedDispatchId);
                  return selectedDispatch && (
                    <>
                      <Text style={styles.predictionText}>
                        <Text style={styles.predictionLabel}>Dispatch ID: </Text>
                        #{selectedDispatch.id}
                      </Text>
                      <Text style={styles.predictionText}>
                        <Text style={styles.predictionLabel}>Status: </Text>
                        {selectedDispatch.status === 0 ? 'Pending' : 'Active'}
                      </Text>
                    </>
                  );
                })()}
              </View>
            )}
          </View>
        )}        <View style={styles.buttonContainer}>
          <Button
            title={isLoadingRoute ? "Loading Route..." : "Recompute Route"}
            onPress={fetchRoute}
            disabled={isLoadingRoute}
          />
        </View>
      </ScrollView>
    );
  }
















  const styles = StyleSheet.create({
    container: {
      flex: 1,
      padding: 16,
    },
    header: {
      alignItems: 'center',
      marginBottom: 32,
      marginTop: 16,
      paddingBottom: 16,
      borderBottomWidth: 1,
      borderBottomColor: '#eee',
    },
    title: {
      fontSize: 24,
      fontWeight: 'bold',
      color: '#0a7ea4',
    },
    subtitle: {
      fontSize: 18,
      color: '#666',
      marginTop: 8,
    },
    roleText: {
      fontSize: 14,
      color: '#666',
      marginTop: 4,
    },
    content: {
      flex: 1,
      gap: 24,
    },
    dashboardTitle: {
      fontSize: 20,
      fontWeight: '600',
      color: '#333',
    },
    description: {
      fontSize: 16,
      color: '#666',
      lineHeight: 24,
    },
   
   
    statLabel: {
      fontSize: 14,
      fontWeight: '600',
      color: '#666',
    },
    statNumber: {
      color: '#0a7ea4',
      fontSize: 24,
      fontWeight: 'bold',
    },
    logoutButton: {
      backgroundColor: '#dc3545',
      borderRadius: 8,
      padding: 16,
      alignItems: 'center',
      marginTop: 'auto',
      marginBottom: 16,
    },
    logoutButtonText: {
      color: '#fff',
      fontSize: 16,
      fontWeight: '600',
    },
    markerContainer: {
      alignItems: 'center',
    },
    marker: {
      width: 12,
      height: 12,
      borderRadius: 6,
      borderWidth: 2,
      borderColor: '#fff',
    },
    markerText: {
      fontSize: 10,
      fontWeight: 'bold',
      color: '#333',
      marginTop: 2,
      backgroundColor: 'rgba(255,255,255,0.8)',
      paddingHorizontal: 4,
      paddingVertical: 1,
      borderRadius: 3,
    },
    buttonContainer: {
      position: 'absolute',
      bottom: 20,
      left: 20,
      right: 20,
      backgroundColor: 'rgba(255,255,255,0.9)',
      borderRadius: 8,
      padding: 10,
    },
    predictionInfo: {
      position: 'absolute',
      top: 50,
      left: 20,
      right: 20,
      backgroundColor: 'rgba(255,255,255,0.95)',
      borderRadius: 12,
      padding: 15,
      shadowColor: '#000',
      shadowOffset: { width: 0, height: 2 },
      shadowOpacity: 0.25,
      shadowRadius: 3.84,
      elevation: 5,
      zIndex: 1000,
    },
    predictionInfoMinimized: {
      padding: 8,
    },
    predictionHeader: {
      flexDirection: 'row',
      justifyContent: 'space-between',
      alignItems: 'center',
      marginBottom: 10,
    },
    predictionContent: {
      // Content wrapper for when not minimized
    },
    minimizeButton: {
      backgroundColor: '#f0f0f0',
      borderRadius: 15,
      width: 30,
      height: 30,
      justifyContent: 'center',
      alignItems: 'center',
    },
    minimizeButtonText: {
      fontSize: 16,
      color: '#666',
      fontWeight: 'bold',
    },
    predictionTitle: {
      fontSize: 16,
      fontWeight: 'bold',
      color: '#007AFF',
      flex: 1,
    },
    predictionText: {
      fontSize: 14,
      color: '#333',
      marginBottom: 5,
    },
    predictionLabel: {
      fontWeight: '600',
      color: '#666',
    },
    // New styles for DispatchContext integration
    counterContainer: {
      backgroundColor: '#fff',
      padding: 16,
      margin: 16,
      borderRadius: 12,
      shadowColor: '#000',
      shadowOffset: { width: 0, height: 2 },
      shadowOpacity: 0.1,
      shadowRadius: 3.84,
      elevation: 5,
    },
    counterTitle: {
      fontSize: 18,
      fontWeight: 'bold',
      color: '#2c3e50',
      marginBottom: 12,
      textAlign: 'center',
    },
    counterControls: {
      flexDirection: 'row',
      alignItems: 'center',
      justifyContent: 'center',
      marginBottom: 8,
    },
    counterButton: {
      backgroundColor: '#3498db',
      width: 40,
      height: 40,
      borderRadius: 20,
      justifyContent: 'center',
      alignItems: 'center',
      marginHorizontal: 10,
    },
    counterButtonText: {
      color: 'white',
      fontSize: 20,
      fontWeight: 'bold',
    },
    counterValue: {
      fontSize: 32,
      fontWeight: 'bold',
      color: '#2c3e50',
      minWidth: 60,
      textAlign: 'center',
    },
    resetButton: {
      backgroundColor: '#e74c3c',
      paddingHorizontal: 12,
      paddingVertical: 6,
      borderRadius: 12,
      marginLeft: 15,
    },
    resetButtonText: {
      color: 'white',
      fontSize: 12,
      fontWeight: 'bold',
    },
    counterDescription: {
      fontSize: 14,
      color: '#7f8c8d',
      textAlign: 'center',
      fontStyle: 'italic',
    },
    statsContainer: {
      backgroundColor: '#fff',
      padding: 16,
      margin: 16,
      marginTop: 0,
      borderRadius: 12,
      shadowColor: '#000',
      shadowOffset: { width: 0, height: 2 },
      shadowOpacity: 0.1,
      shadowRadius: 3.84,
      elevation: 5,
    },
    statsTitle: {
      fontSize: 18,
      fontWeight: 'bold',
      color: '#2c3e50',
      marginBottom: 12,
      textAlign: 'center',
    },
    errorContainer: {
      alignItems: 'center',
      padding: 16,
    },
    errorText: {
      color: '#e74c3c',
      fontSize: 14,
      fontStyle: 'italic',
      textAlign: 'center',
      marginBottom: 8,
    },
    retryButton: {
      backgroundColor: '#e74c3c',
      paddingHorizontal: 16,
      paddingVertical: 8,
      borderRadius: 6,
    },
    retryButtonText: {
      color: 'white',
      fontWeight: 'bold',
    },
    statsGrid: {
      flexDirection: 'row',
      flexWrap: 'wrap',
      justifyContent: 'space-between',
    },
    statCard: {
      backgroundColor: '#f8f9fa',
      padding: 16,
      borderRadius: 8,
      alignItems: 'center',
      width: '48%',
      marginBottom: 10,
    },
  
    emsBasesContainer: {
      backgroundColor: '#fff',
      padding: 16,
      margin: 16,
      marginTop: 0,
      borderRadius: 12,
      shadowColor: '#000',
      shadowOffset: { width: 0, height: 2 },
      shadowOpacity: 0.1,
      shadowRadius: 3.84,
      elevation: 5,
    },
    emsBasesTitle: {
      fontSize: 18,
      fontWeight: 'bold',
      color: '#2c3e50',
      marginBottom: 12,
    },
    loader: {
      marginVertical: 20,
    },
    baseCard: {
      backgroundColor: '#f8f9fa',
      padding: 12,
      marginBottom: 8,
      borderRadius: 8,
      borderLeftWidth: 4,
      borderLeftColor: '#e74c3c',
    },
    baseName: {
      fontSize: 14,
      fontWeight: 'bold',
      color: '#2c3e50',
      marginBottom: 6,
    },
    baseStats: {
      flexDirection: 'row',
      justifyContent: 'space-between',
      marginBottom: 4,
    },
    baseStatText: {
      fontSize: 12,
      color: '#7f8c8d',
    },
    baseCoords: {
      fontSize: 11,
      color: '#95a5a6',
      fontFamily: 'monospace',
    },
    moreBasesText: {
      fontSize: 12,
      color: '#95a5a6',
      fontStyle: 'italic',
      textAlign: 'center',
      marginTop: 8,
    },
    mapSection: {
      backgroundColor: '#fff',
      margin: 16,
      marginTop: 0,
      borderRadius: 12,
      shadowColor: '#000',
      shadowOffset: { width: 0, height: 2 },
      shadowOpacity: 0.1,
      shadowRadius: 3.84,
      elevation: 5,
      overflow: 'hidden',
    },
    mapTitle: {
      fontSize: 18,
      fontWeight: 'bold',
      color: '#2c3e50',
      padding: 16,
      paddingBottom: 8,
    },
    mapContainer: {
      height: 300,
      borderRadius: 8,
      margin: 16,
      marginTop: 0,
      overflow: 'hidden',
    },
    // New styles for dispatch selection
    dispatchSelectionContainer: {
      backgroundColor: '#fff',
      padding: 16,
      margin: 16,
      borderRadius: 12,
      shadowColor: '#000',
      shadowOffset: { width: 0, height: 2 },
      shadowOpacity: 0.1,
      shadowRadius: 3.84,
      elevation: 5,
    },
    dispatchSelectionTitle: {
      fontSize: 18,
      fontWeight: 'bold',
      color: '#2c3e50',
      marginBottom: 12,
      textAlign: 'center',
    },
    toggleContainer: {
      flexDirection: 'row',
      backgroundColor: '#f8f9fa',
      borderRadius: 8,
      marginBottom: 16,
      padding: 4,
    },
    toggleButton: {
      flex: 1,
      paddingVertical: 8,
      paddingHorizontal: 12,
      borderRadius: 6,
      alignItems: 'center',
    },
    activeToggle: {
      backgroundColor: '#007AFF',
    },
    toggleText: {
      fontSize: 14,
      fontWeight: '600',
      color: '#666',
    },
    activeToggleText: {
      color: '#fff',
    },
    dispatchPickerContainer: {
      backgroundColor: '#f8f9fa',
      padding: 12,
      borderRadius: 8,
    },
    pickerLabel: {
      fontSize: 14,
      fontWeight: '600',
      color: '#333',
      marginBottom: 8,
    },
    pickerContainer: {
      backgroundColor: '#fff',
      borderRadius: 8,
      borderWidth: 1,
      borderColor: '#ddd',
      marginBottom: 12,
    },
    picker: {
      height: 50,
    },
    selectedDispatchInfo: {
      backgroundColor: '#fff',
      padding: 12,
      borderRadius: 8,
      borderLeftWidth: 4,
      borderLeftColor: '#007AFF',
    },
    selectedDispatchTitle: {
      fontSize: 16,
      fontWeight: 'bold',
      color: '#2c3e50',
      marginBottom: 8,
    },
    dispatchInfoText: {
      fontSize: 14,
      color: '#666',
      marginBottom: 4,
    },
    loadingText: {
      fontSize: 14,
      color: '#007AFF',
      textAlign: 'center',
      fontStyle: 'italic',
    },
    noDispatchesText: {
      fontSize: 14,
      color: '#666',
      textAlign: 'center',
      fontStyle: 'italic',
    },
  })
