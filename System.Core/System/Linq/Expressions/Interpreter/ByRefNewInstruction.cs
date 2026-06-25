using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001D6 RID: 470
	[Token(Token = "0x20001D6")]
	internal class ByRefNewInstruction : NewInstruction
	{
		// Token: 0x060009A9 RID: 2473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A9")]
		[Address(RVA = "0x9B4AA0", Offset = "0x9B3EA0", VA = "0x109B4AA0")]
		internal ByRefNewInstruction(ConstructorInfo target, int argumentCount, ByRefUpdater[] byrefArgs)
		{
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000207")]
		public override string InstructionName
		{
			[Token(Token = "0x60009AA")]
			[Address(RVA = "0x9B4AD0", Offset = "0x9B3ED0", VA = "0x109B4AD0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x00005310 File Offset: 0x00003510
		[Token(Token = "0x60009AB")]
		[Address(RVA = "0x9B4860", Offset = "0x9B3C60", VA = "0x109B4860", Slot = "8")]
		public sealed override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0400037A RID: 890
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400037A")]
		private readonly ByRefUpdater[] _byrefArgs;
	}
}
