using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[Flags]
	internal enum VersionChangeType
	{
		// Token: 0x04000044 RID: 68
		[Token(Token = "0x4000044")]
		Bindings = 1,
		// Token: 0x04000045 RID: 69
		[Token(Token = "0x4000045")]
		ViewData = 2,
		// Token: 0x04000046 RID: 70
		[Token(Token = "0x4000046")]
		Hierarchy = 4,
		// Token: 0x04000047 RID: 71
		[Token(Token = "0x4000047")]
		Layout = 8,
		// Token: 0x04000048 RID: 72
		[Token(Token = "0x4000048")]
		StyleSheet = 16,
		// Token: 0x04000049 RID: 73
		[Token(Token = "0x4000049")]
		Styles = 32,
		// Token: 0x0400004A RID: 74
		[Token(Token = "0x400004A")]
		Overflow = 64,
		// Token: 0x0400004B RID: 75
		[Token(Token = "0x400004B")]
		BorderRadius = 128,
		// Token: 0x0400004C RID: 76
		[Token(Token = "0x400004C")]
		BorderWidth = 256,
		// Token: 0x0400004D RID: 77
		[Token(Token = "0x400004D")]
		Transform = 512,
		// Token: 0x0400004E RID: 78
		[Token(Token = "0x400004E")]
		Size = 1024,
		// Token: 0x0400004F RID: 79
		[Token(Token = "0x400004F")]
		Repaint = 2048,
		// Token: 0x04000050 RID: 80
		[Token(Token = "0x4000050")]
		Opacity = 4096
	}
}
