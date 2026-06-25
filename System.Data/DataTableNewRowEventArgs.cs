using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="M:System.Data.DataTable.NewRow" /> method.</summary>
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200003F")]
	public sealed class DataTableNewRowEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of <see cref="T:System.Data.DataTableNewRowEventArgs" />.</summary>
		/// <param name="dataRow">The <see cref="T:System.Data.DataRow" /> being added.</param>
		// Token: 0x0600047E RID: 1150 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600047E")]
		[Address(RVA = "0x76F460", Offset = "0x76E860", VA = "0x1076F460")]
		public DataTableNewRowEventArgs(DataRow dataRow)
		{
		}

		// Token: 0x04000126 RID: 294
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000126")]
		[CompilerGenerated]
		private readonly DataRow <Row>k__BackingField;
	}
}
