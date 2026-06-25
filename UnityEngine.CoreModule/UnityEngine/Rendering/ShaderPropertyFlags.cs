using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001F8 RID: 504
	[Token(Token = "0x20001F8")]
	[Flags]
	public enum ShaderPropertyFlags
	{
		// Token: 0x040005CD RID: 1485
		[Token(Token = "0x40005CD")]
		None = 0,
		// Token: 0x040005CE RID: 1486
		[Token(Token = "0x40005CE")]
		HideInInspector = 1,
		// Token: 0x040005CF RID: 1487
		[Token(Token = "0x40005CF")]
		PerRendererData = 2,
		// Token: 0x040005D0 RID: 1488
		[Token(Token = "0x40005D0")]
		NoScaleOffset = 4,
		// Token: 0x040005D1 RID: 1489
		[Token(Token = "0x40005D1")]
		Normal = 8,
		// Token: 0x040005D2 RID: 1490
		[Token(Token = "0x40005D2")]
		HDR = 16,
		// Token: 0x040005D3 RID: 1491
		[Token(Token = "0x40005D3")]
		Gamma = 32,
		// Token: 0x040005D4 RID: 1492
		[Token(Token = "0x40005D4")]
		NonModifiableTextureData = 64,
		// Token: 0x040005D5 RID: 1493
		[Token(Token = "0x40005D5")]
		MainTexture = 128,
		// Token: 0x040005D6 RID: 1494
		[Token(Token = "0x40005D6")]
		MainColor = 256
	}
}
