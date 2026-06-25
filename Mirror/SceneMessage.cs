using System;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	public struct SceneMessage : NetworkMessage
	{
		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000013")]
		public string sceneName;

		// Token: 0x04000014 RID: 20
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000014")]
		public SceneOperation sceneOperation;

		// Token: 0x04000015 RID: 21
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000015")]
		public bool customHandling;
	}
}
