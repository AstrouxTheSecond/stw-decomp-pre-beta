using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA256" /> hash for the input data using the managed library.</summary>
	// Token: 0x020003C7 RID: 967
	[Token(Token = "0x20003C7")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SHA256Managed : SHA256
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA256Managed" /> class using the managed library.</summary>
		/// <exception cref="T:System.InvalidOperationException">The Federal Information Processing Standards (FIPS) security setting is enabled. This implementation is not part of the Windows Platform FIPS-validated cryptographic algorithms.</exception>
		// Token: 0x06001FB0 RID: 8112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FB0")]
		[Address(RVA = "0xAB5600", Offset = "0xAB4A00", VA = "0x10AB5600")]
		public SHA256Managed()
		{
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.SHA256Managed" />.</summary>
		// Token: 0x06001FB1 RID: 8113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FB1")]
		[Address(RVA = "0xAB4B00", Offset = "0xAB3F00", VA = "0x10AB4B00", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>When overridden in a derived class, routes data written to the object into the <see cref="T:System.Security.Cryptography.SHA256" /> hash algorithm for computing the hash.</summary>
		/// <param name="rgb">The input data.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the array to use as data.</param>
		// Token: 0x06001FB2 RID: 8114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FB2")]
		[Address(RVA = "0xAB49A0", Offset = "0xAB3DA0", VA = "0x10AB49A0", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		/// <summary>When overridden in a derived class, finalizes the hash computation after the last data is processed by the cryptographic stream object.</summary>
		/// <returns>The computed hash code.</returns>
		// Token: 0x06001FB3 RID: 8115 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FB3")]
		[Address(RVA = "0xAB49B0", Offset = "0xAB3DB0", VA = "0x10AB49B0", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FB4")]
		[Address(RVA = "0xAB49C0", Offset = "0xAB3DC0", VA = "0x10AB49C0")]
		private void InitializeState()
		{
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FB5")]
		[Address(RVA = "0xAB5410", Offset = "0xAB4810", VA = "0x10AB5410")]
		private void _HashData(byte[] partIn, int ibStart, int cbSize)
		{
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FB6")]
		[Address(RVA = "0xAB5240", Offset = "0xAB4640", VA = "0x10AB5240")]
		private byte[] _EndHash()
		{
			return null;
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FB7")]
		[Address(RVA = "0xAB4C40", Offset = "0xAB4040", VA = "0x10AB4C40")]
		private unsafe static void SHATransform(uint* expandedBuffer, uint* state, byte* block)
		{
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x00013BC0 File Offset: 0x00011DC0
		[Token(Token = "0x6001FB8")]
		[Address(RVA = "0xAB4B70", Offset = "0xAB3F70", VA = "0x10AB4B70")]
		private static uint RotateRight(uint x, int n)
		{
			return 0U;
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x00013BD8 File Offset: 0x00011DD8
		[Token(Token = "0x6001FB9")]
		[Address(RVA = "0xAB4980", Offset = "0xAB3D80", VA = "0x10AB4980")]
		private static uint Ch(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x00013BF0 File Offset: 0x00011DF0
		[Token(Token = "0x6001FBA")]
		[Address(RVA = "0xAB4B50", Offset = "0xAB3F50", VA = "0x10AB4B50")]
		private static uint Maj(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x00013C08 File Offset: 0x00011E08
		[Token(Token = "0x6001FBB")]
		[Address(RVA = "0xAB56C0", Offset = "0xAB4AC0", VA = "0x10AB56C0")]
		private static uint sigma_0(uint x)
		{
			return 0U;
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x00013C20 File Offset: 0x00011E20
		[Token(Token = "0x6001FBC")]
		[Address(RVA = "0xAB5730", Offset = "0xAB4B30", VA = "0x10AB5730")]
		private static uint sigma_1(uint x)
		{
			return 0U;
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x00013C38 File Offset: 0x00011E38
		[Token(Token = "0x6001FBD")]
		[Address(RVA = "0xAB5160", Offset = "0xAB4560", VA = "0x10AB5160")]
		private static uint Sigma_0(uint x)
		{
			return 0U;
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x00013C50 File Offset: 0x00011E50
		[Token(Token = "0x6001FBE")]
		[Address(RVA = "0xAB51D0", Offset = "0xAB45D0", VA = "0x10AB51D0")]
		private static uint Sigma_1(uint x)
		{
			return 0U;
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FBF")]
		[Address(RVA = "0xAB4BA0", Offset = "0xAB3FA0", VA = "0x10AB4BA0")]
		private unsafe static void SHA256Expand(uint* x)
		{
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001FC0")]
		[Address(RVA = "0xAB55B0", Offset = "0xAB49B0", VA = "0x10AB55B0")]
		static SHA256Managed()
		{
		}

		// Token: 0x04001215 RID: 4629
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001215")]
		private byte[] _buffer;

		// Token: 0x04001216 RID: 4630
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001216")]
		private long _count;

		// Token: 0x04001217 RID: 4631
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001217")]
		private uint[] _stateSHA256;

		// Token: 0x04001218 RID: 4632
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001218")]
		private uint[] _W;

		// Token: 0x04001219 RID: 4633
		[Token(Token = "0x4001219")]
		private static readonly uint[] _K;
	}
}
