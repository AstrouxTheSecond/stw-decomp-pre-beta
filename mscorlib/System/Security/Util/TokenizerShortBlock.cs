using System;
using Cpp2IlInjected;

namespace System.Security.Util
{
	// Token: 0x02000390 RID: 912
	[Token(Token = "0x2000390")]
	internal sealed class TokenizerShortBlock
	{
		// Token: 0x06001EA6 RID: 7846 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EA6")]
		[Address(RVA = "0xABCEA0", Offset = "0xABC2A0", VA = "0x10ABCEA0")]
		public TokenizerShortBlock()
		{
		}

		// Token: 0x0400115A RID: 4442
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400115A")]
		internal short[] m_block;

		// Token: 0x0400115B RID: 4443
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400115B")]
		internal TokenizerShortBlock m_next;
	}
}
