using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TelemetryConnect
{
	/// <summary>
	/// Represents a packet of telemetry data
	/// </summary>
	public class TelemetryData
	{

		/// <summary>
		/// gets or sets the Gyroscope X value
		/// </summary>
		public float GyroX { get; set; }

		/// <summary>
		/// gets or sets the Gyroscope Y value
		/// </summary>
		public float GyroY { get; set; }

		/// <summary>
		/// gets or sets the Gyroscope Z value
		/// </summary>
		public float GyroZ { get; set; }


		/// <summary>
		/// Gets or sets the airpressure value
		/// </summary>
		public float AirPressure { get; set; }

		/// <summary>
		/// Gets or sets the rear engine power value
		/// </summary>
		public int EngineRearPower { get; set; }

		/// <summary>
		/// Gets or sets the left engine power value
		/// </summary>
		public int EngineLeftPower { get; set; }

		/// <summary>
		/// Gets or sets the right engine power value
		/// </summary>
		public int EngineRightPower { get; set; }

		/// <summary>
		/// Gets or sets the yaw servo position value
		/// </summary>
		public int YawServoPosition { get; set; }

		/// <summary>
		/// Gets or sets the compassHeading value
		/// </summary>
		public int CompassHeading { get; set; }

		/// <summary>
		/// Gets or sets the RC channel 1 input
		/// </summary>
		public int RcChannel1Input { get; set; }

		/// <summary>
		/// Gets or sets the RC channel 2 input
		/// </summary>
		public int RcChannel2Input { get; set; }

		/// <summary>
		/// Gets or sets the RC channel 3 input
		/// </summary>
		public int RcChannel3Input { get; set; }

		/// <summary>
		/// Gets or sets the RC channel 4 input
		/// </summary>
		public int RcChannel4Input { get; set; }

		/// <summary>
		/// Gets or sets the RC channel 5 input
		/// </summary>
		public int RcChannel5Input { get; set; }

		/// <summary>
		/// Gets or sets the raw flags byte value
		/// </summary>
		public ushort Flags_raw { get; set; }

		/// <summary>
		/// Returns the System ready flag state
		/// </summary>
		public Boolean Flag_RDY
		{
			get
			{
				return getFlagBit(0);
			}
		}

		/// <summary>
		/// Returns the RC Channel 1 input state
		/// </summary>
		public Boolean Flag_RC1_ACT
		{
			get
			{
				return getFlagBit(1);
			}
		}

		/// <summary>
		/// Returns the RC Channel 2 input state
		/// </summary>
		public Boolean Flag_RC2_ACT
		{
			get
			{
				return getFlagBit(2);
			}
		}

		/// <summary>
		/// Returns the RC Channel 3 input state
		/// </summary>
		public Boolean Flag_RC3_ACT
		{
			get
			{
				return getFlagBit(3);
			}
		}

		/// <summary>
		/// Returns the RC Channel 4 input state
		/// </summary>
		public Boolean Flag_RC4_ACT
		{
			get
			{
				return getFlagBit(4);
			}
		}

		/// <summary>
		/// Returns the RC Channel 5 input state
		/// </summary>
		public Boolean Flag_RC5_ACT
		{
			get
			{
				return getFlagBit(5);
			}
		}

		/// <summary>
		/// Returns the rear engine active state
		/// </summary>
		public Boolean Flag_REARENG_ACT
		{
			get
			{
				return getFlagBit(6);
			}
		}

		/// <summary>
		/// Returns the left engine active state
		/// </summary>
		public Boolean Flag_LEFTENG_ACT
		{
			get
			{
				return getFlagBit(7);
			}
		}

		/// <summary>
		/// Returns the right engine active state
		/// </summary>
		public Boolean Flag_RIGHTENG_ACT
		{
			get
			{
				return getFlagBit(8);
			}
		}

		/// <summary>
		/// Returns the yaw servo active state
		/// </summary>
		public Boolean Flag_YSRV_ACT
		{
			get
			{
				return getFlagBit(9);
			}
		}

		/// <summary>
		/// Constructor
		/// </summary>
		public TelemetryData()
		{

		}


		/// <summary>
		/// Converts raw gyro data to degrees/second
		/// </summary>
		/// <param name="raw">The raw gyro data</param>
		/// <returns></returns>
		public static float RawtoDegreesSecond(float raw)
		{
			return (float) (raw / 14.375);
		}


		/// <summary>
		/// Concerts raw airpressure data to Pascal
		/// </summary>
		/// <param name="raw">the raw data</param>
		/// <returns></returns>
		public static float RawToPascal(float raw)
		{
			return (float)(raw / 4);
		}

		/// <summary>
		/// Returns the state of the designated flag bit
		/// </summary>
		/// <param name="bitNumber">The zero based bit location in the flags field</param>
		/// <returns>true if the bit is set. Else false</returns>
		private Boolean getFlagBit(int bitNumber)
		{
			ushort mask = (ushort) Math.Pow(2, bitNumber);
			ushort result = (ushort) (Flags_raw & mask);

			return (result != 0);
		}

	}
}
