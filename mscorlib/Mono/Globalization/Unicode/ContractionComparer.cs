using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	internal class ContractionComparer : IComparer<Contraction>
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x6000077")]
		[Address(RVA = "0x89AB60", Offset = "0x899F60", VA = "0x1089AB60", Slot = "4")]
		public int Compare(Contraction c1, Contraction c2)
		{
			return 0;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000078")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ContractionComparer()
		{
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000079")]
		[Address(RVA = "0x89AC40", Offset = "0x89A040", VA = "0x1089AC40")]
		static ContractionComparer()
		{
		}

		// Token: 0x0400005E RID: 94
		[Token(Token = "0x400005E")]
		public static readonly ContractionComparer Instance;
	}
}
