using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000052")]
	internal enum ValueType
	{
		// Token: 0x0400019E RID: 414
		[Token(Token = "0x400019E")]
		Unknown = -1,
		// Token: 0x0400019F RID: 415
		[Token(Token = "0x400019F")]
		Null,
		// Token: 0x040001A0 RID: 416
		[Token(Token = "0x40001A0")]
		Bool,
		// Token: 0x040001A1 RID: 417
		[Token(Token = "0x40001A1")]
		Numeric,
		// Token: 0x040001A2 RID: 418
		[Token(Token = "0x40001A2")]
		Str,
		// Token: 0x040001A3 RID: 419
		[Token(Token = "0x40001A3")]
		Float,
		// Token: 0x040001A4 RID: 420
		[Token(Token = "0x40001A4")]
		Decimal,
		// Token: 0x040001A5 RID: 421
		[Token(Token = "0x40001A5")]
		Object,
		// Token: 0x040001A6 RID: 422
		[Token(Token = "0x40001A6")]
		Date
	}
}
