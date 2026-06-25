using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001CB RID: 459
	[Token(Token = "0x20001CB")]
	internal abstract class NegateInstruction : Instruction
	{
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x000051A8 File Offset: 0x000033A8
		[Token(Token = "0x170001FE")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000988")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000989 RID: 2441 RVA: 0x000051C0 File Offset: 0x000033C0
		[Token(Token = "0x170001FF")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000989")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000200")]
		public override string InstructionName
		{
			[Token(Token = "0x600098A")]
			[Address(RVA = "0xA15560", Offset = "0xA14960", VA = "0x10A15560", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600098B")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private NegateInstruction()
		{
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600098C")]
		[Address(RVA = "0xA15390", Offset = "0xA14790", VA = "0x10A15390")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000370 RID: 880
		[Token(Token = "0x4000370")]
		private static Instruction s_Int16;

		// Token: 0x04000371 RID: 881
		[Token(Token = "0x4000371")]
		private static Instruction s_Int32;

		// Token: 0x04000372 RID: 882
		[Token(Token = "0x4000372")]
		private static Instruction s_Int64;

		// Token: 0x04000373 RID: 883
		[Token(Token = "0x4000373")]
		private static Instruction s_Single;

		// Token: 0x04000374 RID: 884
		[Token(Token = "0x4000374")]
		private static Instruction s_Double;

		// Token: 0x020001CC RID: 460
		[Token(Token = "0x20001CC")]
		private sealed class NegateInt16 : NegateInstruction
		{
			// Token: 0x0600098D RID: 2445 RVA: 0x000051D8 File Offset: 0x000033D8
			[Token(Token = "0x600098D")]
			[Address(RVA = "0xA15590", Offset = "0xA14990", VA = "0x10A15590", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600098E RID: 2446 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600098E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateInt16()
			{
			}
		}

		// Token: 0x020001CD RID: 461
		[Token(Token = "0x20001CD")]
		private sealed class NegateInt32 : NegateInstruction
		{
			// Token: 0x0600098F RID: 2447 RVA: 0x000051F0 File Offset: 0x000033F0
			[Token(Token = "0x600098F")]
			[Address(RVA = "0xA15620", Offset = "0xA14A20", VA = "0x10A15620", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000990 RID: 2448 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000990")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateInt32()
			{
			}
		}

		// Token: 0x020001CE RID: 462
		[Token(Token = "0x20001CE")]
		private sealed class NegateInt64 : NegateInstruction
		{
			// Token: 0x06000991 RID: 2449 RVA: 0x00005208 File Offset: 0x00003408
			[Token(Token = "0x6000991")]
			[Address(RVA = "0xA156B0", Offset = "0xA14AB0", VA = "0x10A156B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000992 RID: 2450 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000992")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateInt64()
			{
			}
		}

		// Token: 0x020001CF RID: 463
		[Token(Token = "0x20001CF")]
		private sealed class NegateSingle : NegateInstruction
		{
			// Token: 0x06000993 RID: 2451 RVA: 0x00005220 File Offset: 0x00003420
			[Token(Token = "0x6000993")]
			[Address(RVA = "0xA15760", Offset = "0xA14B60", VA = "0x10A15760", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000994 RID: 2452 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000994")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateSingle()
			{
			}
		}

		// Token: 0x020001D0 RID: 464
		[Token(Token = "0x20001D0")]
		private sealed class NegateDouble : NegateInstruction
		{
			// Token: 0x06000995 RID: 2453 RVA: 0x00005238 File Offset: 0x00003438
			[Token(Token = "0x6000995")]
			[Address(RVA = "0xA152E0", Offset = "0xA146E0", VA = "0x10A152E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000996 RID: 2454 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000996")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NegateDouble()
			{
			}
		}
	}
}
