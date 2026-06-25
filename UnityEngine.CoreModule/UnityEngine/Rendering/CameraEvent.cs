using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001D7 RID: 471
	[Token(Token = "0x20001D7")]
	public enum CameraEvent
	{
		// Token: 0x040004DD RID: 1245
		[Token(Token = "0x40004DD")]
		BeforeDepthTexture,
		// Token: 0x040004DE RID: 1246
		[Token(Token = "0x40004DE")]
		AfterDepthTexture,
		// Token: 0x040004DF RID: 1247
		[Token(Token = "0x40004DF")]
		BeforeDepthNormalsTexture,
		// Token: 0x040004E0 RID: 1248
		[Token(Token = "0x40004E0")]
		AfterDepthNormalsTexture,
		// Token: 0x040004E1 RID: 1249
		[Token(Token = "0x40004E1")]
		BeforeGBuffer,
		// Token: 0x040004E2 RID: 1250
		[Token(Token = "0x40004E2")]
		AfterGBuffer,
		// Token: 0x040004E3 RID: 1251
		[Token(Token = "0x40004E3")]
		BeforeLighting,
		// Token: 0x040004E4 RID: 1252
		[Token(Token = "0x40004E4")]
		AfterLighting,
		// Token: 0x040004E5 RID: 1253
		[Token(Token = "0x40004E5")]
		BeforeFinalPass,
		// Token: 0x040004E6 RID: 1254
		[Token(Token = "0x40004E6")]
		AfterFinalPass,
		// Token: 0x040004E7 RID: 1255
		[Token(Token = "0x40004E7")]
		BeforeForwardOpaque,
		// Token: 0x040004E8 RID: 1256
		[Token(Token = "0x40004E8")]
		AfterForwardOpaque,
		// Token: 0x040004E9 RID: 1257
		[Token(Token = "0x40004E9")]
		BeforeImageEffectsOpaque,
		// Token: 0x040004EA RID: 1258
		[Token(Token = "0x40004EA")]
		AfterImageEffectsOpaque,
		// Token: 0x040004EB RID: 1259
		[Token(Token = "0x40004EB")]
		BeforeSkybox,
		// Token: 0x040004EC RID: 1260
		[Token(Token = "0x40004EC")]
		AfterSkybox,
		// Token: 0x040004ED RID: 1261
		[Token(Token = "0x40004ED")]
		BeforeForwardAlpha,
		// Token: 0x040004EE RID: 1262
		[Token(Token = "0x40004EE")]
		AfterForwardAlpha,
		// Token: 0x040004EF RID: 1263
		[Token(Token = "0x40004EF")]
		BeforeImageEffects,
		// Token: 0x040004F0 RID: 1264
		[Token(Token = "0x40004F0")]
		AfterImageEffects,
		// Token: 0x040004F1 RID: 1265
		[Token(Token = "0x40004F1")]
		AfterEverything,
		// Token: 0x040004F2 RID: 1266
		[Token(Token = "0x40004F2")]
		BeforeReflections,
		// Token: 0x040004F3 RID: 1267
		[Token(Token = "0x40004F3")]
		AfterReflections,
		// Token: 0x040004F4 RID: 1268
		[Token(Token = "0x40004F4")]
		BeforeHaloAndLensFlares,
		// Token: 0x040004F5 RID: 1269
		[Token(Token = "0x40004F5")]
		AfterHaloAndLensFlares
	}
}
