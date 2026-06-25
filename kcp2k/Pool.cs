using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace kcp2k
{
	// Token: 0x02000014 RID: 20
	[Token(Token = "0x200000F")]
	public class Pool<T>
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005A")]
		[Address(RVA = "0xFA3560", Offset = "0xFA2960", VA = "0x10FA3560")]
		public Pool(Func<T> objectGenerator, Action<T> objectResetter, int initialCapacity)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600005B")]
		[Address(RVA = "0xFA34F0", Offset = "0xFA28F0", VA = "0x10FA34F0")]
		public T Take()
		{
			return null;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005C")]
		[Address(RVA = "0xFA34A0", Offset = "0xFA28A0", VA = "0x10FA34A0")]
		public void Return(T item)
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005D")]
		[Address(RVA = "0xFA3470", Offset = "0xFA2870", VA = "0x10FA3470")]
		public void Clear()
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000224C File Offset: 0x0000044C
		[Token(Token = "0x17000008")]
		public int Count
		{
			[Token(Token = "0x600005E")]
			[Address(RVA = "0xFA3610", Offset = "0xFA2A10", VA = "0x10FA3610")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000095 RID: 149
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000087")]
		private readonly Stack<T> objects;

		// Token: 0x04000096 RID: 150
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000088")]
		private readonly Func<T> objectGenerator;

		// Token: 0x04000097 RID: 151
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000089")]
		private readonly Action<T> objectResetter;
	}
}
