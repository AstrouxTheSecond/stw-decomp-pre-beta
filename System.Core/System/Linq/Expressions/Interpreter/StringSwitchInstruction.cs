using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000F9 RID: 249
	[Token(Token = "0x20000F9")]
	internal sealed class StringSwitchInstruction : Instruction
	{
		// Token: 0x06000661 RID: 1633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000661")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		internal StringSwitchInstruction(Dictionary<string, int> cases, StrongBox<int> nullCase)
		{
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000189")]
		public override string InstructionName
		{
			[Token(Token = "0x6000662")]
			[Address(RVA = "0xA1B780", Offset = "0xA1AB80", VA = "0x10A1B780", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00003A38 File Offset: 0x00001C38
		[Token(Token = "0x1700018A")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000663")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x00003A50 File Offset: 0x00001C50
		[Token(Token = "0x6000664")]
		[Address(RVA = "0xA1B6E0", Offset = "0xA1AAE0", VA = "0x10A1B6E0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x0400021D RID: 541
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400021D")]
		private readonly Dictionary<string, int> _cases;

		// Token: 0x0400021E RID: 542
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400021E")]
		private readonly StrongBox<int> _nullCase;
	}
}
