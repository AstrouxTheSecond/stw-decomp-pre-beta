using System;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x02000041 RID: 65
	[Token(Token = "0x2000041")]
	internal struct CFRange
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x5D54C0", Offset = "0x5D48C0", VA = "0x105D54C0")]
		public CFRange(int loc, int len)
		{
		}

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400006B")]
		public IntPtr Location;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400006C")]
		public IntPtr Length;
	}
}
