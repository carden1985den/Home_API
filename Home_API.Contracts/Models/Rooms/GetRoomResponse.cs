using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Contracts.Models.Rooms
{
    internal class GetRoomResponse
    {
        public int RoomAmount { get; set; }
        public RoomView[] Rooms { get; set; }
    }

    public class RoomView
    {
        public string Name { get; set; }
        public string Area { get; set; }
        public bool GasConnected { get; set; }
        public int Voltage { get; set; }
    }
}
