using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000441 RID: 1089
	[Token(Token = "0x2000441")]
	internal sealed class SerObjectInfoInit
	{
		// Token: 0x0600229F RID: 8863 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600229F")]
		[Address(RVA = "0x358680", Offset = "0x357A80", VA = "0x10358680")]
		public SerObjectInfoInit()
		{
		}

		// Token: 0x0400144B RID: 5195
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400144B")]
		internal Hashtable seenBeforeTable;

		// Token: 0x0400144C RID: 5196
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400144C")]
		internal int objectInfoIdCount;

		// Token: 0x0400144D RID: 5197
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400144D")]
		internal SerStack oiPool;
	}
}
