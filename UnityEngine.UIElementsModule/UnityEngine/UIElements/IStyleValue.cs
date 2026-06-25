using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	internal interface IStyleValue<T>
	{
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002CF RID: 719
		[Token(Token = "0x170000D7")]
		T value { [Token(Token = "0x60002CF")] [Address(Slot = "0")] get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002D0 RID: 720
		[Token(Token = "0x170000D8")]
		StyleKeyword keyword { [Token(Token = "0x60002D0")] [Address(Slot = "1")] get; }
	}
}
