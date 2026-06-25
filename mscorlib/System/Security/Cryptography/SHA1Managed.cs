using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Computes the <see cref="T:System.Security.Cryptography.SHA1" /> hash for the input data using the managed library.</summary>
	// Token: 0x020003C5 RID: 965
	[Token(Token = "0x20003C5")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SHA1Managed : SHA1
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SHA1Managed" /> class.</summary>
		/// <exception cref="T:System.InvalidOperationException">This class is not compliant with the FIPS algorithm.</exception>
		// Token: 0x06001FA5 RID: 8101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA5")]
		[Address(RVA = "0xAB47C0", Offset = "0xAB3BC0", VA = "0x10AB47C0")]
		public SHA1Managed()
		{
		}

		/// <summary>Initializes an instance of <see cref="T:System.Security.Cryptography.SHA1Managed" />.</summary>
		// Token: 0x06001FA6 RID: 8102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA6")]
		[Address(RVA = "0xAB4020", Offset = "0xAB3420", VA = "0x10AB4020", Slot = "16")]
		public override void Initialize()
		{
		}

		/// <summary>Routes data written to the object into the <see cref="T:System.Security.Cryptography.SHA1Managed" /> hash algorithm for computing the hash.</summary>
		/// <param name="rgb">The input data.</param>
		/// <param name="ibStart">The offset into the byte array from which to begin using data.</param>
		/// <param name="cbSize">The number of bytes in the array to use as data.</param>
		// Token: 0x06001FA7 RID: 8103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA7")]
		[Address(RVA = "0xAB4000", Offset = "0xAB3400", VA = "0x10AB4000", Slot = "17")]
		protected override void HashCore(byte[] rgb, int ibStart, int cbSize)
		{
		}

		/// <summary>Returns the computed <see cref="T:System.Security.Cryptography.SHA1" /> hash value after all data has been written to the object.</summary>
		/// <returns>The computed hash code.</returns>
		// Token: 0x06001FA8 RID: 8104 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FA8")]
		[Address(RVA = "0xAB4010", Offset = "0xAB3410", VA = "0x10AB4010", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FA9")]
		[Address(RVA = "0x9CE7A0", Offset = "0x9CDBA0", VA = "0x109CE7A0")]
		private void InitializeState()
		{
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FAA")]
		[Address(RVA = "0xAB4680", Offset = "0xAB3A80", VA = "0x10AB4680")]
		private void _HashData(byte[] partIn, int ibStart, int cbSize)
		{
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001FAB")]
		[Address(RVA = "0xAB44B0", Offset = "0xAB38B0", VA = "0x10AB44B0")]
		private byte[] _EndHash()
		{
			return null;
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FAC")]
		[Address(RVA = "0xAB40B0", Offset = "0xAB34B0", VA = "0x10AB40B0")]
		private unsafe static void SHATransform(uint* expandedBuffer, uint* state, byte* block)
		{
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FAD")]
		[Address(RVA = "0xAB4070", Offset = "0xAB3470", VA = "0x10AB4070")]
		private unsafe static void SHAExpand(uint* x)
		{
		}

		// Token: 0x04001211 RID: 4625
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001211")]
		private byte[] _buffer;

		// Token: 0x04001212 RID: 4626
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001212")]
		private long _count;

		// Token: 0x04001213 RID: 4627
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001213")]
		private uint[] _stateSHA1;

		// Token: 0x04001214 RID: 4628
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001214")]
		private uint[] _expandedBuffer;
	}
}
