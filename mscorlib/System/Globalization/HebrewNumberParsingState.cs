using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002C8 RID: 712
	[Token(Token = "0x20002C8")]
	internal enum HebrewNumberParsingState
	{
		// Token: 0x04000DD9 RID: 3545
		[Token(Token = "0x4000DD9")]
		InvalidHebrewNumber,
		// Token: 0x04000DDA RID: 3546
		[Token(Token = "0x4000DDA")]
		NotHebrewDigit,
		// Token: 0x04000DDB RID: 3547
		[Token(Token = "0x4000DDB")]
		FoundEndOfHebrewNumber,
		// Token: 0x04000DDC RID: 3548
		[Token(Token = "0x4000DDC")]
		ContinueParsing
	}
}
