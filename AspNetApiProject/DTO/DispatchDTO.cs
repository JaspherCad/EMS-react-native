using System.ComponentModel.DataAnnotations;

namespace AspNetApiProject.DTO
{
    // INPUT DTO - matches FastAPI PredictionRequest
    public class DispatchRequest
    {

        // [Required]
        [RegularExpression("^(male|female|robot)")]
        public string? PatientGender { get; set; } = string.Empty;

        [Required]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120")]
        public int PatientAge { get; set; }

        // [Required]
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string? PatientName { get; set; } = string.Empty;

        // [Required]
        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? PatientAddress { get; set; } = string.Empty;

        [Required]
        [Range(14.60, 14.68, ErrorMessage = "Latitude must be between 14.60 and 14.68 (Marikina area)")]
        public double Latitude { get; set; }

        [Required]
        [Range(121.07, 121.13, ErrorMessage = "Longitude must be between 121.07 and 121.13 (Marikina area)")]
        public double Longitude { get; set; }

        [Required]
        [RegularExpression("^(low|medium|high)$", ErrorMessage = "Severity must be 'low', 'medium', or 'high'")]
        public string Severity { get; set; } = string.Empty;


        public int SelectedHospitalId { get; set; }

        public int SelectedEmsBaseId { get; set; } 

        [Required]
        [StringLength(50, ErrorMessage = "Condition cannot exceed 50 characters")]
        public string Condition { get; set; } = string.Empty;
    }

    // OUTPUT DTOs - matches FastAPI PredictionResponse
    public class HospitalInfo
    {
        public int? Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Level { get; set; } = string.Empty;
        public List<double>? Coords { get; set; } = new();
        public double? DistanceKm { get; set; }
    }


    public class PatientInfo
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientGender { get; set; } = string.Empty;
        public int PatientAge { get; set; }
        public string PatientAddress { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }


    public class EmsBaseInfo
    {
        public int? BaseId { get; set; }
        public string? BaseName { get; set; } = string.Empty;
        public List<double>? Coords { get; set; } = new();
        public double? DistanceKm { get; set; }
        public double? TimeMin { get; set; }
        public bool? IsRoadDistance { get; set; }

        public ICollection<UserInfo>? Drivers { get; set; } = new List<UserInfo>();

        //lists of dispatches
        public ICollection<DispatchSummary>? Dispatches { get; set; } = new List<DispatchSummary>();

    }

    public class TimeComponents
    {
        public double DispatchTime { get; set; }
        public double TimeToPatient { get; set; }
        public double OnSceneTime { get; set; }
        public double TimeToHospital { get; set; }
        public double HandoverTime { get; set; }
        public double TotalTime { get; set; }
    }

    public class DispatchResponse
    {

        // add whoDispatchedId and PatientsInfo
        public Guid WhoDispatchedId { get; set; }
        public UserInfo? WhoDispatched { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public int? DispatchId { get; set; }

        public PatientInfo? Patient { get; set; }
        public HospitalInfo? Hospital { get; set; }
        public EmsBaseInfo? EmsBase { get; set; }
        public TimeComponents? TimeComponents { get; set; }
        public bool IsFallbackCalculation { get; set; }
        public List<string> Errors { get; set; } = new();
    }

    // Internal DTO for FastAPI communication
    public class FastApiPredictionRequest
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
        public string severity { get; set; } = string.Empty;
        public string condition { get; set; } = string.Empty;
    }

    public class FastApiPredictionResponse
    {
        public FastApiHospital hospital { get; set; } = new();
        public FastApiEmsBase ems_base { get; set; } = new();
        public FastApiTimeComponents time_components { get; set; } = new();
        public bool is_fallback_calculation { get; set; }
    }

    public class FastApiHospital
    {
        public int id { get; set; }
        public string name { get; set; } = string.Empty;
        public string level { get; set; } = string.Empty;
        public List<double> coords { get; set; } = new();
        public double distance_km { get; set; }
    }

    public class FastApiEmsBase
    {
        public int base_id { get; set; }
        public string base_name { get; set; } = string.Empty;
        public List<double> coords { get; set; } = new();
        public double distance_km { get; set; }
        public double time_min { get; set; }
        public bool is_road_distance { get; set; }
    }

