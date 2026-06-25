using System;
using System.Diagnostics.Tracing;
using Cpp2IlInjected;

namespace System.Collections.Concurrent
{
	// Token: 0x0200057D RID: 1405
	[Token(Token = "0x200057D")]
	[EventSource]
	internal sealed class CDSCollectionETWBCLProvider : EventSource
	{
		// Token: 0x06002978 RID: 10616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002978")]
		[Address(RVA = "0x997C00", Offset = "0x997000", VA = "0x10997C00")]
		private CDSCollectionETWBCLProvider()
		{
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002979")]
		[Address(RVA = "0x997B40", Offset = "0x996F40", VA = "0x10997B40")]
		[Event(3)]
		public void ConcurrentDictionary_AcquiringAllLocks(int numOfBuckets)
		{
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600297A")]
		[Address(RVA = "0x997B70", Offset = "0x996F70", VA = "0x10997B70")]
		static CDSCollectionETWBCLProvider()
		{
		}

		// Token: 0x040017C4 RID: 6084
		[Token(Token = "0x40017C4")]
		public static CDSCollectionETWBCLProvider Log;
	}
}
