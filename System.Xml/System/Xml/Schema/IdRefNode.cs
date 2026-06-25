using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000264 RID: 612
	[Token(Token = "0x2000264")]
	internal class IdRefNode
	{
		// Token: 0x06001776 RID: 6006 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001776")]
		[Address(RVA = "0x1C96D0", Offset = "0x1C8AD0", VA = "0x101C96D0")]
		internal IdRefNode(IdRefNode next, string id, int lineNo, int linePos)
		{
		}

		// Token: 0x04000CBB RID: 3259
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000CBB")]
		internal string Id;

		// Token: 0x04000CBC RID: 3260
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000CBC")]
		internal int LineNo;

		// Token: 0x04000CBD RID: 3261
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000CBD")]
		internal int LinePos;

		// Token: 0x04000CBE RID: 3262
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000CBE")]
		internal IdRefNode Next;
	}
}
