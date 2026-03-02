using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices.Domain.Devices;

public enum DeviceState
{
    Available = 0,
    InUse = 1,
    Inactive = 2
}