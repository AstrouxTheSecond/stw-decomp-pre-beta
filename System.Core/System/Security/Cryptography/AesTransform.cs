using System;
using Cpp2IlInjected;
using Mono.Security.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	internal class AesTransform : SymmetricTransform
	{
		// Token: 0x0600009C RID: 156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009C")]
		[Address(RVA = "0xFDF3A0", Offset = "0xFDE7A0", VA = "0x10FDF3A0")]
		public AesTransform(Aes algo, bool encryption, byte[] key, byte[] iv)
		{
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009D")]
		[Address(RVA = "0xFDBD60", Offset = "0xFDB160", VA = "0x10FDBD60", Slot = "15")]
		protected override void ECB(byte[] input, byte[] output)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x600009E")]
		[Address(RVA = "0xFDF090", Offset = "0xFDE490", VA = "0x10FDF090")]
		private uint SubByte(uint a)
		{
			return 0U;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600009F")]
		[Address(RVA = "0xFDBD90", Offset = "0xFDB190", VA = "0x10FDBD90")]
		private void Encrypt128(byte[] indata, byte[] outdata, uint[] ekey)
		{
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000A0")]
		[Address(RVA = "0xFD8AC0", Offset = "0xFD7EC0", VA = "0x10FD8AC0")]
		private void Decrypt128(byte[] indata, byte[] outdata, uint[] ekey)
		{
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000A1")]
		[Address(RVA = "0xFDF190", Offset = "0xFDE590", VA = "0x10FDF190")]
		static AesTransform()
		{
		}

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400001F")]
		private uint[] expandedKey;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000020")]
		private int Nk;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000021")]
		private int Nr;

		// Token: 0x04000022 RID: 34
		[Token(Token = "0x4000022")]
		private static readonly uint[] Rcon;

		// Token: 0x04000023 RID: 35
		[Token(Token = "0x4000023")]
		private static readonly byte[] SBox;

		// Token: 0x04000024 RID: 36
		[Token(Token = "0x4000024")]
		private static readonly byte[] iSBox;

		// Token: 0x04000025 RID: 37
		[Token(Token = "0x4000025")]
		private static readonly uint[] T0;

		// Token: 0x04000026 RID: 38
		[Token(Token = "0x4000026")]
		private static readonly uint[] T1;

		// Token: 0x04000027 RID: 39
		[Token(Token = "0x4000027")]
		private static readonly uint[] T2;

		// Token: 0x04000028 RID: 40
		[Token(Token = "0x4000028")]
		private static readonly uint[] T3;

		// Token: 0x04000029 RID: 41
		[Token(Token = "0x4000029")]
		private static readonly uint[] iT0;

		// Token: 0x0400002A RID: 42
		[Token(Token = "0x400002A")]
		private static readonly uint[] iT1;

		// Token: 0x0400002B RID: 43
		[Token(Token = "0x400002B")]
		private static readonly uint[] iT2;

		// Token: 0x0400002C RID: 44
		[Token(Token = "0x400002C")]
		private static readonly uint[] iT3;
	}
}
