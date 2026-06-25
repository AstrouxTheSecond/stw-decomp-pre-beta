using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq
{
	// Token: 0x02000039 RID: 57
	[Token(Token = "0x2000039")]
	internal struct Buffer<TElement>
	{
		// Token: 0x06000168 RID: 360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000168")]
		[Address(RVA = "0xE2E1B0", Offset = "0xE2D5B0", VA = "0x10E2E1B0")]
		internal Buffer(IEnumerable<TElement> source)
		{
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000169")]
		[Address(RVA = "0xE2DD10", Offset = "0xE2D110", VA = "0x10E2DD10")]
		internal TElement[] ToArray()
		{
			return null;
		}

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009B")]
		internal TElement[] items;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400009C")]
		internal int count;
	}
}
