using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000DD RID: 221
	[Token(Token = "0x20000DD")]
	internal sealed class GetArrayItemInstruction : Instruction
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005C2")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private GetArrayItemInstruction()
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00003450 File Offset: 0x00001650
		[Token(Token = "0x17000149")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60005C3")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x1700014A")]
		public override int ProducedStack
		{
			[Token(Token = "0x60005C4")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014B")]
		public override string InstructionName
		{
			[Token(Token = "0x60005C5")]
			[Address(RVA = "0x9BE950", Offset = "0x9BDD50", VA = "0x109BE950", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00003480 File Offset: 0x00001680
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x9BE860", Offset = "0x9BDC60", VA = "0x109BE860", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x9BE900", Offset = "0x9BDD00", VA = "0x109BE900")]
		static GetArrayItemInstruction()
		{
		}

		// Token: 0x040001ED RID: 493
		[Token(Token = "0x40001ED")]
		internal static readonly GetArrayItemInstruction Instance;
	}
}
