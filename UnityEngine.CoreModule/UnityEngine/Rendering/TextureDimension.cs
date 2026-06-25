using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001E4 RID: 484
	[Token(Token = "0x20001E4")]
	public enum TextureDimension
	{
		// Token: 0x0400057B RID: 1403
		[Token(Token = "0x400057B")]
		Unknown = -1,
		// Token: 0x0400057C RID: 1404
		[Token(Token = "0x400057C")]
		None,
		// Token: 0x0400057D RID: 1405
		[Token(Token = "0x400057D")]
		Any,
		// Token: 0x0400057E RID: 1406
		[Token(Token = "0x400057E")]
		Tex2D,
		// Token: 0x0400057F RID: 1407
		[Token(Token = "0x400057F")]
		Tex3D,
		// Token: 0x04000580 RID: 1408
		[Token(Token = "0x4000580")]
		Cube,
		// Token: 0x04000581 RID: 1409
		[Token(Token = "0x4000581")]
		Tex2DArray,
		// Token: 0x04000582 RID: 1410
		[Token(Token = "0x4000582")]
		CubeArray
	}
}
