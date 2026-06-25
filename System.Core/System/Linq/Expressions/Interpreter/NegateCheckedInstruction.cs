using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001D1 RID: 465
	[Token(Token = "0x20001D1")]
	internal abstract class NegateCheckedInstruction : Instruction
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x00005250 File Offset: 0x00003450
		[Token(Token = "0x17000201")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000997")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x00005268 File Offset: 0x00003468
		[Token(Token = "0x17000202")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000998")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000203")]
		public override string InstructionName
		{
			[Token(Token = "0x6000999")]
			[Address(RVA = "0xA14F10", Offset = "0xA14310", VA = "0x10A14F10", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600099A")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private NegateCheckedInstruction()
		{
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600099B")]
		[Address(RVA = "0xA14DD0", Offset = "0xA141D0", VA = "0x10A14DD0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000375 RID: 885
		[Token(Token = "0x4000375")]
		private static Instruction s_Int16;

		// Token: 0x04000376 RID: 886
		[Token(Token = "0x4000376")]
		private static Instruction s_Int32;

		// Token: 0x04000377 RID: 887
		[Token(Token = "0x4000377")]
		private static Instruction s_Int64;

		// Token: 0x020001D2 RID: 466
		[Token(Token = "0x20001D2")]
		private sealed class NegateCheckedInt32 : NegateCheckedInstruction
		{
			// Token: 0x0600099C RID: 2460 RVA: 0x00005280 File Offset: 0x00003480
			[Token(Token = "0x600099C")]
			[Address(RVA = "0xA15090", Offset = "0xA14490", VA = "0x10A15090", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600099D RID: 2461 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600099D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateCheckedInt32()
			{
			}
		}

		// Token: 0x020001D3 RID: 467
		[Token(Token = "0x20001D3")]
		private sealed class NegateCheckedInt16 : NegateCheckedInstruction
		{
			// Token: 0x0600099E RID: 2462 RVA: 0x00005298 File Offset: 0x00003498
			[Token(Token = "0x600099E")]
			[Address(RVA = "0xA14F40", Offset = "0xA14340", VA = "0x10A14F40", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600099F RID: 2463 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600099F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateCheckedInt16()
			{
			}
		}

		// Token: 0x020001D4 RID: 468
		[Token(Token = "0x20001D4")]
		private sealed class NegateCheckedInt64 : NegateCheckedInstruction
		{
			// Token: 0x060009A0 RID: 2464 RVA: 0x000052B0 File Offset: 0x000034B0
			[Token(Token = "0x60009A0")]
			[Address(RVA = "0xA151B0", Offset = "0xA145B0", VA = "0x10A151B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009A1 RID: 2465 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009A1")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateCheckedInt64()
			{
			}
		}
	}
}
