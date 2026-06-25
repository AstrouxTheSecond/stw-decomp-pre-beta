using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200002C")]
	internal enum VisualTreeUpdatePhase
	{
		// Token: 0x040000AD RID: 173
		[Token(Token = "0x40000AD")]
		ViewData,
		// Token: 0x040000AE RID: 174
		[Token(Token = "0x40000AE")]
		Bindings,
		// Token: 0x040000AF RID: 175
		[Token(Token = "0x40000AF")]
		Animation,
		// Token: 0x040000B0 RID: 176
		[Token(Token = "0x40000B0")]
		Styles,
		// Token: 0x040000B1 RID: 177
		[Token(Token = "0x40000B1")]
		Layout,
		// Token: 0x040000B2 RID: 178
		[Token(Token = "0x40000B2")]
		TransformClip,
		// Token: 0x040000B3 RID: 179
		[Token(Token = "0x40000B3")]
		Repaint,
		// Token: 0x040000B4 RID: 180
		[Token(Token = "0x40000B4")]
		Count
	}
}
