using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002E9 RID: 745
	[Token(Token = "0x20002E9")]
	internal struct InternalCodePageDataItem
	{
		// Token: 0x04000EDB RID: 3803
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000EDB")]
		internal ushort codePage;

		// Token: 0x04000EDC RID: 3804
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x4000EDC")]
		internal ushort uiFamilyCodePage;

		// Token: 0x04000EDD RID: 3805
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000EDD")]
		internal uint flags;

		// Token: 0x04000EDE RID: 3806
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000EDE")]
		internal string Names;
	}
}
