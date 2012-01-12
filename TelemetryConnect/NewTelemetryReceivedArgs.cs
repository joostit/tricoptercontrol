using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TelemetryConnect
{

	/// <summary>
	/// The delegate definition for the NewTelemetryReceived event
	/// </summary>
	/// <param name="sender">The event sender</param>
	/// <param name="args">Event arguments</param>
	public delegate void NewTelemetryReceivedHandler(object sender, NewTelemetryReceivedArgs args);

	/// <summary>
	/// Event arguments for the NewTelemetryReceived event
	/// </summary>
	public class NewTelemetryReceivedArgs : EventArgs
	{
		/// <summary>
		/// Gets the Telemetry data. Returns null if the received data was invalid
		/// </summary>
		public TelemetryData Data { get; private set; }

		/// <summary>
		/// returns true if the received data is valid
		/// </summary>
		public Boolean DataValid { get; private set; }

		/// <summary>
		/// The time at which the data was received
		/// </summary>
		public DateTime TimeStamp { get; set; }

		/// <summary>
		/// Constructor. Indicates that invalid data was received 
		/// </summary>
		public NewTelemetryReceivedArgs()
		{
			DataValid = false;
			Data = null;
			TimeStamp = DateTime.Now;
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="valid">true if the data was valid</param>
		/// <param name="data">The received data</param>
		public NewTelemetryReceivedArgs(Boolean valid, TelemetryData data)
		{
			DataValid = valid;
			Data = data;
			TimeStamp = DateTime.Now;
		}

		/// <summary>
		/// Constructor
		/// </summary>
		/// <param name="valid">true if the data was valid</param>
		/// <param name="data">The received data</param>
		/// <param name="timeStamp">The timeStamp at which the data was recevied</param>
		public NewTelemetryReceivedArgs(Boolean valid, TelemetryData data, DateTime timeStamp)
			: this(valid, data)
		{
			TimeStamp = timeStamp;
		}
	}
}
