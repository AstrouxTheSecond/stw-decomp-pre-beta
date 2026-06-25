using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace Mirror
{
	// Token: 0x0200007D RID: 125
	[Token(Token = "0x200005E")]
	public class Pool<T>
	{
		// Token: 0x060003BA RID: 954 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x873870", Offset = "0x872C70", VA = "0x10873870")]
		public Pool(Func<T> objectGenerator, int initialCapacity)
		{
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x873840", Offset = "0x872C40", VA = "0x10873840")]
		[Obsolete]
		public T Take()
		{
			return null;
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x243820", Offset = "0x242C20", VA = "0x10243820")]
		public T Get()
		{
			return null;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x6F3650", Offset = "0x6F2A50", VA = "0x106F3650")]
		public void Return(T item)
		{
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060003BE RID: 958 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x17000062")]
		public int Count
		{
			[Token(Token = "0x6000377")]
			[Address(RVA = "0x873920", Offset = "0x872D20", VA = "0x10873920")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000110")]
		private readonly Stack<T> objects;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000111")]
		private readonly Func<T> objectGenerator;
	}
}
