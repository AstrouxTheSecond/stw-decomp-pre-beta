using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000076 RID: 118
	[Token(Token = "0x2000057")]
	public class SyncSortedSet<T> : SyncSet<T>
	{
		// Token: 0x06000396 RID: 918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034F")]
		[Address(RVA = "0x874000", Offset = "0x873400", VA = "0x10874000")]
		public SyncSortedSet()
		{
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000350")]
		[Address(RVA = "0x874040", Offset = "0x873440", VA = "0x10874040")]
		public SyncSortedSet(IComparer<T> comparer)
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x6000351")]
		[Address(RVA = "0x878D30", Offset = "0x878130", VA = "0x10878D30")]
		public new SortedSet<T>.Enumerator GetEnumerator()
		{
			return default(SortedSet<T>.Enumerator);
		}
	}
}
