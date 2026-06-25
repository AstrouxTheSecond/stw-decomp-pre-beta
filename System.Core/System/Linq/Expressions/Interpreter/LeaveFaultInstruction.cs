using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F2 RID: 242
	[Token(Token = "0x20000F2")]
	internal sealed class LeaveFaultInstruction : Instruction
	{
		// Token: 0x06000638 RID: 1592 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000638")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private LeaveFaultInstruction()
		{
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00003888 File Offset: 0x00001A88
		[Token(Token = "0x17000177")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000639")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000038A0 File Offset: 0x00001AA0
		[Token(Token = "0x17000178")]
		public override int ConsumedContinuations
		{
			[Token(Token = "0x600063A")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "6")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000179")]
		public override string InstructionName
		{
			[Token(Token = "0x600063B")]
			[Address(RVA = "0x6D73B0", Offset = "0x6D67B0", VA = "0x106D73B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x000038B8 File Offset: 0x00001AB8
		[Token(Token = "0x600063C")]
		[Address(RVA = "0x6D7330", Offset = "0x6D6730", VA = "0x106D7330", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600063D")]
		[Address(RVA = "0x6D7360", Offset = "0x6D6760", VA = "0x106D7360")]
		static LeaveFaultInstruction()
		{
		}

		// Token: 0x0400020D RID: 525
		[Token(Token = "0x400020D")]
		internal static readonly Instruction Instance;
	}
}
