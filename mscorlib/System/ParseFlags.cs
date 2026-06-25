using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000F2 RID: 242
	[Token(Token = "0x20000F2")]
	[Flags]
	internal enum ParseFlags
	{
		// Token: 0x040003C8 RID: 968
		[Token(Token = "0x40003C8")]
		HaveYear = 1,
		// Token: 0x040003C9 RID: 969
		[Token(Token = "0x40003C9")]
		HaveMonth = 2,
		// Token: 0x040003CA RID: 970
		[Token(Token = "0x40003CA")]
		HaveDay = 4,
		// Token: 0x040003CB RID: 971
		[Token(Token = "0x40003CB")]
		HaveHour = 8,
		// Token: 0x040003CC RID: 972
		[Token(Token = "0x40003CC")]
		HaveMinute = 16,
		// Token: 0x040003CD RID: 973
		[Token(Token = "0x40003CD")]
		HaveSecond = 32,
		// Token: 0x040003CE RID: 974
		[Token(Token = "0x40003CE")]
		HaveTime = 64,
		// Token: 0x040003CF RID: 975
		[Token(Token = "0x40003CF")]
		HaveDate = 128,
		// Token: 0x040003D0 RID: 976
		[Token(Token = "0x40003D0")]
		TimeZoneUsed = 256,
		// Token: 0x040003D1 RID: 977
		[Token(Token = "0x40003D1")]
		TimeZoneUtc = 512,
		// Token: 0x040003D2 RID: 978
		[Token(Token = "0x40003D2")]
		ParsedMonthName = 1024,
		// Token: 0x040003D3 RID: 979
		[Token(Token = "0x40003D3")]
		CaptureOffset = 2048,
		// Token: 0x040003D4 RID: 980
		[Token(Token = "0x40003D4")]
		YearDefault = 4096,
		// Token: 0x040003D5 RID: 981
		[Token(Token = "0x40003D5")]
		Rfc1123Pattern = 8192,
		// Token: 0x040003D6 RID: 982
		[Token(Token = "0x40003D6")]
		UtcSortPattern = 16384
	}
}
