using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001D9 RID: 473
	[Token(Token = "0x20001D9")]
	public enum LightEvent
	{
		// Token: 0x040004F7 RID: 1271
		[Token(Token = "0x40004F7")]
		BeforeShadowMap,
		// Token: 0x040004F8 RID: 1272
		[Token(Token = "0x40004F8")]
		AfterShadowMap,
		// Token: 0x040004F9 RID: 1273
		[Token(Token = "0x40004F9")]
		BeforeScreenspaceMask,
		// Token: 0x040004FA RID: 1274
		[Token(Token = "0x40004FA")]
		AfterScreenspaceMask,
		// Token: 0x040004FB RID: 1275
		[Token(Token = "0x40004FB")]
		BeforeShadowMapPass,
		// Token: 0x040004FC RID: 1276
		[Token(Token = "0x40004FC")]
		AfterShadowMapPass
	}
}
