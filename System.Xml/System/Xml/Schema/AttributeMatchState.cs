using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001F1 RID: 497
	[Token(Token = "0x20001F1")]
	internal enum AttributeMatchState
	{
		// Token: 0x040009B6 RID: 2486
		[Token(Token = "0x40009B6")]
		AttributeFound,
		// Token: 0x040009B7 RID: 2487
		[Token(Token = "0x40009B7")]
		AnyIdAttributeFound,
		// Token: 0x040009B8 RID: 2488
		[Token(Token = "0x40009B8")]
		UndeclaredElementAndAttribute,
		// Token: 0x040009B9 RID: 2489
		[Token(Token = "0x40009B9")]
		UndeclaredAttribute,
		// Token: 0x040009BA RID: 2490
		[Token(Token = "0x40009BA")]
		AnyAttributeLax,
		// Token: 0x040009BB RID: 2491
		[Token(Token = "0x40009BB")]
		AnyAttributeSkip,
		// Token: 0x040009BC RID: 2492
		[Token(Token = "0x40009BC")]
		ProhibitedAnyAttribute,
		// Token: 0x040009BD RID: 2493
		[Token(Token = "0x40009BD")]
		ProhibitedAttribute,
		// Token: 0x040009BE RID: 2494
		[Token(Token = "0x40009BE")]
		AttributeNameMismatch,
		// Token: 0x040009BF RID: 2495
		[Token(Token = "0x40009BF")]
		ValidateAttributeInvalidCall
	}
}
