using System;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>Specifies how the collection is changed.</summary>
	// Token: 0x020000C2 RID: 194
	[Token(Token = "0x20000C2")]
	public enum CollectionChangeAction
	{
		/// <summary>Specifies that an element was added to the collection.</summary>
		// Token: 0x0400033F RID: 831
		[Token(Token = "0x400033F")]
		Add = 1,
		/// <summary>Specifies that an element was removed from the collection.</summary>
		// Token: 0x04000340 RID: 832
		[Token(Token = "0x4000340")]
		Remove,
		/// <summary>Specifies that the entire collection has changed. This is caused by using methods that manipulate the entire collection, such as <see cref="M:System.Collections.CollectionBase.Clear" />.</summary>
		// Token: 0x04000341 RID: 833
		[Token(Token = "0x4000341")]
		Refresh
	}
}
