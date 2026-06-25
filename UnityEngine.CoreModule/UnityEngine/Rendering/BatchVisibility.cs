using System;
using Cpp2IlInjected;

namespace UnityEngine.Rendering
{
	// Token: 0x020001EB RID: 491
	[Token(Token = "0x20001EB")]
	public struct BatchVisibility
	{
		// Token: 0x04000594 RID: 1428
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000594")]
		public readonly int offset;

		// Token: 0x04000595 RID: 1429
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000595")]
		public readonly int instancesCount;

		// Token: 0x04000596 RID: 1430
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000596")]
		public int visibleCount;
	}
}
