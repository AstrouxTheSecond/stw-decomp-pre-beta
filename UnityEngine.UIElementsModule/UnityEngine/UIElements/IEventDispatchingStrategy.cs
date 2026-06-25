using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000054 RID: 84
	[Token(Token = "0x2000054")]
	internal interface IEventDispatchingStrategy
	{
		// Token: 0x0600019C RID: 412
		[Token(Token = "0x600019C")]
		[Address(Slot = "0")]
		bool CanDispatchEvent(EventBase evt);

		// Token: 0x0600019D RID: 413
		[Token(Token = "0x600019D")]
		[Address(Slot = "1")]
		void DispatchEvent(EventBase evt, IPanel panel);
	}
}
