using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO.Ports;
using Utilities;

namespace TelemetryConnect
{
	/// <summary>
	/// Connects to the tricopter telemetry channel
	/// </summary>
	public class TricopterTelemetryConnector
	{
		/// <summary>
		/// Defines the maximum packet size
		/// </summary>
		private const int maxPacketSize = 60;

		/// <summary>
		/// Defines the stopbyte used at the end of a packet
		/// </summary>
		private const char StopByte = (char)0x25;

		/// <summary>
		/// defines the start bytes sequence
		/// </summary>
		private char[] startSequence = new char[]{(char) 0x23, (char) 0x54, (char) 0x40, (char) 0x21};

		/// <summary>
		/// Gets or sets the Parity that is used for communication
		/// </summary>
		public Parity PortParity { get; set; }

		/// <summary>
		/// Gets or sets the number of stopbits that are used
		/// </summary>
		public StopBits PortStopBits { get; set; }

		/// <summary>
		/// Gets or sets the baud rate that is used
		/// </summary>
		public int PortBaudRate { get; set; }

		/// <summary>
		/// Gets or sets the number of databits that is used for communication
		/// </summary>
		public int PortDataBits { get; set; }

		/// <summary>
		/// Gets raised when new telemetry data is available
		/// </summary>
		public event NewTelemetryReceivedHandler NewTelemetryDataReceived;

		/// <summary>
		/// The serial port listener thread
		/// </summary>
		private Thread listenerThread = null;

		/// <summary>
		/// The serialPort from which data is received
		/// </summary>
		private SerialPort listenerPort = null;

		/// <summary>
		/// represents the inputBuffer
		/// </summary>
		private List<char> inputBuffer;

		/// <summary>
		/// true if a packet is currently being received
		/// </summary>
		private Boolean receivingpacket = false;

		/// <summary>
		/// while true, the listener loop keeps running
		/// </summary>
		private Boolean runListener = false;

		/// <summary>
		/// Holds the last received characters in reverse order. This is used for finding the start bytes sequence.
		/// </summary>
		private List<char> lastreceivedBytes;

		/// <summary>
		/// contructor
		/// </summary>
		public TricopterTelemetryConnector()
		{
			PortParity = Parity.None;
			PortStopBits = StopBits.One;
			PortBaudRate = 4800;
			PortDataBits = 8;
		}


		/// <summary>
		/// Connects to the specified COM port and starts listening
		/// </summary>
		/// <param name="comPort">The COM port ID</param>
		public void connect(String comPort)
		{
			try
			{
				listenerPort = new SerialPort(comPort, PortBaudRate, PortParity, PortDataBits, PortStopBits);
				listenerPort.Open();

				listenerPort.DiscardInBuffer(); // Flush the buffers
				listenerPort.DiscardOutBuffer();

				listenerThread = new Thread(this.serialPortListener);
				listenerThread.Name = "SerialPortListener";
				listenerThread.IsBackground = true;
				inputBuffer = new List<char>();
				runListener = true;
				receivingpacket = false;
				lastreceivedBytes = new List<char>();
				listenerThread.Start();
			}
			catch (Exception exc)
			{
				throw exc;
			}
		}


		/// <summary>
		/// Disconnects from the serial port and stops listening
		/// </summary>
		public void disconnect()
		{
			try
			{
				runListener = false;
				listenerThread.Interrupt();
				listenerThread.Join();
				listenerPort.Close();
				listenerPort.Dispose();
			}
			catch { }
		}


		/// <summary>
		/// Searches all available COM ports and returns the ID of the one where a tricopter was found
		/// </summary>
		/// <returns>The ComPort ID at which a tricopter was found, or null of the search failed</returns>
		public String findTelemetryChannel()
		{
			throw new NotImplementedException("Auto searching is not implemented yet");
		}


		/// <summary>
		/// Runs on a new thread and listens on the serial port for data
		/// </summary>
		private void serialPortListener()
		{
			int bytesToRead = 0;
			while (runListener)
			{
				try
				{
					bytesToRead = listenerPort.BytesToRead;
					
					if (bytesToRead != 0)
					{
						char[] buffer = new char[bytesToRead];
						listenerPort.Read(buffer, 0, bytesToRead);
						processReceivedBytes(buffer);
						Thread.Sleep(0);
					}
					else
					{
						Thread.Sleep(30);
					}
				}
				catch (ThreadInterruptedException)
				{

				}
				catch (System.IO.IOException)
				{
					Thread.Sleep(100);
				}

			}
		}


		/// <summary>
		/// Processes the received bytes
		/// </summary>
		/// <param name="receivedBytes">an array containing the bytes that were received</param>
		private void processReceivedBytes(char[] receivedBytes)
		{
			for (int i = 0; i < receivedBytes.Length; i++)
			{

				lastreceivedBytes.Insert(0, receivedBytes[i]);
				try
				{
					lastreceivedBytes.RemoveAt(4);
				}
				catch { }

				if (checkStartSequence())
				{
					lastreceivedBytes.Clear();
					receivingpacket = true;

					inputBuffer.Clear();
					inputBuffer.InsertRange(0, startSequence);
					continue;
				}

				// If a packet is being received, fill the buffer. Otherwise try to find the start bytes sequence
				if (receivingpacket)
				{
					inputBuffer.Add(receivedBytes[i]);

					// If the requered number of bytes have been received, try to decipher it
					if (inputBuffer.Count >= maxPacketSize)
					{
						receivingpacket = false;
						if (receivedBytes[i] == StopByte)
						{
							processCompletedPackage();
						}
						else
						{
							RaiseInvalidDataEvent();
						}
						inputBuffer = new List<char>();
					}
				}


			}
		}


