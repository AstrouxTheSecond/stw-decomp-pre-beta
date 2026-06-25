using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000252 RID: 594
	[Token(Token = "0x2000252")]
	[Flags]
	internal enum PInfo
	{
		// Token: 0x04000B3E RID: 2878
		[Token(Token = "0x4000B3E")]
		Attributes = 1,
		// Token: 0x04000B3F RID: 2879
		[Token(Token = "0x4000B3F")]
		GetMethod = 2,
		// Token: 0x04000B40 RID: 2880
		[Token(Token = "0x4000B40")]
		SetMethod = 4,
		// Token: 0x04000B41 RID: 2881
		[Token(Token = "0x4000B41")]
		ReflectedType = 8,
		// Token: 0x04000B42 RID: 2882
		[Token(Token = "0x4000B42")]
		DeclaringType = 16,
		// Token: 0x04000B43 RID: 2883
		[Token(Token = "0x4000B43")]
		Name = 32
	}
}
