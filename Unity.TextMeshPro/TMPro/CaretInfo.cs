using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200005B")]
	public struct CaretInfo
	{
		// Token: 0x06000527 RID: 1319 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public CaretInfo(int index, CaretPosition position)
		{
		}

		// Token: 0x040004F8 RID: 1272
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000465")]
		public int index;

		// Token: 0x040004F9 RID: 1273
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000466")]
		public CaretPosition position;
	}
}
