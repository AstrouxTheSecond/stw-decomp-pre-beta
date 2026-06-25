using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000053")]
	public enum PropagationPhase
	{
		// Token: 0x040000F4 RID: 244
		[Token(Token = "0x40000F4")]
		None,
		// Token: 0x040000F5 RID: 245
		[Token(Token = "0x40000F5")]
		TrickleDown,
		// Token: 0x040000F6 RID: 246
		[Token(Token = "0x40000F6")]
		AtTarget,
		// Token: 0x040000F7 RID: 247
		[Token(Token = "0x40000F7")]
		DefaultActionAtTarget = 5,
		// Token: 0x040000F8 RID: 248
		[Token(Token = "0x40000F8")]
		BubbleUp = 3,
		// Token: 0x040000F9 RID: 249
		[Token(Token = "0x40000F9")]
		DefaultAction
	}
}
