using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000BF RID: 191
	[Token(Token = "0x20000BF")]
	public struct RangeInt
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x000052E0 File Offset: 0x000034E0
		[Token(Token = "0x17000129")]
		public int end
		{
			[Token(Token = "0x600056C")]
			[Address(RVA = "0xA2B330", Offset = "0xA2A730", VA = "0x10A2B330")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056D")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public RangeInt(int start, int length)
		{
		}

		// Token: 0x04000372 RID: 882
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000372")]
		public int start;

		// Token: 0x04000373 RID: 883
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000373")]
		public int length;
	}
}
