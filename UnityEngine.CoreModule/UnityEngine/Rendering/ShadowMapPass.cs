using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001DA RID: 474
	[Token(Token = "0x20001DA")]
	[Flags]
	public enum ShadowMapPass
	{
		// Token: 0x040004FE RID: 1278
		[Token(Token = "0x40004FE")]
		PointlightPositiveX = 1,
		// Token: 0x040004FF RID: 1279
		[Token(Token = "0x40004FF")]
		PointlightNegativeX = 2,
		// Token: 0x04000500 RID: 1280
		[Token(Token = "0x4000500")]
		PointlightPositiveY = 4,
		// Token: 0x04000501 RID: 1281
		[Token(Token = "0x4000501")]
		PointlightNegativeY = 8,
		// Token: 0x04000502 RID: 1282
		[Token(Token = "0x4000502")]
		PointlightPositiveZ = 16,
		// Token: 0x04000503 RID: 1283
		[Token(Token = "0x4000503")]
		PointlightNegativeZ = 32,
		// Token: 0x04000504 RID: 1284
		[Token(Token = "0x4000504")]
		DirectionalCascade0 = 64,
		// Token: 0x04000505 RID: 1285
		[Token(Token = "0x4000505")]
		DirectionalCascade1 = 128,
		// Token: 0x04000506 RID: 1286
		[Token(Token = "0x4000506")]
		DirectionalCascade2 = 256,
		// Token: 0x04000507 RID: 1287
		[Token(Token = "0x4000507")]
		DirectionalCascade3 = 512,
		// Token: 0x04000508 RID: 1288
		[Token(Token = "0x4000508")]
		Spotlight = 1024,
		// Token: 0x04000509 RID: 1289
		[Token(Token = "0x4000509")]
		Pointlight = 63,
		// Token: 0x0400050A RID: 1290
		[Token(Token = "0x400050A")]
		Directional = 960,
		// Token: 0x0400050B RID: 1291
		[Token(Token = "0x400050B")]
		All = 2047
	}
}
