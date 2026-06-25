using System;
using Cpp2IlInjected;

namespace System.IO
{
	// Token: 0x0200027D RID: 637
	[Token(Token = "0x200027D")]
	internal abstract class SearchResultHandler<TSource>
	{
		// Token: 0x0600165B RID: 5723
		[Token(Token = "0x600165B")]
		[Address(Slot = "4")]
		internal abstract bool IsResultIncluded(SearchResult result);

		// Token: 0x0600165C RID: 5724
		[Token(Token = "0x600165C")]
		[Address(Slot = "5")]
		internal abstract TSource CreateObject(SearchResult result);

		// Token: 0x0600165D RID: 5725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600165D")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected SearchResultHandler()
		{
		}
	}
}
