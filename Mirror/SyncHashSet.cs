using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x2000056")]
	public class SyncHashSet<T> : SyncSet<T>
	{
		// Token: 0x06000393 RID: 915 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034C")]
		[Address(RVA = "0x874000", Offset = "0x873400", VA = "0x10874000")]
		public SyncHashSet()
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034D")]
		[Address(RVA = "0x874040", Offset = "0x873440", VA = "0x10874040")]
		public SyncHashSet(IEqualityComparer<T> comparer)
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x600034E")]
		[Address(RVA = "0x873F60", Offset = "0x873360", VA = "0x10873F60")]
		public new HashSet<T>.Enumerator GetEnumerator()
		{
			return default(HashSet<T>.Enumerator);
		}
	}
}
