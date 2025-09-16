using AspNetApiProject.DTO;
using AspNetApiProject.Data;
using AspNetApiProject.Models;
using AspNetApiProject.Services.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Text;
using System.Text.Json;


//TODO:
//#error Sept 06 2025 (3:46pm)
/*
FK_Dispatches_EmsBases_EmsBaseId --prefill EmsBases... bruh

MessageText: insert or update on table "Dispatches" violates foreign key constraint "FK_Dispatches_EmsBases_EmsBaseId"

maybe also HospitalId....
*/

// #end-error
//
namespace AspNetApiProject.Services
{
    public class DispatchService : IDispatchService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<DispatchService> _logger;
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<AspNetApiProject.Hubs.DispatchesHub> _hubContext;

        public DispatchService(
            HttpClient httpClient, 
            ILogger<DispatchService> logger, 
            IConfiguration configuration, 
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager,
            IHubContext<AspNetApiProject.Hubs.DispatchesHub> hubContext)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
            _context = context;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        /*
        CreateDispatchAsync -> (calls) CallMLPredictionAsync (calls FastAPI) -> returns prediction (or null on failure)
        */


        public async Task<FastApiPredictionResponse?> CallMLPredictionAsync(DispatchRequest request)
        //minimize this


        {
            try
            {
                //  create api request -> serialize to json
                //  ->StringContent(StringJson, Encoding, MediaTypeHeaderValue)
                //  -> htmlClientPostAsync



                // returns JSON RESPONSE -> ReadAsStringAsync
                // Deserialize to FastApiPredictionResponse
                var fastApiRequest = new FastApiPredictionRequest
                {
                    latitude = request.Latitude,
                    longitude = request.Longitude,
                    severity = request.Severity.ToLower(),
                    condition = request.Condition
                };

                // get api url from config
                var fastApiUrl = _configuration["FastApi:BaseUrl"] ?? "http://localhost:8000";
                var endpoint = $"{fastApiUrl}/predict";

                _logger.LogInformation("fast api request: {fastApiRequest}", fastApiRequest);

                // JSONize the fastApiRequest serialize.
                var json = JsonSerializer.Serialize(fastApiRequest, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });


                //                StringContent(String, Encoding, MediaTypeHeaderValue)
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                _logger.LogInformation(content.ToString());
                _logger.LogInformation("Calling FastAPI at {Endpoint} with data: {Data}", endpoint, json);

                var response = await _httpClient.PostAsync(endpoint, content);

                if (response.IsSuccessStatusCode)
                //return raw DESERIALIZED prediction JSON
                {
                    var responseJson = await response.Content.ReadAsStringAsync();
                    var prediction = JsonSerializer.Deserialize<FastApiPredictionResponse>(responseJson, new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    });

                    _logger.LogInformation("Successfully received prediction from FastAPI");
                    return prediction;
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogError("FastAPI returned error: {StatusCode} - {Content}", response.StatusCode, errorContent);
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling FastAPI ML service");
                return null;
            }
        }



        // output: CallMLPredictionAsync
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













        //so instead of saving to database, we just call the ML predict, send the same format BUT all from predicted values only
        public async Task<DispatchResponse> RecommendDispatchAsync(DispatchRequest request, Guid userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                _logger.LogInformation("Creating dispatch for user {UserId}", userId);

                // Step 1: Call FastAPI ML service for prediction
                var prediction = await CallMLPredictionAsync(request);
                // DESERIALIZED prediction JSON
                if (prediction == null)
                {
                    return new DispatchResponse
                    {
                        Success = false,
                        Message = "Failed to get prediction from ML service",
                        Errors = new List<string> { "ML service unavailable" }
                    };
                }
                _logger.LogInformation(prediction.ToString());


                //create patient data.
                // basically, all input is the Patient info.. but for fun let's add patient details such as name.. etc.
                var patient = new Models.Patient
                {
                    Name = request.PatientName,
                    Gender = request.PatientGender,
                    Age = request.PatientAge,
                    Address = request.PatientAddress,
                    //#note: four basic request.
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    Severity = request.Severity,
                    Condition = request.Condition
                };


                var dispatch = new Models.Dispatch
                {
                    // output: CallMLPredictionAsync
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
                    // #note:} == prediction variable

                    WhoDispatchedId = userId,
                    CreationTime = DateTime.UtcNow,
                    HospitalId = prediction.hospital.id,
                    EmsBaseId = prediction.ems_base.base_id,
                    PatientId = patient.Id,
                    EmergencyLatitude = request.Latitude,
                    EmergencyLongitude = request.Longitude,
                    Severity = request.Severity,
                    Condition = request.Condition,
                    DistanceToHospitalKm = prediction.hospital.distance_km,
                    DistanceToEmsBaseKm = prediction.ems_base.distance_km,
                    EstimatedTotalTimeMin = prediction.time_components.total_time,
                    IsFallbackCalculation = prediction.is_fallback_calculation
                };

                // Save dispatch to database

                await transaction.CommitAsync();

                _logger.LogInformation("Dispatch {DispatchId} created successfully for user {UserId}", dispatch.Id, userId);


                return new DispatchResponse
                {

                    Success = true,
                    WhoDispatchedId = userId,
                    Message = "Dispatch created successfully",
                    DispatchId = dispatch.Id,
                    Patient = new PatientInfo
                    {
                        PatientId = patient.Id,
                        PatientName = patient.Name,
                        PatientGender = patient.Gender,
                        PatientAge = patient.Age,
                        PatientAddress = patient.Address,
                        Severity = patient.Severity,
                        Condition = patient.Condition,
                        Latitude = patient.Latitude,
                        Longitude = patient.Longitude
                    },
                    Hospital = new HospitalInfo
                    {
                        Id = prediction.hospital.id,
                        Name = prediction.hospital.name,
                        Level = prediction.hospital.level,
                        Coords = prediction.hospital.coords,
                        DistanceKm = prediction.hospital.distance_km
                    },
                    EmsBase = new EmsBaseInfo
                    {
                        BaseId = prediction.ems_base.base_id,
                        BaseName = prediction.ems_base.base_name,
                        Coords = prediction.ems_base.coords,
                        DistanceKm = prediction.ems_base.distance_km,
                        TimeMin = prediction.ems_base.time_min,
                        IsRoadDistance = prediction.ems_base.is_road_distance
                    },
                    TimeComponents = new TimeComponents
                    {
                        DispatchTime = prediction.time_components.dispatch_time,
                        TimeToPatient = prediction.time_components.time_to_patient,
                        OnSceneTime = prediction.time_components.on_scene_time,
                        TimeToHospital = prediction.time_components.time_to_hospital,
                        HandoverTime = prediction.time_components.handover_time,
                        TotalTime = prediction.time_components.total_time
                    },
                    IsFallbackCalculation = prediction.is_fallback_calculation
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating dispatch for user {UserId}", userId);
                return new DispatchResponse
                {
                    Success = false,
                    Message = "An error occurred while creating dispatch",
                    Errors = new List<string> { ex.Message }
                };
            }
        }


        //#error  BUT THIS TIME! INSTEAD OF Sending prediction values, we pick the DTO requestsss.

        public async Task<DispatchResponse> CreateDispatchAsync(DispatchRequest request, Guid userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {

                // since we have hospitalId and emsBaseid we can fetch them here
                var hospital = await _context.Hospitals.FindAsync(request.SelectedHospitalId);
                if (hospital == null)
                {
                    _logger.LogWarning("Hospital with ID {HospitalId} not found.", request.SelectedHospitalId);
                    return new DispatchResponse
                    {
                        Success = false,
                        Message = "Invalid request",
                        Errors = new List<string> { $"Hospital with ID {request.SelectedHospitalId} does not exist." }
                    };
                }

                var emsBase = await _context.EmsBases.FindAsync(request.SelectedEmsBaseId);
                if (emsBase == null)
                {
                    _logger.LogWarning("EMS Base with ID {EmsBaseId} not found.", request.SelectedEmsBaseId);
                    return new DispatchResponse
                    {
                        Success = false,
                        Message = "Invalid request",
                        Errors = new List<string> { $"EMS Base with ID {request.SelectedEmsBaseId} does not exist." }
                    };
                }


                _logger.LogInformation("Creating dispatch for user {UserId}", userId);

                // Step 1: Call FastAPI ML service for prediction
                var prediction = await CallMLPredictionAsync(request);
                // DESERIALIZED prediction JSON
                if (prediction == null)
                {
                    return new DispatchResponse
                    {
                        Success = false,
                        Message = "Failed to get prediction from ML service",
                        Errors = new List<string> { "ML service unavailable" }
                    };
                }
                _logger.LogInformation(prediction.ToString());


                //create patient data.
                // basically, all input is the Patient info.. but for fun let's add patient details such as name.. etc.
                var patient = new Models.Patient
                {
                    Name = request.PatientName,
                    Gender = request.PatientGender,
                    Age = request.PatientAge,
                    Address = request.PatientAddress,


                    //#note: four basic request.


                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    Severity = request.Severity,
                    Condition = request.Condition
                };

                // Save patient first to get the ID
                await _context.Patients.AddAsync(patient);
                await _context.SaveChangesAsync(); // Save to get patient.Id




                // Step 2: Save dispatch record to database
                var dispatch = new Models.Dispatch
                {
                    // output: CallMLPredictionAsync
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
                    // #note:} == prediction variable

                    WhoDispatchedId = userId,
                    CreationTime = DateTime.UtcNow,

                    // REPLACE prediction with request.HospitalId
                    // REPLACE prediction with request.EmsBaseId
                    HospitalId = request.SelectedHospitalId,
                    EmsBaseId = request.SelectedEmsBaseId,


                    PatientId = patient.Id,
                    EmergencyLatitude = request.Latitude,
                    EmergencyLongitude = request.Longitude,
                    Severity = request.Severity,
                    Condition = request.Condition,

                    Status = DispatchStatus.EmsDispatched,

                    DistanceToHospitalKm = prediction.hospital.distance_km,
                    DistanceToEmsBaseKm = prediction.ems_base.distance_km,
                    EstimatedTotalTimeMin = prediction.time_components.total_time,
                    IsFallbackCalculation = prediction.is_fallback_calculation
                };

                // Save dispatch to database
                await _context.Dispatches.AddAsync(dispatch);
                await _context.SaveChangesAsync();

                // If we get here, commit the transaction
                await transaction.CommitAsync();

                _logger.LogInformation("Dispatch {DispatchId} created successfully for user {UserId}", dispatch.Id, userId);

                // Broadcast new dispatch to all connected clients via SignalR
                try
                {
                    await AspNetApiProject.Hubs.DispatchesHub.BroadcastNewDispatch(_hubContext, dispatch.Id, this);
                }
                catch (Exception signalREx)
                {
                    _logger.LogWarning(signalREx, "Failed to broadcast new dispatch via SignalR, but dispatch was created successfully");
                }


                return new DispatchResponse
                {

                    Success = true,
                    Message = "Dispatch created successfully",
                    DispatchId = dispatch.Id,
                    Patient = new PatientInfo
                    {
                        PatientId = patient.Id,
                        PatientName = patient.Name,
                        PatientGender = patient.Gender,
                        PatientAge = patient.Age,
                        PatientAddress = patient.Address,
                        Severity = patient.Severity,
                        Condition = patient.Condition,
                        Latitude = patient.Latitude,
                        Longitude = patient.Longitude
                    },
                    Hospital = new HospitalInfo
                    {
                        Id = hospital.Id,
                        Name = hospital.HospitalName, // Assuming property name in Model is HospitalName
                        Level = hospital.Level,       // Assuming property name in Model is Level
                        Coords = new List<double> { hospital.Latitude, hospital.Longitude },
                        DistanceKm = prediction.hospital.distance_km
                    },
                    EmsBase = new EmsBaseInfo
                    {
                        BaseId = emsBase.Id,
                        BaseName = emsBase.BaseName, 
                        Coords = new List<double> { emsBase.Latitude, emsBase.Longitude },
                        DistanceKm = prediction.ems_base.distance_km,
                        TimeMin = prediction.ems_base.time_min,
                        IsRoadDistance = prediction.ems_base.is_road_distance
                    },
                    TimeComponents = new TimeComponents
                    {
                        DispatchTime = prediction.time_components.dispatch_time,
                        TimeToPatient = prediction.time_components.time_to_patient,
                        OnSceneTime = prediction.time_components.on_scene_time,
                        TimeToHospital = prediction.time_components.time_to_hospital,
                        HandoverTime = prediction.time_components.handover_time,
                        TotalTime = prediction.time_components.total_time
                    },
                    IsFallbackCalculation = prediction.is_fallback_calculation
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating dispatch for user {UserId}", userId);
                return new DispatchResponse
                {
                    Success = false,
                    Message = "An error occurred while creating dispatch",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<bool> UpdateDispatchStatusAsync(int dispatchId, Models.DispatchStatus status, Guid updatedBy, string? notes = null)
        {
            try
            {
                var dispatch = await _context.Dispatches.FindAsync(dispatchId);
                if (dispatch == null)
                {
                    _logger.LogWarning("Dispatch {DispatchId} not found for status update", dispatchId);
                    return false;
                }

                dispatch.Status = status;
                dispatch.StatusUpdatedAt = DateTime.UtcNow;
                dispatch.StatusUpdatedBy = updatedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Dispatch {DispatchId} status updated to {Status} by user {UserId}",
                    dispatchId, status, updatedBy);

                // Broadcast status update via SignalR
                try
                {
                    var user = await _userManager.FindByIdAsync(updatedBy.ToString());
                    var updateInfo = new
                    {
                        DispatchId = dispatchId,
                        Status = status,
                        UpdatedAt = DateTime.UtcNow,
                        UpdatedBy = user?.FullName ?? user?.Email ?? "Unknown"
                    };

                    await _hubContext.Clients.All.SendAsync("DispatchStatusUpdated", updateInfo);
                    
                    // Send updated dispatches list
                    var dispatches = await GetDispatchesV2Async();
                    await _hubContext.Clients.All.SendAsync("DispatchesList", dispatches);
                }
                catch (Exception signalREx)
                {
                    _logger.LogWarning(signalREx, "Failed to broadcast dispatch status update via SignalR");
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating dispatch status for dispatch {DispatchId}", dispatchId);
                return false;
            }
        }

        public async Task<DispatchListResponse> GetDispatchesAsync(Models.DispatchStatus? status = null, string? severity = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                //when buiding query,, do not await
                var query = _context.Dispatches
                    .Include(d => d.Hospital)
                    .Include(d => d.EmsBase)
                    .Include(d => d.WhoDispatchedUser)
                    .Include(d => d.Patient)
                    .AsQueryable();

                if (status.HasValue)
                    query = query.Where(d => d.Status == status.Value);

                if (!string.IsNullOrEmpty(severity))
                    query = query.Where(d => d.Severity.ToLower() == severity.ToLower());

                if (fromDate.HasValue)
                    query = query.Where(d => d.CreationTime >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(d => d.CreationTime <= toDate.Value);

                var totalCount = await query.CountAsync();

                var dispatches = await query
                    .OrderByDescending(d => d.CreationTime)
                    .Select(d => new DispatchSummary
                    {
                        Id = d.Id,
                        WhoDispatched = d.WhoDispatchedUser != null ? new UserInfo
                        {
                            Id = d.WhoDispatchedUser.Id,
                            FullName = d.WhoDispatchedUser.FullName,
                            Email = d.WhoDispatchedUser.Email
                        } : null,
                        CreationTime = d.CreationTime,
                        Status = d.Status,
                        StatusUpdatedAt = d.StatusUpdatedAt,
                        Severity = d.Severity,
                        Condition = d.Condition,
                        PatientName = d.Patient != null ? d.Patient.Name : "Unknown",
                        HospitalName = d.Hospital != null ? d.Hospital.HospitalName : "Unknown Hospital",
                        EmsBaseName = d.EmsBase != null ? d.EmsBase.BaseName : "Unknown EMS Base",
                        DispatcherName = d.WhoDispatchedUser != null ? (d.WhoDispatchedUser.FullName ?? d.WhoDispatchedUser.Email ?? "Unknown") : "Unknown Dispatcher",
                        EstimatedTotalTimeMin = d.EstimatedTotalTimeMin
                    })
                    .ToListAsync();

                return new DispatchListResponse
                {
                    Dispatches = dispatches,
                    TotalCount = totalCount,
                    Page = 1, //deprecated
                    PageSize = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches");
                return new DispatchListResponse { Dispatches = new List<DispatchSummary>() };
            }
        }

        public async Task<DispatchListResponseV2Preferred> GetDispatchesV2Async(Models.DispatchStatus? status = null, string? severity = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var query = _context.Dispatches
                    .Include(d => d.Hospital)
                    .Include(d => d.EmsBase)
                    .Include(d => d.WhoDispatchedUser)
                    .Include(d => d.Patient)
                    .AsQueryable();

                if (status.HasValue)
                    query = query.Where(d => d.Status == status.Value);

                if (!string.IsNullOrEmpty(severity))
                    query = query.Where(d => d.Severity.ToLower() == severity.ToLower());

                if (fromDate.HasValue)
                    query = query.Where(d => d.CreationTime >= fromDate.Value);

                if (toDate.HasValue)
                    query = query.Where(d => d.CreationTime <= toDate.Value);

                var totalCount = await query.CountAsync();

                var dispatches = await query
                    .OrderByDescending(d => d.CreationTime)
                    .Select(d => new DispatchSummaryV2Preferred
                    {
                        Id = d.Id,
                        CreationTime = d.CreationTime,
                        Status = d.Status,
                        StatusUpdatedAt = d.StatusUpdatedAt,
                        PatientName = d.Patient != null ? d.Patient.Name : "Unknown",
                        Condition = d.Condition,
                        Severity = d.Severity,
                        
                        // Patient coordinates (userLat/userLon in frontend)
                        UserLat = d.EmergencyLatitude,
                        UserLon = d.EmergencyLongitude,
                        
                        // Hospital coordinates and info
                        HospitalLat = d.Hospital != null ? d.Hospital.Latitude : 0,
                        HospitalLon = d.Hospital != null ? d.Hospital.Longitude : 0,
                        HospitalName = d.Hospital != null ? d.Hospital.HospitalName : "Unknown Hospital",
                        HospitalLevel = d.Hospital != null ? d.Hospital.Level : "Unknown",
                        
                        // Distance and time info
                        Distance = d.DistanceToHospitalKm ?? 0,
                        TotalTime = d.EstimatedTotalTimeMin ?? 0,
                        
                        // Prediction flags - for dispatches, this is always true since they went through the system
                        Prediction = true,
                        // For dispatches, we'll assume they used recommended hospital unless we have specific tracking
                        IsRecommended = true, // This could be enhanced with actual tracking in the future
                        
                        // Additional dispatch info
                        DispatcherName = d.WhoDispatchedUser != null ? (d.WhoDispatchedUser.FullName ?? d.WhoDispatchedUser.Email ?? "Unknown") : "Unknown Dispatcher",
                        EmsBaseName = d.EmsBase != null ? d.EmsBase.BaseName : "Unknown EMS Base"
                    })
                    .ToListAsync();

                return new DispatchListResponseV2Preferred
                {
                    Dispatches = dispatches,
                    TotalCount = totalCount,
                    Page = 1,
                    PageSize = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches V2");
                return new DispatchListResponseV2Preferred { Dispatches = new List<DispatchSummaryV2Preferred>() };
            }
        }

        public async Task<DispatchListResponse> GetDispatchesByUserAsync(Guid userId)
        {
            try
            {   //when fetching always eager.

                var query = _context.Dispatches
                    .Include(d => d.Hospital)
                    .Include(d => d.EmsBase)
                    .Include(d => d.WhoDispatchedUser)
                    .Include(d => d.Patient)
                    .Where(d => d.WhoDispatchedId == userId);

                var totalCount = await query.CountAsync();

                var dispatches = await query
                    .OrderByDescending(d => d.CreationTime)
                    .Select(d => new DispatchSummary
                    {
                        Id = d.Id,
                        WhoDispatched = d.WhoDispatchedUser != null ? new UserInfo
                        {
                            Id = d.WhoDispatchedUser.Id,
                            FullName = d.WhoDispatchedUser.FullName,
                            Email = d.WhoDispatchedUser.Email
                        } : null,
                        CreationTime = d.CreationTime,
                        Status = d.Status,
                        StatusUpdatedAt = d.StatusUpdatedAt,
                        Severity = d.Severity,
                        Condition = d.Condition,
                        PatientName = d.Patient != null ? d.Patient.Name : "Unknown",
                        HospitalName = d.Hospital != null ? d.Hospital.HospitalName : "Unknown Hospital",
                        EmsBaseName = d.EmsBase != null ? d.EmsBase.BaseName : "Unknown EMS Base",
                        DispatcherName = d.WhoDispatchedUser != null ? (d.WhoDispatchedUser.FullName ?? d.WhoDispatchedUser.Email ?? "Unknown") : "Unknown Dispatcher",
                        EstimatedTotalTimeMin = d.EstimatedTotalTimeMin
                    })
                    .ToListAsync();

                return new DispatchListResponse
                {
                    Dispatches = dispatches,
                    TotalCount = totalCount,
                    Page = 1,
                    PageSize = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dispatches for user {UserId}", userId);
                return new DispatchListResponse { Dispatches = new List<DispatchSummary>() };
            }
        }

        public async Task<ResponseTimeReport> GetResponseTimeReportAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var completedDispatches = await _context.Dispatches
                    .Where(d => d.CreationTime >= fromDate && d.CreationTime <= toDate)
                    .Where(d => d.Status == Models.DispatchStatus.Completed)
                    .Where(d => d.EstimatedTotalTimeMin.HasValue)
                    .Select(d => d.EstimatedTotalTimeMin.Value)
                    .ToListAsync();

                if (!completedDispatches.Any())
                {
                    return new ResponseTimeReport
                    {
                        FromDate = fromDate,
                        ToDate = toDate,
                        TotalDispatches = 0
                    };
                }

                var average = completedDispatches.Average();
                var sorted = completedDispatches.OrderBy(x => x).ToList();
                var median = sorted.Count % 2 == 0
                    ? (sorted[sorted.Count / 2 - 1] + sorted[sorted.Count / 2]) / 2
                    : sorted[sorted.Count / 2];

                return new ResponseTimeReport
                {
                    AverageResponseTimeMinutes = average,
                    MedianResponseTimeMinutes = median,
                    TotalDispatches = completedDispatches.Count,
                    FromDate = fromDate,
                    ToDate = toDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting response time report");
                return new ResponseTimeReport { FromDate = fromDate, ToDate = toDate };
            }
        }

        public async Task<HospitalUtilizationReport> GetHospitalUtilizationReportAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var hospitalStats = await _context.Dispatches
                    .Include(d => d.Hospital)
                    .Where(d => d.CreationTime >= fromDate && d.CreationTime <= toDate)
                    .GroupBy(d => new { d.HospitalId, d.Hospital.HospitalName })
                    .Select(g => new HospitalUsageStats
                    {
                        HospitalId = g.Key.HospitalId,
                        HospitalName = g.Key.HospitalName,
                        TotalDispatches = g.Count(),
                        AverageDistance = g.Where(d => d.DistanceToHospitalKm.HasValue)
                                         .Average(d => d.DistanceToHospitalKm!.Value),
                        MostCommonCondition = g.GroupBy(d => d.Condition)
                                             .OrderByDescending(cg => cg.Count())
                                             .First().Key
                    })
                    .ToListAsync();

                return new HospitalUtilizationReport
                {
                    Hospitals = hospitalStats,
                    FromDate = fromDate,
                    ToDate = toDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting hospital utilization report");
                return new HospitalUtilizationReport { Hospitals = new List<HospitalUsageStats>(), FromDate = fromDate, ToDate = toDate };
            }
        }

        public async Task<IEnumerable<HospitalInfo>> GetAllHospitalAsync()
        {
            try
            {
                var hospitals = _context.Hospitals
                .Select(hospital => new HospitalInfo
                {
                    Id = hospital.Id,
                    Name = hospital.HospitalName,
                    Level = hospital.Level,
                    Coords = new List<double>
                        {
                            hospital.Latitude,
                            hospital.Longitude
                        }
                }).ToList();

                return hospitals;

            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to unassign basta");
                throw e;
            }
        }




        public async Task<IEnumerable<EmsBaseInfo>> GetAllDispatchByAllBaseAsync()
        {
            try
            {
                // Debug: Check total dispatch count
                var totalDispatches = await _context.Dispatches.CountAsync();
                _logger.LogInformation("Total dispatches in database: {TotalDispatches}", totalDispatches);

                var emsBasesWithDispatches = _context.EmsBases
                .Include(emsBases => emsBases.Dispatches)
                    .ThenInclude(EBdispatches => EBdispatches.WhoDispatchedUser)
                .Include(emsBases => emsBases.Dispatches)
                    .ThenInclude(EBdispatches => EBdispatches.Hospital)
                .Include(emsBases => emsBases.Dispatches)
                    .ThenInclude(EBdispatches => EBdispatches.Patient)
                .Include(emsBases => emsBases.Drivers)
                    .ToList();

                _logger.LogInformation("Found {EmsBaseCount} EMS bases", emsBasesWithDispatches.Count);

                // Debug: Log dispatch counts per base
                foreach (var emsBase in emsBasesWithDispatches)
                {
                    _logger.LogInformation("EMS Base {BaseId} ({BaseName}) has {DispatchCount} dispatches and {DriverCount} drivers",
                        emsBase.Id, emsBase.BaseName, emsBase.Dispatches?.Count ?? 0, emsBase.Drivers?.Count ?? 0);

                    // Log each driver for debugging
                    if (emsBase.Drivers != null)
                    {
                        foreach (var driver in emsBase.Drivers)
                        {
                            _logger.LogInformation("  - Driver: {DriverId} ({DriverEmail}) - {DriverName}",
                                driver.Id, driver.Email, driver.FullName);
                        }
                    }
                }

                var result = emsBasesWithDispatches
                .Select(emsBase => new EmsBaseInfo
                {
                    BaseId = emsBase.Id,
                    BaseName = emsBase.BaseName,
                    Coords = new List<double> { emsBase.Latitude, emsBase.Longitude },
                    DistanceKm = 0,
                    Drivers = emsBase.Drivers?.Select(drivers => new UserInfo
                    {
                        Id = drivers.Id,
                        Email = drivers.Email ?? string.Empty,
                        FullName = drivers.FullName ?? string.Empty
                    }).ToList() ?? new List<UserInfo>(),
                    TimeMin = emsBase.Dispatches.Any() ?
                emsBase.Dispatches.Average(d => d.EstimatedTotalTimeMin ?? 0) : 0,
                    IsRoadDistance = false,


                    // MANY TO ONE
                    Dispatches = emsBase.Dispatches.Select(dispatch => new DispatchSummary
                    {
                        Id = dispatch.Id,
                        CreationTime = dispatch.CreationTime,
                        Status = dispatch.Status,
                        StatusUpdatedAt = dispatch.StatusUpdatedAt,
                        Severity = dispatch.Severity,
                        Condition = dispatch.Condition,
                        PatientName = dispatch.Patient != null ? dispatch.Patient.Name : "Unknown",
                        HospitalName = dispatch.Hospital?.HospitalName ?? "Unknown Hospital",
                        EmsBaseName = emsBase.BaseName,
                        DispatcherName = dispatch.WhoDispatchedUser != null ?
                    (dispatch.WhoDispatchedUser.FullName ?? dispatch.WhoDispatchedUser.Email ?? "Unknown") : "Unknown",
                        WhoDispatched = dispatch.WhoDispatchedUser != null ? new UserInfo
                        {
                            Id = dispatch.WhoDispatchedUser.Id,
                            FullName = dispatch.WhoDispatchedUser.FullName,
                            Email = dispatch.WhoDispatchedUser.Email
                        } : null,
                        EstimatedTotalTimeMin = dispatch.EstimatedTotalTimeMin
                    }).ToList()
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all dispatch by EMS base");
                return Enumerable.Empty<EmsBaseInfo>();
            }
        }


        public async Task<PerformanceMetrics> GetPerformanceMetricsAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var allDispatches = await _context.Dispatches
                    .Where(d => d.CreationTime >= fromDate && d.CreationTime <= toDate)
                    .ToListAsync();

                var totalDispatches = allDispatches.Count;
                var completedDispatches = allDispatches.Count(d => d.Status == Models.DispatchStatus.Completed);
                var cancelledDispatches = allDispatches.Count(d => d.Status == Models.DispatchStatus.Cancelled);

                var completionRate = totalDispatches > 0 ? (double)completedDispatches / totalDispatches * 100 : 0;

                var averageResponseTime = allDispatches
                    .Where(d => d.EstimatedTotalTimeMin.HasValue)
                    .Average(d => d.EstimatedTotalTimeMin!.Value);

                return new PerformanceMetrics
                {
                    TotalDispatches = totalDispatches,
                    CompletedDispatches = completedDispatches,
                    CancelledDispatches = cancelledDispatches,
                    CompletionRate = completionRate,
                    AverageResponseTime = averageResponseTime,
                    FromDate = fromDate,
                    ToDate = toDate
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting performance metrics");
                return new PerformanceMetrics { FromDate = fromDate, ToDate = toDate };
            }
        }

        // Driver management implementations
        public async Task<bool> AssignDriverToDispatchAsync(int dispatchId, Guid driverId, Guid assignedBy)
        {
            try
            {
                var dispatch = await _context.Dispatches.FindAsync(dispatchId);
                if (dispatch == null)
                {
                    _logger.LogWarning("Dispatch {DispatchId} not found for driver assignment", dispatchId);
                    return false;
                }

                // Verify driver exists and has Driver role
                var driver = await _userManager.FindByIdAsync(driverId.ToString());
                if (driver == null)
                {
                    _logger.LogWarning("Driver {DriverId} not found", driverId);
                    return false;
                }

                var isDriver = await _userManager.IsInRoleAsync(driver, "Driver");
                if (!isDriver)
                {
                    _logger.LogWarning("User {DriverId} is not in Driver role", driverId);
                    return false;
                }

                dispatch.DriverId = driverId;
                dispatch.StatusUpdatedAt = DateTime.UtcNow;
                dispatch.StatusUpdatedBy = assignedBy;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Driver {DriverId} assigned to dispatch {DispatchId} by {AssignedBy}",
                    driverId, dispatchId, assignedBy);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning driver {DriverId} to dispatch {DispatchId}", driverId, dispatchId);
                return false;
            }
        }

        public async Task<bool> UpdateDriverLocationAsync(int dispatchId, double latitude, double longitude)
        {
            try
            {
                var dispatch = await _context.Dispatches.FindAsync(dispatchId);
                if (dispatch == null)
                {
                    _logger.LogWarning("Dispatch {DispatchId} not found for location update", dispatchId);
                    return false;
                }

                if (dispatch.DriverId == null)
                {
                    _logger.LogWarning("No driver assigned to dispatch {DispatchId}", dispatchId);
                    return false;
                }

                dispatch.DriverCurrentLatitude = latitude;
                dispatch.DriverCurrentLongitude = longitude;
                dispatch.DriverLocationUpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Driver location updated for dispatch {DispatchId}: ({Lat}, {Lng})",
                    dispatchId, latitude, longitude);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating driver location for dispatch {DispatchId}", dispatchId);
                return false;
            }
        }

        public async Task<DriverLocationResponse?> GetDriverLocationAsync(int dispatchId)
        {
            try
            {
                var dispatch = await _context.Dispatches
                    .Include(d => d.Driver)
                    .FirstOrDefaultAsync(d => d.Id == dispatchId);

                if (dispatch == null)
                {
                    return null;
                }

                return new DriverLocationResponse
                {
                    DispatchId = dispatch.Id,
                    DriverId = dispatch.DriverId,
                    DriverName = dispatch.Driver?.FullName ?? dispatch.Driver?.Email ?? "Unknown",
                    Latitude = dispatch.DriverCurrentLatitude,
                    Longitude = dispatch.DriverCurrentLongitude,
                    LastUpdated = dispatch.DriverLocationUpdatedAt,
                    IsAssigned = dispatch.DriverId != null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting driver location for dispatch {DispatchId}", dispatchId);
                return null;
            }
        }

        public async Task<IEnumerable<DriverLocationResponse>> GetAllActiveDriverLocationsAsync()
        {
            try
            {
                var activeDispatches = await _context.Dispatches
                    .Include(d => d.Driver)
                    .Where(d => d.DriverId != null &&
                               d.Status != Models.DispatchStatus.Completed &&
                               d.Status != Models.DispatchStatus.Cancelled)
                    .Select(d => new DriverLocationResponse
                    {
                        DispatchId = d.Id,
                        DriverId = d.DriverId,
                        DriverName = d.Driver != null ? (d.Driver.FullName ?? d.Driver.Email ?? "Unknown") : "Unknown",
                        Latitude = d.DriverCurrentLatitude,
                        Longitude = d.DriverCurrentLongitude,
                        LastUpdated = d.DriverLocationUpdatedAt,
                        IsAssigned = true
                    })
                    .ToListAsync();

                return activeDispatches;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all active driver locations");
                return new List<DriverLocationResponse>();
            }
        }

        public async Task UnassignDriverFromDispatchAsync(int dispatchId)
        {
            try
            {
                var dispatch = await _context.Dispatches.FindAsync(dispatchId);
                if (dispatch == null)
                {
                    throw new ArgumentException($"Dispatch with ID {dispatchId} not found");
                }

                dispatch.DriverId = null;
                dispatch.Driver = null;
                dispatch.DriverCurrentLatitude = null;
                dispatch.DriverCurrentLongitude = null;
                dispatch.DriverLocationUpdatedAt = null;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Driver unassigned from dispatch {DispatchId}", dispatchId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to unassign driver from dispatch {DispatchId}", dispatchId);
                throw;
            }
        }

        public async Task<IEnumerable<DispatchResponse>> GetDriverDispatchHistoryAsync(Guid driverId)
        {
            try
            {
                var dispatches = await _context.Dispatches
                    .Where(d => d.DriverId == driverId)
                    .Include(d => d.Hospital)
                    .Include(d => d.EmsBase)
                    .Include(d => d.Patient)
                    .OrderByDescending(d => d.CreationTime)
                    .ToListAsync();

                return dispatches.Select(d => new DispatchResponse
                {
                    Success = true,
                    DispatchId = d.Id,
                    Message = "Dispatch retrieved successfully",
                    Patient = d.Patient != null ? new PatientInfo
                    {
                        PatientId = d.Patient.Id,
                        PatientName = d.Patient.Name,
                        PatientGender = d.Patient.Gender,
                        PatientAge = d.Patient.Age,
                        PatientAddress = d.Patient.Address,
                        Severity = d.Patient.Severity,
                        Condition = d.Patient.Condition,
                        Latitude = d.Patient.Latitude,
                        Longitude = d.Patient.Longitude
                    } : null,
                    Hospital = d.Hospital != null ? new HospitalInfo
                    {
                        Id = d.Hospital.Id,
                        Name = d.Hospital.HospitalName,
                        Level = "Unknown", // You may need to add this field to Hospital model
                        Coords = new List<double> { d.Hospital.Latitude, d.Hospital.Longitude },
                        DistanceKm = d.DistanceToHospitalKm ?? 0
                    } : null,
                    EmsBase = d.EmsBase != null ? new EmsBaseInfo
                    {
                        BaseId = d.EmsBase.Id,
                        BaseName = d.EmsBase.BaseName,
                        Coords = new List<double> { d.EmsBase.Latitude, d.EmsBase.Longitude },
                        DistanceKm = d.DistanceToEmsBaseKm ?? 0,
                        TimeMin = d.EstimatedTotalTimeMin ?? 0,
                        IsRoadDistance = false
                    } : null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get dispatch history for driver {DriverId}", driverId);
                throw;
            }
        }
    }
}

