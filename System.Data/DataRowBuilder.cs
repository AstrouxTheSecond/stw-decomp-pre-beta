using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>The <see langword="DataRowBuilder" /> type supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200002B")]
	public sealed class DataRowBuilder
	{
		// Token: 0x06000300 RID: 768 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal DataRowBuilder(DataTable table, int record)
		{
		}

		// Token: 0x0400008D RID: 141
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008D")]
		internal readonly DataTable _table;

		// Token: 0x0400008E RID: 142
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400008E")]
		internal int _record;
	}
}
