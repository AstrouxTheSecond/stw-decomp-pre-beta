using System;
using System.Collections.Concurrent;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200044D RID: 1101
	[Token(Token = "0x200044D")]
	internal sealed class NameCache
	{
		// Token: 0x0600232F RID: 9007 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600232F")]
		[Address(RVA = "0x6656F0", Offset = "0x664AF0", VA = "0x106656F0")]
		internal object GetCachedValue(string name)
		{
			return null;
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002330")]
		[Address(RVA = "0x665780", Offset = "0x664B80", VA = "0x10665780")]
		internal void SetCachedValue(object value)
		{
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002331")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public NameCache()
		{
		}

		// Token: 0x06002332 RID: 9010 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002332")]
		[Address(RVA = "0x6657F0", Offset = "0x664BF0", VA = "0x106657F0")]
		static NameCache()
		{
		}

		// Token: 0x040014D0 RID: 5328
		[Token(Token = "0x40014D0")]
		private static ConcurrentDictionary<string, object> ht;

		// Token: 0x040014D1 RID: 5329
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014D1")]
		private string name;
	}
}
