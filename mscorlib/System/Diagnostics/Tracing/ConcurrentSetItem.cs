using System;
using Cpp2IlInjected;

namespace System.Diagnostics.Tracing
{
	// Token: 0x020005CD RID: 1485
	[Token(Token = "0x20005CD")]
	internal abstract class ConcurrentSetItem<KeyType, ItemType> where ItemType : ConcurrentSetItem<KeyType, ItemType>
	{
		// Token: 0x06002B44 RID: 11076
		[Token(Token = "0x6002B44")]
		[Address(Slot = "4")]
		public abstract int Compare(ItemType other);

		// Token: 0x06002B45 RID: 11077
		[Token(Token = "0x6002B45")]
		[Address(Slot = "5")]
		public abstract int Compare(KeyType key);

		// Token: 0x06002B46 RID: 11078 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B46")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		protected ConcurrentSetItem()
		{
		}
	}
}
