using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[Token(Token = "0x2000007")]
	public struct AccelerationEvent
	{
		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000025")]
		internal float x;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000026")]
		internal float y;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000027")]
		internal float z;

		// Token: 0x04000028 RID: 40
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000028")]
		internal float m_TimeDelta;
	}
}
