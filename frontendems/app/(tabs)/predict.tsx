import { Link, Stack, router } from 'expo-router';
import { StyleSheet, Text, View, TextInput, Button, Alert, Platform, Modal, TouchableOpacity, ScrollView, RefreshControl, ActivityIndicator } from 'react-native';
import { SafeAreaView } from 'react-native-safe-area-context';
import { Picker } from '@react-native-picker/picker';
import { WebView } from 'react-native-webview';
import { useEffect, useState } from 'react';
import { predict, getAllHospitals, predictOnlyDoNotSaveDatabase } from '@/apiCalls/api';
import { EmsBaseInfo, useDispatch } from '../../contexts/DispatchContext';





// #info: 
/*

1: this is where we predict value.
simple map:
INPUT -> SEND TO API -> OUTPUT

2: Send the output to screen index: 

(tabs)/index have:
[userCoordinates, hospitalCoordinates, routeCoordinates].

then we replace its value with:

[
    [longitude, latitude], 

    [predictedHospitalCoordinates.longitude, predictedHospitalCoordinates.latitude],

    [well, routeCoordinates is computed inside (tabs)/index... so keep that.]

]
*/
// #end-info: 


// #warning
/* 
UPDATE 12/09/2025 
drop down lists of hospital
    show all hospital BUT highlighs the recommended hospital and show why it is the recommended hospital. maybe show severity, location wise, etc etc.

drop down lists of ambulances
    show active (online) hospital user drivers.
    pick them.







*/
// #end-warning





type HospitaltType = {
    id: number;
    name: string;
    latitude?: number;
    longitude?: number;
};




