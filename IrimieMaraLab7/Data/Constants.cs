using System;
using System.Collections.Generic;
using System.Text;

namespace IrimieMaraLab7.Data;

public static class Constants
{
    public static string BaseAddress =>
        DeviceInfo.Platform == DevicePlatform.Android 
        ? "http://10.0.2.2:5128" 
        : "http://localhost:5128";
}
