using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x02000059 RID: 89
	[Token(Token = "0x2000033")]
	internal class TMP_ObjectPool<T> where T : new()
	{
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00003108 File Offset: 0x00001308
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700008A")]
		public int countAll
		{
			[Token(Token = "0x600026B")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600026C")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x1700008B")]
		public int countActive
		{
			[Token(Token = "0x600026D")]
			[Address(RVA = "0x950F20", Offset = "0x950320", VA = "0x10950F20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00003138 File Offset: 0x00001338
		[Token(Token = "0x1700008C")]
		public int countInactive
		{
			[Token(Token = "0x600026E")]
			[Address(RVA = "0x6F7780", Offset = "0x6F6B80", VA = "0x106F7780")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x950EC0", Offset = "0x9502C0", VA = "0x10950EC0")]
		public TMP_ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
		{
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000270")]
		[Address(RVA = "0x950D30", Offset = "0x950130", VA = "0x10950D30")]
		public T Get()
		{
			return null;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000271")]
		[Address(RVA = "0x950DE0", Offset = "0x9501E0", VA = "0x10950DE0")]
		public void Release(T element)
		{
		}

		// Token: 0x04000208 RID: 520
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019C")]
		private readonly Stack<T> m_Stack;

		// Token: 0x04000209 RID: 521
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019D")]
		private readonly UnityAction<T> m_ActionOnGet;

		// Token: 0x0400020A RID: 522
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019E")]
		private readonly UnityAction<T> m_ActionOnRelease;

		// Token: 0x0400020B RID: 523
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400019F")]
		[CompilerGenerated]
		private int <countAll>k__BackingField;
	}
}
