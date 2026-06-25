using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200018A RID: 394
	[Token(Token = "0x200018A")]
	[Flags]
	internal enum RestrictionFlags
	{
		// Token: 0x0400083C RID: 2108
		[Token(Token = "0x400083C")]
		Length = 1,
		// Token: 0x0400083D RID: 2109
		[Token(Token = "0x400083D")]
		MinLength = 2,
		// Token: 0x0400083E RID: 2110
		[Token(Token = "0x400083E")]
		MaxLength = 4,
		// Token: 0x0400083F RID: 2111
		[Token(Token = "0x400083F")]
		Pattern = 8,
		// Token: 0x04000840 RID: 2112
		[Token(Token = "0x4000840")]
		Enumeration = 16,
		// Token: 0x04000841 RID: 2113
		[Token(Token = "0x4000841")]
		WhiteSpace = 32,
		// Token: 0x04000842 RID: 2114
		[Token(Token = "0x4000842")]
		MaxInclusive = 64,
		// Token: 0x04000843 RID: 2115
		[Token(Token = "0x4000843")]
		MaxExclusive = 128,
		// Token: 0x04000844 RID: 2116
		[Token(Token = "0x4000844")]
		MinInclusive = 256,
		// Token: 0x04000845 RID: 2117
		[Token(Token = "0x4000845")]
		MinExclusive = 512,
		// Token: 0x04000846 RID: 2118
		[Token(Token = "0x4000846")]
		TotalDigits = 1024,
		// Token: 0x04000847 RID: 2119
		[Token(Token = "0x4000847")]
		FractionDigits = 2048
	}
}
