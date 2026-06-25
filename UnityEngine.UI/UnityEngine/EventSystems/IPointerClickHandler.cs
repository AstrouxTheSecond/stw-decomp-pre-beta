using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009D RID: 157
	[Token(Token = "0x2000056")]
	public interface IPointerClickHandler : IEventSystemHandler
	{
		// Token: 0x060005A3 RID: 1443
		[Token(Token = "0x600051C")]
		[Address(Slot = "0")]
		void OnPointerClick(PointerEventData eventData);
	}
}