    public class FastApiTimeComponents
    {
        public double dispatch_time { get; set; }
        public double time_to_patient { get; set; }
        public double on_scene_time { get; set; }
        public double time_to_hospital { get; set; }
        public double handover_time { get; set; }
        public double total_time { get; set; }
    }

    // Status update DTOs
    public class UpdateDispatchStatusRequest
    {
        [Required]
        public Models.DispatchStatus Status { get; set; }
        
        public string? Notes { get; set; }
    }

    // Driver assignment and location DTOs
    public class AssignDriverRequest
    {
        [Required]
        public int DispatchId { get; set; }
        
        [Required]
        public Guid DriverId { get; set; }
    }

    public class UpdateDriverLocationRequest
    {
        [Required]
        public int DispatchId { get; set; }
        
        [Required]
        [Range(14.60, 14.68, ErrorMessage = "Latitude must be between 14.60 and 14.68 (Marikina area)")]
        public double Latitude { get; set; }

        [Required]
        [Range(121.07, 121.13, ErrorMessage = "Longitude must be between 121.07 and 121.13 (Marikina area)")]
        public double Longitude { get; set; }
    }

    public class DriverLocationResponse
    {
        public int DispatchId { get; set; }
        public Guid? DriverId { get; set; }
        public string? DriverName { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public DateTime? LastUpdated { get; set; }
        public bool IsAssigned { get; set; }
    }

    // Report DTOs
    public class DispatchListResponse
    {
        public List<DispatchSummary> Dispatches { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class DispatchSummary
    {
        public int Id { get; set; }
        public DateTime CreationTime { get; set; }
        public Models.DispatchStatus Status { get; set; }
        public DateTime? StatusUpdatedAt { get; set; }
        public string Severity { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public string HospitalName { get; set; } = string.Empty;
        public string EmsBaseName { get; set; } = string.Empty;
        public string DispatcherName { get; set; } = string.Empty;

        public UserInfo WhoDispatched { get; set; }
        public double? EstimatedTotalTimeMin { get; set; }
    }

    public class DispatchListResponseV2Preferred
    {
        public List<DispatchSummaryV2Preferred> Dispatches { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }

    public class DispatchSummaryV2Preferred
    {
        public int Id { get; set; }
        public DateTime CreationTime { get; set; }
        public Models.DispatchStatus Status { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string Condition { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        
        // Patient coordinates (userLat/userLon in frontend)
        public double UserLat { get; set; }  // patientLat actually
        public double UserLon { get; set; }  // patientLon actually
        
        // Hospital coordinates and info
        public double HospitalLat { get; set; }
        public double HospitalLon { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public string HospitalLevel { get; set; } = string.Empty;
        
        // Distance and time info
        public double Distance { get; set; }  // distanceKm
        public double TotalTime { get; set; }  // totalTime in minutes
        
        // Prediction flags
        public bool Prediction { get; set; } = true;  // always true for dispatches
        public bool IsRecommended { get; set; }  // whether this was AI recommended hospital
        
        // Additional dispatch info
        public string DispatcherName { get; set; } = string.Empty;
        public string EmsBaseName { get; set; } = string.Empty;
        public DateTime? StatusUpdatedAt { get; set; }
    }
    

    public class ResponseTimeReport
    {
        public double AverageResponseTimeMinutes { get; set; }
        public double MedianResponseTimeMinutes { get; set; }
        public int TotalDispatches { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public class HospitalUtilizationReport
    {
        public List<HospitalUsageStats> Hospitals { get; set; } = new();
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public class HospitalUsageStats
    {
        public int HospitalId { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public int TotalDispatches { get; set; }
        public double AverageDistance { get; set; }
        public string MostCommonCondition { get; set; } = string.Empty;
    }

    public class PerformanceMetrics
    {
        public int TotalDispatches { get; set; }
        public int CompletedDispatches { get; set; }
        public int CancelledDispatches { get; set; }
        public double CompletionRate { get; set; }
        public double AverageResponseTime { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}
