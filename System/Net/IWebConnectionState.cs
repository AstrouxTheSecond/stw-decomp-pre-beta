using System;
using Cpp2IlInjected;

namespace System.Net
{
	// Token: 0x020001D0 RID: 464
	[Token(Token = "0x20001D0")]
	internal interface IWebConnectionState
	{
		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000A97 RID: 2711
		[Token(Token = "0x17000205")]
		WebConnectionGroup Group { [Token(Token = "0x6000A97")] [Address(Slot = "0")] get; }

		// Token: 0x06000A98 RID: 2712
		[Token(Token = "0x6000A98")]
		[Address(Slot = "1")]
		bool TrySetBusy();

		// Token: 0x06000A99 RID: 2713
		[Token(Token = "0x6000A99")]
		[Address(Slot = "2")]
		void SetIdle();
	}
}
