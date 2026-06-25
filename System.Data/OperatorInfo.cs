using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000057 RID: 87
	[Token(Token = "0x2000057")]
	internal sealed class OperatorInfo
	{
		// Token: 0x06000551 RID: 1361 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		internal OperatorInfo(Nodes type, int op, int pri)
		{
		}

		// Token: 0x040001DC RID: 476
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001DC")]
		internal Nodes _type;

		// Token: 0x040001DD RID: 477
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001DD")]
		internal int _op;

		// Token: 0x040001DE RID: 478
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001DE")]
		internal int _priority;
	}
}