export default function Predict() {
    // Use the DispatchContext
    const {
        emsBases,
        isLoading: emsLoading,
        error: emsError,
        count,
        incrementCount,
        decrementCount,
        refreshEmsData,
        getTotalDrivers,
        getDriversByBaseId,
        getEmsBaseById,
    } = useDispatch();

    // Existing state
    const [latitude, setLatitude] = useState('14.65');
    const [longitude, setLongitude] = useState('121.10');
    const [severity, setSeverity] = useState('medium');
    const [condition, setCondition] = useState('Fracture');
    const [showMapModal, setShowMapModal] = useState(false);
    const [allHospitals, setAllHospitals] = useState<HospitaltType[]>([])
    const [selectedHospitalId, setSelectedHospitalId] = useState<number | null>(null)

    //reco states
    const [recommendedEmsBaseId, setRecommendedEmsBaseId] = useState<number | null>(null)
    const [recommendedHospitalId, setRecommendedHospitalId] = useState<number | null>(null)

    // EMS Base selection state
    const [selectedEmsBaseId, setSelectedEmsBaseId] = useState<number | null>(null);
    const [selectedDriverId, setSelectedDriverId] = useState<string | null>(null);


    useEffect(() => { //use effect should not return PROMISES.
        const fetchAllHospital = async () => {
            const response = await getAllHospitals();
            if (response) {
                setAllHospitals(response);
                // Set the first hospital as default selection if no hospital is selected
                if (!selectedHospitalId && response.length > 0) {
                    setSelectedHospitalId(response[0].id);
                }
            }
        }
        fetchAllHospital()
    }, [])



    const handlePredict = async () => {
        const lat = parseFloat(latitude);
        const lon = parseFloat(longitude);

        if (isNaN(lat) || isNaN(lon)) {
            Alert.alert('Invalid Input', 'Please enter valid latitude and longitude');
            return;
        }

        const inputData = {
            latitude: lat,
            longitude: lon,
            severity: severity,
            condition: condition,
            patientGender: "male",
            patientAge: 34,
            patientName: "Juan Dela Cruz",
            patientAddress: "Brgy. Example, Marikina",
            SelectedHospitalId: selectedHospitalId,
            SelectedEmsBaseId: selectedEmsBaseId,

        };


        try {
            console.log('Input data:', JSON.stringify(inputData, null, 2));
            //#note: THIS IS THE SUBMISSION PART WHERE WE SAVE TO DATABASE... NOT RECOMMEND PRED
            const response = await predict(inputData);

            console.log('Prediction response:', response);


            //#warning: UPDATE! get response.hospital.id here then send that ID to LISTS of HOSPITAL as a recommendation rather than LOCKED hospital... sometimes we have to rely on human judgment than  rely on ai


            //  then instead of response.hospital.coords[0].toString(), 
            //we do selectedHospital.coords... where we setHospitalLists in API to fetch all hospital from backend.... 
            // + setSelectedHospita on pick.. ez right?




            // setRecommended hspital ID from AI prediction
            if (response.hospital && response.hospital.id) {
                // Only update if it's actually different to prevent unnecessary re-renders
                if (recommendedHospitalId !== response.hospital.id && recommendedEmsBaseId !== response.emsBase.baseId) {
                    setRecommendedHospitalId(response.hospital.id);
                    setRecommendedEmsBaseId(response.emsBase.baseId);

                }
                // Auto-select the recommended hospital if user hasn't made a choice yet
                if (!selectedHospitalId) {
                    setSelectedHospitalId(response.hospital.id);
                }
                if (!selectedEmsBaseId) {
                    setSelectedEmsBaseId(response.emsBase.baseId);
                }
            }

            // Get the selected hospital details from allHospitals list
            const selectedHospital = (allHospitals as HospitaltType[]).find((h) => h.id === selectedHospitalId);

            // If no hospital is selected, use the first available or the recommended one
            const hospitalToUse = selectedHospital ||
                (allHospitals as HospitaltType[]).find((h) => h.id === recommendedHospitalId) ||
                (allHospitals as HospitaltType[])[0];

            // Use selected hospital coordinates, fallback to predicted if not found
            const hospitalCoords = hospitalToUse && hospitalToUse.latitude && hospitalToUse.longitude ?
                [hospitalToUse.latitude, hospitalToUse.longitude] :
                response.hospital.coords;

            // SEND THE SELECTED DATA AS "PARAMETER"... 

            router.push({
                pathname: '/(tabs)',
                params: {
                    userLat: lat.toString(), //patientLat actually
                    userLon: lon.toString(), //patientLon actually
                    // #note: DO NOT DELETE! Now instead of response.hospital.coords, we pick the SELECT HOSPI
                    hospitalLat: hospitalCoords[0].toString(),
                    hospitalLon: hospitalCoords[1].toString(),
                    hospitalName: hospitalToUse?.name || response.hospital.name,
                    hospitalLevel: response.hospital.level,
                    distance: response.hospital.distanceKm.toString(),
                    totalTime: response.timeComponents.totalTime.toString(),
                    prediction: 'true',
                    isRecommended: (selectedHospitalId || hospitalToUse?.id) === recommendedHospitalId ? 'true' : 'false'
                }
            });

        } catch (error) {
            console.error('Error occurred while predicting:', error);
            Alert.alert('Error', 'Failed to get prediction. Please try again.');
        }


    };

    const handleMapMessage = (event: any) => {
        try {
            const data = JSON.parse(event.nativeEvent.data);
            if (data.type === 'locationSelected') {
                setLatitude(data.lat.toString());
                setLongitude(data.lng.toString());
                setShowMapModal(false);
                Alert.alert('Location Set', `Lat: ${data.lat.toFixed(6)}, Lng: ${data.lng.toFixed(6)}`);
            }
        } catch (error) {
            console.error('Error parsing map message:', error);
        }
    };

    const getMapHTML = () => {
        const currentLat = parseFloat(latitude) || 14.65;
        const currentLng = parseFloat(longitude) || 121.10;

        return `
      <!DOCTYPE html>
      <html>
      <head>
        <meta name="viewport" content="width=device-width, initial-scale=1.0">
        <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css" />
        <style>
          body { margin: 0; padding: 0; font-family: Arial, sans-serif; }
          #map { height: calc(100vh - 60px); width: 100vw; }
          #instructions { 
            height: 60px; 
            background: #007AFF; 
            color: white; 
            display: flex; 
            align-items: center; 
            justify-content: center; 
            font-size: 16px; 
            font-weight: bold;
          }
        </style>
        <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
      </head>
      <body>
        <div id="instructions">Tap on the map to select a location</div>
        <div id="map"></div>
        <script>
          const map = L.map('map').setView([${currentLat}, ${currentLng}], 13);
          
          L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '© OpenStreetMap contributors'
          }).addTo(map);
          
          let marker = L.marker([${currentLat}, ${currentLng}]).addTo(map);
          
          map.on('click', function(e) {
            const lat = e.latlng.lat;
            const lng = e.latlng.lng;
            
            // Remove existing marker
            if (marker) {
              map.removeLayer(marker);
            }
            
            // Add new marker
            marker = L.marker([lat, lng]).addTo(map);
            
            // Send coordinates back to React Native
            if (window.ReactNativeWebView) {
              window.ReactNativeWebView.postMessage(JSON.stringify({
                type: 'locationSelected',
                lat: lat,
                lng: lng
              }));
            }
          });
        </script>
      </body>
      </html>
    `;
    };

    return (
        <SafeAreaView style={styles.container}>
            <ScrollView
                contentContainerStyle={styles.scrollContainer}
                refreshControl={
                    <RefreshControl refreshing={emsLoading} onRefresh={refreshEmsData} />
                }
            >
                {/* Counter Demo - Shared with Dashboard */}
                <View style={styles.counterContainer}>
                    <Text style={styles.counterTitle}>📊 Shared Counter: {count}</Text>
                    <View style={styles.counterControls}>
                        <TouchableOpacity style={styles.counterButton} onPress={decrementCount}>
                            <Text style={styles.counterButtonText}>-</Text>
                        </TouchableOpacity>
                        <TouchableOpacity style={styles.counterButton} onPress={incrementCount}>
                            <Text style={styles.counterButtonText}>+</Text>
                        </TouchableOpacity>
                    </View>
                    <Text style={styles.counterDescription}>
                        Try switching tabs to see this stays in sync!
                    </Text>
                </View>

                <Text style={styles.title}>🏥 Hospital Prediction</Text>

                <View style={styles.inputContainer}>
                    <Text style={styles.label}>Location</Text>
                    <View style={styles.locationRow}>
                        <View style={styles.coordInput}>
                            <Text style={styles.coordLabel}>Latitude</Text>
                            <TextInput
                                style={styles.input}
                                value={latitude}
                                onChangeText={setLatitude}
                                placeholder="Latitude"
                                keyboardType="numeric"
                            />
                        </View>
                        <View style={styles.coordInput}>
                            <Text style={styles.coordLabel}>Longitude</Text>
                            <TextInput
                                style={styles.input}
                                value={longitude}
                                onChangeText={setLongitude}
                                placeholder="Longitude"
                                keyboardType="numeric"
                            />
                        </View>
                    </View>
                    <TouchableOpacity
                        style={styles.mapButton}
                        onPress={() => setShowMapModal(true)}
                    >
                        <Text style={styles.mapButtonText}>📍 Pick Location on Map</Text>
                    </TouchableOpacity>
                </View>

                <View style={styles.inputContainer}>
                    <Text style={styles.label}>Severity</Text>
                    <View style={styles.pickerContainer}>
                        <Picker
                            selectedValue={severity}
                            onValueChange={(itemValue) => setSeverity(itemValue)}
                            style={styles.picker}
                        >
                            <Picker.Item label="low" value="low" />
                            <Picker.Item label="medium" value="medium" />
                            <Picker.Item label="high" value="high" />
                        </Picker>
                    </View>
                </View>

                <View style={styles.inputContainer}>
                    <Text style={styles.label}>Condition</Text>
                    <View style={styles.pickerContainer}>
                        <Picker
                            selectedValue={condition}
                            onValueChange={(itemValue) => setCondition(itemValue)}
                            style={styles.picker}
                        >
                            <Picker.Item label="Minor injury" value="Minor injury" />
                            <Picker.Item label="Fever" value="Fever" />
                            <Picker.Item label="Laceration" value="Laceration" />
                            <Picker.Item label="Fracture" value="Fracture" />
                            <Picker.Item label="Moderate respiratory distress" value="Moderate respiratory distress" />
                            <Picker.Item label="Abdominal pain" value="Abdominal pain" />
                            <Picker.Item label="Heart attack" value="Heart attack" />
                            <Picker.Item label="Major trauma" value="Major trauma" />
                            <Picker.Item label="Stroke" value="Stroke" />
                        </Picker>
                    </View>
                </View>




                <View style={styles.inputContainer}>
                    <Text style={styles.label}>
                        Hospital
                        {recommendedHospitalId && (
                            <Text style={styles.recommendedLabel}> (AI Recommended: {(allHospitals as HospitaltType[]).find(h => h.id === recommendedHospitalId)?.name})</Text>
                        )}
                    </Text>
                    <View style={styles.pickerContainer}>
                        <Picker
                            selectedValue={selectedHospitalId || (allHospitals.length > 0 ? allHospitals[0].id : 1)}
                            onValueChange={(hospitalId) => setSelectedHospitalId(hospitalId)}
                            style={styles.picker}
                        >
                            {(allHospitals as HospitaltType[]).map((hospital) => (
                                <Picker.Item
                                    key={hospital.id}
                                    label={`${hospital.id === recommendedHospitalId ? '⭐ (AI Recommended) ' : ''}${hospital.name}`}
                                    value={hospital.id}
                                />
                            ))}
                        </Picker>
                    </View>
                </View>

                <View style={styles.buttonContainer}>
                    <TouchableOpacity
                        style={[styles.predictButton, { marginBottom: 10 }]}
                        onPress={async () => {
                            const lat = parseFloat(latitude);
                            const lon = parseFloat(longitude);
                            if (!isNaN(lat) && !isNaN(lon)) {
                                try {
                                    const form = {
                                        latitude: lat,
                                        longitude: lon,
                                        severity: severity,
                                        condition: condition,

                                        SelectedHospitalId: selectedHospitalId,
                                        SelectedEmsBaseId: 163, //#warning: DOESNT MATTER

                                    }
                                    const response = await predictOnlyDoNotSaveDatabase(form);
                                    if (response.hospital && response.hospital.id) {
                                 
                                            setRecommendedHospitalId(response.hospital.id);
                                            setRecommendedEmsBaseId(response.emsBase.baseId);

                                        
                                    }
                                } catch (error) {
                                    console.error('Error getting recommendation:', error);
                                }
                            }
                        }}
                    >
                        <Text style={styles.predictButtonText}>Get AI Recommendation</Text>
                    </TouchableOpacity>




                    {/* EMS Base and Driver Selection */}
                    <View style={styles.emsSection}>
                        <Text style={styles.emsSectionTitle}>🚑 EMS Base Selection</Text>

                        {emsError ? (
                            <View style={styles.errorContainer}>
                                <Text style={styles.errorText}>Error loading EMS data: {emsError}</Text>
                                <TouchableOpacity onPress={refreshEmsData} style={styles.retryButton}>
                                    <Text style={styles.retryButtonText}>Retry</Text>
                                </TouchableOpacity>
                            </View>
                        ) : emsLoading ? (
                            <View style={styles.loadingContainer}>
                                <ActivityIndicator size="large" color="#007AFF" />
                                <Text style={styles.loadingText}>Loading EMS bases...</Text>
                            </View>
                        ) : (
                            <>
                                <Text style={styles.emsStatsText}>
                                    📊 {emsBases.length} bases • {getTotalDrivers()} total drivers
                                </Text>

                                {/* EMS Base Selection */}
                                <View style={styles.baseSelectionContainer}>
                                    {recommendedHospitalId && (
                                        <Text style={styles.recommendedLabel}> (AI Recommended: {(emsBases as EmsBaseInfo[]).find(h => h.baseId === recommendedEmsBaseId)?.baseName})</Text>
                                    )}
                                    <Text style={styles.baseSelectionLabel}>Select EMS Base:</Text>
                                    {emsBases.map((base) => (
                                        <TouchableOpacity
                                            key={base.baseId}
                                            style={[
                                                styles.baseOption,
                                                selectedEmsBaseId === base.baseId && styles.selectedBaseOption,
                                                base.baseId === recommendedEmsBaseId && styles.recommendedBaseOption
                                            ]}
                                            onPress={() => {
                                                setSelectedEmsBaseId(base.baseId);
                                                setSelectedDriverId(null); // Reset driver selection
                                            }}
                                        >
                                            <Text style={[
                                                styles.baseName,
                                                base.baseId === recommendedEmsBaseId && styles.baseNameRecommended
                                            ]}>
                                                {base.baseId === recommendedEmsBaseId ? 
                                                    `⭐ (AI Recommended) ${base.baseName}` : 
                                                    base.baseName
                                                }
                                            </Text>

                                            {/* <Text style={styles.baseName}>
                                                {base.baseId === recommendedEmsBaseId ?
                                                    (`⭐ (AI Recommended) ' : ''}${base.baseName}`)

                                                    :
                                                    (base.baseName)
                                                }

                                            </Text> */}
                                            <Text style={styles.baseInfo}>
                                                👥 {base.drivers?.length || 0} drivers •
                                                📋 {base.dispatches?.length || 0} dispatches
                                            </Text>
                                            <Text style={styles.baseCoords}>
                                                📍 {base.coords[0].toFixed(4)}, {base.coords[1].toFixed(4)}
                                            </Text>
                                        </TouchableOpacity>
                                    ))}
                                </View>

                                {/* Driver Selection (if base is selected) */}
                                {selectedEmsBaseId && (
                                    <View style={styles.driverSelectionContainer}>
                                        <Text style={styles.driverSelectionLabel}>
                                            Select Driver from {getEmsBaseById(selectedEmsBaseId)?.baseName}:
                                        </Text>
                                        {getDriversByBaseId(selectedEmsBaseId).map((driver) => (
                                            <TouchableOpacity
                                                key={driver.id}
                                                style={[
                                                    styles.driverOption,
                                                    selectedDriverId === driver.id && styles.selectedDriverOption
                                                ]}
                                                onPress={() => setSelectedDriverId(driver.id)}
                                            >
                                                <Text style={styles.driverName}>{driver.fullName}</Text>
                                                <Text style={styles.driverEmail}>{driver.email}</Text>
                                            </TouchableOpacity>
                                        ))}
                                    </View>
                                )}
                            </>
                        )}
                    </View>

                    <Button
                        title="Create Dispatch"
                        onPress={handlePredict}
                        color="#28a745"
                    />
                </View>

            </ScrollView>

            {/* Map Modal */}
            <Modal
                visible={showMapModal}
                animationType="slide"
                presentationStyle="fullScreen"
            >
                <SafeAreaView style={styles.modalContainer}>
                    <View style={styles.modalHeader}>
                        <TouchableOpacity
                            style={styles.closeButton}
                            onPress={() => setShowMapModal(false)}
                        >
                            <Text style={styles.closeButtonText}>✕ Close</Text>
                        </TouchableOpacity>
                    </View>
                    <WebView
                        style={styles.webview}
                        source={{ html: getMapHTML() }}
                        onMessage={handleMapMessage}
                        javaScriptEnabled={true}
                        domStorageEnabled={true}
                        originWhitelist={['*']}
                    />
                </SafeAreaView>
            </Modal>
        </SafeAreaView>
    );
}

