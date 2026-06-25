using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	// Token: 0x02000078 RID: 120
	[Token(Token = "0x200003D")]
	internal class ObjectPool<T> where T : new()
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00003E40 File Offset: 0x00002040
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700013A")]
		public int countAll
		{
			[Token(Token = "0x600046E")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x600046F")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00003E58 File Offset: 0x00002058
		[Token(Token = "0x1700013B")]
		public int countActive
		{
			[Token(Token = "0x6000470")]
			[Address(RVA = "0x950F20", Offset = "0x950320", VA = "0x10950F20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00003E70 File Offset: 0x00002070
		[Token(Token = "0x1700013C")]
		public int countInactive
		{
			[Token(Token = "0x6000471")]
			[Address(RVA = "0x6F7780", Offset = "0x6F6B80", VA = "0x106F7780")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000472")]
		[Address(RVA = "0x950EC0", Offset = "0x9502C0", VA = "0x10950EC0")]
		public ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
		{
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x950D30", Offset = "0x950130", VA = "0x10950D30")]
		public T Get()
		{
			return null;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000474")]
		[Address(RVA = "0xFA0B40", Offset = "0xF9FF40", VA = "0x10FA0B40")]
		public void Release(T element)
		{
		}

		// Token: 0x0400024D RID: 589
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000174")]
		private readonly Stack<T> m_Stack;

		// Token: 0x0400024E RID: 590
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000175")]
		private readonly UnityAction<T> m_ActionOnGet;

		// Token: 0x0400024F RID: 591
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000176")]
		private readonly UnityAction<T> m_ActionOnRelease;

		// Token: 0x04000250 RID: 592
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000177")]
		[CompilerGenerated]
		private int <countAll>k__BackingField;
	}
}
