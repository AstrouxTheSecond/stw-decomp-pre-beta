using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000052")]
	public interface IPointerEnterHandler : IEventSystemHandler
	{
		// Token: 0x0600059F RID: 1439
		[Token(Token = "0x6000518")]
		[Address(Slot = "0")]
		void OnPointerEnter(PointerEventData eventData);
	}
}
