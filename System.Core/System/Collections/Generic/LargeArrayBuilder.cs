using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x02000265 RID: 613
	[Token(Token = "0x2000265")]
	internal struct LargeArrayBuilder<T>
	{
		// Token: 0x06000BD1 RID: 3025 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD1")]
		[Address(RVA = "0xD2CD50", Offset = "0xD2C150", VA = "0x10D2CD50")]
		public LargeArrayBuilder(bool initialize)
		{
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD2")]
		[Address(RVA = "0xD2CCE0", Offset = "0xD2C0E0", VA = "0x10D2CCE0")]
		public LargeArrayBuilder(int maxCapacity)
		{
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0xD2C740", Offset = "0xD2BB40", VA = "0x10D2C740")]
		public void AddRange(IEnumerable<T> items)
		{
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD4")]
		[Address(RVA = "0xD2CAA0", Offset = "0xD2BEA0", VA = "0x10D2CAA0")]
		public void CopyTo(T[] array, int arrayIndex, int count)
		{
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD5")]
		[Address(RVA = "0xD2CB70", Offset = "0xD2BF70", VA = "0x10D2CB70")]
		public T[] GetBuffer(int index)
		{
			return null;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BD6")]
		[Address(RVA = "0xD2CBF0", Offset = "0xD2BFF0", VA = "0x10D2CBF0")]
		public T[] ToArray()
		{
			return null;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00006588 File Offset: 0x00004788
		[Token(Token = "0x6000BD7")]
		[Address(RVA = "0xD2CCB0", Offset = "0xD2C0B0", VA = "0x10D2CCB0")]
		public bool TryMove(out T[] array)
		{
			return default(bool);
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0xD2C920", Offset = "0xD2BD20", VA = "0x10D2C920")]
		private void AllocateBuffer()
		{
		}

		// Token: 0x0400042C RID: 1068
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042C")]
		private readonly int _maxCapacity;

		// Token: 0x0400042D RID: 1069
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042D")]
		private T[] _first;

		// Token: 0x0400042E RID: 1070
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042E")]
		private ArrayBuilder<T[]> _buffers;

		// Token: 0x0400042F RID: 1071
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400042F")]
		private T[] _current;

		// Token: 0x04000430 RID: 1072
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000430")]
		private int _index;

		// Token: 0x04000431 RID: 1073
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000431")]
		private int _count;
	}
}
