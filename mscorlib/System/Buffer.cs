using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Manipulates arrays of primitive types.</summary>
	// Token: 0x020000B9 RID: 185
	[Token(Token = "0x20000B9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public static class Buffer
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x000043B0 File Offset: 0x000025B0
		[Token(Token = "0x600051F")]
		[Address(RVA = "0x9967F0", Offset = "0x995BF0", VA = "0x109967F0")]
		internal static bool InternalBlockCopy(Array src, int srcOffsetBytes, Array dst, int dstOffsetBytes, int byteCount)
		{
			return default(bool);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000043C8 File Offset: 0x000025C8
		[Token(Token = "0x6000520")]
		[Address(RVA = "0x996720", Offset = "0x995B20", VA = "0x10996720")]
		internal unsafe static int IndexOfByte(byte* src, byte value, int index, int count)
		{
			return 0;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x000043E0 File Offset: 0x000025E0
		[Token(Token = "0x6000521")]
		[Address(RVA = "0x996AC0", Offset = "0x995EC0", VA = "0x10996AC0")]
		private static int _ByteLength(Array array)
		{
			return 0;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000522")]
		[Address(RVA = "0x996A80", Offset = "0x995E80", VA = "0x10996A80")]
		internal unsafe static void ZeroMemory(byte* src, long len)
		{
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000523")]
		[Address(RVA = "0x996A40", Offset = "0x995E40", VA = "0x10996A40")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal unsafe static void Memcpy(byte[] dest, int destIndex, byte* src, int srcIndex, int len)
		{
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000524")]
		[Address(RVA = "0x996810", Offset = "0x995C10", VA = "0x10996810")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
		internal unsafe static void Memcpy(byte* pDest, int destIndex, byte[] src, int srcIndex, int len)
		{
		}

		/// <summary>Returns the number of bytes in the specified array.</summary>
		/// <param name="array">An array.</param>
		/// <returns>The number of bytes in the array.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is not a primitive.</exception>
		/// <exception cref="T:System.OverflowException">
		///   <paramref name="array" /> is larger than 2 gigabytes (GB).</exception>
		// Token: 0x06000525 RID: 1317 RVA: 0x000043F8 File Offset: 0x000025F8
		[Token(Token = "0x6000525")]
		[Address(RVA = "0x996680", Offset = "0x995A80", VA = "0x10996680")]
		public static int ByteLength(Array array)
		{
			return 0;
		}

		/// <summary>Copies a specified number of bytes from a source array starting at a particular offset to a destination array starting at a particular offset.</summary>
		/// <param name="src">The source buffer.</param>
		/// <param name="srcOffset">The zero-based byte offset into <paramref name="src" />.</param>
		/// <param name="dst">The destination buffer.</param>
		/// <param name="dstOffset">The zero-based byte offset into <paramref name="dst" />.</param>
		/// <param name="count">The number of bytes to copy.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="src" /> or <paramref name="dst" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="src" /> or <paramref name="dst" /> is not an array of primitives.  
		/// -or-  
		/// The number of bytes in <paramref name="src" /> is less than <paramref name="srcOffset" /> plus <paramref name="count" />.  
		/// -or-  
		/// The number of bytes in <paramref name="dst" /> is less than <paramref name="dstOffset" /> plus <paramref name="count" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="srcOffset" />, <paramref name="dstOffset" />, or <paramref name="count" /> is less than 0.</exception>
		// Token: 0x06000526 RID: 1318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000526")]
		[Address(RVA = "0x9964C0", Offset = "0x9958C0", VA = "0x109964C0")]
		public static void BlockCopy(Array src, int srcOffset, Array dst, int dstOffset, int count)
		{
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000527")]
		[Address(RVA = "0x996BF0", Offset = "0x995FF0", VA = "0x10996BF0")]
		internal unsafe static void memcpy4(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000528")]
		[Address(RVA = "0x996B70", Offset = "0x995F70", VA = "0x10996B70")]
		internal unsafe static void memcpy2(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000529")]
		[Address(RVA = "0x996AD0", Offset = "0x995ED0", VA = "0x10996AD0")]
		private unsafe static void memcpy1(byte* dest, byte* src, int size)
		{
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600052A")]
		[Address(RVA = "0x996850", Offset = "0x995C50", VA = "0x10996850")]
		internal unsafe static void Memcpy(byte* dest, byte* src, int size)
		{
		}
	}
}
