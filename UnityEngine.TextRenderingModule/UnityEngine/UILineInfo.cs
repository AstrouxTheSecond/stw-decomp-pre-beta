using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[UsedByNativeCode]
	public struct UILineInfo
	{
		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003A")]
		public int startCharIdx;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400003B")]
		public int height;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003C")]
		public float topY;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003D")]
		public float leading;
	}
}
