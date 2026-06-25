using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000A6 RID: 166
	[Token(Token = "0x200005F")]
	public interface IDeselectHandler : IEventSystemHandler
	{
		// Token: 0x060005AC RID: 1452
		[Token(Token = "0x6000525")]
		[Address(Slot = "0")]
		void OnDeselect(BaseEventData eventData);
	}
}
