using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	// Token: 0x020003FD RID: 1021
	[Token(Token = "0x20003FD")]
	[Serializable]
	internal class LongList
	{
		// Token: 0x06002140 RID: 8512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002140")]
		[Address(RVA = "0x349F10", Offset = "0x349310", VA = "0x10349F10")]
		internal LongList()
		{
		}

		// Token: 0x06002141 RID: 8513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002141")]
		[Address(RVA = "0x349F70", Offset = "0x349370", VA = "0x10349F70")]
		internal LongList(int startingSize)
		{
		}

		// Token: 0x06002142 RID: 8514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002142")]
		[Address(RVA = "0x349CF0", Offset = "0x3490F0", VA = "0x10349CF0")]
		internal void Add(long value)
		{
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x000143B8 File Offset: 0x000125B8
		[Token(Token = "0x17000484")]
		internal int Count
		{
			[Token(Token = "0x6002143")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002144")]
		[Address(RVA = "0x349F00", Offset = "0x349300", VA = "0x10349F00")]
		internal void StartEnumeration()
		{
		}

		// Token: 0x06002145 RID: 8517 RVA: 0x000143D0 File Offset: 0x000125D0
		[Token(Token = "0x6002145")]
		[Address(RVA = "0x349E10", Offset = "0x349210", VA = "0x10349E10")]
		internal bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000143E8 File Offset: 0x000125E8
		[Token(Token = "0x17000485")]
		internal long Current
		{
			[Token(Token = "0x6002146")]
			[Address(RVA = "0x349FD0", Offset = "0x3493D0", VA = "0x10349FD0")]
			get
			{
				return 0L;
			}
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x00014400 File Offset: 0x00012600
		[Token(Token = "0x6002147")]
		[Address(RVA = "0x349E80", Offset = "0x349280", VA = "0x10349E80")]
		internal bool RemoveElement(long value)
		{
			return default(bool);
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002148")]
		[Address(RVA = "0x349DA0", Offset = "0x3491A0", VA = "0x10349DA0")]
		private void EnlargeArray()
		{
		}

		// Token: 0x040012AC RID: 4780
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40012AC")]
		private long[] m_values;

		// Token: 0x040012AD RID: 4781
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40012AD")]
		private int m_count;

		// Token: 0x040012AE RID: 4782
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40012AE")]
		private int m_totalItems;

		// Token: 0x040012AF RID: 4783
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40012AF")]
		private int m_currentItem;
	}
}
