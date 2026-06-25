using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000EF RID: 239
	[Token(Token = "0x20000EF")]
	internal struct DateTimeToken
	{
		// Token: 0x040003B4 RID: 948
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003B4")]
		internal DateTimeParse.DTT dtt;

		// Token: 0x040003B5 RID: 949
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003B5")]
		internal TokenType suffix;

		// Token: 0x040003B6 RID: 950
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003B6")]
		internal int num;
	}
}
