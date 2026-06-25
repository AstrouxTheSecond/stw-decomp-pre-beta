using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000199 RID: 409
	[Token(Token = "0x2000199")]
	internal abstract class LocalAccessInstruction : Instruction
	{
		// Token: 0x060008E7 RID: 2279 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008E7")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		protected LocalAccessInstruction(int index)
		{
		}

		// Token: 0x04000346 RID: 838
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000346")]
		internal readonly int _index;
	}
}
