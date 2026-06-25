using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	public enum SceneOperation : byte
	{
		// Token: 0x04000017 RID: 23
		[Token(Token = "0x4000017")]
		Normal,
		// Token: 0x04000018 RID: 24
		[Token(Token = "0x4000018")]
		LoadAdditive,
		// Token: 0x04000019 RID: 25
		[Token(Token = "0x4000019")]
		UnloadAdditive
	}
}
