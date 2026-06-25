using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200022A RID: 554
	[Token(Token = "0x200022A")]
	internal sealed class TypeEqualsInstruction : Instruction
	{
		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00005C70 File Offset: 0x00003E70
		[Token(Token = "0x17000234")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A8F")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00005C88 File Offset: 0x00003E88
		[Token(Token = "0x17000235")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A90")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000236")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A91")]
			[Address(RVA = "0xA1E240", Offset = "0xA1D640", VA = "0x10A1E240", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A92")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private TypeEqualsInstruction()
		{
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00005CA0 File Offset: 0x00003EA0
		[Token(Token = "0x6000A93")]
		[Address(RVA = "0xA1E190", Offset = "0xA1D590", VA = "0x10A1E190", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0xA1E1F0", Offset = "0xA1D5F0", VA = "0x10A1E1F0")]
		static TypeEqualsInstruction()
		{
		}

		// Token: 0x040003C7 RID: 967
		[Token(Token = "0x40003C7")]
		public static readonly TypeEqualsInstruction Instance;
	}
}
