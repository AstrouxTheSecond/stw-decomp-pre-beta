using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000EA RID: 234
	[Token(Token = "0x20000EA")]
	internal class BranchInstruction : OffsetInstruction
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000165")]
		public override Instruction[] Cache
		{
			[Token(Token = "0x6000608")]
			[Address(RVA = "0x9B3CF0", Offset = "0x9B30F0", VA = "0x109B3CF0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x9B3CA0", Offset = "0x9B30A0", VA = "0x109B3CA0")]
		internal BranchInstruction()
		{
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x9B3CC0", Offset = "0x9B30C0", VA = "0x109B3CC0")]
		public BranchInstruction(bool hasResult, bool hasValue)
		{
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000166")]
		public override string InstructionName
		{
			[Token(Token = "0x600060B")]
			[Address(RVA = "0x9B3F30", Offset = "0x9B3330", VA = "0x109B3F30", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x17000167")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600060C")]
			[Address(RVA = "0x9B3F20", Offset = "0x9B3320", VA = "0x109B3F20", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x17000168")]
		public override int ProducedStack
		{
			[Token(Token = "0x600060D")]
			[Address(RVA = "0x6D72F0", Offset = "0x6D66F0", VA = "0x106D72F0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040001FF RID: 511
		[Token(Token = "0x40001FF")]
		private static Instruction[][][] s_caches;

		// Token: 0x04000200 RID: 512
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000200")]
		internal readonly bool _hasResult;

		// Token: 0x04000201 RID: 513
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000201")]
		internal readonly bool _hasValue;
	}
}
