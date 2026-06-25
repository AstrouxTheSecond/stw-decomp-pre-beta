using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200018F RID: 399
	[Token(Token = "0x200018F")]
	internal abstract class ByRefUpdater
	{
		// Token: 0x060008C4 RID: 2244 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008C4")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		public ByRefUpdater(int argumentIndex)
		{
		}

		// Token: 0x060008C5 RID: 2245
		[Token(Token = "0x60008C5")]
		[Address(Slot = "4")]
		public abstract void Update(InterpretedFrame frame, object value);

		// Token: 0x060008C6 RID: 2246 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008C6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public virtual void UndefineTemps(InstructionList instructions, LocalVariables locals)
		{
		}

		// Token: 0x04000333 RID: 819
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000333")]
		public readonly int ArgumentIndex;
	}
}
