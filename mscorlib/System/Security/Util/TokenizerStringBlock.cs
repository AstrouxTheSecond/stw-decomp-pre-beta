using System;
using Cpp2IlInjected;

namespace System.Security.Util
{
	// Token: 0x02000391 RID: 913
	[Token(Token = "0x2000391")]
	internal sealed class TokenizerStringBlock
	{
		// Token: 0x06001EA7 RID: 7847 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EA7")]
		[Address(RVA = "0xABD470", Offset = "0xABC870", VA = "0x10ABD470")]
		public TokenizerStringBlock()
		{
		}

		// Token: 0x0400115C RID: 4444
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400115C")]
		internal string[] m_block;

		// Token: 0x0400115D RID: 4445
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400115D")]
		internal TokenizerStringBlock m_next;
	}
}
