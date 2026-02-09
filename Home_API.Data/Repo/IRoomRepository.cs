using Home_API.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Data.Repo
{
    /// <summary>
    /// Интерфейс определяет методы для доступа к объектам типа Room в базе 
    /// </summary>
    public interface IRoomRepository
    {
        Task<Room> GetRoomByName(string name);
        Task<Room> GetRoomById(Guid id);
        Task AddRoom(Room room);
        Task Update(Room room);
    }
}