		/// <summary>
		/// Checks if a start sequence was received.
		/// </summary>
		/// <returns>true if a startsequence was received</returns>
		private Boolean checkStartSequence()
		{
			Boolean retVal = false;
			if (lastreceivedBytes.Count > 3)
			{
				if (lastreceivedBytes[3] == startSequence[0]
					&& lastreceivedBytes[2] == startSequence[1]
					&& lastreceivedBytes[1] == startSequence[2]
					&& lastreceivedBytes[0] == startSequence[3])
				{
					retVal = true;
				}
			}
			return retVal;
		}


		/// <summary>
		/// Processes and parses the complete message data that was received
		/// </summary>
		private void processCompletedPackage()
		{
			// First validate the CRC
			if (!checkCrc())
			{
				RaiseInvalidDataEvent();
				return;
			}

			TelemetryData data = new TelemetryData();

			try
			{
				data.GyroX = DataEncoding.getSignedValue(inputBuffer[4], inputBuffer[5], inputBuffer[6], inputBuffer[7]);
				data.GyroY = DataEncoding.getSignedValue(inputBuffer[8], inputBuffer[9], inputBuffer[10], inputBuffer[11]);
				data.GyroZ = DataEncoding.getSignedValue(inputBuffer[12], inputBuffer[13], inputBuffer[14], inputBuffer[15]);

				data.AirPressure = DataEncoding.getUnsignedValue(inputBuffer[16], inputBuffer[17], inputBuffer[18], inputBuffer[19], inputBuffer[20], inputBuffer[21]);

				data.EngineRearPower = DataEncoding.getUnsignedValue(inputBuffer[22], inputBuffer[23], inputBuffer[24]);
				data.EngineLeftPower = DataEncoding.getUnsignedValue(inputBuffer[25], inputBuffer[26], inputBuffer[27]);
				data.EngineRightPower = DataEncoding.getUnsignedValue(inputBuffer[28], inputBuffer[29], inputBuffer[30]);

				data.YawServoPosition = DataEncoding.getSignedValue(inputBuffer[31], inputBuffer[32], inputBuffer[33], inputBuffer[34]);
				data.CompassHeading = DataEncoding.getUnsignedValue(inputBuffer[35], inputBuffer[36], inputBuffer[37]);

				data.RcChannel1Input = DataEncoding.getUnsignedValue(inputBuffer[38], inputBuffer[39], inputBuffer[40]);
				data.RcChannel2Input = DataEncoding.getUnsignedValue(inputBuffer[41], inputBuffer[42], inputBuffer[43]);
				data.RcChannel3Input = DataEncoding.getUnsignedValue(inputBuffer[44], inputBuffer[45], inputBuffer[46]);
				data.RcChannel4Input = DataEncoding.getUnsignedValue(inputBuffer[47], inputBuffer[48], inputBuffer[49]);
				data.RcChannel5Input = DataEncoding.getUnsignedValue(inputBuffer[50], inputBuffer[51], inputBuffer[52]);

				data.Flags_raw = DataEncoding.getUnsignedValue(inputBuffer[53], inputBuffer[54], inputBuffer[55], inputBuffer[56]);
				asyncRaiseNewDataEvent(new NewTelemetryReceivedArgs(true, data));
			}
			catch(Exception exc)
			{
				GC.KeepAlive(exc);
				RaiseInvalidDataEvent();
			}

		}


		


		/// <summary>
		/// Checks the CRC value in the current input buffer
		/// </summary>
		/// <returns>true if the crc is valid</returns>
		private Boolean checkCrc()
		{
			// ToDo: Implement CRC checking
			return true;
		}


		/// <summary>
		/// Raises the NewTelemetryReceived event which indicates that invalid data was received
		/// </summary>
		private void RaiseInvalidDataEvent()
		{
			NewTelemetryReceivedArgs args = new NewTelemetryReceivedArgs();
			asyncRaiseNewDataEvent(args);
		}

		/// <summary>
		/// Raises the NewTelemetryReceived event on a threadpoolThread
		/// </summary>
		/// <param name="args">The event args</param>
		private void asyncRaiseNewDataEvent(NewTelemetryReceivedArgs args)
		{
			ThreadPool.QueueUserWorkItem(new WaitCallback(this.raiseNewDataEvent), args);
		}

		/// <summary>
		/// Gets called on a threadpool thread and raises the event. This method should not be called manually
		/// </summary>
		/// <param name="data">The event args</param>
		private void raiseNewDataEvent(Object data)
		{
			NewTelemetryReceivedArgs args = (NewTelemetryReceivedArgs) data;
			if (NewTelemetryDataReceived != null)
			{
				NewTelemetryDataReceived.Invoke(this, args);
			}
		}


	

	}
}
