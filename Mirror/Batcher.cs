using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	public class Batcher
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000E")]
		[Address(RVA = "0x62C680", Offset = "0x62BA80", VA = "0x1062C680")]
		public Batcher(int threshold)
		{
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x62C350", Offset = "0x62B750", VA = "0x1062C350")]
		public void AddMessage(ArraySegment<byte> message, double timeStamp)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x62C410", Offset = "0x62B810", VA = "0x1062C410")]
		private static void CopyAndReturn(NetworkWriterPooled batch, NetworkWriter writer)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002054 File Offset: 0x00000254
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x62C510", Offset = "0x62B910", VA = "0x1062C510")]
		public bool GetBatch(NetworkWriter writer)
		{
			return default(bool);
		}

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000007")]
		private readonly int threshold;

		// Token: 0x04000008 RID: 8
		[Token(Token = "0x4000008")]
		public const int HeaderSize = 8;

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000009")]
		private Queue<NetworkWriterPooled> batches;

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000A")]
		private NetworkWriterPooled batch;
	}
}
