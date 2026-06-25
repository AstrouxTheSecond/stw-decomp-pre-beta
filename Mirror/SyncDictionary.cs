using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000069 RID: 105
	[Token(Token = "0x2000052")]
	public class SyncDictionary<TKey, TValue> : SyncIDictionary<TKey, TValue>
	{
		// Token: 0x06000332 RID: 818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x873D00", Offset = "0x873100", VA = "0x10873D00")]
		public SyncDictionary()
		{
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x873DD0", Offset = "0x8731D0", VA = "0x10873DD0")]
		public SyncDictionary(IEqualityComparer<TKey> eq)
		{
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000300")]
		[Address(RVA = "0x873D60", Offset = "0x873160", VA = "0x10873D60")]
		public SyncDictionary(IDictionary<TKey, TValue> d)
		{
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000335 RID: 821 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700005A")]
		public new Dictionary<TKey, TValue>.ValueCollection Values
		{
			[Token(Token = "0x6000301")]
			[Address(RVA = "0x873ED0", Offset = "0x8732D0", VA = "0x10873ED0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x1700005B")]
		public new Dictionary<TKey, TValue>.KeyCollection Keys
		{
			[Token(Token = "0x6000302")]
			[Address(RVA = "0x873E40", Offset = "0x873240", VA = "0x10873E40")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00003228 File Offset: 0x00001428
		[Token(Token = "0x6000303")]
		[Address(RVA = "0x873C50", Offset = "0x873050", VA = "0x10873C50")]
		public new Dictionary<TKey, TValue>.Enumerator GetEnumerator()
		{
			return default(Dictionary<TKey, TValue>.Enumerator);
		}
	}
}
