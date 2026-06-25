using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001C3 RID: 451
	[Token(Token = "0x20001C3")]
	internal class FtpRequestCreator : IWebRequestCreate
	{
		// Token: 0x060009DC RID: 2524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DC")]
		[Address(RVA = "0x60A210", Offset = "0x609610", VA = "0x1060A210", Slot = "4")]
		public WebRequest Create(Uri uri)
		{
			return null;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009DD")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public FtpRequestCreator()
		{
		}
	}
}
