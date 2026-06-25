using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001C4 RID: 452
	[Token(Token = "0x20001C4")]
	internal abstract class MulOvfInstruction : Instruction
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x000050E8 File Offset: 0x000032E8
		[Token(Token = "0x170001FB")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000977")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x00005100 File Offset: 0x00003300
		[Token(Token = "0x170001FC")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000978")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FD")]
		public override string InstructionName
		{
			[Token(Token = "0x6000979")]
			[Address(RVA = "0xA13AB0", Offset = "0xA12EB0", VA = "0x10A13AB0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600097A")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private MulOvfInstruction()
		{
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600097B")]
		[Address(RVA = "0xA138C0", Offset = "0xA12CC0", VA = "0x10A138C0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x0400036A RID: 874
		[Token(Token = "0x400036A")]
		private static Instruction s_Int16;

		// Token: 0x0400036B RID: 875
		[Token(Token = "0x400036B")]
		private static Instruction s_Int32;

		// Token: 0x0400036C RID: 876
		[Token(Token = "0x400036C")]
		private static Instruction s_Int64;

		// Token: 0x0400036D RID: 877
		[Token(Token = "0x400036D")]
		private static Instruction s_UInt16;

		// Token: 0x0400036E RID: 878
		[Token(Token = "0x400036E")]
		private static Instruction s_UInt32;

		// Token: 0x0400036F RID: 879
		[Token(Token = "0x400036F")]
		private static Instruction s_UInt64;

		// Token: 0x020001C5 RID: 453
		[Token(Token = "0x20001C5")]
		private sealed class MulOvfInt16 : MulOvfInstruction
		{
			// Token: 0x0600097C RID: 2428 RVA: 0x00005118 File Offset: 0x00003318
			[Token(Token = "0x600097C")]
			[Address(RVA = "0xA13AE0", Offset = "0xA12EE0", VA = "0x10A13AE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600097D RID: 2429 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600097D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulOvfInt16()
			{
			}
		}

		// Token: 0x020001C6 RID: 454
		[Token(Token = "0x20001C6")]
		private sealed class MulOvfInt32 : MulOvfInstruction
		{
			// Token: 0x0600097E RID: 2430 RVA: 0x00005130 File Offset: 0x00003330
			[Token(Token = "0x600097E")]
			[Address(RVA = "0xA13D70", Offset = "0xA13170", VA = "0x10A13D70", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600097F RID: 2431 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600097F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulOvfInt32()
			{
			}
		}

		// Token: 0x020001C7 RID: 455
		[Token(Token = "0x20001C7")]
		private sealed class MulOvfInt64 : MulOvfInstruction
		{
			// Token: 0x06000980 RID: 2432 RVA: 0x00005148 File Offset: 0x00003348
			[Token(Token = "0x6000980")]
			[Address(RVA = "0xA13F90", Offset = "0xA13390", VA = "0x10A13F90", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000981 RID: 2433 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000981")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulOvfInt64()
			{
			}
		}

		// Token: 0x020001C8 RID: 456
		[Token(Token = "0x20001C8")]
		private sealed class MulOvfUInt16 : MulOvfInstruction
		{
			// Token: 0x06000982 RID: 2434 RVA: 0x00005160 File Offset: 0x00003360
			[Token(Token = "0x6000982")]
			[Address(RVA = "0xA141F0", Offset = "0xA135F0", VA = "0x10A141F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000983 RID: 2435 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000983")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulOvfUInt16()
			{
			}
		}

		// Token: 0x020001C9 RID: 457
		[Token(Token = "0x20001C9")]
		private sealed class MulOvfUInt32 : MulOvfInstruction
		{
			// Token: 0x06000984 RID: 2436 RVA: 0x00005178 File Offset: 0x00003378
			[Token(Token = "0x6000984")]
			[Address(RVA = "0xA14470", Offset = "0xA13870", VA = "0x10A14470", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000985 RID: 2437 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000985")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulOvfUInt32()
			{
			}
		}

		// Token: 0x020001CA RID: 458
		[Token(Token = "0x20001CA")]
		private sealed class MulOvfUInt64 : MulOvfInstruction
		{
			// Token: 0x06000986 RID: 2438 RVA: 0x00005190 File Offset: 0x00003390
			[Token(Token = "0x6000986")]
			[Address(RVA = "0xA14640", Offset = "0xA13A40", VA = "0x10A14640", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000987 RID: 2439 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000987")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulOvfUInt64()
			{
			}
		}
	}
}
