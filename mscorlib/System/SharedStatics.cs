using System;
using System.Security.Util;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200012E RID: 302
	[Token(Token = "0x200012E")]
	internal sealed class SharedStatics
	{
		// Token: 0x06000AD7 RID: 2775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private SharedStatics()
		{
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000AD8")]
		[Address(RVA = "0xABA860", Offset = "0xAB9C60", VA = "0x10ABA860")]
		public static Tokenizer.StringMaker GetSharedStringMaker()
		{
			return null;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD9")]
		[Address(RVA = "0xABAA50", Offset = "0xAB9E50", VA = "0x10ABAA50")]
		public static void ReleaseSharedStringMaker(ref Tokenizer.StringMaker maker)
		{
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000ADA")]
		[Address(RVA = "0xABAB80", Offset = "0xAB9F80", VA = "0x10ABAB80")]
		static SharedStatics()
		{
		}

		// Token: 0x0400049A RID: 1178
		[Token(Token = "0x400049A")]
		private static readonly SharedStatics _sharedStatics;

		// Token: 0x0400049B RID: 1179
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400049B")]
		private Tokenizer.StringMaker _maker;
	}
}
