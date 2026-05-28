namespace W12_7S
{
    public partial class Form1 : Form
    {
        private readonly CanDevice _canDevice = new CanDevice();

        private readonly BatteryProtocolParser _bPP = new BatteryProtocolParser();

        private readonly BatteryTelemetry _bT = new BatteryTelemetry();

        private readonly CanConfig _canConfig = new CanConfig();
       
        public Form1()
        {
            InitializeComponent();
            cB_BaudRate.Items.Add("125k");
            cB_BaudRate.Items.Add("250k");
            cB_BaudRate.Items.Add("500k");
            cB_BaudRate.Items.Add("1M");
            cB_BaudRate.SelectedIndex = 0;  // 默认选中第一个（125k）

            cB_Channel.Items.Add(0);
            cB_Channel.Items.Add(1);
            cB_Channel.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!_canDevice.IsConnected)
            {              
                //获取界面波特率和通道号 并赋值给config中的变量
                _canConfig.CanInd = (uint)cB_Channel.SelectedIndex; // 通道号从0开始                                                                   
                _canConfig.BaudRate = ConvertBaudRateToInt(cB_BaudRate.SelectedItem!.ToString()!);
                //调用canDevice的Connect的方法，并用刚更新的config参数
                _canDevice.Connect(_canConfig);
                timer_rec.Start();
                return;
            }
            else
            {
                _canDevice.Disconnect();
                timer_rec.Stop();
                //断开CAN设备的代码
            }          
        }

        private void timer_rec_Tick(object sender, EventArgs e)
        {            
            List<CanFrame> frames = _canDevice.receiveframe();

            foreach (var frame in frames)
            {
                _bPP.Parse(frame, _bT);//解析每一帧数据，更新_bT对象中的数据
            }
            UpdateUi();
        }
        private void UpdateUi()
        {
            dataGridView1[0, 0].Value = _bT.BatteryVoltage;
            // 更新UI的代码后续补充
        }
        private int ConvertBaudRateToInt(string baudString)
        {
            switch (baudString)
            {
                case "125k":  return 125000;
                case "250k":  return 250000;
                case "500k":  return 500000;
                case "1M":    return 1000000;
                default:      return 125000;
            }
        }
    }
}
