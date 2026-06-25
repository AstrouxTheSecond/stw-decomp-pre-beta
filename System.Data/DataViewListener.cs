using System;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x2000044")]
	internal sealed class DataViewListener
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C2")]
		[Address(RVA = "0x7706A0", Offset = "0x76FAA0", VA = "0x107706A0")]
		internal DataViewListener(DataView dv)
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C3")]
		[Address(RVA = "0x76FBE0", Offset = "0x76EFE0", VA = "0x1076FBE0")]
		private void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0x76FF30", Offset = "0x76F330", VA = "0x1076FF30")]
		private void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0x76FCA0", Offset = "0x76F0A0", VA = "0x1076FCA0")]
		private void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C6")]
		[Address(RVA = "0x76FE90", Offset = "0x76F290", VA = "0x1076FE90")]
		internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove)
		{
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C7")]
		[Address(RVA = "0x76FD60", Offset = "0x76F160", VA = "0x1076FD60")]
		internal void IndexListChanged(ListChangedEventArgs e)
		{
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C8")]
		[Address(RVA = "0x770220", Offset = "0x76F620", VA = "0x10770220")]
		internal void RegisterMetaDataEvents(DataTable table)
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004C9")]
		[Address(RVA = "0x770460", Offset = "0x76F860", VA = "0x10770460")]
		internal void UnregisterMetaDataEvents()
		{
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004CA")]
		[Address(RVA = "0x770480", Offset = "0x76F880", VA = "0x10770480")]
		private void UnregisterMetaDataEvents(bool updateListeners)
		{
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004CB")]
		[Address(RVA = "0x76FFD0", Offset = "0x76F3D0", VA = "0x1076FFD0")]
		internal void RegisterListChangedEvent(Index index)
		{
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004CC")]
		[Address(RVA = "0x770380", Offset = "0x76F780", VA = "0x10770380")]
		internal void UnregisterListChangedEvent()
		{
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004CD")]
		[Address(RVA = "0x76FC80", Offset = "0x76F080", VA = "0x1076FC80")]
		private void CleanUp(bool updateListeners)
		{
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004CE")]
		[Address(RVA = "0x7700A0", Offset = "0x76F4A0", VA = "0x107700A0")]
		private void RegisterListener(DataTable table)
		{
		}

		// Token: 0x04000142 RID: 322
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000142")]
		private readonly WeakReference _dvWeak;

		// Token: 0x04000143 RID: 323
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000143")]
		private DataTable _table;

		// Token: 0x04000144 RID: 324
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000144")]
		private Index _index;

		// Token: 0x04000145 RID: 325
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000145")]
		internal readonly int _objectID;
	}
}
