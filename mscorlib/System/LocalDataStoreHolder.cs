using System;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200008D")]
	internal sealed class LocalDataStoreHolder
	{
		// Token: 0x06000403 RID: 1027 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000403")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public LocalDataStoreHolder(LocalDataStore store)
		{
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000404")]
		[Address(RVA = "0x830000", Offset = "0x82F400", VA = "0x10830000", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700007B")]
		public LocalDataStore Store
		{
			[Token(Token = "0x6000405")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040001D7 RID: 471
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001D7")]
		private LocalDataStore m_Store;
	}
}
