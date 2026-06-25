using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x200005F")]
	public interface IMouseEvent
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001B7 RID: 439
		[Token(Token = "0x17000082")]
		EventModifiers modifiers { [Token(Token = "0x60001B7")] [Address(Slot = "0")] get; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001B8 RID: 440
		[Token(Token = "0x17000083")]
		Vector2 mousePosition { [Token(Token = "0x60001B8")] [Address(Slot = "1")] get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001B9 RID: 441
		[Token(Token = "0x17000084")]
		Vector2 mouseDelta { [Token(Token = "0x60001B9")] [Address(Slot = "2")] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001BA RID: 442
		[Token(Token = "0x17000085")]
		int clickCount { [Token(Token = "0x60001BA")] [Address(Slot = "3")] get; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001BB RID: 443
		[Token(Token = "0x17000086")]
		int button { [Token(Token = "0x60001BB")] [Address(Slot = "4")] get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001BC RID: 444
		[Token(Token = "0x17000087")]
		int pressedButtons { [Token(Token = "0x60001BC")] [Address(Slot = "5")] get; }
	}
}
