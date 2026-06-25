using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x020001DD RID: 477
	[Token(Token = "0x20001DD")]
	[UsedByNativeCode]
	public enum GraphicsDeviceType
	{
		// Token: 0x0400052A RID: 1322
		[Token(Token = "0x400052A")]
		[Obsolete]
		OpenGL2,
		// Token: 0x0400052B RID: 1323
		[Token(Token = "0x400052B")]
		[Obsolete]
		Direct3D9,
		// Token: 0x0400052C RID: 1324
		[Token(Token = "0x400052C")]
		Direct3D11,
		// Token: 0x0400052D RID: 1325
		[Token(Token = "0x400052D")]
		[Obsolete]
		PlayStation3,
		// Token: 0x0400052E RID: 1326
		[Token(Token = "0x400052E")]
		Null,
		// Token: 0x0400052F RID: 1327
		[Token(Token = "0x400052F")]
		[Obsolete]
		Xbox360 = 6,
		// Token: 0x04000530 RID: 1328
		[Token(Token = "0x4000530")]
		OpenGLES2 = 8,
		// Token: 0x04000531 RID: 1329
		[Token(Token = "0x4000531")]
		OpenGLES3 = 11,
		// Token: 0x04000532 RID: 1330
		[Token(Token = "0x4000532")]
		[Obsolete]
		PlayStationVita,
		// Token: 0x04000533 RID: 1331
		[Token(Token = "0x4000533")]
		PlayStation4,
		// Token: 0x04000534 RID: 1332
		[Token(Token = "0x4000534")]
		XboxOne,
		// Token: 0x04000535 RID: 1333
		[Token(Token = "0x4000535")]
		[Obsolete]
		PlayStationMobile,
		// Token: 0x04000536 RID: 1334
		[Token(Token = "0x4000536")]
		Metal,
		// Token: 0x04000537 RID: 1335
		[Token(Token = "0x4000537")]
		OpenGLCore,
		// Token: 0x04000538 RID: 1336
		[Token(Token = "0x4000538")]
		Direct3D12,
		// Token: 0x04000539 RID: 1337
		[Token(Token = "0x4000539")]
		[Obsolete]
		N3DS,
		// Token: 0x0400053A RID: 1338
		[Token(Token = "0x400053A")]
		Vulkan = 21,
		// Token: 0x0400053B RID: 1339
		[Token(Token = "0x400053B")]
		Switch,
		// Token: 0x0400053C RID: 1340
		[Token(Token = "0x400053C")]
		XboxOneD3D12,
		// Token: 0x0400053D RID: 1341
		[Token(Token = "0x400053D")]
		GameCoreXboxOne,
		// Token: 0x0400053E RID: 1342
		[Token(Token = "0x400053E")]
		[Obsolete]
		GameCoreScarlett,
		// Token: 0x0400053F RID: 1343
		[Token(Token = "0x400053F")]
		GameCoreXboxSeries = 25,
		// Token: 0x04000540 RID: 1344
		[Token(Token = "0x4000540")]
		PlayStation5
	}
}
