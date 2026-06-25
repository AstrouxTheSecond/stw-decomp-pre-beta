using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace Unity.Collections
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	[UsedByNativeCode]
	public enum Allocator
	{
		// Token: 0x0400000F RID: 15
		[Token(Token = "0x400000F")]
		Invalid,
		// Token: 0x04000010 RID: 16
		[Token(Token = "0x4000010")]
		None,
		// Token: 0x04000011 RID: 17
		[Token(Token = "0x4000011")]
		Temp,
		// Token: 0x04000012 RID: 18
		[Token(Token = "0x4000012")]
		TempJob,
		// Token: 0x04000013 RID: 19
		[Token(Token = "0x4000013")]
		Persistent,
		// Token: 0x04000014 RID: 20
		[Token(Token = "0x4000014")]
		AudioKernel
	}
}
