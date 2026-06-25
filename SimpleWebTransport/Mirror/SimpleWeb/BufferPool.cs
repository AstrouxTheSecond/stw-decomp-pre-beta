using System;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000D")]
	public class BufferPool
	{
		// Token: 0x06000045 RID: 69 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000043")]
		[Address(RVA = "0xFE9E70", Offset = "0xFE9270", VA = "0x10FE9E70")]
		public BufferPool(int bucketCount, int smallest, int largest)
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000044")]
		[Address(RVA = "0xFE9E20", Offset = "0xFE9220", VA = "0x10FE9E20")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x379A0", Offset = "0x36DA0")]
		private void Validate()
		{
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000045")]
		[Address(RVA = "0xFE9D20", Offset = "0xFE9120", VA = "0x10FE9D20")]
		public ArrayBuffer Take(int size)
		{
			return null;
		}

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001D")]
		internal readonly BufferBucket[] buckets;

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001E")]
		private readonly int bucketCount;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001F")]
		private readonly int smallest;

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000020")]
		private readonly int largest;
	}
}
