using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x0200058A RID: 1418
	[Token(Token = "0x200058A")]
	public static class CollectionExtensions
	{
		// Token: 0x060029E0 RID: 10720 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029E0")]
		[Address(RVA = "0xBDE0F0", Offset = "0xBDD4F0", VA = "0x10BDE0F0")]
		public static TValue GetValueOrDefault<TValue, TKey>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key)
		{
			return null;
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029E1")]
		[Address(RVA = "0xBDE010", Offset = "0xBDD410", VA = "0x10BDE010")]
		public static TValue GetValueOrDefault<TValue, TKey>(this IReadOnlyDictionary<TKey, TValue> dictionary, TKey key, TValue defaultValue)
		{
			return null;
		}
	}
}
