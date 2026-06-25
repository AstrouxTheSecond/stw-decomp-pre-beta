using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000050 RID: 80
	[Token(Token = "0x2000050")]
	internal enum ElementProperties : uint
	{
		// Token: 0x040001D3 RID: 467
		[Token(Token = "0x40001D3")]
		DEFAULT,
		// Token: 0x040001D4 RID: 468
		[Token(Token = "0x40001D4")]
		URI_PARENT,
		// Token: 0x040001D5 RID: 469
		[Token(Token = "0x40001D5")]
		BOOL_PARENT,
		// Token: 0x040001D6 RID: 470
		[Token(Token = "0x40001D6")]
		NAME_PARENT = 4U,
		// Token: 0x040001D7 RID: 471
		[Token(Token = "0x40001D7")]
		EMPTY = 8U,
		// Token: 0x040001D8 RID: 472
		[Token(Token = "0x40001D8")]
		NO_ENTITIES = 16U,
		// Token: 0x040001D9 RID: 473
		[Token(Token = "0x40001D9")]
		HEAD = 32U,
		// Token: 0x040001DA RID: 474
		[Token(Token = "0x40001DA")]
		BLOCK_WS = 64U,
		// Token: 0x040001DB RID: 475
		[Token(Token = "0x40001DB")]
		HAS_NS = 128U
	}
}
