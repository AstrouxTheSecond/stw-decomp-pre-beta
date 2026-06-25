using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000070 RID: 112
	[Token(Token = "0x2000070")]
	[Flags]
	public enum RenderTextureCreationFlags
	{
		// Token: 0x04000184 RID: 388
		[Token(Token = "0x4000184")]
		MipMap = 1,
		// Token: 0x04000185 RID: 389
		[Token(Token = "0x4000185")]
		AutoGenerateMips = 2,
		// Token: 0x04000186 RID: 390
		[Token(Token = "0x4000186")]
		SRGB = 4,
		// Token: 0x04000187 RID: 391
		[Token(Token = "0x4000187")]
		EyeTexture = 8,
		// Token: 0x04000188 RID: 392
		[Token(Token = "0x4000188")]
		EnableRandomWrite = 16,
		// Token: 0x04000189 RID: 393
		[Token(Token = "0x4000189")]
		CreatedFromScript = 32,
		// Token: 0x0400018A RID: 394
		[Token(Token = "0x400018A")]
		AllowVerticalFlip = 128,
		// Token: 0x0400018B RID: 395
		[Token(Token = "0x400018B")]
		NoResolvedColorSurface = 256,
		// Token: 0x0400018C RID: 396
		[Token(Token = "0x400018C")]
		DynamicallyScalable = 1024,
		// Token: 0x0400018D RID: 397
		[Token(Token = "0x400018D")]
		BindMS = 2048
	}
}
