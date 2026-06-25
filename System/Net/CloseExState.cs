using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200018B RID: 395
	[Token(Token = "0x200018B")]
	[Flags]
	internal enum CloseExState
	{
		// Token: 0x040005E2 RID: 1506
		[Token(Token = "0x40005E2")]
		Normal = 0,
		// Token: 0x040005E3 RID: 1507
		[Token(Token = "0x40005E3")]
		Abort = 1,
		// Token: 0x040005E4 RID: 1508
		[Token(Token = "0x40005E4")]
		Silent = 2
	}
}