const styles = StyleSheet.create({
    container: {
        flex: 1,
        padding: 20,
        backgroundColor: '#fff',
    },
    title: {
        fontSize: 24,
        fontWeight: 'bold',
        textAlign: 'center',
        marginBottom: 20,
        color: '#333',
    },
    inputContainer: {
        marginBottom: 15,
    },
    label: {
        fontSize: 16,
        fontWeight: '600',
        marginBottom: 5,
        color: '#333',
    },
    recommendedLabel: {
        fontSize: 14,
        fontWeight: '500',
        color: '#007AFF',
    },
    locationRow: {
        flexDirection: 'row',
        gap: 10,
        marginBottom: 10,
    },
    coordInput: {
        flex: 1,
    },
    coordLabel: {
        fontSize: 14,
        fontWeight: '500',
        marginBottom: 5,
        color: '#666',
    },
    input: {
        borderWidth: 1,
        borderColor: '#ddd',
        borderRadius: 8,
        padding: Platform.OS === 'ios' ? 12 : 8,
        fontSize: 16,
        backgroundColor: '#f9f9f9',
    },
    mapButton: {
        backgroundColor: '#007AFF',
        padding: 12,
        borderRadius: 8,
        alignItems: 'center',
        marginTop: 5,
    },
    mapButtonText: {
        color: '#fff',
        fontSize: 16,
        fontWeight: '600',
    },
    pickerContainer: {
        borderWidth: 1,
        borderColor: '#ddd',
        borderRadius: 8,
        backgroundColor: '#f9f9f9',
        overflow: 'hidden',
    },
    picker: {
        height: Platform.OS === 'ios' ? 200 : 50,
    },
    buttonContainer: {
        marginTop: 20,
        borderRadius: 8,
        overflow: 'hidden',
    },
    predictButton: {
        backgroundColor: '#007AFF',
        padding: 12,
        borderRadius: 8,
        alignItems: 'center',
    },
    predictButtonText: {
        color: '#fff',
        fontSize: 16,
        fontWeight: '600',
    },
    modalContainer: {
        flex: 1,
        backgroundColor: '#fff',
    },
    modalHeader: {
        padding: 15,
        backgroundColor: '#f8f8f8',
        borderBottomWidth: 1,
        borderBottomColor: '#ddd',
    },
    closeButton: {
        backgroundColor: '#ff3b30',
        padding: 10,
        borderRadius: 8,
        alignItems: 'center',
        alignSelf: 'flex-end',
    },
    closeButtonText: {
        color: '#fff',
        fontSize: 16,
        fontWeight: '600',
    },
    webview: {
        flex: 1,
    },
    link: {
        marginTop: 15,
        paddingVertical: 15,
    },
    // New styles for DispatchContext integration
    scrollContainer: {
        flexGrow: 1,
    },
    counterContainer: {
        backgroundColor: '#f0f8ff',
        padding: 12,
        margin: 16,
        borderRadius: 8,
        alignItems: 'center',
        borderWidth: 1,
        borderColor: '#007AFF',
    },
    counterTitle: {
        fontSize: 16,
        fontWeight: 'bold',
        color: '#007AFF',
        marginBottom: 8,
    },
    counterControls: {
        flexDirection: 'row',
        alignItems: 'center',
        marginBottom: 6,
    },
    counterButton: {
        backgroundColor: '#007AFF',
        width: 30,
        height: 30,
        borderRadius: 15,
        justifyContent: 'center',
        alignItems: 'center',
        marginHorizontal: 10,
    },
    counterButtonText: {
        color: 'white',
        fontSize: 16,
        fontWeight: 'bold',
    },
    counterDescription: {
        fontSize: 12,
        color: '#666',
        textAlign: 'center',
        fontStyle: 'italic',
    },
    emsSection: {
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
    emsSectionTitle: {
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
    loadingContainer: {
        alignItems: 'center',
        padding: 20,
    },
    loadingText: {
        color: '#007AFF',
        fontSize: 14,
        marginTop: 8,
    },
    emsStatsText: {
        fontSize: 14,
        color: '#666',
        textAlign: 'center',
        marginBottom: 16,
        backgroundColor: '#f8f9fa',
        padding: 8,
        borderRadius: 6,
    },
    baseSelectionContainer: {
        marginBottom: 16,
    },
    baseSelectionLabel: {
        fontSize: 16,
        fontWeight: '600',
        color: '#333',
        marginBottom: 8,
    },
    baseOption: {
        backgroundColor: '#f8f9fa',
        padding: 12,
        marginBottom: 8,
        borderRadius: 8,
        borderWidth: 1,
        borderColor: '#e9ecef',
    },
    selectedBaseOption: {
        backgroundColor: '#e3f2fd',
        borderColor: '#007AFF',
        borderWidth: 2,
    },
    baseName: {
        fontSize: 14,
        fontWeight: 'bold',
        color: '#2c3e50',
        marginBottom: 4,
    },
    baseNameRecommended: {
        color: '#28a745',
        fontSize: 14,
        fontWeight: 'bold',
    },
    recommendedBaseOption: {
        backgroundColor: '#d4edda',
        borderColor: '#28a745',
        borderWidth: 2,
        shadowColor: '#28a745',
        shadowOffset: { width: 0, height: 2 },
        shadowOpacity: 0.2,
        shadowRadius: 4,
        elevation: 3,
    },
    baseName_recommended: {
        backgroundColor: '#c0ffe0ff',
        borderColor: '#00ff48ff',
        borderWidth: 2,
    },
    baseInfo: {
        fontSize: 12,
        color: '#666',
        marginBottom: 2,
    },
    baseCoords: {
        fontSize: 11,
        color: '#95a5a6',
        fontFamily: 'monospace',
    },
    driverSelectionContainer: {
        marginTop: 8,
        padding: 12,
        backgroundColor: '#f1f8ff',
        borderRadius: 8,
    },
    driverSelectionLabel: {
        fontSize: 14,
        fontWeight: '600',
        color: '#333',
        marginBottom: 8,
    },
    driverOption: {
        backgroundColor: '#fff',
        padding: 10,
        marginBottom: 6,
        borderRadius: 6,
        borderWidth: 1,
        borderColor: '#e9ecef',
    },
    selectedDriverOption: {
        backgroundColor: '#e8f5e8',
        borderColor: '#28a745',
        borderWidth: 2,
    },
    driverName: {
        fontSize: 13,
        fontWeight: 'bold',
        color: '#2c3e50',
        marginBottom: 2,
    },
    driverEmail: {
        fontSize: 11,
        color: '#666',
    },
});
