using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Data.QueryData
{
    public  class UpdateRoomQueryData
    {
        public string newName {  get; set; }
        public int newArea { get; set; }
        public bool newGasConnected { get; set; }
        public int newVoltage { get; set; }
    }
}
