using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000094 RID: 148
	[Token(Token = "0x2000094")]
	internal enum SchemaFormat
	{
		// Token: 0x040002FE RID: 766
		[Token(Token = "0x40002FE")]
		Public = 1,
		// Token: 0x040002FF RID: 767
		[Token(Token = "0x40002FF")]
		Remoting,
		// Token: 0x04000300 RID: 768
		[Token(Token = "0x4000300")]
		WebService,
		// Token: 0x04000301 RID: 769
		[Token(Token = "0x4000301")]
		RemotingSkipSchema,
		// Token: 0x04000302 RID: 770
		[Token(Token = "0x4000302")]
		WebServiceSkipSchema
	}
}
