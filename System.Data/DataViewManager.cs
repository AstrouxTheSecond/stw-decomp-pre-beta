using System;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Contains a default <see cref="T:System.Data.DataViewSettingCollection" /> for each <see cref="T:System.Data.DataTable" /> in a <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x02000045 RID: 69
	[Token(Token = "0x2000045")]
	public class DataViewManager : MarshalByValueComponent
	{
		/// <summary>Gets the <see cref="T:System.Data.DataViewSettingCollection" /> for each <see cref="T:System.Data.DataTable" /> in the <see cref="T:System.Data.DataSet" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataViewSettingCollection" /> for each <see langword="DataTable" />.</returns>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CF")]
		public DataViewSettingCollection DataViewSettings
		{
			[Token(Token = "0x60004CF")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004D0")]
		[Address(RVA = "0x770710", Offset = "0x76FB10", VA = "0x10770710")]
		static DataViewManager()
		{
		}

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000146")]
		private DataViewSettingCollection _dataViewSettingsCollection;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000147")]
		internal int _nViews;

		// Token: 0x04000148 RID: 328
		[Token(Token = "0x4000148")]
		private static NotSupportedException s_notSupported;
	}
}
