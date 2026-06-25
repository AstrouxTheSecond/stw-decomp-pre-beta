using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x020002F9 RID: 761
	[Token(Token = "0x20002F9")]
	internal class SparselyPopulatedArray<T> where T : class
	{
		// Token: 0x06001B4C RID: 6988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B4C")]
		[Address(RVA = "0xB44B30", Offset = "0xB43F30", VA = "0x10B44B30")]
		internal SparselyPopulatedArray(int initialSize)
		{
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001B4D RID: 6989 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003B6")]
		internal SparselyPopulatedArrayFragment<T> Tail
		{
			[Token(Token = "0x6001B4D")]
			[Address(RVA = "0x950870", Offset = "0x94FC70", VA = "0x10950870")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001B4E RID: 6990 RVA: 0x00012330 File Offset: 0x00010530
		[Token(Token = "0x6001B4E")]
		[Address(RVA = "0xB44940", Offset = "0xB43D40", VA = "0x10B44940")]
		internal SparselyPopulatedArrayAddInfo<T> Add(T element)
		{
			return default(SparselyPopulatedArrayAddInfo<T>);
		}

		// Token: 0x04000F51 RID: 3921
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F51")]
		private SparselyPopulatedArrayFragment<T> m_tail;
	}
}
