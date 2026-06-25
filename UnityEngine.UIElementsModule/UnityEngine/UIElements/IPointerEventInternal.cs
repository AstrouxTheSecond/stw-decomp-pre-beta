using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000075")]
	internal interface IPointerEventInternal
	{
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600022B RID: 555
		// (set) Token: 0x0600022C RID: 556
		[Token(Token = "0x170000A9")]
		bool triggeredByOS { [Token(Token = "0x600022B")] [Address(Slot = "0")] get; [Token(Token = "0x600022C")] [Address(Slot = "1")] set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600022D RID: 557
		// (set) Token: 0x0600022E RID: 558
		[Token(Token = "0x170000AA")]
		bool recomputeTopElementUnderPointer { [Token(Token = "0x600022D")] [Address(Slot = "2")] get; [Token(Token = "0x600022E")] [Address(Slot = "3")] set; }
	}
}
