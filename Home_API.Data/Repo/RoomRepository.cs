using Home_API.Data.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Home_API.Data.Repo
{
    public class RoomRepository : IRoomRepository
    {
        private HomeApiContext _context;
        public RoomRepository(HomeApiContext context)
        {
            _context = context;
        }
        /// <summary>
        ///  Добавить новую комнату
        /// </summary>
        public async Task AddRoom(Room room)
        {
            var entry = _context.Entry(room);

            if (entry.State == EntityState.Detached)
                await _context.AddAsync(room);

            await _context.SaveChangesAsync();
        }

        public async Task<Room> GetRoomByName(string name)
        {
            try
            {
                return await _context.Rooms.Where(r => r.Name == name).FirstOrDefaultAsync();
            }
            catch {
                return null;
            }
        }
    }
}
