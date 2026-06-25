using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200001F RID: 31
	[Token(Token = "0x2000019")]
	internal sealed class MaskHelper : IDisposable
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007A")]
		[Address(RVA = "0xFEC040", Offset = "0xFEB440", VA = "0x10FEC040")]
		public MaskHelper()
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600007B")]
		[Address(RVA = "0xFEBFC0", Offset = "0xFEB3C0", VA = "0x10FEBFC0", Slot = "4")]
		public void Dispose()
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000022B0 File Offset: 0x000004B0
		[Token(Token = "0x600007C")]
		[Address(RVA = "0xFEBFF0", Offset = "0xFEB3F0", VA = "0x10FEBFF0")]
		public int WriteMask(byte[] buffer, int offset)
		{
			return 0;
		}

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000047")]
		private readonly byte[] maskBuffer;

		// Token: 0x0400005E RID: 94
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000048")]
		private readonly RNGCryptoServiceProvider random;
	}
}
