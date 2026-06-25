using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000034 RID: 52
	[Token(Token = "0x2000034")]
	public struct CullingGroupEvent
	{
		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000075")]
		private int m_Index;

		// Token: 0x04000076 RID: 118
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000076")]
		private byte m_PrevState;

		// Token: 0x04000077 RID: 119
		[FieldOffset(Offset = "0x5")]
		[Token(Token = "0x4000077")]
		private byte m_ThisState;
	}
}
