using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001B2 RID: 434
	[Token(Token = "0x20001B2")]
	internal abstract class ModuloInstruction : Instruction
	{
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00004F08 File Offset: 0x00003108
		[Token(Token = "0x170001F5")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600094D")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00004F20 File Offset: 0x00003120
		[Token(Token = "0x170001F6")]
		public override int ProducedStack
		{
			[Token(Token = "0x600094E")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001F7")]
		public override string InstructionName
		{
			[Token(Token = "0x600094F")]
			[Address(RVA = "0xA12690", Offset = "0xA11A90", VA = "0x10A12690", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000950")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private ModuloInstruction()
		{
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000951")]
		[Address(RVA = "0xA12410", Offset = "0xA11810", VA = "0x10A12410")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x0400035A RID: 858
		[Token(Token = "0x400035A")]
		private static Instruction s_Int16;

		// Token: 0x0400035B RID: 859
		[Token(Token = "0x400035B")]
		private static Instruction s_Int32;

		// Token: 0x0400035C RID: 860
		[Token(Token = "0x400035C")]
		private static Instruction s_Int64;

		// Token: 0x0400035D RID: 861
		[Token(Token = "0x400035D")]
		private static Instruction s_UInt16;

		// Token: 0x0400035E RID: 862
		[Token(Token = "0x400035E")]
		private static Instruction s_UInt32;

		// Token: 0x0400035F RID: 863
		[Token(Token = "0x400035F")]
		private static Instruction s_UInt64;

		// Token: 0x04000360 RID: 864
		[Token(Token = "0x4000360")]
		private static Instruction s_Single;

		// Token: 0x04000361 RID: 865
		[Token(Token = "0x4000361")]
		private static Instruction s_Double;

		// Token: 0x020001B3 RID: 435
		[Token(Token = "0x20001B3")]
		private sealed class ModuloInt16 : ModuloInstruction
		{
			// Token: 0x06000952 RID: 2386 RVA: 0x00004F38 File Offset: 0x00003138
			[Token(Token = "0x6000952")]
			[Address(RVA = "0xA126C0", Offset = "0xA11AC0", VA = "0x10A126C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000953 RID: 2387 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000953")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloInt16()
			{
			}
		}

		// Token: 0x020001B4 RID: 436
		[Token(Token = "0x20001B4")]
		private sealed class ModuloInt32 : ModuloInstruction
		{
			// Token: 0x06000954 RID: 2388 RVA: 0x00004F50 File Offset: 0x00003150
			[Token(Token = "0x6000954")]
			[Address(RVA = "0xA12820", Offset = "0xA11C20", VA = "0x10A12820", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000955 RID: 2389 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000955")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloInt32()
			{
			}
		}

		// Token: 0x020001B5 RID: 437
		[Token(Token = "0x20001B5")]
		private sealed class ModuloInt64 : ModuloInstruction
		{
			// Token: 0x06000956 RID: 2390 RVA: 0x00004F68 File Offset: 0x00003168
			[Token(Token = "0x6000956")]
			[Address(RVA = "0xA12970", Offset = "0xA11D70", VA = "0x10A12970", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000957 RID: 2391 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000957")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloInt64()
			{
			}
		}

		// Token: 0x020001B6 RID: 438
		[Token(Token = "0x20001B6")]
		private sealed class ModuloUInt16 : ModuloInstruction
		{
			// Token: 0x06000958 RID: 2392 RVA: 0x00004F80 File Offset: 0x00003180
			[Token(Token = "0x6000958")]
			[Address(RVA = "0xA12C60", Offset = "0xA12060", VA = "0x10A12C60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000959 RID: 2393 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000959")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloUInt16()
			{
			}
		}

		// Token: 0x020001B7 RID: 439
		[Token(Token = "0x20001B7")]
		private sealed class ModuloUInt32 : ModuloInstruction
		{
			// Token: 0x0600095A RID: 2394 RVA: 0x00004F98 File Offset: 0x00003198
			[Token(Token = "0x600095A")]
			[Address(RVA = "0xA12DC0", Offset = "0xA121C0", VA = "0x10A12DC0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600095B RID: 2395 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600095B")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloUInt32()
			{
			}
		}

		// Token: 0x020001B8 RID: 440
		[Token(Token = "0x20001B8")]
		private sealed class ModuloUInt64 : ModuloInstruction
		{
			// Token: 0x0600095C RID: 2396 RVA: 0x00004FB0 File Offset: 0x000031B0
			[Token(Token = "0x600095C")]
			[Address(RVA = "0xA12F20", Offset = "0xA12320", VA = "0x10A12F20", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600095D RID: 2397 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600095D")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloUInt64()
			{
			}
		}

		// Token: 0x020001B9 RID: 441
		[Token(Token = "0x20001B9")]
		private sealed class ModuloSingle : ModuloInstruction
		{
			// Token: 0x0600095E RID: 2398 RVA: 0x00004FC8 File Offset: 0x000031C8
			[Token(Token = "0x600095E")]
			[Address(RVA = "0xA12AE0", Offset = "0xA11EE0", VA = "0x10A12AE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600095F RID: 2399 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600095F")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloSingle()
			{
			}
		}

		// Token: 0x020001BA RID: 442
		[Token(Token = "0x20001BA")]
		private sealed class ModuloDouble : ModuloInstruction
		{
			// Token: 0x06000960 RID: 2400 RVA: 0x00004FE0 File Offset: 0x000031E0
			[Token(Token = "0x6000960")]
			[Address(RVA = "0xA122A0", Offset = "0xA116A0", VA = "0x10A122A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000961 RID: 2401 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000961")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ModuloDouble()
			{
			}
		}
	}
}
