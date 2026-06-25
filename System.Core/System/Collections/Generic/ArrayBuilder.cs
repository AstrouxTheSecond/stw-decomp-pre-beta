using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x02000266 RID: 614
	[Token(Token = "0x2000266")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal struct ArrayBuilder<T>
	{
		// Token: 0x06000BD9 RID: 3033 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BD9")]
		[Address(RVA = "0xF43BA0", Offset = "0xF42FA0", VA = "0x10F43BA0")]
		public ArrayBuilder(int capacity)
		{
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x000065A0 File Offset: 0x000047A0
		[Token(Token = "0x17000269")]
		public int Capacity
		{
			[Token(Token = "0x6000BDA")]
			[Address(RVA = "0xF43C00", Offset = "0xF43000", VA = "0x10F43C00")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000065B8 File Offset: 0x000047B8
		[Token(Token = "0x1700026A")]
		public int Count
		{
			[Token(Token = "0x6000BDB")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700026B")]
		public T Item
		{
			[Token(Token = "0x6000BDC")]
			[Address(RVA = "0x31E5C0", Offset = "0x31D9C0", VA = "0x1031E5C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDD")]
		[Address(RVA = "0xF438D0", Offset = "0xF42CD0", VA = "0x10F438D0")]
		public void Add(T item)
		{
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000BDE")]
		[Address(RVA = "0xF43AA0", Offset = "0xF42EA0", VA = "0x10F43AA0")]
		public T[] ToArray()
		{
			return null;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BDF")]
		[Address(RVA = "0xF43B60", Offset = "0xF42F60", VA = "0x10F43B60")]
		public void UncheckedAdd(T item)
		{
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000BE0")]
		[Address(RVA = "0xF43980", Offset = "0xF42D80", VA = "0x10F43980")]
		private void EnsureCapacity(int minimum)
		{
		}

		// Token: 0x04000432 RID: 1074
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000432")]
		private T[] _array;

		// Token: 0x04000433 RID: 1075
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000433")]
		private int _count;
	}
}
