using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x0200017F RID: 383
	[Token(Token = "0x200017F")]
	internal enum WebHeaderCollectionType : ushort
	{
		// Token: 0x040005AD RID: 1453
		[Token(Token = "0x40005AD")]
		Unknown,
		// Token: 0x040005AE RID: 1454
		[Token(Token = "0x40005AE")]
		WebRequest,
		// Token: 0x040005AF RID: 1455
		[Token(Token = "0x40005AF")]
		WebResponse,
		// Token: 0x040005B0 RID: 1456
		[Token(Token = "0x40005B0")]
		HttpWebRequest,
		// Token: 0x040005B1 RID: 1457
		[Token(Token = "0x40005B1")]
		HttpWebResponse,
		// Token: 0x040005B2 RID: 1458
		[Token(Token = "0x40005B2")]
		HttpListenerRequest,
		// Token: 0x040005B3 RID: 1459
		[Token(Token = "0x40005B3")]
		HttpListenerResponse,
		// Token: 0x040005B4 RID: 1460
		[Token(Token = "0x40005B4")]
		FtpWebRequest,
		// Token: 0x040005B5 RID: 1461
		[Token(Token = "0x40005B5")]
		FtpWebResponse,
		// Token: 0x040005B6 RID: 1462
		[Token(Token = "0x40005B6")]
		FileWebRequest,
		// Token: 0x040005B7 RID: 1463
		[Token(Token = "0x40005B7")]
		FileWebResponse
	}
}
