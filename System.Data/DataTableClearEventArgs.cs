using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="M:System.Data.DataTable.Clear" /> method.</summary>
	// Token: 0x0200003C RID: 60
	[Token(Token = "0x200003C")]
	public sealed class DataTableClearEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataTableClearEventArgs" /> class.</summary>
		/// <param name="dataTable">The <see cref="T:System.Data.DataTable" /> whose rows are being cleared.</param>
		// Token: 0x0600045A RID: 1114 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600045A")]
		[Address(RVA = "0x76D200", Offset = "0x76C600", VA = "0x1076D200")]
		public DataTableClearEventArgs(DataTable dataTable)
		{
		}

		// Token: 0x0400011D RID: 285
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400011D")]
		[CompilerGenerated]
		private readonly DataTable <Table>k__BackingField;
	}
}
