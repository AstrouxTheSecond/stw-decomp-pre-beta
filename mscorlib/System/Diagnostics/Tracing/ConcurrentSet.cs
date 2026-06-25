using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005CC RID: 1484
	[Token(Token = "0x20005CC")]
	internal struct ConcurrentSet<KeyType, ItemType> where ItemType : ConcurrentSetItem<KeyType, ItemType>
	{
		// Token: 0x06002B42 RID: 11074 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B42")]
		[Address(RVA = "0xC58650", Offset = "0xC57A50", VA = "0x10C58650")]
		public ItemType TryGet(KeyType key)
		{
			return null;
		}

		// Token: 0x06002B43 RID: 11075 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B43")]
		[Address(RVA = "0xC584C0", Offset = "0xC578C0", VA = "0x10C584C0")]
		public ItemType GetOrAdd(ItemType newItem)
		{
			return null;
		}

		// Token: 0x04001855 RID: 6229
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001855")]
		private ItemType[] items;
	}
}
