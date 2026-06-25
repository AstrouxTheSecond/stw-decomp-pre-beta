using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000CC RID: 204
	[Token(Token = "0x20000CC")]
	[Flags]
	public enum HideFlags
	{
		// Token: 0x04000381 RID: 897
		[Token(Token = "0x4000381")]
		None = 0,
		// Token: 0x04000382 RID: 898
		[Token(Token = "0x4000382")]
		HideInHierarchy = 1,
		// Token: 0x04000383 RID: 899
		[Token(Token = "0x4000383")]
		HideInInspector = 2,
		// Token: 0x04000384 RID: 900
		[Token(Token = "0x4000384")]
		DontSaveInEditor = 4,
		// Token: 0x04000385 RID: 901
		[Token(Token = "0x4000385")]
		NotEditable = 8,
		// Token: 0x04000386 RID: 902
		[Token(Token = "0x4000386")]
		DontSaveInBuild = 16,
		// Token: 0x04000387 RID: 903
		[Token(Token = "0x4000387")]
		DontUnloadUnusedAsset = 32,
		// Token: 0x04000388 RID: 904
		[Token(Token = "0x4000388")]
		DontSave = 52,
		// Token: 0x04000389 RID: 905
		[Token(Token = "0x4000389")]
		HideAndDontSave = 61
	}
}
