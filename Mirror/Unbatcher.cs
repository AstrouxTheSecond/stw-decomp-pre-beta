using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	public class Unbatcher
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000206C File Offset: 0x0000026C
		[Token(Token = "0x17000001")]
		public int BatchesCount
		{
			[Token(Token = "0x6000012")]
			[Address(RVA = "0x62AE70", Offset = "0x62A270", VA = "0x1062AE70")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x62AC20", Offset = "0x62A020", VA = "0x1062AC20")]
		private void StartReadingBatch(NetworkWriterPooled batch)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002084 File Offset: 0x00000284
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x62AA00", Offset = "0x629E00", VA = "0x1062AA00")]
		public bool AddBatch(ArraySegment<byte> batch)
		{
			return default(bool);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000209C File Offset: 0x0000029C
		[Token(Token = "0x6000015")]
		[Address(RVA = "0x62AAD0", Offset = "0x629ED0", VA = "0x1062AAD0")]
		public bool GetNextMessage(out NetworkReader message, out double remoteTimeStamp)
		{
			return default(bool);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x62ADF0", Offset = "0x62A1F0", VA = "0x1062ADF0")]
		public Unbatcher()
		{
		}

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000B")]
		private Queue<NetworkWriterPooled> batches;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000C")]
		private NetworkReader reader;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400000D")]
		private double readerRemoteTimeStamp;
	}
}
