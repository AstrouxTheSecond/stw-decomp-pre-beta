using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000263 RID: 611
	[Token(Token = "0x2000263")]
	internal enum ValidatorState
	{
		// Token: 0x04000CAF RID: 3247
		[Token(Token = "0x4000CAF")]
		None,
		// Token: 0x04000CB0 RID: 3248
		[Token(Token = "0x4000CB0")]
		Start,
		// Token: 0x04000CB1 RID: 3249
		[Token(Token = "0x4000CB1")]
		TopLevelAttribute,
		// Token: 0x04000CB2 RID: 3250
		[Token(Token = "0x4000CB2")]
		TopLevelTextOrWS,
		// Token: 0x04000CB3 RID: 3251
		[Token(Token = "0x4000CB3")]
		Element,
		// Token: 0x04000CB4 RID: 3252
		[Token(Token = "0x4000CB4")]
		Attribute,
		// Token: 0x04000CB5 RID: 3253
		[Token(Token = "0x4000CB5")]
		EndOfAttributes,
		// Token: 0x04000CB6 RID: 3254
		[Token(Token = "0x4000CB6")]
		Text,
		// Token: 0x04000CB7 RID: 3255
		[Token(Token = "0x4000CB7")]
		Whitespace,
		// Token: 0x04000CB8 RID: 3256
		[Token(Token = "0x4000CB8")]
		EndElement,
		// Token: 0x04000CB9 RID: 3257
		[Token(Token = "0x4000CB9")]
		SkipToEndElement,
		// Token: 0x04000CBA RID: 3258
		[Token(Token = "0x4000CBA")]
		Finish
	}
}
