using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x200005F")]
	[Flags]
	public enum CameraType
	{
		// Token: 0x040000CE RID: 206
		[Token(Token = "0x40000CE")]
		Game = 1,
		// Token: 0x040000CF RID: 207
		[Token(Token = "0x40000CF")]
		SceneView = 2,
		// Token: 0x040000D0 RID: 208
		[Token(Token = "0x40000D0")]
		Preview = 4,
		// Token: 0x040000D1 RID: 209
		[Token(Token = "0x40000D1")]
		VR = 8,
		// Token: 0x040000D2 RID: 210
		[Token(Token = "0x40000D2")]
		Reflection = 16
	}
}
