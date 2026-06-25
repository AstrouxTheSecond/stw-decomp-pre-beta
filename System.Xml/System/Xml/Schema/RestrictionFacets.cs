using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200018C RID: 396
	[Token(Token = "0x200018C")]
	internal class RestrictionFacets
	{
		// Token: 0x0600100A RID: 4106 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600100A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public RestrictionFacets()
		{
		}

		// Token: 0x0400084C RID: 2124
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400084C")]
		internal int Length;

		// Token: 0x0400084D RID: 2125
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400084D")]
		internal int MinLength;

		// Token: 0x0400084E RID: 2126
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400084E")]
		internal int MaxLength;

		// Token: 0x0400084F RID: 2127
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400084F")]
		internal ArrayList Patterns;

		// Token: 0x04000850 RID: 2128
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000850")]
		internal ArrayList Enumeration;

		// Token: 0x04000851 RID: 2129
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000851")]
		internal XmlSchemaWhiteSpace WhiteSpace;

		// Token: 0x04000852 RID: 2130
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000852")]
		internal object MaxInclusive;

		// Token: 0x04000853 RID: 2131
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000853")]
		internal object MaxExclusive;

		// Token: 0x04000854 RID: 2132
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000854")]
		internal object MinInclusive;

		// Token: 0x04000855 RID: 2133
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000855")]
		internal object MinExclusive;

		// Token: 0x04000856 RID: 2134
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000856")]
		internal int TotalDigits;

		// Token: 0x04000857 RID: 2135
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000857")]
		internal int FractionDigits;

		// Token: 0x04000858 RID: 2136
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000858")]
		internal RestrictionFlags Flags;

		// Token: 0x04000859 RID: 2137
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000859")]
		internal RestrictionFlags FixedFlags;
	}
}
