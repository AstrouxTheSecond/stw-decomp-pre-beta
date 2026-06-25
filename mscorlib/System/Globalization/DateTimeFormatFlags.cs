using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002BB RID: 699
	[Token(Token = "0x20002BB")]
	[Flags]
	internal enum DateTimeFormatFlags
	{
		// Token: 0x04000D27 RID: 3367
		[Token(Token = "0x4000D27")]
		None = 0,
		// Token: 0x04000D28 RID: 3368
		[Token(Token = "0x4000D28")]
		UseGenitiveMonth = 1,
		// Token: 0x04000D29 RID: 3369
		[Token(Token = "0x4000D29")]
		UseLeapYearMonth = 2,
		// Token: 0x04000D2A RID: 3370
		[Token(Token = "0x4000D2A")]
		UseSpacesInMonthNames = 4,
		// Token: 0x04000D2B RID: 3371
		[Token(Token = "0x4000D2B")]
		UseHebrewRule = 8,
		// Token: 0x04000D2C RID: 3372
		[Token(Token = "0x4000D2C")]
		UseSpacesInDayNames = 16,
		// Token: 0x04000D2D RID: 3373
		[Token(Token = "0x4000D2D")]
		UseDigitPrefixInTokens = 32,
		// Token: 0x04000D2E RID: 3374
		[Token(Token = "0x4000D2E")]
		NotInitialized = -1
	}
}
