using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000091")]
	internal sealed class LocalDataStoreMgr
	{
		// Token: 0x06000415 RID: 1045 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000415")]
		[Address(RVA = "0x8303F0", Offset = "0x82F7F0", VA = "0x108303F0")]
		public LocalDataStoreHolder CreateLocalDataStore()
		{
			return null;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000416")]
		[Address(RVA = "0x830570", Offset = "0x82F970", VA = "0x10830570")]
		public void DeleteLocalDataStore(LocalDataStore store)
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000417")]
		[Address(RVA = "0x8300C0", Offset = "0x82F4C0", VA = "0x108300C0")]
		public LocalDataStoreSlot AllocateDataSlot()
		{
			return null;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000418")]
		[Address(RVA = "0x8302E0", Offset = "0x82F6E0", VA = "0x108302E0")]
		public LocalDataStoreSlot AllocateNamedDataSlot(string name)
		{
			return null;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000419")]
		[Address(RVA = "0x8308D0", Offset = "0x82FCD0", VA = "0x108308D0")]
		public LocalDataStoreSlot GetNamedDataSlot(string name)
		{
			return null;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041A")]
		[Address(RVA = "0x8307E0", Offset = "0x82FBE0", VA = "0x108307E0")]
		public void FreeNamedDataSlot(string name)
		{
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041B")]
		[Address(RVA = "0x830660", Offset = "0x82FA60", VA = "0x10830660")]
		internal void FreeDataSlot(int slot, long cookie)
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041C")]
		[Address(RVA = "0x8309E0", Offset = "0x82FDE0", VA = "0x108309E0")]
		public void ValidateSlot(LocalDataStoreSlot slot)
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00003E10 File Offset: 0x00002010
		[Token(Token = "0x600041D")]
		[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
		internal int GetSlotTableLength()
		{
			return 0;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041E")]
		[Address(RVA = "0x830A50", Offset = "0x82FE50", VA = "0x10830A50")]
		public LocalDataStoreMgr()
		{
		}

		// Token: 0x040001DF RID: 479
		[Token(Token = "0x40001DF")]
		private const int InitialSlotTableSize = 64;

		// Token: 0x040001E0 RID: 480
		[Token(Token = "0x40001E0")]
		private const int SlotTableDoubleThreshold = 512;

		// Token: 0x040001E1 RID: 481
		[Token(Token = "0x40001E1")]
		private const int LargeSlotTableSizeIncrease = 128;

		// Token: 0x040001E2 RID: 482
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001E2")]
		private bool[] m_SlotInfoTable;

		// Token: 0x040001E3 RID: 483
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001E3")]
		private int m_FirstAvailableSlot;

		// Token: 0x040001E4 RID: 484
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001E4")]
		private List<LocalDataStore> m_ManagedLocalDataStores;

		// Token: 0x040001E5 RID: 485
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001E5")]
		private Dictionary<string, LocalDataStoreSlot> m_KeyToSlotMap;

		// Token: 0x040001E6 RID: 486
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001E6")]
		private long m_CookieGenerator;
	}
}
