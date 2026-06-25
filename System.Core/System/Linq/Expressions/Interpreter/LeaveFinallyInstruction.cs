using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F0 RID: 240
	[Token(Token = "0x20000F0")]
	internal sealed class LeaveFinallyInstruction : Instruction
	{
		// Token: 0x0600062D RID: 1581 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600062D")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private LeaveFinallyInstruction()
		{
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00003828 File Offset: 0x00001A28
		[Token(Token = "0x17000173")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600062E")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000174")]
		public override string InstructionName
		{
			[Token(Token = "0x600062F")]
			[Address(RVA = "0x6D7470", Offset = "0x6D6870", VA = "0x106D7470", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x00003840 File Offset: 0x00001A40
		[Token(Token = "0x6000630")]
		[Address(RVA = "0x6D73E0", Offset = "0x6D67E0", VA = "0x106D73E0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000631")]
		[Address(RVA = "0x6D7420", Offset = "0x6D6820", VA = "0x106D7420")]
		static LeaveFinallyInstruction()
		{
		}

		// Token: 0x0400020B RID: 523
		[Token(Token = "0x400020B")]
		internal static readonly Instruction Instance;
	}
}
