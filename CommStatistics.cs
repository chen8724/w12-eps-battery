using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace W12_EPS_Battery
{
    internal class CommStatistics
    {
        public long ReceiveCount { get; private set; } //接收帧数
        public long SendCount { get; private set; }   //发送帧数
        public DateTime LastReceiveTime { get; private set; }   //最后一次接收时间

        public void RecordReceive()
        {
            ReceiveCount++;
            LastReceiveTime = DateTime.Now;
        }

        public void RecordSend()
        {
            SendCount++;
        }

        public void Reset()
        {
            ReceiveCount = 0;
            SendCount = 0;
            LastReceiveTime = DateTime.MinValue;
        }
    }
}

