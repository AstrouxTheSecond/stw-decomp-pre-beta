using System;
using Cpp2IlInjected;

namespace TMPro
{
	// Token: 0x02000088 RID: 136
	[Token(Token = "0x2000059")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x17560", Offset = "0x16960")]
	public struct TMP_TextProcessingStack<T>
	{
		// Token: 0x06000516 RID: 1302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0x952BA0", Offset = "0x951FA0", VA = "0x10952BA0")]
		public TMP_TextProcessingStack(T[] stack)
		{
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x952C60", Offset = "0x952060", VA = "0x10952C60")]
		public TMP_TextProcessingStack(int capacity)
		{
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0x952A70", Offset = "0x951E70", VA = "0x10952A70")]
		public TMP_TextProcessingStack(int capacity, int rolloverSize)
		{
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00004248 File Offset: 0x00002448
		[Token(Token = "0x17000139")]
		public int Count
		{
			[Token(Token = "0x60004A7")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700013A")]
		public T current
		{
			[Token(Token = "0x60004A8")]
			[Address(RVA = "0x951220", Offset = "0x950620", VA = "0x10951220")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00004260 File Offset: 0x00002460
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013B")]
		public int rolloverSize
		{
			[Token(Token = "0x60004A9")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60004AA")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x952320", Offset = "0x951720", VA = "0x10952320")]
		internal static void SetDefault(TMP_TextProcessingStack<T>[] stack, T item)
		{
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0x9510E0", Offset = "0x9504E0", VA = "0x109510E0")]
		public void Clear()
		{
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0x9521A0", Offset = "0x9515A0", VA = "0x109521A0")]
		public void SetDefault(T item)
		{
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0x950F70", Offset = "0x950370", VA = "0x10950F70")]
		public void Add(T item)
		{
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0x951F90", Offset = "0x951390", VA = "0x10951F90")]
		public T Remove()
		{
			return null;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B0")]
		[Address(RVA = "0x951AB0", Offset = "0x950EB0", VA = "0x10951AB0")]
		public void Push(T item)
		{
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0x951610", Offset = "0x950A10", VA = "0x10951610")]
		public T Pop()
		{
			return null;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0x951450", Offset = "0x950850", VA = "0x10951450")]
		public T Peek()
		{
			return null;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0x951220", Offset = "0x950620", VA = "0x10951220")]
		public T CurrentItem()
		{
			return null;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004B4")]
		[Address(RVA = "0x951910", Offset = "0x950D10", VA = "0x10951910")]
		public T PreviousItem()
		{
			return null;
		}

		// Token: 0x040004ED RID: 1261
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045A")]
		public T[] itemStack;

		// Token: 0x040004EE RID: 1262
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045B")]
		public int index;

		// Token: 0x040004EF RID: 1263
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045C")]
		private T m_DefaultItem;

		// Token: 0x040004F0 RID: 1264
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045D")]
		private int m_Capacity;

		// Token: 0x040004F1 RID: 1265
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045E")]
		private int m_RolloverSize;

		// Token: 0x040004F2 RID: 1266
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400045F")]
		private int m_Count;

		// Token: 0x040004F3 RID: 1267
		[Token(Token = "0x4000460")]
		private const int k_DefaultCapacity = 4;
	}
}
