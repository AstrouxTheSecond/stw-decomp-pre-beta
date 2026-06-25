using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200043B RID: 1083
	[Token(Token = "0x200043B")]
	[Serializable]
	internal enum ValueFixupEnum
	{
		// Token: 0x04001403 RID: 5123
		[Token(Token = "0x4001403")]
		Empty,
		// Token: 0x04001404 RID: 5124
		[Token(Token = "0x4001404")]
		Array,
		// Token: 0x04001405 RID: 5125
		[Token(Token = "0x4001405")]
		Header,
		// Token: 0x04001406 RID: 5126
		[Token(Token = "0x4001406")]
		Member
	}
}
