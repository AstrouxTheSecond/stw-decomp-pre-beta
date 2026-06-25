using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200006D RID: 109
	[Token(Token = "0x200006D")]
	internal enum AnalyzeTypeIsResult
	{
		// Token: 0x040000D7 RID: 215
		[Token(Token = "0x40000D7")]
		KnownFalse,
		// Token: 0x040000D8 RID: 216
		[Token(Token = "0x40000D8")]
		KnownTrue,
		// Token: 0x040000D9 RID: 217
		[Token(Token = "0x40000D9")]
		KnownAssignable,
		// Token: 0x040000DA RID: 218
		[Token(Token = "0x40000DA")]
		Unknown
	}
}
