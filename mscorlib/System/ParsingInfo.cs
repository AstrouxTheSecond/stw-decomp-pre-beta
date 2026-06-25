using System;
using System.Globalization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000F4 RID: 244
	[Token(Token = "0x20000F4")]
	internal struct ParsingInfo
	{
		// Token: 0x060008C1 RID: 2241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008C1")]
		[Address(RVA = "0xB0A600", Offset = "0xB09A00", VA = "0x10B0A600")]
		internal void Init()
		{
		}

		// Token: 0x040003E7 RID: 999
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003E7")]
		internal Calendar calendar;

		// Token: 0x040003E8 RID: 1000
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40003E8")]
		internal int dayOfWeek;

		// Token: 0x040003E9 RID: 1001
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003E9")]
		internal DateTimeParse.TM timeMark;

		// Token: 0x040003EA RID: 1002
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003EA")]
		internal bool fUseHour12;

		// Token: 0x040003EB RID: 1003
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003EB")]
		internal bool fUseTwoDigitYear;

		// Token: 0x040003EC RID: 1004
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003EC")]
		internal bool fAllowInnerWhite;

		// Token: 0x040003ED RID: 1005
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003ED")]
		internal bool fAllowTrailingWhite;

		// Token: 0x040003EE RID: 1006
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40003EE")]
		internal bool fCustomNumberParser;

		// Token: 0x040003EF RID: 1007
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003EF")]
		internal DateTimeParse.MatchNumberDelegate parseNumberDelegate;
	}
}
