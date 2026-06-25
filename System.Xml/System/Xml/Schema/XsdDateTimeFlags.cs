using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x0200027E RID: 638
	[Token(Token = "0x200027E")]
	[Flags]
	internal enum XsdDateTimeFlags
	{
		// Token: 0x04000E03 RID: 3587
		[Token(Token = "0x4000E03")]
		DateTime = 1,
		// Token: 0x04000E04 RID: 3588
		[Token(Token = "0x4000E04")]
		Time = 2,
		// Token: 0x04000E05 RID: 3589
		[Token(Token = "0x4000E05")]
		Date = 4,
		// Token: 0x04000E06 RID: 3590
		[Token(Token = "0x4000E06")]
		GYearMonth = 8,
		// Token: 0x04000E07 RID: 3591
		[Token(Token = "0x4000E07")]
		GYear = 16,
		// Token: 0x04000E08 RID: 3592
		[Token(Token = "0x4000E08")]
		GMonthDay = 32,
		// Token: 0x04000E09 RID: 3593
		[Token(Token = "0x4000E09")]
		GDay = 64,
		// Token: 0x04000E0A RID: 3594
		[Token(Token = "0x4000E0A")]
		GMonth = 128,
		// Token: 0x04000E0B RID: 3595
		[Token(Token = "0x4000E0B")]
		XdrDateTimeNoTz = 256,
		// Token: 0x04000E0C RID: 3596
		[Token(Token = "0x4000E0C")]
		XdrDateTime = 512,
		// Token: 0x04000E0D RID: 3597
		[Token(Token = "0x4000E0D")]
		XdrTimeNoTz = 1024,
		// Token: 0x04000E0E RID: 3598
		[Token(Token = "0x4000E0E")]
		AllXsd = 255
	}
}
