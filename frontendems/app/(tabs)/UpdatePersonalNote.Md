NEW UPDATE: VIBE CODED PART

PERSONAL NOTE:

BEFORE:
1: goto predict.tsx and input the necessary 4 minimum api reqs
{
  "latitude": 14.656154013461176,
  "longitude": 121.11534118652345,
  "severity": "medium",
  "condition": "Fracture",
  
}

THEN we predict the hospital using api.Predict()    


2: and ems base THEN PUSH IT TO index.tsx where we can see the route
router.push({
                pathname: '/(tabs)',
                params: {
                    userLat: lat.toString(), //patientLat actually
                    userLon: lon.toString(), //patientLon actually
                    // #note: DO NOT DELETE! Now instead of response.hospital.coords, we pick the SELECT HOSPI

##          Imagine PREDICT.val ito... because we rely on predict here rather than human choice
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

3: the index.tsx will recieve that as parameter than just plot it... basically it works!!
BUt it onl relies on PARAMTER which we ""CANT VIEW PAST PLOTS"".. so here's the updated.



# UPDATED
1: same process: 
go to Predict.tsx BUT this time we only click "Suggest" button using api.predict-only({
  "latitude": 14.656154013461176,
  "longitude": 121.11534118652345,
  "severity": "medium",
  "condition": "Fracture",
  "SelectedHospitalId": 1,
})
Where it returns SAME API from GABGAB's API!... again we DONT PLOT just highlight recos.

2: then we highlight the predicted hospital and emsbase on that

3: BUT this time it is only "RECOMMENDATION" then we manually pic if it is the correct hospital...

### SO THIS IS MORE REALISTIC AS MAYBE WE ONLY CARE HERE FOR AI INTEGRATION RATHER THAN WHOLE SYSTEM CHANGE...

3: INSTEAD of the index.tsx (where plot happens) rely on PARAMETER (one time result) we use
# DISPATCHv2
to select and plot user loc and hospital loc BASED ON DISPATCHID.. so basically pick DISPATCH on List<> of dispatch

so we can dynamically change the plot result by picking from List<> of dispathces.. that's alll