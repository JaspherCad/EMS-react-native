using AspNetApiProject.DTO;
using AspNetApiProject.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AspNetApiProject.Services.Interfaces
{
    public interface IDispatchService
    {
        Task<DispatchResponse> CreateDispatchAsync(DispatchRequest request, Guid userId);
        Task<FastApiPredictionResponse?> CallMLPredictionAsync(DispatchRequest request);

        // Status management
        Task<bool> UpdateDispatchStatusAsync(int dispatchId, DispatchStatus status, Guid updatedBy, string? notes = null);

        // Dispatch queries
        Task<DispatchListResponse> GetDispatchesAsync(DispatchStatus? status = null, string? severity = null, DateTime? fromDate = null, DateTime? toDate = null);
        Task<DispatchListResponseV2Preferred> GetDispatchesV2Async(DispatchStatus? status = null, string? severity = null, DateTime? fromDate = null, DateTime? toDate = null);
        Task<DispatchListResponse> GetDispatchesByUserAsync(Guid userId);

        // Reports
        Task<ResponseTimeReport> GetResponseTimeReportAsync(DateTime fromDate, DateTime toDate);
        Task<HospitalUtilizationReport> GetHospitalUtilizationReportAsync(DateTime fromDate, DateTime toDate);
        Task<PerformanceMetrics> GetPerformanceMetricsAsync(DateTime fromDate, DateTime toDate);

        Task<IEnumerable<EmsBaseInfo>> GetAllDispatchByAllBaseAsync();
        Task<DispatchResponse> RecommendDispatchAsync(DispatchRequest request, Guid userId);

        // Driver management
        Task<bool> AssignDriverToDispatchAsync(int dispatchId, Guid driverId, Guid assignedBy);
        Task<bool> UpdateDriverLocationAsync(int dispatchId, double latitude, double longitude);
        Task<DriverLocationResponse?> GetDriverLocationAsync(int dispatchId);
        Task<IEnumerable<DriverLocationResponse>> GetAllActiveDriverLocationsAsync();
        Task UnassignDriverFromDispatchAsync(int dispatchId);
        Task<IEnumerable<DispatchResponse>> GetDriverDispatchHistoryAsync(Guid driverId);
        Task<IEnumerable<HospitalInfo>> GetAllHospitalAsync();
    }
}