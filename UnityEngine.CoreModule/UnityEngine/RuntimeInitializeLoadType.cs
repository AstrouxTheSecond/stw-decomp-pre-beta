using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	public enum RuntimeInitializeLoadType
	{
		// Token: 0x04000375 RID: 885
		[Token(Token = "0x4000375")]
		AfterSceneLoad,
		// Token: 0x04000376 RID: 886
		[Token(Token = "0x4000376")]
		BeforeSceneLoad,
		// Token: 0x04000377 RID: 887
		[Token(Token = "0x4000377")]
		AfterAssembliesLoaded,
		// Token: 0x04000378 RID: 888
		[Token(Token = "0x4000378")]
		BeforeSplashScreen,
		// Token: 0x04000379 RID: 889
		[Token(Token = "0x4000379")]
		SubsystemRegistration
	}
}
