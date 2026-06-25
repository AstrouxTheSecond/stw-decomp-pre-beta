using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.RIPEMD160" /> hash for the input data using the managed library.</summary>
	// Token: 0x020003C0 RID: 960
	[Token(Token = "0x20003C0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class RIPEMD160Managed : RIPEMD160
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.RIPEMD160" /> class.</summary>
		/// <exception cref="T:System.InvalidOperationException">The policy is not compliant with the FIPS algorithm.</exception>
		// Token: 0x06001F82 RID: 8066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F82")]
		[Address(RVA = "0x9CFF30", Offset = "0x9CF330", VA = "0x109CFF30")]
		public RIPEMD160Managed()
		{
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Security.Cryptography.RIPEMD160Managed" /> class using the managed library.</summary>
		// Token: 0x06001F83 RID: 8067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F83")]
		[Address(RVA = "0x9CE870", Offset = "0x9CDC70", VA = "0x109CE870", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>When overridden in a derived class, routes data written to the object into the <see cref="T:System.Security.Cryptography.RIPEMD160" /> hash algorithm for computing the hash.</summary>
		/// <param name="rgb">The input data.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the array to use as data.</param>
		// Token: 0x06001F84 RID: 8068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F84")]
		[Address(RVA = "0x9CE760", Offset = "0x9CDB60", VA = "0x109CE760", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		/// <summary>When overridden in a derived class, finalizes the hash computation after the last data is processed by the cryptographic stream object.</summary>
		/// <returns>The computed hash code in a byte array.</returns>
		// Token: 0x06001F85 RID: 8069 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F85")]
		[Address(RVA = "0x9CE770", Offset = "0x9CDB70", VA = "0x109CE770", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F86")]
		[Address(RVA = "0x9CE7A0", Offset = "0x9CDBA0", VA = "0x109CE7A0")]
		private void InitializeState()
		{
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F87")]
		[Address(RVA = "0x9CFDF0", Offset = "0x9CF1F0", VA = "0x109CFDF0")]
		private void _HashData(byte[] partIn, int ibStart, int cbSize)
		{
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001F88")]
		[Address(RVA = "0x9CFC20", Offset = "0x9CF020", VA = "0x109CFC20")]
		private byte[] _EndHash()
		{
			return null;
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001F89")]
		[Address(RVA = "0x9CE8D0", Offset = "0x9CDCD0", VA = "0x109CE8D0")]
		private unsafe static void MDTransform(uint* blockDWords, uint* state, byte* block)
		{
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x00013AE8 File Offset: 0x00011CE8
		[Token(Token = "0x6001F8A")]
		[Address(RVA = "0x9CE720", Offset = "0x9CDB20", VA = "0x109CE720")]
		private static uint F(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x00013B00 File Offset: 0x00011D00
		[Token(Token = "0x6001F8B")]
		[Address(RVA = "0x9CE730", Offset = "0x9CDB30", VA = "0x109CE730")]
		private static uint G(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x00013B18 File Offset: 0x00011D18
		[Token(Token = "0x6001F8C")]
		[Address(RVA = "0x9CE750", Offset = "0x9CDB50", VA = "0x109CE750")]
		private static uint H(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x00013B30 File Offset: 0x00011D30
		[Token(Token = "0x6001F8D")]
		[Address(RVA = "0x9CE780", Offset = "0x9CDB80", VA = "0x109CE780")]
		private static uint I(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x00013B48 File Offset: 0x00011D48
		[Token(Token = "0x6001F8E")]
		[Address(RVA = "0x9CE8C0", Offset = "0x9CDCC0", VA = "0x109CE8C0")]
		private static uint J(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x040011FE RID: 4606
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40011FE")]
		private byte[] _buffer;

		// Token: 0x040011FF RID: 4607
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40011FF")]
		private long _count;

		// Token: 0x04001200 RID: 4608
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001200")]
		private uint[] _stateMD160;

		// Token: 0x04001201 RID: 4609
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001201")]
		private uint[] _blockDWords;
	}
}
