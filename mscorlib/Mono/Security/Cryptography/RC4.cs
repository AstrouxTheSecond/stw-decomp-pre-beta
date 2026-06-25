using System;
using System.Security.Cryptography;
using Cpp2IlInjected;

namespace Mono.Security.Cryptography
{
	// Token: 0x02000048 RID: 72
	[Token(Token = "0x2000048")]
	internal abstract class RC4 : SymmetricAlgorithm
	{
		// Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x92DEA0", Offset = "0x92D2A0", VA = "0x1092DEA0")]
		public RC4()
		{
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000047")]
		public override byte[] IV
		{
			[Token(Token = "0x60001B2")]
			[Address(RVA = "0x92DF20", Offset = "0x92D320", VA = "0x1092DF20", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B3")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
			set
			{
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x92DC80", Offset = "0x92D080", VA = "0x1092DC80")]
		public static RC4 Create()
		{
			return null;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x92DD80", Offset = "0x92D180", VA = "0x1092DD80")]
		static RC4()
		{
		}

		// Token: 0x04000127 RID: 295
		[Token(Token = "0x4000127")]
		private static KeySizes[] s_legalBlockSizes;

		// Token: 0x04000128 RID: 296
		[Token(Token = "0x4000128")]
		private static KeySizes[] s_legalKeySizes;
	}
}
