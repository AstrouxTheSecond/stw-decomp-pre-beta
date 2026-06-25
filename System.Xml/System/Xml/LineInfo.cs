using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000CF RID: 207
	[Token(Token = "0x20000CF")]
	internal struct LineInfo
	{
		// Token: 0x06000A7D RID: 2685 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A7D")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public LineInfo(int lineNo, int linePos)
		{
		}

		// Token: 0x06000A7E RID: 2686 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A7E")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public void Set(int lineNo, int linePos)
		{
		}

		// Token: 0x04000568 RID: 1384
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000568")]
		internal int lineNo;

		// Token: 0x04000569 RID: 1385
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000569")]
		internal int linePos;
	}
}
