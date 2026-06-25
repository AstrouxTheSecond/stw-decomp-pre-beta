using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA384" /> hash for the input data using the managed library.</summary>
	// Token: 0x020003C9 RID: 969
	[Token(Token = "0x20003C9")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SHA384Managed : SHA384
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA384Managed" /> class.</summary>
		/// <exception cref="T:System.InvalidOperationException">The Federal Information Processing Standards (FIPS) security setting is enabled. This implementation is not part of the Windows Platform FIPS-validated cryptographic algorithms.</exception>
		// Token: 0x06001FC3 RID: 8131 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FC3")]
		[Address(RVA = "0xAB6980", Offset = "0xAB5D80", VA = "0x10AB6980")]
		public SHA384Managed()
		{
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.SHA384Managed" />.</summary>
		// Token: 0x06001FC4 RID: 8132 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FC4")]
		[Address(RVA = "0xAB5A80", Offset = "0xAB4E80", VA = "0x10AB5A80", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>When overridden in a derived class, routes data written to the object into the <see cref="T:System.Security.Cryptography.SHA384Managed" /> hash algorithm for computing the hash.</summary>
		/// <param name="rgb">The input data.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the array to use as data.</param>
		// Token: 0x06001FC5 RID: 8133 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FC5")]
		[Address(RVA = "0xAB58D0", Offset = "0xAB4CD0", VA = "0x10AB58D0", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		/// <summary>When overridden in a derived class, finalizes the hash computation after the last data is processed by the cryptographic stream object.</summary>
		/// <returns>The computed hash code.</returns>
		// Token: 0x06001FC6 RID: 8134 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FC6")]
		[Address(RVA = "0xAB58E0", Offset = "0xAB4CE0", VA = "0x10AB58E0", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FC7")]
		[Address(RVA = "0xAB58F0", Offset = "0xAB4CF0", VA = "0x10AB58F0")]
		private void InitializeState()
		{
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FC8")]
		[Address(RVA = "0xAB6780", Offset = "0xAB5B80", VA = "0x10AB6780")]
		private void _HashData(byte[] partIn, int ibStart, int cbSize)
		{
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FC9")]
		[Address(RVA = "0xAB65B0", Offset = "0xAB59B0", VA = "0x10AB65B0")]
		private byte[] _EndHash()
		{
			return null;
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FCA")]
		[Address(RVA = "0xAB5C00", Offset = "0xAB5000", VA = "0x10AB5C00")]
		private unsafe static void SHATransform(ulong* expandedBuffer, ulong* state, byte* block)
		{
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x00013C68 File Offset: 0x00011E68
		[Token(Token = "0x6001FCB")]
		[Address(RVA = "0xAB5B00", Offset = "0xAB4F00", VA = "0x10AB5B00")]
		private static ulong RotateRight(ulong x, int n)
		{
			return 0UL;
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x00013C80 File Offset: 0x00011E80
		[Token(Token = "0x6001FCC")]
		[Address(RVA = "0xAB58A0", Offset = "0xAB4CA0", VA = "0x10AB58A0")]
		private static ulong Ch(ulong x, ulong y, ulong z)
		{
			return 0UL;
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x00013C98 File Offset: 0x00011E98
		[Token(Token = "0x6001FCD")]
		[Address(RVA = "0xAB5AD0", Offset = "0xAB4ED0", VA = "0x10AB5AD0")]
		private static ulong Maj(ulong x, ulong y, ulong z)
		{
			return 0UL;
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x00013CB0 File Offset: 0x00011EB0
		[Token(Token = "0x6001FCE")]
		[Address(RVA = "0xAB6460", Offset = "0xAB5860", VA = "0x10AB6460")]
		private static ulong Sigma_0(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FCF RID: 8143 RVA: 0x00013CC8 File Offset: 0x00011EC8
		[Token(Token = "0x6001FCF")]
		[Address(RVA = "0xAB6510", Offset = "0xAB5910", VA = "0x10AB6510")]
		private static ulong Sigma_1(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FD0 RID: 8144 RVA: 0x00013CE0 File Offset: 0x00011EE0
		[Token(Token = "0x6001FD0")]
		[Address(RVA = "0xAB6A40", Offset = "0xAB5E40", VA = "0x10AB6A40")]
		private static ulong sigma_0(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x00013CF8 File Offset: 0x00011EF8
		[Token(Token = "0x6001FD1")]
		[Address(RVA = "0xAB6AD0", Offset = "0xAB5ED0", VA = "0x10AB6AD0")]
		private static ulong sigma_1(ulong x)
		{
			return 0UL;
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FD2")]
		[Address(RVA = "0xAB5B40", Offset = "0xAB4F40", VA = "0x10AB5B40")]
		private unsafe static void SHA384Expand(ulong* x)
		{
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001FD3")]
		[Address(RVA = "0xAB6930", Offset = "0xAB5D30", VA = "0x10AB6930")]
		static SHA384Managed()
		{
		}

		// Token: 0x0400121A RID: 4634
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400121A")]
		private byte[] _buffer;

		// Token: 0x0400121B RID: 4635
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400121B")]
		private ulong _count;

		// Token: 0x0400121C RID: 4636
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400121C")]
		private ulong[] _stateSHA384;

		// Token: 0x0400121D RID: 4637
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400121D")]
		private ulong[] _W;

		// Token: 0x0400121E RID: 4638
		[Token(Token = "0x400121E")]
		private static readonly ulong[] _K;
	}
}
