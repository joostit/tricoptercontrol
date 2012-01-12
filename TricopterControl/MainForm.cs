using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Utilities;
using TelemetryConnect;

namespace TricopterControl
{
    public partial class MainForm : Form
    {
		/// <summary>
		/// defines the handler for new telemetry data
		/// </summary>
		/// <param name="args">Event args</param>
		private delegate void newTelemetryDataDelegate(NewTelemetryReceivedArgs args);

		/// <summary>
		/// The telemetry connector
		/// </summary>
		private TricopterTelemetryConnector connector = null;

		/// <summary>
		/// The default COM port ID
		/// </summary>
		private const string defaultComPort = "COM4";

		/// <summary>
		/// Counts the number of valid packets
		/// </summary>
		private int validCount = 0;

		/// <summary>
		/// Counts the number of invalid packets
		/// </summary>
		private int invalidCount = 0;

        public MainForm()
        {
            InitializeComponent();
        }

		private void Form1_Load(object sender, EventArgs e)
		{
			this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.SetStyle(ControlStyles.UserPaint, true);
			this.DoubleBuffered = true;
			test();
		}

		private void test()
		{
			byte val = DataEncoding.byteFromHex('A', 'B');
			GC.KeepAlive(val);
		}



		private void connectButton_Click(object sender, EventArgs e)
		{
			try
			{
				connectButton.Enabled = false;
				disconnectButton.Enabled = true;
				connector = new TricopterTelemetryConnector();
				connector.NewTelemetryDataReceived += new NewTelemetryReceivedHandler(connector_NewTelemetryDataReceived);
				connector.connect(defaultComPort);
			}
			catch (Exception exc)
			{
				MessageBox.Show("Could not connect to the tricopter:\n\n" + exc.Message);
				connectButton.Enabled = true;
				disconnectButton.Enabled = false;
			}
			
		}

		void connector_NewTelemetryDataReceived(object sender, NewTelemetryReceivedArgs args)
		{
			try
			{
				newTelemetryDataDelegate del = new newTelemetryDataDelegate(this.invokedNewDataReceived);
				this.Invoke(del, args);
			}
			catch { }
		}



		private void invokedNewDataReceived(NewTelemetryReceivedArgs args)
		{
			if (args.DataValid)
			{
				validCount++;
				gyroXBox.Text = TelemetryData.RawtoDegreesSecond(args.Data.GyroX).ToString("F3");
				gyroYBox.Text = TelemetryData.RawtoDegreesSecond(args.Data.GyroY).ToString("F3");
				gyroZBox.Text = TelemetryData.RawtoDegreesSecond(args.Data.GyroZ).ToString("F3");

				rcIn1Box.Text = args.Data.RcChannel1Input.ToString();
				rcIn2Box.Text = args.Data.RcChannel2Input.ToString();
				rcIn3Box.Text = args.Data.RcChannel3Input.ToString();
				rcIn4Box.Text = args.Data.RcChannel4Input.ToString();
				rcIn5Box.Text = args.Data.RcChannel5Input.ToString();

				rearEnginePowerBox.Text = args.Data.EngineRearPower.ToString();
				leftEnginePowerBox.Text = args.Data.EngineLeftPower.ToString();
				rightEnginePowerBox.Text = args.Data.EngineRightPower.ToString();

				yawControlPositionBox.Text = args.Data.YawServoPosition.ToString();
				airPressureBox.Text = TelemetryData.RawToPascal(args.Data.AirPressure).ToString("0,0.00");
				compassHeadingBox.Text = args.Data.CompassHeading.ToString();
				flagsFieldBox.Text = "0x" + args.Data.Flags_raw.ToString("X4");

				rdyFlagBox.Checked = args.Data.Flag_RDY;
				rc1FlagBox.Checked = args.Data.Flag_RC1_ACT;
				rc2FlagBox.Checked = args.Data.Flag_RC2_ACT;
				rc3FlagBox.Checked = args.Data.Flag_RC3_ACT;
				rc4FlagBox.Checked = args.Data.Flag_RC4_ACT;
				rc5FlagBox.Checked = args.Data.Flag_RC5_ACT;

				rearEngFlagBox.Checked = args.Data.Flag_REARENG_ACT;
				rightEngFlagBox.Checked = args.Data.Flag_RIGHTENG_ACT;
				leftEngFlagBox.Checked = args.Data.Flag_LEFTENG_ACT;
				ysrvFlagBox.Checked = args.Data.Flag_YSRV_ACT;

				lastUpdateLabel.Text = args.TimeStamp.ToLongTimeString();
			}
			else
			{
				invalidCount++;
			}
			validCountBox.Text = validCount.ToString();
			invalidCountBox.Text = invalidCount.ToString();

		}


		private void disconnectButton_Click(object sender, EventArgs e)
		{
			connectButton.Enabled = true;
			disconnectButton.Enabled = false;
			if (connector != null)
			{
				connector.disconnect();
			}

		}

		private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (connector != null)
			{
				connector.disconnect();
				connector = null;
			}
		}
    }
}
