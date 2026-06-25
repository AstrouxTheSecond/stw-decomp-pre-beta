using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA512" /> hash algorithm for the input data using the managed library.</summary>
	// Token: 0x020003CB RID: 971
	[Token(Token = "0x20003CB")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SHA512Managed : SHA512
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA512Managed" /> class.</summary>
		/// <exception cref="T:System.InvalidOperationException">The Federal Information Processing Standards (FIPS) security setting is enabled. This implementation is not part of the Windows Platform FIPS-validated cryptographic algorithms.</exception>
		// Token: 0x06001FD6 RID: 8150 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FD6")]
		[Address(RVA = "0xAB7CC0", Offset = "0xAB70C0", VA = "0x10AB7CC0")]
		public SHA512Managed()
		{
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Security.Cryptography.SHA512Managed" /> class using the managed library.</summary>
		// Token: 0x06001FD7 RID: 8151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FD7")]
		[Address(RVA = "0xAB6E30", Offset = "0xAB6230", VA = "0x10AB6E30", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>When overridden in a derived class, routes data written to the object into the <see cref="T:System.Security.Cryptography.SHA512Managed" /> hash algorithm for computing the hash.</summary>
		/// <param name="rgb">The input data.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the array to use as data.</param>
		// Token: 0x06001FD8 RID: 8152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FD8")]
		[Address(RVA = "0xAB6C80", Offset = "0xAB6080", VA = "0x10AB6C80", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		/// <summary>When overridden in a derived class, finalizes the hash computation after the last data is processed by the cryptographic stream object.</summary>
		/// <returns>The computed hash code.</returns>
		// Token: 0x06001FD9 RID: 8153 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FD9")]
		[Address(RVA = "0xAB6C90", Offset = "0xAB6090", VA = "0x10AB6C90", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06001FDA RID: 8154 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FDA")]
		[Address(RVA = "0xAB6CA0", Offset = "0xAB60A0", VA = "0x10AB6CA0")]
		private void InitializeState()
		{
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FDB")]
		[Address(RVA = "0xAB7AC0", Offset = "0xAB6EC0", VA = "0x10AB7AC0")]
		private void _HashData(byte[] partIn, int ibStart, int cbSize)
		{
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FDC")]
		[Address(RVA = "0xAB78F0", Offset = "0xAB6CF0", VA = "0x10AB78F0")]
		private byte[] _EndHash()
		{
			return null;
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FDD")]
		[Address(RVA = "0xAB6F40", Offset = "0xAB6340", VA = "0x10AB6F40")]
		private unsafe static void SHATransform(ulong* expandedBuffer, ulong* state, byte* block)
		{
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x00013D10 File Offset: 0x00011F10
		[Token(Token = "0x6001FDE")]
		[Address(RVA = "0xAB5B00", Offset = "0xAB4F00", VA = "0x10AB5B00")]
		private static ulong RotateRight(ulong x, int n)
		{
			return 0UL;
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x00013D28 File Offset: 0x00011F28
		[Token(Token = "0x6001FDF")]
		[Address(RVA = "0xAB58A0", Offset = "0xAB4CA0", VA = "0x10AB58A0")]
		private static ulong Ch(ulong x, ulong y, ulong z)
		{
			return 0UL;
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x00013D40 File Offset: 0x00011F40
		[Token(Token = "0x6001FE0")]
		[Address(RVA = "0xAB5AD0", Offset = "0xAB4ED0", VA = "0x10AB5AD0")]
		private static ulong Maj(ulong x, ulong y, ulong z)
		{
			return 0UL;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x00013D58 File Offset: 0x00011F58
		[Token(Token = "0x6001FE1")]
		[Address(RVA = "0xAB77A0", Offset = "0xAB6BA0", VA = "0x10AB77A0")]
		private static ulong Sigma_0(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x00013D70 File Offset: 0x00011F70
		[Token(Token = "0x6001FE2")]
		[Address(RVA = "0xAB7850", Offset = "0xAB6C50", VA = "0x10AB7850")]
		private static ulong Sigma_1(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x00013D88 File Offset: 0x00011F88
		[Token(Token = "0x6001FE3")]
		[Address(RVA = "0xAB7D80", Offset = "0xAB7180", VA = "0x10AB7D80")]
		private static ulong sigma_0(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x00013DA0 File Offset: 0x00011FA0
		[Token(Token = "0x6001FE4")]
		[Address(RVA = "0xAB7E10", Offset = "0xAB7210", VA = "0x10AB7E10")]
		private static ulong sigma_1(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FE5")]
		[Address(RVA = "0xAB6E80", Offset = "0xAB6280", VA = "0x10AB6E80")]
		private unsafe static void SHA512Expand(ulong* x)
		{
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001FE6")]
		[Address(RVA = "0xAB7C70", Offset = "0xAB7070", VA = "0x10AB7C70")]
		static SHA512Managed()
		{
		}

		// Token: 0x0400121F RID: 4639
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400121F")]
		private byte[] _buffer;

		// Token: 0x04001220 RID: 4640
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001220")]
		private ulong _count;

		// Token: 0x04001221 RID: 4641
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001221")]
		private ulong[] _stateSHA512;

		// Token: 0x04001222 RID: 4642
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001222")]
		private ulong[] _W;

		// Token: 0x04001223 RID: 4643
		[Token(Token = "0x4001223")]
		private static readonly ulong[] _K;
	}
}
