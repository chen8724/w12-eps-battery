using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W12_EPS_Battery
{
    internal class CanFrame
    {
        public uint CanId { get; set; }//CAN ID
        public byte[] Data { get; set; } = new byte[8];//CAN数据
        public byte DataLength { get; set; }//CAN数据长度
        public DateTime Timestamp { get; set; }//时间戳
        public bool IsExtendedFrame { get; set; }//是否扩展帧
        public bool IsRemoteFrame { get; set; }//是否远程帧
    }
}

