using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000F5 RID: 245
	[Token(Token = "0x20000F5")]
	internal enum TokenType
	{
		// Token: 0x040003F1 RID: 1009
		[Token(Token = "0x40003F1")]
		NumberToken = 1,
		// Token: 0x040003F2 RID: 1010
		[Token(Token = "0x40003F2")]
		YearNumberToken,
		// Token: 0x040003F3 RID: 1011
		[Token(Token = "0x40003F3")]
		Am,
		// Token: 0x040003F4 RID: 1012
		[Token(Token = "0x40003F4")]
		Pm,
		// Token: 0x040003F5 RID: 1013
		[Token(Token = "0x40003F5")]
		MonthToken,
		// Token: 0x040003F6 RID: 1014
		[Token(Token = "0x40003F6")]
		EndOfString,
		// Token: 0x040003F7 RID: 1015
		[Token(Token = "0x40003F7")]
		DayOfWeekToken,
		// Token: 0x040003F8 RID: 1016
		[Token(Token = "0x40003F8")]
		TimeZoneToken,
		// Token: 0x040003F9 RID: 1017
		[Token(Token = "0x40003F9")]
		EraToken,
		// Token: 0x040003FA RID: 1018
		[Token(Token = "0x40003FA")]
		DateWordToken,
		// Token: 0x040003FB RID: 1019
		[Token(Token = "0x40003FB")]
		UnknownToken,
		// Token: 0x040003FC RID: 1020
		[Token(Token = "0x40003FC")]
		HebrewNumber,
		// Token: 0x040003FD RID: 1021
		[Token(Token = "0x40003FD")]
		JapaneseEraToken,
		// Token: 0x040003FE RID: 1022
		[Token(Token = "0x40003FE")]
		TEraToken,
		// Token: 0x040003FF RID: 1023
		[Token(Token = "0x40003FF")]
		IgnorableSymbol,
		// Token: 0x04000400 RID: 1024
		[Token(Token = "0x4000400")]
		SEP_Unk = 256,
		// Token: 0x04000401 RID: 1025
		[Token(Token = "0x4000401")]
		SEP_End = 512,
		// Token: 0x04000402 RID: 1026
		[Token(Token = "0x4000402")]
		SEP_Space = 768,
		// Token: 0x04000403 RID: 1027
		[Token(Token = "0x4000403")]
		SEP_Am = 1024,
		// Token: 0x04000404 RID: 1028
		[Token(Token = "0x4000404")]
		SEP_Pm = 1280,
		// Token: 0x04000405 RID: 1029
		[Token(Token = "0x4000405")]
		SEP_Date = 1536,
		// Token: 0x04000406 RID: 1030
		[Token(Token = "0x4000406")]
		SEP_Time = 1792,
		// Token: 0x04000407 RID: 1031
		[Token(Token = "0x4000407")]
		SEP_YearSuff = 2048,
		// Token: 0x04000408 RID: 1032
		[Token(Token = "0x4000408")]
		SEP_MonthSuff = 2304,
		// Token: 0x04000409 RID: 1033
		[Token(Token = "0x4000409")]
		SEP_DaySuff = 2560,
		// Token: 0x0400040A RID: 1034
		[Token(Token = "0x400040A")]
		SEP_HourSuff = 2816,
		// Token: 0x0400040B RID: 1035
		[Token(Token = "0x400040B")]
		SEP_MinuteSuff = 3072,
		// Token: 0x0400040C RID: 1036
		[Token(Token = "0x400040C")]
		SEP_SecondSuff = 3328,
		// Token: 0x0400040D RID: 1037
		[Token(Token = "0x400040D")]
		SEP_LocalTimeMark = 3584,
		// Token: 0x0400040E RID: 1038
		[Token(Token = "0x400040E")]
		SEP_DateOrOffset = 3840,
		// Token: 0x0400040F RID: 1039
		[Token(Token = "0x400040F")]
		RegularTokenMask = 255,
		// Token: 0x04000410 RID: 1040
		[Token(Token = "0x4000410")]
		SeparatorTokenMask = 65280
	}
}
