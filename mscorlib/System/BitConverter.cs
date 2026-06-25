using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Converts base data types to an array of bytes, and an array of bytes to base data types.</summary>
	// Token: 0x020000B7 RID: 183
	[Token(Token = "0x20000B7")]
	public static class BitConverter
	{
		// Token: 0x060004E9 RID: 1257 RVA: 0x00004050 File Offset: 0x00002250
		[Token(Token = "0x60004E9")]
		[Address(RVA = "0x994710", Offset = "0x993B10", VA = "0x10994710")]
		private static bool AmILittleEndian()
		{
			return default(bool);
		}

		/// <summary>Returns the specified Boolean value as a byte array.</summary>
		/// <param name="value">A Boolean value.</param>
		/// <returns>A byte array with length 1.</returns>
		// Token: 0x060004EA RID: 1258 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x994AB0", Offset = "0x993EB0", VA = "0x10994AB0")]
		public static byte[] GetBytes(bool value)
		{
			return null;
		}

		/// <summary>Returns the specified Unicode character value as an array of bytes.</summary>
		/// <param name="value">A character to convert.</param>
		/// <returns>An array of bytes with length 2.</returns>
		// Token: 0x060004EB RID: 1259 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x994960", Offset = "0x993D60", VA = "0x10994960")]
		public static byte[] GetBytes(char value)
		{
			return null;
		}

		/// <summary>Returns the specified 16-bit signed integer value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 2.</returns>
		// Token: 0x060004EC RID: 1260 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x994B10", Offset = "0x993F10", VA = "0x10994B10")]
		public static byte[] GetBytes(short value)
		{
			return null;
		}

		/// <summary>Returns the specified 32-bit signed integer value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 4.</returns>
		// Token: 0x060004ED RID: 1261 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x994A50", Offset = "0x993E50", VA = "0x10994A50")]
		public static byte[] GetBytes(int value)
		{
			return null;
		}

		/// <summary>Returns the specified 64-bit signed integer value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 8.</returns>
		// Token: 0x060004EE RID: 1262 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x994730", Offset = "0x993B30", VA = "0x10994730")]
		public static byte[] GetBytes(long value)
		{
			return null;
		}

		/// <summary>Returns the specified 16-bit unsigned integer value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 2.</returns>
		// Token: 0x060004EF RID: 1263 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x9948C0", Offset = "0x993CC0", VA = "0x109948C0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte[] GetBytes(ushort value)
		{
			return null;
		}

		/// <summary>Returns the specified 32-bit unsigned integer value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 4.</returns>
		// Token: 0x060004F0 RID: 1264 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004F0")]
		[Address(RVA = "0x9947A0", Offset = "0x993BA0", VA = "0x109947A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte[] GetBytes(uint value)
		{
			return null;
		}

		/// <summary>Returns the specified 64-bit unsigned integer value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 8.</returns>
		// Token: 0x060004F1 RID: 1265 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004F1")]
		[Address(RVA = "0x994B70", Offset = "0x993F70", VA = "0x10994B70")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static byte[] GetBytes(ulong value)
		{
			return null;
		}

		/// <summary>Returns the specified single-precision floating point value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 4.</returns>
		// Token: 0x060004F2 RID: 1266 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x994830", Offset = "0x993C30", VA = "0x10994830")]
		public static byte[] GetBytes(float value)
		{
			return null;
		}

		/// <summary>Returns the specified double-precision floating point value as an array of bytes.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>An array of bytes with length 8.</returns>
		// Token: 0x060004F3 RID: 1267 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x994A00", Offset = "0x993E00", VA = "0x10994A00")]
		public static byte[] GetBytes(double value)
		{
			return null;
		}

		/// <summary>Returns a Unicode character converted from two bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A character formed by two bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> equals the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004F4 RID: 1268 RVA: 0x00004068 File Offset: 0x00002268
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x994CF0", Offset = "0x9940F0", VA = "0x10994CF0")]
		public static char ToChar(byte[] value, int startIndex)
		{
			return '\0';
		}

		/// <summary>Returns a 16-bit signed integer converted from two bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A 16-bit signed integer formed by two bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> equals the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004F5 RID: 1269 RVA: 0x00004080 File Offset: 0x00002280
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x994E60", Offset = "0x994260", VA = "0x10994E60")]
		public static short ToInt16(byte[] value, int startIndex)
		{
			return 0;
		}

		/// <summary>Returns a 32-bit signed integer converted from four bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A 32-bit signed integer formed by four bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> is greater than or equal to the length of <paramref name="value" /> minus 3, and is less than or equal to the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004F6 RID: 1270 RVA: 0x00004098 File Offset: 0x00002298
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x994F60", Offset = "0x994360", VA = "0x10994F60")]
		public static int ToInt32(byte[] value, int startIndex)
		{
			return 0;
		}

		/// <summary>Returns a 64-bit signed integer converted from eight bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A 64-bit signed integer formed by eight bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> is greater than or equal to the length of <paramref name="value" /> minus 7, and is less than or equal to the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004F7 RID: 1271 RVA: 0x000040B0 File Offset: 0x000022B0
		[Token(Token = "0x60004F7")]
		[Address(RVA = "0x995080", Offset = "0x994480", VA = "0x10995080")]
		public static long ToInt64(byte[] value, int startIndex)
		{
			return 0L;
		}

		/// <summary>Returns a 16-bit unsigned integer converted from two bytes at a specified position in a byte array.</summary>
		/// <param name="value">The array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A 16-bit unsigned integer formed by two bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> equals the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004F8 RID: 1272 RVA: 0x000040C8 File Offset: 0x000022C8
		[Token(Token = "0x60004F8")]
		[Address(RVA = "0x995640", Offset = "0x994A40", VA = "0x10995640")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ushort ToUInt16(byte[] value, int startIndex)
		{
			return 0;
		}

		/// <summary>Returns a 32-bit unsigned integer converted from four bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A 32-bit unsigned integer formed by four bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> is greater than or equal to the length of <paramref name="value" /> minus 3, and is less than or equal to the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004F9 RID: 1273 RVA: 0x000040E0 File Offset: 0x000022E0
		[Token(Token = "0x60004F9")]
		[Address(RVA = "0x9956F0", Offset = "0x994AF0", VA = "0x109956F0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static uint ToUInt32(byte[] value, int startIndex)
		{
			return 0U;
		}

		/// <summary>Returns a 64-bit unsigned integer converted from eight bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A 64-bit unsigned integer formed by the eight bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> is greater than or equal to the length of <paramref name="value" /> minus 7, and is less than or equal to the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004FA RID: 1274 RVA: 0x000040F8 File Offset: 0x000022F8
		[Token(Token = "0x60004FA")]
		[Address(RVA = "0x9957A0", Offset = "0x994BA0", VA = "0x109957A0")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public static ulong ToUInt64(byte[] value, int startIndex)
		{
			return 0UL;
		}

		/// <summary>Returns a single-precision floating point number converted from four bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A single-precision floating point number formed by four bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> is greater than or equal to the length of <paramref name="value" /> minus 3, and is less than or equal to the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004FB RID: 1275 RVA: 0x00004110 File Offset: 0x00002310
		[Token(Token = "0x60004FB")]
		[Address(RVA = "0x995230", Offset = "0x994630", VA = "0x10995230")]
		public static float ToSingle(byte[] value, int startIndex)
		{
			return 0f;
		}

		/// <summary>Returns a double-precision floating point number converted from eight bytes at a specified position in a byte array.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <returns>A double precision floating point number formed by eight bytes beginning at <paramref name="startIndex" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="startIndex" /> is greater than or equal to the length of <paramref name="value" /> minus 7, and is less than or equal to the length of <paramref name="value" /> minus 1.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x060004FC RID: 1276 RVA: 0x00004128 File Offset: 0x00002328
		[Token(Token = "0x60004FC")]
		[Address(RVA = "0x994DA0", Offset = "0x9941A0", VA = "0x10994DA0")]
		public static double ToDouble(byte[] value, int startIndex)
		{
			return 0.0;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00004140 File Offset: 0x00002340
		[Token(Token = "0x60004FD")]
		[Address(RVA = "0x994BC0", Offset = "0x993FC0", VA = "0x10994BC0")]
		private static char GetHexValue(int i)
		{
			return '\0';
		}

		/// <summary>Converts the numeric value of each element of a specified subarray of bytes to its equivalent hexadecimal string representation.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <param name="startIndex">The starting position within <paramref name="value" />.</param>
		/// <param name="length">The number of array elements in <paramref name="value" /> to convert.</param>
		/// <returns>A string of hexadecimal pairs separated by hyphens, where each pair represents the corresponding element in a subarray of <paramref name="value" />; for example, "7F-2C-4A-00".</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> or <paramref name="length" /> is less than zero.  
		/// -or-  
		/// <paramref name="startIndex" /> is greater than zero and is greater than or equal to the length of <paramref name="value" />.</exception>
		/// <exception cref="T:System.ArgumentException">The combination of <paramref name="startIndex" /> and <paramref name="length" /> does not specify a position within <paramref name="value" />; that is, the <paramref name="startIndex" /> parameter is greater than the length of <paramref name="value" /> minus the <paramref name="length" /> parameter.</exception>
		// Token: 0x060004FE RID: 1278 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004FE")]
		[Address(RVA = "0x995370", Offset = "0x994770", VA = "0x10995370")]
		public static string ToString(byte[] value, int startIndex, int length)
		{
			return null;
		}

		/// <summary>Converts the numeric value of each element of a specified array of bytes to its equivalent hexadecimal string representation.</summary>
		/// <param name="value">An array of bytes.</param>
		/// <returns>A string of hexadecimal pairs separated by hyphens, where each pair represents the corresponding element in <paramref name="value" />; for example, "7F-2C-4A-00".</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x060004FF RID: 1279 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004FF")]
		[Address(RVA = "0x9952E0", Offset = "0x9946E0", VA = "0x109952E0")]
		public static string ToString(byte[] value)
		{
			return null;
		}

		/// <summary>Returns a Boolean value converted from the byte at a specified position in a byte array.</summary>
		/// <param name="value">A byte array.</param>
		/// <param name="startIndex">The index of the byte within <paramref name="value" />.</param>
		/// <returns>
		///   <see langword="true" /> if the byte at <paramref name="startIndex" /> in <paramref name="value" /> is nonzero; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="value" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="startIndex" /> is less than zero or greater than the length of <paramref name="value" /> minus 1.</exception>
		// Token: 0x06000500 RID: 1280 RVA: 0x00004158 File Offset: 0x00002358
		[Token(Token = "0x6000500")]
		[Address(RVA = "0x994BF0", Offset = "0x993FF0", VA = "0x10994BF0")]
		public static bool ToBoolean(byte[] value, int startIndex)
		{
			return default(bool);
		}

		/// <summary>Converts the specified double-precision floating point number to a 64-bit signed integer.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A 64-bit signed integer whose value is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000501 RID: 1281 RVA: 0x00004170 File Offset: 0x00002370
		[Token(Token = "0x6000501")]
		[Address(RVA = "0x387AC0", Offset = "0x386EC0", VA = "0x10387AC0")]
		public static long DoubleToInt64Bits(double value)
		{
			return 0L;
		}

		/// <summary>Converts the specified 64-bit signed integer to a double-precision floating point number.</summary>
		/// <param name="value">The number to convert.</param>
		/// <returns>A double-precision floating point number whose value is equivalent to <paramref name="value" />.</returns>
		// Token: 0x06000502 RID: 1282 RVA: 0x00004188 File Offset: 0x00002388
		[Token(Token = "0x6000502")]
		[Address(RVA = "0x994BE0", Offset = "0x993FE0", VA = "0x10994BE0")]
		public static double Int64BitsToDouble(long value)
		{
			return 0.0;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000503")]
		[Address(RVA = "0x995850", Offset = "0x994C50", VA = "0x10995850")]
		static BitConverter()
		{
		}

		/// <summary>Indicates the byte order ("endianness") in which data is stored in this computer architecture.</summary>
		// Token: 0x04000208 RID: 520
		[Token(Token = "0x4000208")]
		public static readonly bool IsLittleEndian;
	}
}
