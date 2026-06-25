using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000161 RID: 353
	[Token(Token = "0x2000161")]
	internal enum LabelScopeKind
	{
		// Token: 0x040002C8 RID: 712
		[Token(Token = "0x40002C8")]
		Statement,
		// Token: 0x040002C9 RID: 713
		[Token(Token = "0x40002C9")]
		Block,
		// Token: 0x040002CA RID: 714
		[Token(Token = "0x40002CA")]
		Switch,
		// Token: 0x040002CB RID: 715
		[Token(Token = "0x40002CB")]
		Lambda,
		// Token: 0x040002CC RID: 716
		[Token(Token = "0x40002CC")]
		Try,
		// Token: 0x040002CD RID: 717
		[Token(Token = "0x40002CD")]
		Catch,
		// Token: 0x040002CE RID: 718
		[Token(Token = "0x40002CE")]
		Finally,
		// Token: 0x040002CF RID: 719
		[Token(Token = "0x40002CF")]
		Filter,
		// Token: 0x040002D0 RID: 720
		[Token(Token = "0x40002D0")]
		Expression
	}
}
