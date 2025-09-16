using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetApiProject.Models
{
    public enum DispatchStatus
    {
        Created = 0,           // Just created, waiting for EMS
        EmsDispatched = 1,     // EMS unit has been notified/dispatched
        EnRoute = 2,           // EMS is on the way to patient
        OnScene = 3,           // EMS arrived at scene


        // IF  status === 0,1,2,3 SHOW [userLocation,patientLocation]
        // ELSE SHOW [patientLocation,hospitalLocation] 


        PatientPickedUp = 4,   // Patient is in ambulance
        EnRouteToHospital = 5, // Heading to hospital
        AtHospital = 6,        // Arrived at hospital
        PatientHandedOver = 7, // Patient transferred to hospital
        Completed = 8,         // Mission completed
        Cancelled = 9          // Dispatch was cancelled
    }

    //     input: 
    // {
    //   "latitude": 14.65,
    //   "longitude": 121.10,
    //   "severity": "medium",
    //   "condition": "Fracture"
    // }



    // output:
    // {
    //     "hospital": {
    //         "id": 1,
    //         "name": "Amang Rodriguez Memorial Medical Center",
    //         "level": "3",
    //         "coords": [
    //             14.6361025,
    //             121.0984445
    //         ],
    //         "distance_km": 1.5543661172970407
    //     },
    //     "ems_base": {
    //         "base_id": 166,
    //         "base_name": "166 Base - CHO Office, Barangay Sto.niño",
    //         "coords": [
    //             14.6399746,
    //             121.0965973
    //         ],
    

    // theoriticially: ems base as ambulacne so i need userDriver current position

    //         "distance_km": 1.1733404026496732,
    //         "time_min": 1.7600106039745098,
    //         "is_road_distance": false
    //     },
    //     "time_components": {
    //         "dispatch_time": 2.0,
    //         "time_to_patient": 1.7600106039745098,
    //         "on_scene_time": 10.0,
    //         "time_to_hospital": 0.2307999682325173,
    //         "handover_time": 5.0,
    //         "total_time": 18.990810572207028
    //     },
    //     "is_fallback_calculation": false
    // }

    public class Dispatch
    {
        public int Id { get; set; }
        public Guid WhoDispatchedId { get; set; }

        public ApplicationUser WhoDispatchedUser { get; set; }

        public DateTime CreationTime { get; set; }

        // Status tracking - defaults to Created
        public DispatchStatus Status { get; set; } = DispatchStatus.Created;
        public DateTime? StatusUpdatedAt { get; set; }
        public Guid? StatusUpdatedBy { get; set; }

        public int HospitalId { get; set; }

        public Hospital Hospital { get; set; }

        public int EmsBaseId { get; set; } //aka ambulance

        public EmsBase EmsBase { get; set; } //aka ambulance

        // Optional Driver relationship (who will pick up patient)
        public Guid? DriverId { get; set; }
        public ApplicationUser? Driver { get; set; }

        // Driver's current location (updated in real-time)
        public double? DriverCurrentLatitude { get; set; }
        public double? DriverCurrentLongitude { get; set; }
        public DateTime? DriverLocationUpdatedAt { get; set; }

        // Optional Patient relationship
        public int? PatientId { get; set; }
        public Patient? Patient { get; set; }

        // #note:  INPUT

        // Emergency location (where incident occurred)
        public double EmergencyLatitude { get; set; }
        public double EmergencyLongitude { get; set; }

        // Patient condition
        public string Severity { get; set; } = string.Empty; // "low", "medium", "high"
        public string Condition { get; set; } = string.Empty; // "Fracture", "Heart Attack", etc.

        // #end-note:  INPUT

        // Calculated results 
        public double? DistanceToHospitalKm { get; set; }
        public double? DistanceToEmsBaseKm { get; set; }
        public double? EstimatedTotalTimeMin { get; set; }
        public bool IsFallbackCalculation { get; set; }

    }

    // MANY TO ONE HOSPITAL
    //dispatch 1 : hospital 2
    //dispatch 2 : hospital 2
    //dispatch 3 : hospital 1
    //dispatch 4 : hospital 2
    //dispatch 5 : hospital 5
    //dispatch 6 : hospital 2


    //MANY TO ONE EMSBASE



}
