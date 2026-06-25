using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004C3 RID: 1219
	[Token(Token = "0x20004C3")]
	internal interface IInternalMessage
	{
		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06002596 RID: 9622
		// (set) Token: 0x06002597 RID: 9623
		[Token(Token = "0x1700054C")]
		Identity TargetIdentity { [Token(Token = "0x6002596")] [Address(Slot = "0")] get; [Token(Token = "0x6002597")] [Address(Slot = "1")] set; }

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06002598 RID: 9624
		// (set) Token: 0x06002599 RID: 9625
		[Token(Token = "0x1700054D")]
		string Uri { [Token(Token = "0x6002598")] [Address(Slot = "2")] get; [Token(Token = "0x6002599")] [Address(Slot = "3")] set; }
	}
}
