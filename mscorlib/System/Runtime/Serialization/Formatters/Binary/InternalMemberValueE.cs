using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000438 RID: 1080
	[Token(Token = "0x2000438")]
	[Serializable]
	internal enum InternalMemberValueE
	{
		// Token: 0x040013D9 RID: 5081
		[Token(Token = "0x40013D9")]
		Empty,
		// Token: 0x040013DA RID: 5082
		[Token(Token = "0x40013DA")]
		InlineValue,
		// Token: 0x040013DB RID: 5083
		[Token(Token = "0x40013DB")]
		Nested,
		// Token: 0x040013DC RID: 5084
		[Token(Token = "0x40013DC")]
		Reference,
		// Token: 0x040013DD RID: 5085
		[Token(Token = "0x40013DD")]
		Null
	}
}
