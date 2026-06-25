using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="E:System.Data.DataTable.RowChanged" />, <see cref="E:System.Data.DataTable.RowChanging" />, <see cref="M:System.Data.DataTable.OnRowDeleting(System.Data.DataRowChangeEventArgs)" />, and <see cref="M:System.Data.DataTable.OnRowDeleted(System.Data.DataRowChangeEventArgs)" /> events.</summary>
	// Token: 0x0200002D RID: 45
	[Token(Token = "0x200002D")]
	public class DataRowChangeEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataRowChangeEventArgs" /> class.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> upon which an action is occuring.</param>
		/// <param name="action">One of the <see cref="T:System.Data.DataRowAction" /> values.</param>
		// Token: 0x06000301 RID: 769 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000301")]
		[Address(RVA = "0x96E750", Offset = "0x96DB50", VA = "0x1096E750")]
		public DataRowChangeEventArgs(DataRow row, DataRowAction action)
		{
		}

		// Token: 0x04000098 RID: 152
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000098")]
		[CompilerGenerated]
		private readonly DataRow <Row>k__BackingField;

		// Token: 0x04000099 RID: 153
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000099")]
		[CompilerGenerated]
		private readonly DataRowAction <Action>k__BackingField;
	}
}
