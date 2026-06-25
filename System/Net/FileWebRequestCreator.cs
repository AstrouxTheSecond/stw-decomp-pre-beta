using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001A9 RID: 425
	[Token(Token = "0x20001A9")]
	internal class FileWebRequestCreator : IWebRequestCreate
	{
		// Token: 0x06000938 RID: 2360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal FileWebRequestCreator()
		{
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x606B00", Offset = "0x605F00", VA = "0x10606B00", Slot = "4")]
		public WebRequest Create(Uri uri)
		{
			return null;
		}
	}
}
