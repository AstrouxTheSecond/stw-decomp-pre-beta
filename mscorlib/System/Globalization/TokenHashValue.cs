using System;
using Cpp2IlInjected;

namespace System.Globalization
{
	// Token: 0x020002BD RID: 701
	[Token(Token = "0x20002BD")]
	internal class TokenHashValue
	{
		// Token: 0x06001926 RID: 6438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001926")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		internal TokenHashValue(string tokenString, TokenType tokenType, int tokenValue)
		{
		}

		// Token: 0x04000D83 RID: 3459
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D83")]
		internal string tokenString;

		// Token: 0x04000D84 RID: 3460
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000D84")]
		internal TokenType tokenType;

		// Token: 0x04000D85 RID: 3461
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D85")]
		internal int tokenValue;
	}
}
