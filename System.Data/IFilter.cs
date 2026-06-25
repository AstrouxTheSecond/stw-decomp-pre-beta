using System;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x200005F")]
	internal interface IFilter
	{
		// Token: 0x060005A4 RID: 1444
		[Token(Token = "0x60005A4")]
		[Address(Slot = "0")]
		bool Invoke(DataRow row, DataRowVersion version);
	}
}
