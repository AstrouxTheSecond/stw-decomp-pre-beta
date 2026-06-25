using System;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Dynamic.Utils
{
	// Token: 0x02000260 RID: 608
	[Token(Token = "0x2000260")]
	internal static class EmptyReadOnlyCollection<T>
	{
		// Token: 0x06000B93 RID: 2963 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000B93")]
		[Address(RVA = "0xC0CD50", Offset = "0xC0C150", VA = "0x10C0CD50")]
		static EmptyReadOnlyCollection()
		{
		}

		// Token: 0x04000429 RID: 1065
		[Token(Token = "0x4000429")]
		public static readonly ReadOnlyCollection<T> Instance;
	}
}
