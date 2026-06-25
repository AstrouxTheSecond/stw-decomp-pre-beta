using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Encapsulates a memory slot to store local data. This class cannot be inherited.</summary>
	// Token: 0x02000090 RID: 144
	[Token(Token = "0x2000090")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class LocalDataStoreSlot
	{
		// Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000410")]
		[Address(RVA = "0x508560", Offset = "0x507960", VA = "0x10508560")]
		internal LocalDataStoreSlot(LocalDataStoreMgr mgr, int slot, long cookie)
		{
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700007E")]
		internal LocalDataStoreMgr Manager
		{
			[Token(Token = "0x6000411")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00003DE0 File Offset: 0x00001FE0
		[Token(Token = "0x1700007F")]
		internal int Slot
		{
			[Token(Token = "0x6000412")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[Token(Token = "0x17000080")]
		internal long Cookie
		{
			[Token(Token = "0x6000413")]
			[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Ensures that resources are freed and other cleanup operations are performed when the garbage collector reclaims the <see cref="T:System.LocalDataStoreSlot" /> object.</summary>
		// Token: 0x06000414 RID: 1044 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000414")]
		[Address(RVA = "0x830AD0", Offset = "0x82FED0", VA = "0x10830AD0", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x040001DC RID: 476
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001DC")]
		private LocalDataStoreMgr m_mgr;

		// Token: 0x040001DD RID: 477
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001DD")]
		private int m_slot;

		// Token: 0x040001DE RID: 478
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001DE")]
		private long m_cookie;
	}
}
