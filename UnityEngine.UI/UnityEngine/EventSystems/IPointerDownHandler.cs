using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009B RID: 155
	[Token(Token = "0x2000054")]
	public interface IPointerDownHandler : IEventSystemHandler
	{
		// Token: 0x060005A1 RID: 1441
		[Token(Token = "0x600051A")]
		[Address(Slot = "0")]
		void OnPointerDown(PointerEventData eventData);
	}
}
