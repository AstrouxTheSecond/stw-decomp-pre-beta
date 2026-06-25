using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000016 RID: 22
	[Token(Token = "0x2000016")]
	internal class ObjectPool<T> where T : new()
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000022F8 File Offset: 0x000004F8
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		public int maxSize
		{
			[Token(Token = "0x6000054")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000055")]
			[Address(RVA = "0xFA0C90", Offset = "0xFA0090", VA = "0x10FA0C90")]
			set
			{
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000056")]
		[Address(RVA = "0xFA0C20", Offset = "0xFA0020", VA = "0x10FA0C20")]
		public ObjectPool(int maxSize = 100)
		{
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x6000057")]
		[Address(RVA = "0x873920", Offset = "0x872D20", VA = "0x10873920")]
		public int Size()
		{
			return 0;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x6000058")]
		[Address(RVA = "0xFA09F0", Offset = "0xF9FDF0", VA = "0x10FA09F0")]
		public T Get()
		{
			return null;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000059")]
		[Address(RVA = "0xFA0A50", Offset = "0xF9FE50", VA = "0x10FA0A50")]
		public void Release(T element)
		{
		}

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003E")]
		private readonly Stack<T> m_Stack;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003F")]
		private int m_MaxSize;
	}
}
