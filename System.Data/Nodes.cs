using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000053")]
	internal enum Nodes
	{
		// Token: 0x040001A8 RID: 424
		[Token(Token = "0x40001A8")]
		Noop,
		// Token: 0x040001A9 RID: 425
		[Token(Token = "0x40001A9")]
		Unop,
		// Token: 0x040001AA RID: 426
		[Token(Token = "0x40001AA")]
		UnopSpec,
		// Token: 0x040001AB RID: 427
		[Token(Token = "0x40001AB")]
		Binop,
		// Token: 0x040001AC RID: 428
		[Token(Token = "0x40001AC")]
		BinopSpec,
		// Token: 0x040001AD RID: 429
		[Token(Token = "0x40001AD")]
		Zop,
		// Token: 0x040001AE RID: 430
		[Token(Token = "0x40001AE")]
		Call,
		// Token: 0x040001AF RID: 431
		[Token(Token = "0x40001AF")]
		Const,
		// Token: 0x040001B0 RID: 432
		[Token(Token = "0x40001B0")]
		Name,
		// Token: 0x040001B1 RID: 433
		[Token(Token = "0x40001B1")]
		Paren,
		// Token: 0x040001B2 RID: 434
		[Token(Token = "0x40001B2")]
		Conv
	}
}
