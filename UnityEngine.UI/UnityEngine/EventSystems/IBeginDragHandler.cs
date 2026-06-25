using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x2000057")]
	public interface IBeginDragHandler : IEventSystemHandler
	{
		// Token: 0x060005A4 RID: 1444
		[Token(Token = "0x600051D")]
		[Address(Slot = "0")]
		void OnBeginDrag(PointerEventData eventData);
	}
}
