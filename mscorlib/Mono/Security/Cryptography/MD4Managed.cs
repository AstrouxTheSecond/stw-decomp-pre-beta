using System;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000043 RID: 67
	[Token(Token = "0x2000043")]
	internal class MD4Managed : MD4
	{
		// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000191")]
		[Address(RVA = "0x927B90", Offset = "0x926F90", VA = "0x10927B90")]
		public MD4Managed()
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x927140", Offset = "0x926540", VA = "0x10927140", Slot = "16")]
		public override void Initialize()
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x926E90", Offset = "0x926290", VA = "0x10926E90", Slot = "17")]
		protected override void HashCore(byte[] array, int ibStart, int cbSize)
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x927000", Offset = "0x926400", VA = "0x10927000", Slot = "18")]
		protected override byte[] HashFinal()
		{
			return null;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x927B00", Offset = "0x926F00", VA = "0x10927B00")]
		private byte[] Padding(int nLength)
		{
			return null;
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x926DB0", Offset = "0x9261B0", VA = "0x10926DB0")]
		private uint F(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002C40 File Offset: 0x00000E40
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x926E20", Offset = "0x926220", VA = "0x10926E20")]
		private uint G(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002C58 File Offset: 0x00000E58
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x926E80", Offset = "0x926280", VA = "0x10926E80")]
		private uint H(uint x, uint y, uint z)
		{
			return 0U;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002C70 File Offset: 0x00000E70
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x927B60", Offset = "0x926F60", VA = "0x10927B60")]
		private uint ROL(uint x, byte n)
		{
			return 0U;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x926D70", Offset = "0x926170", VA = "0x10926D70")]
		private void FF(ref uint a, uint b, uint c, uint d, uint x, byte s)
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x926DD0", Offset = "0x9261D0", VA = "0x10926DD0")]
		private void GG(ref uint a, uint b, uint c, uint d, uint x, byte s)
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x926E40", Offset = "0x926240", VA = "0x10926E40")]
		private void HH(ref uint a, uint b, uint c, uint d, uint x, byte s)
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x926C90", Offset = "0x926090", VA = "0x10926C90")]
		private void Encode(byte[] output, uint[] input)
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x926BB0", Offset = "0x925FB0", VA = "0x10926BB0")]
		private void Decode(uint[] output, byte[] input, int index)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x927250", Offset = "0x926650", VA = "0x10927250")]
		private void MD4Transform(uint[] state, byte[] block, int index)
		{
		}

		// Token: 0x04000116 RID: 278
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000116")]
		private uint[] state;

		// Token: 0x04000117 RID: 279
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000117")]
		private byte[] buffer;

		// Token: 0x04000118 RID: 280
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000118")]
		private uint[] count;

		// Token: 0x04000119 RID: 281
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000119")]
		private uint[] x;

		// Token: 0x0400011A RID: 282
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400011A")]
		private byte[] digest;
	}
}
