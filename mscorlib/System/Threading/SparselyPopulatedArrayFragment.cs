using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x020002FB RID: 763
	[Token(Token = "0x20002FB")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class SparselyPopulatedArrayFragment<T> where T : class
	{
		// Token: 0x06001B52 RID: 6994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B52")]
		[Address(RVA = "0x95D180", Offset = "0x95C580", VA = "0x1095D180")]
		internal SparselyPopulatedArrayFragment(int size)
		{
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B53")]
		[Address(RVA = "0xB44890", Offset = "0xB43C90", VA = "0x10B44890")]
		internal SparselyPopulatedArrayFragment(int size, SparselyPopulatedArrayFragment<T> prev)
		{
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003B9")]
		internal T Item
		{
			[Token(Token = "0x6001B54")]
			[Address(RVA = "0xB44900", Offset = "0xB43D00", VA = "0x10B44900")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x00012360 File Offset: 0x00010560
		[Token(Token = "0x170003BA")]
		internal int Length
		{
			[Token(Token = "0x6001B55")]
			[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003BB")]
		internal SparselyPopulatedArrayFragment<T> Prev
		{
			[Token(Token = "0x6001B56")]
			[Address(RVA = "0x883630", Offset = "0x882A30", VA = "0x10883630")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001B57")]
		[Address(RVA = "0xB44820", Offset = "0xB43C20", VA = "0x10B44820")]
		internal T SafeAtomicRemove(int index, T expectedElement)
		{
			return null;
		}

		// Token: 0x04000F54 RID: 3924
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F54")]
		internal readonly T[] m_elements;

		// Token: 0x04000F55 RID: 3925
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F55")]
		internal int m_freeCount;

		// Token: 0x04000F56 RID: 3926
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F56")]
		internal SparselyPopulatedArrayFragment<T> m_next;

		// Token: 0x04000F57 RID: 3927
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F57")]
		internal SparselyPopulatedArrayFragment<T> m_prev;
	}
}
