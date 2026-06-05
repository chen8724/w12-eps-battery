using System;
using System.Collections.Generic;

namespace W12_EPS_Battery
{
    internal class RandomFrameGenerator
    {
        //模拟数据
        private const uint TelemetryFrame1Id = Constants.Frame_VoltageCurrent;
        private const uint TelemetryFrame2Id = Constants.Frame_CellVoltage1_4;
        private const uint TelemetryFrame3Id = Constants.Frame_CellVoltage5_7;
        private const uint TelemetryFrame4Id = Constants.Frame_TempAndAlarm;
        private const uint ProtocolVersion = Constants.Frame_FirmwareVersion;

        private readonly Random _random = new Random();

        public List<CanFrame> CreateRandomTelemetryFrames()
        {
            double totalVoltage = NextDouble(0.0, 29.4);
            double totalCurrent = NextDouble(-3.0, 6.0);

            double[] cellVoltages = CreateCellVoltages();
            int maxCellIndex = Array.IndexOf(cellVoltages, cellVoltages.Max());
            int minCellIndex = Array.IndexOf(cellVoltages, cellVoltages.Min());

            return new List<CanFrame>
            {
                CreateFrame(TelemetryFrame1Id, CreateFrame1Data(totalVoltage, totalCurrent)),
                CreateFrame(TelemetryFrame2Id, CreateFrame2Data(cellVoltages)),
                CreateFrame(TelemetryFrame3Id, CreateFrame3Data(cellVoltages, maxCellIndex, minCellIndex)),
                CreateFrame(TelemetryFrame4Id, CreateFrame4Data(cellVoltages, totalVoltage, totalCurrent)),
                CreateFrame(ProtocolVersion,GenerateVersionFrame(20,20,06,05))
            };
        }

        private byte[] CreateFrame1Data(double totalVoltage, double totalCurrent)
        {
            byte[] data = new byte[8];
            WriteUInt16LittleEndian(data, 0, (ushort)Math.Round(totalVoltage / 0.01));
            WriteInt16LittleEndian(data, 2, (short)Math.Round(totalCurrent / 0.01));
            data[4] = RandomBool(0.92) ? (byte)0x55 : (byte)0xAA;
            data[5] = RandomBool(0.92) ? (byte)0x55 : (byte)0xAA;
            data[6] = (byte)_random.Next(20, 101);
            data[7] = RandomBool(0.92) ? (byte)0x55 : (byte)0xAA;
            return data;
        }

        private byte[] CreateFrame2Data(double[] cellVoltages)
        {
            byte[] data = new byte[8];
            WriteUInt16LittleEndian(data, 0, (ushort)Math.Round(cellVoltages[0] / 0.001));
            WriteUInt16LittleEndian(data, 2, (ushort)Math.Round(cellVoltages[1] / 0.001));
            WriteUInt16LittleEndian(data, 4, (ushort)Math.Round(cellVoltages[2] / 0.001));
            WriteUInt16LittleEndian(data, 6, (ushort)Math.Round(cellVoltages[3] / 0.001));
            return data;
        }

        private byte[] CreateFrame3Data(double[] cellVoltages, int maxCellIndex, int minCellIndex)
        {
            byte[] data = new byte[8];
            WriteUInt16LittleEndian(data, 0, (ushort)Math.Round(cellVoltages[4] / 0.001));
            WriteUInt16LittleEndian(data, 2, (ushort)Math.Round(cellVoltages[5] / 0.001));
            WriteUInt16LittleEndian(data, 4, (ushort)Math.Round(cellVoltages[6] / 0.001));
            data[6] = (byte)maxCellIndex;
            data[7] = (byte)minCellIndex;
            return data;
        }

        private byte[] CreateFrame4Data(double[] cellVoltages, double totalVoltage, double totalCurrent)
        {
            byte[] data = new byte[8];
            data[0] = (byte)(_random.Next(15, 46) + 55);
            data[1] = (byte)(_random.Next(15, 46) + 55);
            data[2] = (byte)(_random.Next(15, 46) + 55);

            for (int i = 0; i < cellVoltages.Length; i++)
            {
                if (cellVoltages[i] > 4.18)
                {
                    SetBit(data, i < 4 ? 3 : 4, (i % 4) * 2);
                }
                else if (cellVoltages[i] < 3.25)
                {
                    SetBit(data, i < 4 ? 3 : 4, (i % 4) * 2 + 1);
                }
            }

            if (totalVoltage > 29.4) SetBit(data, 5, 0);
            if (totalVoltage < 23.5) SetBit(data, 5, 1);
            if (totalCurrent > 5.0) SetBit(data, 5, 2);
            if (totalCurrent < -2.5) SetBit(data, 5, 3);
            if (data[0] - 55 > 42 || data[1] - 55 > 42 || data[2] - 55 > 42) SetBit(data, 5, 4);
            if (data[0] - 55 < 0 || data[1] - 55 < 0 || data[2] - 55 < 0) SetBit(data, 5, 5);
            if (Math.Abs((data[0] - 55) - (data[1] - 55)) > 15) SetBit(data, 5, 6);
            if (cellVoltages.Max() - cellVoltages.Min() > 0.25) SetBit(data, 5, 7);

            return data;
        }

        private double[] CreateCellVoltages()
        {
            double[] values = new double[7];

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = NextDouble(3.35, 4.15);
            }

            if (RandomBool(0.25))
            {
                values[_random.Next(values.Length)] = NextDouble(4.19, 4.28);
            }

            if (RandomBool(0.25))
            {
                values[_random.Next(values.Length)] = NextDouble(3.05, 3.24);
            }

            return values;
        }

        private CanFrame CreateFrame(uint canId, byte[] data)
        {
            return new CanFrame
            {
                CanId = canId,
                Data = data,
                DataLength = 8,
                Timestamp = DateTime.Now,
                IsExtendedFrame = true,
                IsRemoteFrame = false
            };
        }

        private double NextDouble(double minValue, double maxValue)
        {
            return minValue + _random.NextDouble() * (maxValue - minValue);
        }

        private bool RandomBool(double trueProbability)
        {
            return _random.NextDouble() < trueProbability;
        }

        private void WriteUInt16LittleEndian(byte[] data, int startIndex, ushort value)
        {
            data[startIndex] = (byte)(value & 0xFF);
            data[startIndex + 1] = (byte)(value >> 8);
        }

        private void WriteInt16LittleEndian(byte[] data, int startIndex, short value)
        {
            data[startIndex] = (byte)(value & 0xFF);
            data[startIndex + 1] = (byte)((value >> 8) & 0xFF);
        }

        private void SetBit(byte[] data, int byteIndex, int bitIndex)
        {
            data[byteIndex] |= (byte)(1 << bitIndex);
        }
        public byte[] GenerateVersionFrame(int versionCount, int year, int month, int day)
        {
            byte[] data = new byte[8];

            data[0] = (byte)year;  // 年后两位
            data[1] = (byte)month;
            data[2] = (byte)day;
            data[3] = (byte)versionCount;
            data[4] = 0x57;  // 'W'
            data[5] = 0x0C;  // 12 (W12)
            data[6] = 0x00;  // 
            data[7] = 0x00;  // 预留

            return data;
        }
    }
}
