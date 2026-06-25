using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000F1 RID: 241
	[Token(Token = "0x20000F1")]
	internal enum ParseFailureKind
	{
		// Token: 0x040003C2 RID: 962
		[Token(Token = "0x40003C2")]
		None,
		// Token: 0x040003C3 RID: 963
		[Token(Token = "0x40003C3")]
		ArgumentNull,
		// Token: 0x040003C4 RID: 964
		[Token(Token = "0x40003C4")]
		Format,
		// Token: 0x040003C5 RID: 965
		[Token(Token = "0x40003C5")]
		FormatWithParameter,
		// Token: 0x040003C6 RID: 966
		[Token(Token = "0x40003C6")]
		FormatBadDateTimeCalendar
	}
}
