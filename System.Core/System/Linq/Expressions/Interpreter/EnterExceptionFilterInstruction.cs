using System;
using System.Diagnostics.CodeAnalysis;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F3 RID: 243
	[Token(Token = "0x20000F3")]
	internal sealed class EnterExceptionFilterInstruction : Instruction
	{
		// Token: 0x0600063E RID: 1598 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600063E")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private EnterExceptionFilterInstruction()
		{
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017A")]
		public override string InstructionName
		{
			[Token(Token = "0x600063F")]
			[Address(RVA = "0x9B81A0", Offset = "0x9B75A0", VA = "0x109B81A0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x000038D0 File Offset: 0x00001AD0
		[Token(Token = "0x1700017B")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000640")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x000038E8 File Offset: 0x00001AE8
		[Token(Token = "0x6000641")]
		[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "8")]
		[ExcludeFromCodeCoverage]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000642")]
		[Address(RVA = "0x9B8150", Offset = "0x9B7550", VA = "0x109B8150")]
		static EnterExceptionFilterInstruction()
		{
		}

		// Token: 0x0400020E RID: 526
		[Token(Token = "0x400020E")]
		internal static readonly EnterExceptionFilterInstruction Instance;
	}
}
