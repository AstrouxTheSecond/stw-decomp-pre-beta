using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	public static class TMP_Compatibility
	{
		// Token: 0x06000054 RID: 84 RVA: 0x00002370 File Offset: 0x00000570
		[Token(Token = "0x6000054")]
		[Address(RVA = "0x2B5710", Offset = "0x2B4B10", VA = "0x102B5710")]
		public static TextAlignmentOptions ConvertTextAlignmentEnumValues(TextAlignmentOptions oldValue)
		{
			return (TextAlignmentOptions)0;
		}

		// Token: 0x02000013 RID: 19
		[Token(Token = "0x2000076")]
		public enum AnchorPositions
		{
			// Token: 0x04000060 RID: 96
			[Token(Token = "0x4000570")]
			TopLeft,
			// Token: 0x04000061 RID: 97
			[Token(Token = "0x4000571")]
			Top,
			// Token: 0x04000062 RID: 98
			[Token(Token = "0x4000572")]
			TopRight,
			// Token: 0x04000063 RID: 99
			[Token(Token = "0x4000573")]
			Left,
			// Token: 0x04000064 RID: 100
			[Token(Token = "0x4000574")]
			Center,
			// Token: 0x04000065 RID: 101
			[Token(Token = "0x4000575")]
			Right,
			// Token: 0x04000066 RID: 102
			[Token(Token = "0x4000576")]
			BottomLeft,
			// Token: 0x04000067 RID: 103
			[Token(Token = "0x4000577")]
			Bottom,
			// Token: 0x04000068 RID: 104
			[Token(Token = "0x4000578")]
			BottomRight,
			// Token: 0x04000069 RID: 105
			[Token(Token = "0x4000579")]
			BaseLine,
			// Token: 0x0400006A RID: 106
			[Token(Token = "0x400057A")]
			None
		}
	}
}
