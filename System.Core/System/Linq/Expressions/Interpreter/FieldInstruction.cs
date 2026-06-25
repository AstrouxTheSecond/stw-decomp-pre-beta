using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000131 RID: 305
	[Token(Token = "0x2000131")]
	internal abstract class FieldInstruction : Instruction
	{
		// Token: 0x060006E2 RID: 1762 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E2")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public FieldInstruction(FieldInfo field)
		{
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E3")]
		[Address(RVA = "0x9BE680", Offset = "0x9BDA80", VA = "0x109BE680", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000252 RID: 594
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000252")]
		protected readonly FieldInfo _field;
	}
}
