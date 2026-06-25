using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000049 RID: 73
	[Token(Token = "0x2000049")]
	internal abstract class IncrementalReadDecoder
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000214 RID: 532
		[Token(Token = "0x1700008F")]
		internal abstract bool IsFull { [Token(Token = "0x6000214")] [Address(Slot = "4")] get; }

		// Token: 0x06000215 RID: 533
		[Token(Token = "0x6000215")]
		[Address(Slot = "5")]
		internal abstract int Decode(char[] chars, int startPos, int len);

		// Token: 0x06000216 RID: 534 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected IncrementalReadDecoder()
		{
		}
	}
}
