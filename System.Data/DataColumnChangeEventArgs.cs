using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Provides data for the <see cref="E:System.Data.DataTable.ColumnChanging" /> event.</summary>
	// Token: 0x02000013 RID: 19
	[Token(Token = "0x2000013")]
	public class DataColumnChangeEventArgs : EventArgs
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x9603E0", Offset = "0x95F7E0", VA = "0x109603E0")]
		internal DataColumnChangeEventArgs(DataRow row)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataColumnChangeEventArgs" /> class.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> of the column with the changing value.</param>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> with the changing value.</param>
		/// <param name="value">The new value.</param>
		// Token: 0x060000F2 RID: 242 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x960370", Offset = "0x95F770", VA = "0x10960370")]
		public DataColumnChangeEventArgs(DataRow row, DataColumn column, object value)
		{
		}

		/// <summary>Gets or sets the proposed new value for the column.</summary>
		/// <returns>The proposed value, of type <see cref="T:System.Object" />.</returns>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000044")]
		public object ProposedValue
		{
			[Token(Token = "0x60000F3")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60000F4")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x960350", Offset = "0x95F750", VA = "0x10960350")]
		internal void InitializeColumnChangeEvent(DataColumn column, object value)
		{
		}

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004C")]
		private DataColumn _column;

		// Token: 0x0400004D RID: 77
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004D")]
		[CompilerGenerated]
		private readonly DataRow <Row>k__BackingField;

		// Token: 0x0400004E RID: 78
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004E")]
		[CompilerGenerated]
		private object <ProposedValue>k__BackingField;
	}
}
