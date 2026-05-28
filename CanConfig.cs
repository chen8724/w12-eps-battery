using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W12_7S
{
    internal class CanConfig
    {              
        public uint DeviceType { get; set; } = 21;//设备号        
        public uint DeviceIndex { get; set; } = 0;// 设备索引号 支持多个设备
        public uint CanInd { get; set; } = 0; // 通道号 这个属性可以使用默认值0

        public int BaudRate { get; set; } = 125_000; // 波特率  




        //            DeviceType = 4, //根据实际设备类型设置
        //            DeviceIndex = 0,
        //            CANIndex = 0,
        //            AccCode = 0,
        //            AccMask = 0xFFFFFFFF,
        //            Filter = 1, //根据需要设置过滤器
        //            Timing0 = 0x00, //根据波特率设置
        //            Timing1 = 0x1C, //根据波特率设置
        //            Mode = 0 //正常模式


    }
}
