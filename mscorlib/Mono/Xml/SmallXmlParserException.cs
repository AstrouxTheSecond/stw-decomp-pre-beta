using System;
using Cpp2IlInjected;

namespace Mono.Xml
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	internal class SmallXmlParserException : SystemException
	{
		// Token: 0x06000071 RID: 113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000071")]
		[Address(RVA = "0x92FC20", Offset = "0x92F020", VA = "0x1092FC20")]
		public SmallXmlParserException(string msg, int line, int column)
		{
		}

		// Token: 0x0400004B RID: 75
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400004B")]
		private int line;

		// Token: 0x0400004C RID: 76
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400004C")]
		private int column;
	}
}
