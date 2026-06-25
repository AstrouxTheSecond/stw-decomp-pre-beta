using System;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	// Token: 0x02000095 RID: 149
	[Token(Token = "0x2000095")]
	internal sealed class ExclusiveReference
	{
		// Token: 0x060002E7 RID: 743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0x9358B0", Offset = "0x934CB0", VA = "0x109358B0")]
		internal object Get()
		{
			return null;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x9358F0", Offset = "0x934CF0", VA = "0x109358F0")]
		internal void Release(object obj)
		{
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ExclusiveReference()
		{
		}

		// Token: 0x0400025E RID: 606
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400025E")]
		private RegexRunner _ref;

		// Token: 0x0400025F RID: 607
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400025F")]
		private object _obj;

		// Token: 0x04000260 RID: 608
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000260")]
		private int _locked;
	}
}
