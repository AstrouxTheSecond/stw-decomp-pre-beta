using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Occurs when a target and source <see langword="DataRow" /> have the same primary key value, and the <see cref="P:System.Data.DataSet.EnforceConstraints" /> property is set to true.</summary>
	// Token: 0x02000067 RID: 103
	[Token(Token = "0x2000067")]
	public class MergeFailedEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of a <see cref="T:System.Data.MergeFailedEventArgs" /> class with the <see cref="T:System.Data.DataTable" /> and a description of the merge conflict.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> object.</param>
		/// <param name="conflict">A description of the merge conflict.</param>
		// Token: 0x06000600 RID: 1536 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000600")]
		[Address(RVA = "0x4D0490", Offset = "0x4CF890", VA = "0x104D0490")]
		public MergeFailedEventArgs(DataTable table, string conflict)
		{
		}

		/// <summary>Returns a description of the merge conflict.</summary>
		/// <returns>A description of the merge conflict.</returns>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E7")]
		public string Conflict
		{
			[Token(Token = "0x6000601")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0400022A RID: 554
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400022A")]
		[CompilerGenerated]
		private readonly DataTable <Table>k__BackingField;

		// Token: 0x0400022B RID: 555
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400022B")]
		[CompilerGenerated]
		private readonly string <Conflict>k__BackingField;
	}
}
