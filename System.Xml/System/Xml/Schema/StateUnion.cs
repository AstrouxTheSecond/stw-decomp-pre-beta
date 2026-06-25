using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001FB RID: 507
	[Token(Token = "0x20001FB")]
	[StructLayout(2)]
	internal struct StateUnion
	{
		// Token: 0x04000AEF RID: 2799
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AEF")]
		public int State;

		// Token: 0x04000AF0 RID: 2800
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AF0")]
		public int AllElementsRequired;

		// Token: 0x04000AF1 RID: 2801
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AF1")]
		public int CurPosIndex;

		// Token: 0x04000AF2 RID: 2802
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AF2")]
		public int NumberOfRunningPos;
	}
}
