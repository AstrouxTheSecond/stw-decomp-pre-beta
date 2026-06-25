using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x020002FA RID: 762
	[Token(Token = "0x20002FA")]
	internal struct SparselyPopulatedArrayAddInfo<T> where T : class
	{
		// Token: 0x06001B4F RID: 6991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B4F")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		internal SparselyPopulatedArrayAddInfo(SparselyPopulatedArrayFragment<T> source, int index)
		{
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170003B7")]
		internal SparselyPopulatedArrayFragment<T> Source
		{
			[Token(Token = "0x6001B50")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001B51 RID: 6993 RVA: 0x00012348 File Offset: 0x00010548
		[Token(Token = "0x170003B8")]
		internal int Index
		{
			[Token(Token = "0x6001B51")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000F52 RID: 3922
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F52")]
		private SparselyPopulatedArrayFragment<T> m_source;

		// Token: 0x04000F53 RID: 3923
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F53")]
		private int m_index;
	}
}
