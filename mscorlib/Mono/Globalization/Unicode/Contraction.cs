using System;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000021 RID: 33
	[Token(Token = "0x2000021")]
	internal class Contraction
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000076")]
		[Address(RVA = "0x3E6490", Offset = "0x3E5890", VA = "0x103E6490")]
		public Contraction(int index, char[] source, string replacement, byte[] sortkey)
		{
		}

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400005A")]
		public int Index;

		// Token: 0x0400005B RID: 91
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400005B")]
		public readonly char[] Source;

		// Token: 0x0400005C RID: 92
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005C")]
		public readonly string Replacement;

		// Token: 0x0400005D RID: 93
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400005D")]
		public readonly byte[] SortKey;
	}
}
