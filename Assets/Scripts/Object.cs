using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System.Threading.Tasks;
// using Newtonsoft.Json;

namespace MyGame
{  
      #region DeviceInfo
    public class DeviceInfo
    {
        public string stationId { get; set; }
        public string stationName { get; set; }
        public string maintenanceSchedule { get; set; }

        // [JsonProperty("location")]
        public string place { get; set; }
        public int status { get; set; }
        // [JsonProperty("ErrorName")]
        public string errorName { get; set; }
    }
    #endregion

    }
