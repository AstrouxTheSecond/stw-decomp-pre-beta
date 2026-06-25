using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002C7 RID: 711
	[Token(Token = "0x20002C7")]
	internal struct HebrewNumberParsingContext
	{
		// Token: 0x06001967 RID: 6503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001967")]
		[Address(RVA = "0x86C030", Offset = "0x86B430", VA = "0x1086C030")]
		public HebrewNumberParsingContext(int result)
		{
		}

		// Token: 0x04000DD6 RID: 3542
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000DD6")]
		internal HebrewNumber.HS state;

		// Token: 0x04000DD7 RID: 3543
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000DD7")]
		internal int result;
	}
}
