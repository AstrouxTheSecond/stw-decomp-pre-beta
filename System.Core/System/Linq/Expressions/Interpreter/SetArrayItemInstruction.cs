using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000DE RID: 222
	[Token(Token = "0x20000DE")]
	internal sealed class SetArrayItemInstruction : Instruction
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private SetArrayItemInstruction()
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x1700014C")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005C9")]
			[Address(RVA = "0x212720", Offset = "0x211B20", VA = "0x10212720", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014D")]
		public override string InstructionName
		{
			[Token(Token = "0x60005CA")]
			[Address(RVA = "0xA1B3C0", Offset = "0xA1A7C0", VA = "0x10A1B3C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x60005CB")]
		[Address(RVA = "0xA1B2D0", Offset = "0xA1A6D0", VA = "0x10A1B2D0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005CC")]
		[Address(RVA = "0xA1B370", Offset = "0xA1A770", VA = "0x10A1B370")]
		static SetArrayItemInstruction()
		{
		}

		// Token: 0x040001EE RID: 494
		[Token(Token = "0x40001EE")]
		internal static readonly SetArrayItemInstruction Instance;
	}
}
