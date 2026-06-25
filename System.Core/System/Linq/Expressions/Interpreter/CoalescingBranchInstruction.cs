using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020000E9 RID: 233
	[Token(Token = "0x20000E9")]
	internal sealed class CoalescingBranchInstruction : OffsetInstruction
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000161")]
		public override Instruction[] Cache
		{
			[Token(Token = "0x6000602")]
			[Address(RVA = "0x9B5FF0", Offset = "0x9B53F0", VA = "0x109B5FF0", Slot = "10")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000162")]
		public override string InstructionName
		{
			[Token(Token = "0x6000603")]
			[Address(RVA = "0x9B6050", Offset = "0x9B5450", VA = "0x109B6050", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00003690 File Offset: 0x00001890
		[Token(Token = "0x17000163")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000604")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x000036A8 File Offset: 0x000018A8
		[Token(Token = "0x17000164")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000605")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000036C0 File Offset: 0x000018C0
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x9B5FC0", Offset = "0x9B53C0", VA = "0x109B5FC0", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x9B3C00", Offset = "0x9B3000", VA = "0x109B3C00")]
		public CoalescingBranchInstruction()
		{
		}

		// Token: 0x040001FE RID: 510
		[Token(Token = "0x40001FE")]
		private static Instruction[] s_cache;
	}
}
