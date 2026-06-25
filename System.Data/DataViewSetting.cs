using System;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the default settings for <see cref="P:System.Data.DataView.ApplyDefaultSort" />, <see cref="P:System.Data.DataView.DataViewManager" />, <see cref="P:System.Data.DataView.RowFilter" />, <see cref="P:System.Data.DataView.RowStateFilter" />, <see cref="P:System.Data.DataView.Sort" />, and <see cref="P:System.Data.DataView.Table" /> for DataViews created from the <see cref="T:System.Data.DataViewManager" />.</summary>
	// Token: 0x02000047 RID: 71
	[Token(Token = "0x2000047")]
	[TypeConverter]
	public class DataViewSetting
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004D1")]
		[Address(RVA = "0x770990", Offset = "0x76FD90", VA = "0x10770990")]
		internal DataViewSetting()
		{
		}

		/// <summary>Gets or sets a value indicating whether to use the default sort.</summary>
		/// <returns>
		///   <see langword="true" /> if the default sort is used; otherwise <see langword="false" />.</returns>
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0000335C File Offset: 0x0000155C
		[Token(Token = "0x170000D0")]
		public bool ApplyDefaultSort
		{
			[Token(Token = "0x60004D2")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004D3")]
		[Address(RVA = "0x770970", Offset = "0x76FD70", VA = "0x10770970")]
		internal void SetDataViewManager(DataViewManager dataViewManager)
		{
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004D4")]
		[Address(RVA = "0x770950", Offset = "0x76FD50", VA = "0x10770950")]
		internal void SetDataTable(DataTable table)
		{
		}

		/// <summary>Gets or sets the filter to apply in the <see cref="T:System.Data.DataView" />. See <see cref="P:System.Data.DataView.RowFilter" /> for a code sample using RowFilter.</summary>
		/// <returns>A string that contains the filter to apply.</returns>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D1")]
		public string RowFilter
		{
			[Token(Token = "0x60004D5")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value indicating whether to display Current, Deleted, Modified Current, ModifiedOriginal, New, Original, Unchanged, or no rows in the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>A value that indicates which rows to display.</returns>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00003374 File Offset: 0x00001574
		[Token(Token = "0x170000D2")]
		public DataViewRowState RowStateFilter
		{
			[Token(Token = "0x60004D6")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return DataViewRowState.None;
			}
		}

		/// <summary>Gets or sets a value indicating the sort to apply in the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>The sort to apply in the <see cref="T:System.Data.DataView" />.</returns>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D3")]
		public string Sort
		{
			[Token(Token = "0x60004D7")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000152 RID: 338
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000152")]
		private DataViewManager _dataViewManager;

		// Token: 0x04000153 RID: 339
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000153")]
		private DataTable _table;

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000154")]
		private string _sort;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000155")]
		private string _rowFilter;

		// Token: 0x04000156 RID: 342
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000156")]
		private DataViewRowState _rowStateFilter;

		// Token: 0x04000157 RID: 343
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000157")]
		private bool _applyDefaultSort;
	}
}
