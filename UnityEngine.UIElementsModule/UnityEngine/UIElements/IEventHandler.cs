using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004C RID: 76
	[Token(Token = "0x200004C")]
	public interface IEventHandler
	{
		// Token: 0x06000180 RID: 384
		[Token(Token = "0x6000180")]
		[Address(Slot = "0")]
		void SendEvent(EventBase e);

		// Token: 0x06000181 RID: 385
		[Token(Token = "0x6000181")]
		[Address(Slot = "1")]
		void HandleEvent(EventBase evt);
	}
}
