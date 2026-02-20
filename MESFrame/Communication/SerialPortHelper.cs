using System;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace MESFrame.Communication
{
    /// <summary>
    /// 串口通信辅助类
    /// </summary>
    public class SerialPortHelper
    {
        private SerialPort _serialPort;
        private bool _isConnected = false;

        public event EventHandler<string> DataReceived;

        public bool IsConnected => _isConnected;

        public bool Connect(string portName, int baudRate = 9600, Parity parity = Parity.None, 
            int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    _serialPort.Close();
                }

                _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
                _serialPort.DataReceived += SerialPort_DataReceived;
                _serialPort.Open();
                _isConnected = true;
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"串口连接失败: {ex.Message}");
            }
        }

        public void Disconnect()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.DataReceived -= SerialPort_DataReceived;
                _serialPort.Close();
                _isConnected = false;
            }
        }

        public bool SendData(string data)
        {
            if (!_isConnected || _serialPort == null || !_serialPort.IsOpen)
            {
                throw new Exception("串口未连接！");
            }

            try
            {
                _serialPort.Write(data);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"发送数据失败: {ex.Message}");
            }
        }

        public bool SendBytes(byte[] data)
        {
            if (!_isConnected || _serialPort == null || !_serialPort.IsOpen)
            {
                throw new Exception("串口未连接！");
            }

            try
            {
                _serialPort.Write(data, 0, data.Length);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"发送数据失败: {ex.Message}");
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    string data = _serialPort.ReadExisting();
                    DataReceived?.Invoke(this, data);
                }
            }
            catch (Exception ex)
            {
                // 记录错误日志
                System.Diagnostics.Debug.WriteLine($"接收数据错误: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取可用串口列表（带异常处理）
        /// </summary>
        public static string[] GetAvailablePorts()
        {
            try
            {
                return SerialPort.GetPortNames();
            }
            catch (Exception ex)
            {
                // 记录错误但不抛出异常，返回空数组
                System.Diagnostics.Debug.WriteLine($"获取串口列表失败: {ex.Message}");
                return new string[0];
            }
        }
    }
}
