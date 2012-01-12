using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utilities
{
	/// <summary>
	/// Holds data encoding utility methods
	/// </summary>
	public static class DataEncoding
	{

		/// <summary>
		/// Converts two hex characters into one byte
		/// </summary>
		/// <param name="highNibble">The high nibble Hex character</param>
		/// <param name="lowNibble">The low nibble Hex character</param>
		/// <returns>the byte represented by the two hex values</returns>
		public static byte byteFromHex(char highNibble, char lowNibble)
		{
			byte retVal = 0;
			StringBuilder sb = new StringBuilder(2);
			sb.Append(highNibble);
			sb.Append(lowNibble);
			retVal = Convert.ToByte(sb.ToString(), 16);
			return retVal;
		}


		/// <summary>
		/// Gets the signed value represented by four hexadecimal characters. (Using two's complement)
		/// </summary>
		/// <param name="b0">The lowest nibble</param>
		/// <param name="b1"></param>
		/// <param name="b2"></param>
		/// <param name="b3">The hig</param>
		/// <returns></returns>
		public static short getSignedValue(char h3, char h2, char h1, char h0)
		{
			short retVal = 0;
			byte hByte = byteFromHex(h3, h2);
			byte lByte = byteFromHex(h1, h0);
			retVal = fromTwosComplement(hByte, lByte);
			return retVal;
		}

		public static ushort getUnsignedValue(char h3, char h2, char h1, char h0)
		{
			byte hByte = byteFromHex(h3, h2);
			byte lByte = byteFromHex(h1, h0);
			return (ushort) ((hByte << 8) | lByte);
		}

		public static ushort getUnsignedValue(char h2, char h1, char h0)
		{
			byte hByte = byteFromHex('0', h2);
			byte lByte = byteFromHex(h1, h0);
			return (ushort)((hByte << 8) | lByte);
		}

		public static uint getUnsignedValue(char h5, char h4, char h3, char h2, char h1, char h0)
		{
			byte hhByte = byteFromHex(h5, h4);
			byte hByte = byteFromHex(h3, h2);
			byte lByte = byteFromHex(h1, h0);
			return (uint)( (hhByte << 16 | (hByte << 8) | lByte));
		}


		/// <summary>
		/// Converts two bytes into one signed short using the two's complement method
		/// </summary>
		/// <param name="hByte">HighByte</param>
		/// <param name="lByte">LowerByte</param>
		/// <returns>the signed short value represented by the two bytes</returns>
		private static short fromTwosComplement(byte hByte, byte lByte)
		{
			uint intermediate = (uint)(hByte << 8) | lByte;
			short retVal = 0;
			Boolean negative = (intermediate & (1 << 15)) != 0;

			if (negative)
			{
				retVal = (short)(intermediate | ~((1 << 15) - 1));
			}
			else
			{
				retVal = (short)intermediate;
			}

			return retVal;
		}


	}
}
