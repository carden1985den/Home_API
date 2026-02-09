using Home_API.Data.Models;
using Home_API.Data.QueryData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Data.Repo
{
    public interface IDeviceRepository
    {
        Task<Device[]> GetDevices();
        Task<Device> GetDeviceByName(string name);
        Task<Device> GetDeviceById(Guid id);
        Task AddDevice(Device device, Room room);
        Task UpdateDevice(Device device, Room room, UpdateDeviceQueryData queryData);
        Task DeleteDevice(Device device);
    }
}
