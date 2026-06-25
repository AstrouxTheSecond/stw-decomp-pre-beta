using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001E5 RID: 485
	[Token(Token = "0x20001E5")]
	[Flags]
	public enum CopyTextureSupport
	{
		// Token: 0x04000584 RID: 1412
		[Token(Token = "0x4000584")]
		None = 0,
		// Token: 0x04000585 RID: 1413
		[Token(Token = "0x4000585")]
		Basic = 1,
		// Token: 0x04000586 RID: 1414
		[Token(Token = "0x4000586")]
		Copy3D = 2,
		// Token: 0x04000587 RID: 1415
		[Token(Token = "0x4000587")]
		DifferentTypes = 4,
		// Token: 0x04000588 RID: 1416
		[Token(Token = "0x4000588")]
		TextureToRT = 8,
		// Token: 0x04000589 RID: 1417
		[Token(Token = "0x4000589")]
		RTToTexture = 16
	}
}
