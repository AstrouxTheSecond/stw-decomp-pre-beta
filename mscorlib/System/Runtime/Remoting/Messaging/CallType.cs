using System;
using Cpp2IlInjected;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004D1 RID: 1233
	[Token(Token = "0x20004D1")]
	internal enum CallType
	{
		// Token: 0x04001636 RID: 5686
		[Token(Token = "0x4001636")]
		Sync,
		// Token: 0x04001637 RID: 5687
		[Token(Token = "0x4001637")]
		BeginInvoke,
		// Token: 0x04001638 RID: 5688
		[Token(Token = "0x4001638")]
		EndInvoke,
		// Token: 0x04001639 RID: 5689
		[Token(Token = "0x4001639")]
		OneWay
	}
}
