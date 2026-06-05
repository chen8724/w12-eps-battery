using System.Collections.Generic;

namespace W12_EPS_Battery
{
    /// <summary>
    /// CAN 硬件收发器接口
    /// 职责：定义硬件层面的打开、关闭、发送、接收标准
    /// </summary>
    internal interface ICanTransmitter
    {
        /// <summary>
        /// 打开并初始化硬件
        /// </summary>
        /// <param name="config">包含通道、波特率的配置对象</param>
        /// <returns>成功返回 true，失败返回 false</returns>
        bool Open(CanConfig config);

        /// <summary>
        /// 关闭硬件，释放资源
        /// </summary>
        void Close();

        /// <summary>
        /// 发送一帧 CAN 数据
        /// </summary>
        /// <param name="frame">业务层定义的 CAN 帧对象</param>
        /// <returns>成功返回 true，失败返回 false</returns>
        bool Send(CanFrame frame);

        /// <summary>
        /// 非阻塞接收所有待处理的数据帧
        /// </summary>
        /// <returns>收到的有效帧列表（可能为空）</returns>
        List<CanFrame> Receive();
    }
}