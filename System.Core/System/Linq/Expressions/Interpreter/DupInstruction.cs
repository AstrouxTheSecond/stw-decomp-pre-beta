using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000216 RID: 534
	[Token(Token = "0x2000216")]
	internal sealed class DupInstruction : Instruction
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A53")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private DupInstruction()
		{
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x000059B8 File Offset: 0x00003BB8
		[Token(Token = "0x17000223")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A54")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000224")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A55")]
			[Address(RVA = "0x9B8120", Offset = "0x9B7520", VA = "0x109B8120", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000059D0 File Offset: 0x00003BD0
		[Token(Token = "0x6000A56")]
		[Address(RVA = "0x9B80A0", Offset = "0x9B74A0", VA = "0x109B80A0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A57")]
		[Address(RVA = "0x9B80D0", Offset = "0x9B74D0", VA = "0x109B80D0")]
		static DupInstruction()
		{
		}

		// Token: 0x040003B5 RID: 949
		[Token(Token = "0x40003B5")]
		internal static readonly DupInstruction Instance;
	}
}
