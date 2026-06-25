using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A0 RID: 160
	[Token(Token = "0x2000059")]
	public interface IDragHandler : IEventSystemHandler
	{
		// Token: 0x060005A6 RID: 1446
		[Token(Token = "0x600051F")]
		[Address(Slot = "0")]
		void OnDrag(PointerEventData eventData);
	}
}
