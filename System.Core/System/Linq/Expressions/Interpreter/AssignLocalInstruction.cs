using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200019E RID: 414
	[Token(Token = "0x200019E")]
	internal sealed class AssignLocalInstruction : LocalAccessInstruction, IBoxableInstruction
	{
		// Token: 0x060008F9 RID: 2297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60008F9")]
		[Address(RVA = "0x6D0FF0", Offset = "0x6D03F0", VA = "0x106D0FF0")]
		internal AssignLocalInstruction(int index)
		{
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[Token(Token = "0x170001D4")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60008FA")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00004BD8 File Offset: 0x00002DD8
		[Token(Token = "0x170001D5")]
		public override int ProducedStack
		{
			[Token(Token = "0x60008FB")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D6")]
		public override string InstructionName
		{
			[Token(Token = "0x60008FC")]
			[Address(RVA = "0x9B3AA0", Offset = "0x9B2EA0", VA = "0x109B3AA0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00004BF0 File Offset: 0x00002DF0
		[Token(Token = "0x60008FD")]
		[Address(RVA = "0x9B3A30", Offset = "0x9B2E30", VA = "0x109B3A30", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60008FE")]
		[Address(RVA = "0x9B39D0", Offset = "0x9B2DD0", VA = "0x109B39D0", Slot = "10")]
		public Instruction BoxIfIndexMatches(int index)
		{
			return null;
		}
	}
}
