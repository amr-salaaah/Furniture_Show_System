using NModbus;
using NModbus.Extensions.Enron;
using NModbus.Utility;
using System.Net;
using System.Net.Sockets;

namespace Modbus
{
    using NModbus.Logging;
    using System.Linq;

    /// <summary>
    ///     Demonstration of NModbus
    /// </summary>
    public class ModbusDriver
    {
        private const string PrimarySerialPortName = "COM4";
        private const string SecondarySerialPortName = "COM2";

        private static async Task<int> Main(string[] args)
        {
            var cts = new CancellationTokenSource();

            Console.CancelKeyPress += (sender, eventArgs) => cts.Cancel();

            try
            {
                //ModbusSocketSerialMasterReadRegisters();
                //ModbusSocketSerialMasterWriteRegisters();
                //ModbusSocketSerialMasterReadRegisters();
                await Task.Run(() => { });
				        //ModbusTcpMasterReadInputs();
				        //SimplePerfTest();
				        //ModbusSerialRtuMasterWriteRegisters();
				        //ModbusSerialAsciiMasterReadRegisters();
				        //ModbusTcpMasterReadInputs();
								ModbusTcpMasterReadHoldingRegisters32();
                //StartModbusAsciiSlave();
                //ModbusTcpMasterReadInputsFromModbusSlave();
                //ModbusSerialAsciiMasterReadRegistersFromModbusSlave();
                //StartModbusTcpSlave();
                //StartModbusUdpSlave();
                //StartModbusAsciiSlave();
                //await StartModbusSerialRtuSlaveNetwork(cts.Token);
                //await StartModbusSerialRtuSlaveWithCustomMessage(cts.Token);
            }

            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

            return 0;
        }

        /// <summary>
        ///     Simple Modbus serial RTU master write holding registers example.
        /// </summary>
        
