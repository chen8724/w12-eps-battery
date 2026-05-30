using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W12_EPS_Battery
{
    internal class CanConfig
    {              
        public uint DeviceType { get; set; } = 21;//设备号        
        public uint DeviceIndex { get; set; } = 0;// 设备索引号 支持多个设备
        public uint CanInd { get; set; } = 0; // 通道号 这个属性可以使用默认值0
        public int BaudRate { get; set; } = 125_000; // 波特率  

    }
}

