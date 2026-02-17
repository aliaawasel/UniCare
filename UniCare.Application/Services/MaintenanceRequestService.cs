using AutoMapper;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniCare.Application.Dtos;
using UniCare.Application.Interfaces;
using UniCare.Domain.Entities;
using UniCare.Domain.Enums;
using UniCare.Domain.Interfaces;

namespace UniCare.Application.Services
{
    public class MaintenanceRequestService : IMaintenanceRequestService
    {
        private readonly IGenericRepository<MaintenanceRequest> _genericRepository;
        private readonly IGenericRepository<Log> _logRepo;
        private readonly IGenericRepository<Device> _deviceRepo;

        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly IGenericRepository<MaintenanceRequestImage> _maintenanceRequestImageRepo;

        public MaintenanceRequestService(IGenericRepository<MaintenanceRequest> genericRepository, IGenericRepository<Device> deviceRepo, IMapper mapper, INotificationService notificationService, IGenericRepository<MaintenanceRequestImage> maintenanceRequestImageRepo, IGenericRepository<Log> logRepo)
        {
            _genericRepository = genericRepository;
            _mapper = mapper;
            _notificationService = notificationService;
            _maintenanceRequestImageRepo = maintenanceRequestImageRepo;
            _logRepo = logRepo;
            _deviceRepo = deviceRepo;
        }
        public async Task<IEnumerable<MaintenanceRequestDTO>> GetMyRequests(string userId)
        {
            var maintenanceRequests = await _genericRepository.GetAllAsync(
                x => x.Device.CustomerId == userId && !x.IsDeleted,
                x => x.MaintenanceRequestImages,
                x => x.Device
            );

            var ordered = maintenanceRequests.OrderByDescending(x => x.CreatedAt);
            return _mapper.Map<IEnumerable<MaintenanceRequestDTO>>(ordered);
        }

        public async Task<IEnumerable<MaintenanceRequestDTO>> GetAllRequests()
        {
            var maintenanceRequests = await _genericRepository.GetAllAsync(
                x => !x.IsDeleted,
                x => x.MaintenanceRequestImages,
                x => x.Device,
                x => x.Device.Customer
            );

            var ordered = maintenanceRequests.OrderByDescending(x => x.CreatedAt);
            return _mapper.Map<IEnumerable<MaintenanceRequestDTO>>(ordered);
        }
        public async Task<MaintenanceRequestDTO> Get(int? Id)
        {
            if (Id == null)
                return null;

            var maintenanceRequest = await _genericRepository.GetByIdWithIncludeAsync(
                Id.Value,
                x => x.Device.Customer,
                x => x.MaintenanceRequestImages
            );

            return _mapper.Map<MaintenanceRequestDTO>(maintenanceRequest);
        }

        public async Task<ServiceResponse> Add(MaintenanceRequestDTO obj, List<IFormFile> images)
        {
            try
            {
                // 1️⃣ التأكد من وجود Device
                Device device = null;


                // البحث بالـ SerialNumber
                device = await _deviceRepo
                    .SearchAsync(d => d.SerialNumber == obj.Device.SerialNumber);

                if (device == null)
                {
                    // 2️⃣ إضافة جهاز جديد
                    device = _mapper.Map<Device>(obj.Device);
                    await _deviceRepo.AddAsync(device);
                }


                if (device == null)
                    return new ServiceResponse { Success = false, Message = "Device data is required" };

                // 3️⃣ إنشاء طلب الصيانة
                var maintenanceRequest = _mapper.Map<MaintenanceRequest>(obj);
                maintenanceRequest.DeviceId = device.Id;

                bool saved = await _genericRepository.AddAsync(maintenanceRequest);
                if (!saved)
                    return new ServiceResponse { Success = false, Message = "Failed to add request" };

                // 4️⃣ Log
                await _logRepo.AddAsync(new Log
                {
                    MaintenanceRequestId = maintenanceRequest.Id,
                    MaintenanceRequestStatus = maintenanceRequest.Status,
                    ChangedByUserId = obj.Device.CustomerId,
                    ChangedAt = DateTime.UtcNow
                });

                // 5️⃣ الصور (زي ما هي)
                await SaveImagesAsync(images, maintenanceRequest.Id);

                return new ServiceResponse { Success = true, Message = "Request added successfully" };
            }
            catch (Exception ex)
            {
                return new ServiceResponse { Success = false, Message = ex.Message };
            }
        }
        private async Task SaveImagesAsync(List<IFormFile> images, int requestId)
        {
            if (images == null || !images.Any())
                return;

            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "MaintenanceImages");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            foreach (var file in images)
            {
                var ext = Path.GetExtension(file.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
                    continue;

                string fileName = $"{Guid.NewGuid()}{ext}";
                string savePath = Path.Combine(folderPath, fileName);

                using var stream = new FileStream(savePath, FileMode.Create);
                await file.CopyToAsync(stream);

                await _maintenanceRequestImageRepo.AddAsync(new MaintenanceRequestImage
                {
                    MaintenanceRequestId = requestId,
                    ImageUrl = $"/MaintenanceImages/{fileName}"
                });
            }
        }
        public async Task<ServiceResponse> Update(int id, int status)
        {
            var req = await _genericRepository.GetByIdWithIncludeAsync(id, x => x.Device.Customer);
            if (req == null)
                return new ServiceResponse { Success = false, Message = "Not found" };

            req.Status = (MaintenanceRequestStatus)status;
            var result = await _genericRepository.UpdateAsync(req);
            await _logRepo.AddAsync(new Log
            {
                MaintenanceRequestId = req.Id,
                MaintenanceRequestStatus = (MaintenanceRequestStatus)status,
                ChangedByUserId = req.Device.CustomerId,
                ChangedAt = DateTime.UtcNow
            });
            if (result)
            {
                var userId = req.Device.CustomerId;

                if (!string.IsNullOrEmpty(userId))
                {
                    var newStatus = (MaintenanceRequestStatus)status;
                    string statusText = newStatus.GetDisplayName();

                    await _notificationService.SendNotificationToUserAsync(
                        userId,
                        "Maintenance Request Updated",
                        $"Your request status changed to: {statusText}"
                    );
                }
            }

            return new ServiceResponse
            {
                Success = result,
                Message = result ? "Maintenance Request updated successfully" : "Failed to update Maintenance Request"
            };
        }

        public async Task<ServiceResponse> Delete(int Id)
        {
            var maintenanceRequest = await _genericRepository.GetByIdAsync(Id);

            if (maintenanceRequest == null)
                return new ServiceResponse { Success = false, Message = "maintenance Request not found" };
            maintenanceRequest.IsDeleted = true;
            var res = await _genericRepository.UpdateAsync(maintenanceRequest);
            return new ServiceResponse
            {
                Success = res,
                Message = res ? "maintenance Request Deleted successfully" : "Failed to Delete Credit Request"
            };
        }
        public async Task<IEnumerable<LogDto>> GetRequestHistory(int id)
        {
            var Log = await _logRepo.GetAllAsync(x => x.MaintenanceRequestId == id, x => x.MaintenanceRequest, x => x.User, x => x.MaintenanceRequest.Device);
            var ordered = Log.OrderByDescending(x => x.MaintenanceRequest.CreatedAt);

            return _mapper.Map<IEnumerable<LogDto>>(ordered);
        }
    }

}
