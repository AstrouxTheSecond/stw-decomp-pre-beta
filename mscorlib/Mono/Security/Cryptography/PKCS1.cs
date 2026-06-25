using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x2000044")]
	internal sealed class PKCS1
	{
		// Token: 0x060001A0 RID: 416 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x92CDF0", Offset = "0x92C1F0", VA = "0x1092CDF0")]
		internal static HashAlgorithm CreateFromName(string name)
		{
			return null;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x92D2E0", Offset = "0x92C6E0", VA = "0x1092D2E0")]
		static PKCS1()
		{
		}

		// Token: 0x0400011B RID: 283
		[Token(Token = "0x400011B")]
		private static byte[] emptySHA1;

		// Token: 0x0400011C RID: 284
		[Token(Token = "0x400011C")]
		private static byte[] emptySHA256;

		// Token: 0x0400011D RID: 285
		[Token(Token = "0x400011D")]
		private static byte[] emptySHA384;

		// Token: 0x0400011E RID: 286
		[Token(Token = "0x400011E")]
		private static byte[] emptySHA512;
	}
}
