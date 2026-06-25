using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	internal sealed class LocalDataStore
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x8310C0", Offset = "0x8304C0", VA = "0x108310C0")]
		public LocalDataStore(LocalDataStoreMgr mgr, int InitialCapacity)
		{
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040B")]
		[Address(RVA = "0x830B90", Offset = "0x82FF90", VA = "0x10830B90")]
		internal void Dispose()
		{
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600040C")]
		[Address(RVA = "0x830C10", Offset = "0x830010", VA = "0x10830C10")]
		public object GetData(LocalDataStoreSlot slot)
		{
			return null;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040D")]
		[Address(RVA = "0x830F90", Offset = "0x830390", VA = "0x10830F90")]
		public void SetData(LocalDataStoreSlot slot, object data)
		{
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040E")]
		[Address(RVA = "0x830BB0", Offset = "0x82FFB0", VA = "0x10830BB0")]
		internal void FreeData(int slot, long cookie)
		{
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600040F")]
		[Address(RVA = "0x830D30", Offset = "0x830130", VA = "0x10830D30")]
		private LocalDataStoreElement PopulateElement(LocalDataStoreSlot slot)
		{
			return null;
		}

		// Token: 0x040001DA RID: 474
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001DA")]
		private LocalDataStoreElement[] m_DataTable;

		// Token: 0x040001DB RID: 475
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001DB")]
		private LocalDataStoreMgr m_Manager;
	}
}
