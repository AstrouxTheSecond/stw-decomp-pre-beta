using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000060 RID: 96
	[Token(Token = "0x2000060")]
	internal interface IMouseEventInternal
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001BD RID: 445
		// (set) Token: 0x060001BE RID: 446
		[Token(Token = "0x17000088")]
		bool triggeredByOS { [Token(Token = "0x60001BD")] [Address(Slot = "0")] get; [Token(Token = "0x60001BE")] [Address(Slot = "1")] set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001BF RID: 447
		// (set) Token: 0x060001C0 RID: 448
		[Token(Token = "0x17000089")]
		bool recomputeTopElementUnderMouse { [Token(Token = "0x60001BF")] [Address(Slot = "2")] get; [Token(Token = "0x60001C0")] [Address(Slot = "3")] set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001C1 RID: 449
		// (set) Token: 0x060001C2 RID: 450
		[Token(Token = "0x1700008A")]
		IPointerEvent sourcePointerEvent { [Token(Token = "0x60001C1")] [Address(Slot = "4")] get; [Token(Token = "0x60001C2")] [Address(Slot = "5")] set; }
	}
}
