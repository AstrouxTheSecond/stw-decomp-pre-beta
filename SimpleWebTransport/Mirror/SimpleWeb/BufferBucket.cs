using System;
using System.Collections.Concurrent;
using Cpp2IlInjected;

namespace Mirror.SimpleWeb
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000C")]
	internal class BufferBucket : IBufferOwner
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600003E")]
		[Address(RVA = "0xFE9CC0", Offset = "0xFE90C0", VA = "0x10FE9CC0")]
		public BufferBucket(int arraySize)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0xFE9C00", Offset = "0xFE9000", VA = "0x10FE9C00")]
		public ArrayBuffer Take()
		{
			return null;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000040")]
		[Address(RVA = "0xFE9BB0", Offset = "0xFE8FB0", VA = "0x10FE9BB0", Slot = "4")]
		public void Return(ArrayBuffer buffer)
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000041")]
		[Address(RVA = "0xFE9B90", Offset = "0xFE8F90", VA = "0x10FE9B90")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x55600", Offset = "0x54A00")]
		private void IncrementCreated()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000042")]
		[Address(RVA = "0xFE9B70", Offset = "0xFE8F70", VA = "0x10FE9B70")]
		[Attribute(Name = "ConditionalAttribute", RVA = "0x55600", Offset = "0x54A00")]
		private void DecrementCreated()
		{
		}

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001A")]
		public readonly int arraySize;

		// Token: 0x0400001D RID: 29
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400001B")]
		private readonly ConcurrentQueue<ArrayBuffer> buffers;

		// Token: 0x0400001E RID: 30
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001C")]
		internal int _current;
	}
}
