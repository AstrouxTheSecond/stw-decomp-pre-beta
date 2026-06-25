using System;
using Cpp2IlInjected;

namespace System.Net.Sockets
{
	// Token: 0x02000205 RID: 517
	[Token(Token = "0x2000205")]
	internal enum SocketOperation
	{
		// Token: 0x0400093E RID: 2366
		[Token(Token = "0x400093E")]
		Accept,
		// Token: 0x0400093F RID: 2367
		[Token(Token = "0x400093F")]
		Connect,
		// Token: 0x04000940 RID: 2368
		[Token(Token = "0x4000940")]
		Receive,
		// Token: 0x04000941 RID: 2369
		[Token(Token = "0x4000941")]
		ReceiveFrom,
		// Token: 0x04000942 RID: 2370
		[Token(Token = "0x4000942")]
		Send,
		// Token: 0x04000943 RID: 2371
		[Token(Token = "0x4000943")]
		SendTo,
		// Token: 0x04000944 RID: 2372
		[Token(Token = "0x4000944")]
		RecvJustCallback,
		// Token: 0x04000945 RID: 2373
		[Token(Token = "0x4000945")]
		SendJustCallback,
		// Token: 0x04000946 RID: 2374
		[Token(Token = "0x4000946")]
		Disconnect,
		// Token: 0x04000947 RID: 2375
		[Token(Token = "0x4000947")]
		AcceptReceive,
		// Token: 0x04000948 RID: 2376
		[Token(Token = "0x4000948")]
		ReceiveGeneric,
		// Token: 0x04000949 RID: 2377
		[Token(Token = "0x4000949")]
		SendGeneric
	}
}