        /// <summary>
        /// Simple write to socket connector sending RTU messages
        /// </summary>
        public static void ModbusSocketSerialMasterWriteRegisters()
        {


            using (var sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {

                // configure socket
                var serverIP = IPAddress.Parse("192.168.2.100");
                var serverFullAddr = new IPEndPoint(serverIP, 9000);
                sock.Connect(serverFullAddr);

                var factory = new ModbusFactory();
                IModbusMaster master = factory.CreateMaster(sock);

                byte slaveId = 1;
                ushort startAddress = 100;
                ushort[] registers = new ushort[] { 10, 20, 30 };

                // write three registers
                master.WriteMultipleRegisters(slaveId, startAddress, registers);
            }
        }
        /// <summary>
        /// Simple Read registers using socket and expecting RTU fromatted response messages.
        /// </summary>
        public static void ModbusSocketSerialMasterReadRegisters()
        {


            using (var sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
            {

                // configure socket
                var serverIP = IPAddress.Parse("192.168.2.100");
                var serverFullAddr = new IPEndPoint(serverIP, 9000);
                sock.Connect(serverFullAddr);

                var factory = new ModbusFactory();
                IModbusMaster master = factory.CreateMaster(sock);

                byte slaveId = 1;
                ushort startAddress = 100;
                ushort[] registers = master.ReadHoldingRegisters(slaveId, startAddress, 3);
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine($"Input {(startAddress + i)}={registers[i]}");
                }
            }
        }

        /// <summary>
        ///     Simple Modbus serial ASCII master read holding registers example.
        /// </summary>

        /// <summary>
        ///     Simple Modbus TCP master read inputs example.
        /// </summary>
        public static bool[] TcpMasterReadInputs(ushort num_readings)
        {
            ushort startAddress = 0;
            ushort numInputs = num_readings;
            try
            {
                using (TcpClient client = new TcpClient("127.0.0.1", 502))
                {
                   // Console.WriteLine("Hello, World!");
                    var factory = new ModbusFactory();
                    //Console.WriteLine("Hello, World!");
                    IModbusMaster master = factory.CreateMaster(client);
                    //Console.WriteLine("Hello, World!");

                    // read five input values
                    
                    bool[] inputs = master.ReadCoils(1, startAddress, numInputs);
                    Console.WriteLine("Connection OK");

                    for (int i = 0; i < numInputs; i++)
                    {
                        // Console.WriteLine($"Input {(startAddress + i)}={(inputs[i] ? 1 : 0)}");
                    }
                    return inputs;
                }
            }
            catch 
            {
                Console.WriteLine("Could not connect: ");
                return (new bool[numInputs]);
            }

            // output: 
            // Input 100=0
            // Input 101=0
            // Input 102=0
            // Input 103=0
            // Input 104=0
        }

        /// <summary>
        ///     Simple Modbus TCP master read inputs example.
        /// </summary>
        public static void ModbusTcpMasterReadHoldingRegisters32()
        {
            using (TcpClient client = new TcpClient("10.16.12.50", 502))
            {
                var factory = new ModbusFactory();
                IModbusMaster master = factory.CreateMaster(client);


								byte slaveId = 1;
								ushort startAddress = 7165;
                ushort numInputs = 5;
								UInt32 www = 0x42c80083;

								master.WriteSingleRegister32(slaveId, startAddress, www);
								uint[] registers = master.ReadHoldingRegisters32(slaveId, startAddress, numInputs);

				        for (int i = 0; i < numInputs; i++)
				        {
									Console.WriteLine($"Input {(startAddress + i)}={registers[i]}");
				        }
						}
				}

        /// <summary>
        ///     Simple Modbus UDP master write coils example.
        /// </summary>
        public static void ModbusUdpMasterWriteCoils()
        {
            using (UdpClient client = new UdpClient())
            {
                IPEndPoint endPoint = new IPEndPoint(new IPAddress(new byte[] { 127, 0, 0, 1 }), 502);
                client.Connect(endPoint);

                var factory = new ModbusFactory();

                var master = factory.CreateMaster(client);

                ushort startAddress = 1;

                // write three coils
                master.WriteMultipleCoils(0, startAddress, new bool[] { true, false, true });
            }

        }

        /// <summary>
        ///     Simple Modbus serial ASCII slave example.
        /// </summary>
      
        /// <summary>
        ///     Simple Modbus serial RTU slave example.
        /// </summary>
       
        private class HmiBufferRequestmessage : IModbusMessage
        {
            public byte FunctionCode { get; set; }

            public byte SlaveAddress { get; set; }

            public byte[] MessageFrame { get; private set; }

            public byte[] ProtocolDataUnit { get; private set; }

            public ushort TransactionId { get; set; }

            public void Initialize(byte[] frame)
            {
                SlaveAddress = frame[0];
                FunctionCode = frame[1];

                MessageFrame = frame
                    .Take(frame.Length - 2)
                    .ToArray();

                ProtocolDataUnit = frame
                    .Skip(1)
                    .ToArray();
            }
        }

        private class HmiBufferResponseMessage : IModbusMessage
        {
            public byte FunctionCode { get; set; }

            public byte SlaveAddress { get; set; }

            public byte[] MessageFrame { get; private set; }

            public byte[] ProtocolDataUnit { get; private set; }

            public ushort TransactionId { get; set; }

            public void Initialize(byte[] frame)
            {
                SlaveAddress = frame[0];
                FunctionCode = frame[1];

                MessageFrame = frame
                    .Take(frame.Length - 2)
                    .ToArray();

                ProtocolDataUnit = frame
                    .Skip(1)
                    .ToArray();
            }
        }

        private class HmiBufferFunctionService : IModbusFunctionService
        {
            public byte FunctionCode => 45;

            public IModbusMessage CreateRequest(byte[] frame)
            {
                Console.WriteLine($"HMI Buffer Message Receieved - {frame.Length} bytes");

                var request = new HmiBufferRequestmessage();

                request.Initialize(frame);

                return request;
            }

            public IModbusMessage HandleSlaveRequest(IModbusMessage request, ISlaveDataStore dataStore)
            {
                Console.WriteLine("HMI Buffer Message Receieved");

                throw new NotImplementedException();
            }

            public int GetRtuRequestBytesToRead(byte[] frameStart)
            {
                byte registerCountMSB = frameStart[4];
                byte registerCountLSB = frameStart[5];

                int numberOfRegisters = ( registerCountMSB << 8) + registerCountLSB;

                Console.WriteLine($"Got Hmi Buffer Request for {numberOfRegisters} registers.");

                return (numberOfRegisters * 2) + 1;
            }

            public int GetRtuResponseBytesToRead(byte[] frameStart)
            {
                return 4;
            }
        }


        
        /// <summary>
        /// Simple Modbus serial RTU slave example.
        /// </summary>
       
        /// <summary>
        ///     Simple Modbus serial USB ASCII slave example.
        /// </summary>
        public static void StartModbusSerialUsbAsciiSlave()
        {
            // TODO
        }

        /// <summary>
        ///     Simple Modbus serial USB RTU slave example.
        /// </summary>
        public static void StartModbusSerialUsbRtuSlave()
        {
            // TODO
        }

        /// <summary>
        ///     Simple Modbus TCP slave example.
        /// </summary>
        public  void StartModbusTcpSlave()
        {
            int port = 502;
            IPAddress address = new IPAddress(new byte[] { 127, 0, 0, 1 });

            // create and start the TCP slave
            TcpListener slaveTcpListener = new TcpListener(address, port);
            slaveTcpListener.Start();

            IModbusFactory factory = new ModbusFactory();

            IModbusSlaveNetwork network = factory.CreateSlaveNetwork(slaveTcpListener);

            IModbusSlave slave1 = factory.CreateSlave(1);
            IModbusSlave slave2 = factory.CreateSlave(2);

            network.AddSlave(slave1);
            network.AddSlave(slave2);

            network.ListenAsync().GetAwaiter().GetResult();

            // prevent the main thread from exiting
            Thread.Sleep(Timeout.Infinite);
        }

        /// <summary>
        ///     Simple Modbus UDP slave example.
        /// </summary>
        public static void StartModbusUdpSlave()
        {
            using (UdpClient client = new UdpClient(502))
            {
                var factory = new ModbusFactory();
                IModbusSlaveNetwork network = factory.CreateSlaveNetwork(client);

                IModbusSlave slave1 = factory.CreateSlave(1);
                IModbusSlave slave2 = factory.CreateSlave(2);

                network.AddSlave(slave1);
                network.AddSlave(slave2);

                network.ListenAsync().GetAwaiter().GetResult();

                // prevent the main thread from exiting
                Thread.Sleep(Timeout.Infinite);
            }
        }

        /// <summary>
        ///     Modbus TCP master and slave example.
        /// </summary>
        public static void ModbusTcpMasterReadInputsFromModbusSlave()
        {
            byte slaveId = 1;
            int port = 502;
            IPAddress address = new IPAddress(new byte[] { 127, 0, 0, 1 });

            // create and start the TCP slave
            TcpListener slaveTcpListener = new TcpListener(address, port);
            slaveTcpListener.Start();

            var factory = new ModbusFactory();
            var network = factory.CreateSlaveNetwork(slaveTcpListener);

            IModbusSlave slave = factory.CreateSlave(slaveId);

            network.AddSlave(slave);

            var listenTask = network.ListenAsync();

            // create the master
            TcpClient masterTcpClient = new TcpClient(address.ToString(), port);
            IModbusMaster master = factory.CreateMaster(masterTcpClient);

            ushort numInputs = 10;
            ushort startAddress = 0;

            // read five register values
            ushort[] inputs = master.ReadInputRegisters(0, startAddress, numInputs);

            for (int i = 0; i < numInputs; i++)
            {
                Console.WriteLine($"Register {(startAddress + i)}={(inputs[i])}");
            }

            // clean up
            masterTcpClient.Close();
            slaveTcpListener.Stop();

            // output
            // Register 100=0
            // Register 101=0
            // Register 102=0
            // Register 103=0
            // Register 104=0
        }

        /// <summary>
        ///     Modbus serial ASCII master and slave example.
        /// </summary>
       
    }
}
