using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200004A")]
	[NativeType]
	public enum ComputeBufferMode
	{
		// Token: 0x040000A1 RID: 161
		[Token(Token = "0x40000A1")]
		Immutable,
		// Token: 0x040000A2 RID: 162
		[Token(Token = "0x40000A2")]
		Dynamic,
		// Token: 0x040000A3 RID: 163
		[Token(Token = "0x40000A3")]
		Circular,
		// Token: 0x040000A4 RID: 164
		[Token(Token = "0x40000A4")]
		StreamOut,
		// Token: 0x040000A5 RID: 165
		[Token(Token = "0x40000A5")]
		SubUpdates
	}
}
