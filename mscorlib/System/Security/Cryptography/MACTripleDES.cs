using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes a Message Authentication Code (MAC) using <see cref="T:System.Security.Cryptography.TripleDES" /> for the input data <see cref="T:System.Security.Cryptography.CryptoStream" />.</summary>
	// Token: 0x020003B5 RID: 949
	[Token(Token = "0x20003B5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class MACTripleDES : KeyedHashAlgorithm
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.MACTripleDES" /> class.</summary>
		// Token: 0x06001F3C RID: 7996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F3C")]
		[Address(RVA = "0x9CB350", Offset = "0x9CA750", VA = "0x109CB350")]
		public MACTripleDES()
		{
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.MACTripleDES" />.</summary>
		// Token: 0x06001F3D RID: 7997 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F3D")]
		[Address(RVA = "0x9CB340", Offset = "0x9CA740", VA = "0x109CB340", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>Routes data written to the object into the <see cref="T:System.Security.Cryptography.TripleDES" /> encryptor for computing the Message Authentication Code (MAC).</summary>
		/// <param name="rgbData">The input data.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the array to use as data.</param>
		// Token: 0x06001F3E RID: 7998 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F3E")]
		[Address(RVA = "0x9CB0E0", Offset = "0x9CA4E0", VA = "0x109CB0E0", Slot = "17")]
		protected override void HashCore(byte[] rgbData, int ibStart, int cbSize)
		{
		}

		/// <summary>Returns the computed Message Authentication Code (MAC) after all data is written to the object.</summary>
		/// <returns>The computed MAC.</returns>
		// Token: 0x06001F3F RID: 7999 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F3F")]
		[Address(RVA = "0x9CB210", Offset = "0x9CA610", VA = "0x109CB210", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		/// <summary>Releases the resources used by the <see cref="T:System.Security.Cryptography.MACTripleDES" /> instance.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> if the method is called from an <see cref="M:System.IDisposable.Dispose" /> implementation; otherwise, <see langword="false" />.</param>
		// Token: 0x06001F40 RID: 8000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F40")]
		[Address(RVA = "0x9CB010", Offset = "0x9CA410", VA = "0x109CB010", Slot = "15")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x040011D3 RID: 4563
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40011D3")]
		private ICryptoTransform m_encryptor;

		// Token: 0x040011D4 RID: 4564
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011D4")]
		private CryptoStream _cs;

		// Token: 0x040011D5 RID: 4565
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40011D5")]
		private TailStream _ts;

		// Token: 0x040011D6 RID: 4566
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40011D6")]
		private int m_bytesPerBlock;

		// Token: 0x040011D7 RID: 4567
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40011D7")]
		private TripleDES des;
	}
}
