using System;
using System.Net.Sockets;
using NModbus;
using NModbus.Serial;
using System.IO.Ports;

namespace MESFrame.Communication
{
    /// <summary>
    /// Modbus通信辅助类（支持RTU和TCP）
    /// </summary>
    public class ModbusHelper : IDisposable
    {
        private IModbusMaster? _master;
        private SerialPort? _serialPort;
        private TcpClient? _tcpClient;
        private bool _isConnected = false;
        private ModbusType _modbusType;

        public enum ModbusType
        {
            RTU,    // 串口RTU
            TCP     // TCP/IP
        }

        public bool IsConnected => _isConnected;
        
        /// <summary>获取当前连接类型</summary>
        public ModbusType ConnectionType => _modbusType;

        /// <summary>连接Modbus RTU（串口）</summary>
        public bool ConnectRTU(string portName, int baudRate = 9600, Parity parity = Parity.Even, 
            int dataBits = 8, StopBits stopBits = StopBits.One, byte slaveId = 1)
        {
            try
            {
                _modbusType = ModbusType.RTU;
                _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
                var factory = new ModbusFactory();
                _master = factory.CreateRtuMaster(_serialPort);
                _master.Transport.ReadTimeout = 1000;
                _master.Transport.WriteTimeout = 1000;
                _serialPort.Open();
                _isConnected = true;
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Modbus RTU连接失败: {ex.Message}");
            }
        }

        /// <summary>连接Modbus TCP</summary>
        public bool ConnectTCP(string ipAddress, int port = 502, byte slaveId = 1)
        {
            try
            {
                _modbusType = ModbusType.TCP;
                _tcpClient = new TcpClient(ipAddress, port);
                var factory = new ModbusFactory();
                _master = factory.CreateMaster(_tcpClient);
                _master.Transport.ReadTimeout = 1000;
                _master.Transport.WriteTimeout = 1000;
                _isConnected = true;
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Modbus TCP连接失败: {ex.Message}");
            }
        }

        /// <summary>读取保持寄存器</summary>
        public ushort[] ReadHoldingRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (!_isConnected || _master == null)
                throw new Exception("Modbus未连接");
            return _master.ReadHoldingRegisters(slaveAddress, startAddress, numberOfPoints);
        }

        /// <summary>读取输入寄存器</summary>
        public ushort[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (!_isConnected || _master == null)
                throw new Exception("Modbus未连接");
            return _master.ReadInputRegisters(slaveAddress, startAddress, numberOfPoints);
        }

        /// <summary>读取线圈状态</summary>
        public bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            if (!_isConnected || _master == null)
                throw new Exception("Modbus未连接");
            return _master.ReadCoils(slaveAddress, startAddress, numberOfPoints);
        }

        /// <summary>写入单个保持寄存器</summary>
        public void WriteSingleRegister(byte slaveAddress, ushort registerAddress, ushort value)
        {
            if (!_isConnected || _master == null)
                throw new Exception("Modbus未连接");
            _master.WriteSingleRegister(slaveAddress, registerAddress, value);
        }

        /// <summary>写入多个保持寄存器</summary>
        public void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, ushort[] data)
        {
            if (!_isConnected || _master == null)
                throw new Exception("Modbus未连接");
            _master.WriteMultipleRegisters(slaveAddress, startAddress, data);
        }

        public void Disconnect()
        {
            _isConnected = false;
            _master?.Dispose();
            _serialPort?.Close();
            _tcpClient?.Close();
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
