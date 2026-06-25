using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001C8 RID: 456
	[Token(Token = "0x20001C8")]
	internal class HttpRequestCreator : IWebRequestCreate
	{
		// Token: 0x06000A2D RID: 2605 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A2D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal HttpRequestCreator()
		{
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A2E")]
		[Address(RVA = "0x611830", Offset = "0x610C30", VA = "0x10611830", Slot = "4")]
		public WebRequest Create(Uri uri)
		{
			return null;
		}
	}
}
