using System;
using System.Collections.Concurrent;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000077 RID: 119
	[Token(Token = "0x2000077")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	[Attribute(Name = "NullableAttribute", RVA = "0x105E0", Offset = "0xF9E0")]
	internal class ThreadSafeStore<TKey, TValue>
	{
		// Token: 0x0600026B RID: 619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026B")]
		[Address(RVA = "0xE74DB0", Offset = "0xE741B0", VA = "0x10E74DB0")]
		public ThreadSafeStore(Func<TKey, TValue> creator)
		{
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600026C")]
		[Address(RVA = "0xE74D70", Offset = "0xE74170", VA = "0x10E74D70")]
		public TValue Get(TKey key)
		{
			return null;
		}

		// Token: 0x040001B1 RID: 433
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B1")]
		private readonly ConcurrentDictionary<TKey, TValue> _concurrentStore;

		// Token: 0x040001B2 RID: 434
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001B2")]
		private readonly Func<TKey, TValue> _creator;
	}
}
