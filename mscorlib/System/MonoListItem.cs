using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200017B RID: 379
	[Token(Token = "0x200017B")]
	internal sealed class MonoListItem
	{
		// Token: 0x06000E82 RID: 3714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E82")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public MonoListItem()
		{
		}

		// Token: 0x04000619 RID: 1561
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000619")]
		private MonoListItem next;

		// Token: 0x0400061A RID: 1562
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400061A")]
		private object data;
	}
}
