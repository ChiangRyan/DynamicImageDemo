using System;
using System.Net.Sockets;
using NModbus;

public class ModbusService
{
    private string _ipAddress;
    private int _port;
    private ModbusFactory _factory;
    private TcpClient _tcpClient;
    private IModbusMaster _modbusMaster;

    public ModbusService(string ipAddress, int port)
    {
        _ipAddress = ipAddress;
        _port = port;
        _factory = new ModbusFactory();
    }

    private void Connect()
    {
        if (_tcpClient == null || !_tcpClient.Connected)
        {
            _tcpClient = new TcpClient(_ipAddress, _port);
            _modbusMaster = _factory.CreateMaster(_tcpClient);
        }
    }

    public ushort[] ReadHoldingRegisters(ushort startAddress, ushort numberOfPoints)
    {
        try
        {
            Connect();
            return _modbusMaster.ReadHoldingRegisters(2, startAddress, numberOfPoints);
        }
        catch (Exception ex)
        {
            // 处理错误
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    public void WriteSingleRegister(ushort address, ushort value)
    {
        try
        {
            Connect();
            _modbusMaster.WriteSingleRegister(2, address, value);
        }
        catch (Exception ex)
        {
            // 处理错误
            Console.WriteLine($"Error: {ex.Message}");
            throw;
        }
    }

    // 添加更多功能方法
}
