using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Contains a read-only collection of <see cref="T:System.Data.DataViewSetting" /> objects for each <see cref="T:System.Data.DataTable" /> in a <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x02000048 RID: 72
	[Token(Token = "0x2000048")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class DataViewSettingCollection
	{
		/// <summary>Gets the <see cref="T:System.Data.DataViewSetting" /> objects of the specified <see cref="T:System.Data.DataTable" /> from the collection.</summary>
		/// <param name="table">The <see cref="T:System.Data.DataTable" /> to find.</param>
		/// <returns>A collection of <see cref="T:System.Data.DataViewSetting" /> objects.</returns>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000D4")]
		public virtual DataViewSetting Item
		{
			[Token(Token = "0x60004D8")]
			[Address(RVA = "0x770790", Offset = "0x76FB90", VA = "0x10770790", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60004D9")]
			[Address(RVA = "0x7708C0", Offset = "0x76FCC0", VA = "0x107708C0", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004DA")]
		[Address(RVA = "0x770760", Offset = "0x76FB60", VA = "0x10770760")]
		internal void Remove(DataTable table)
		{
		}

		// Token: 0x04000158 RID: 344
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000158")]
		private readonly DataViewManager _dataViewManager;

		// Token: 0x04000159 RID: 345
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000159")]
		private readonly Hashtable _list;
	}
}
