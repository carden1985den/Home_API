using System;
using System.Collections.Generic;
using System.Text;

namespace Home_API.Data.QueryData
{
    public class UpdateDeviceQueryData
    {
        public string NewName { get; set; }
        public string NewSerial { get; set; }

        public UpdateDeviceQueryData(string newName, string newSerial)
        {
            NewName = newName;
            NewSerial = newSerial;
        }
    }
}
