using System;
using Cpp2IlInjected;

namespace System.Threading
{
	// Token: 0x020002F7 RID: 759
	[Token(Token = "0x20002F7")]
	internal struct CancellationCallbackCoreWorkArguments
	{
		// Token: 0x06001B48 RID: 6984 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001B48")]
		[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
		public CancellationCallbackCoreWorkArguments(SparselyPopulatedArrayFragment<CancellationCallbackInfo> currArrayFragment, int currArrayIndex)
		{
		}

		// Token: 0x04000F49 RID: 3913
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000F49")]
		internal SparselyPopulatedArrayFragment<CancellationCallbackInfo> m_currArrayFragment;

		// Token: 0x04000F4A RID: 3914
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000F4A")]
		internal int m_currArrayIndex;
	}
}
