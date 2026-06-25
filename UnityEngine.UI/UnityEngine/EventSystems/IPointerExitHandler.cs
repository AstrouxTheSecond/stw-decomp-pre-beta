using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009A RID: 154
	[Token(Token = "0x2000053")]
	public interface IPointerExitHandler : IEventSystemHandler
	{
		// Token: 0x060005A0 RID: 1440
		[Token(Token = "0x6000519")]
		[Address(Slot = "0")]
		void OnPointerExit(PointerEventData eventData);
	}
}
