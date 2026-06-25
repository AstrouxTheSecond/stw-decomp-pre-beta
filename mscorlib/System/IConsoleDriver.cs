using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000174 RID: 372
	[Token(Token = "0x2000174")]
	internal interface IConsoleDriver
	{
		// Token: 0x06000E4F RID: 3663
		[Token(Token = "0x6000E4F")]
		[Address(Slot = "0")]
		ConsoleKeyInfo ReadKey(bool intercept);
	}
}
