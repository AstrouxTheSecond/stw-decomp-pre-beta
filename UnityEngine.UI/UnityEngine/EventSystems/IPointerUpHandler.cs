using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009C RID: 156
	[Token(Token = "0x2000055")]
	public interface IPointerUpHandler : IEventSystemHandler
	{
		// Token: 0x060005A2 RID: 1442
		[Token(Token = "0x600051B")]
		[Address(Slot = "0")]
		void OnPointerUp(PointerEventData eventData);
	}
}
