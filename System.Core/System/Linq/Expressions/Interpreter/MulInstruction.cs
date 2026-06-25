using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001BB RID: 443
	[Token(Token = "0x20001BB")]
	internal abstract class MulInstruction : Instruction
	{
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Token(Token = "0x170001F8")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000962")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00005010 File Offset: 0x00003210
		[Token(Token = "0x170001F9")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000963")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001FA")]
		public override string InstructionName
		{
			[Token(Token = "0x6000964")]
			[Address(RVA = "0xA13470", Offset = "0xA12870", VA = "0x10A13470", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private MulInstruction()
		{
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000966")]
		[Address(RVA = "0xA131F0", Offset = "0xA125F0", VA = "0x10A131F0")]
		public static Instruction Create(Type type)
		{
			return null;
		}

		// Token: 0x04000362 RID: 866
		[Token(Token = "0x4000362")]
		private static Instruction s_Int16;

		// Token: 0x04000363 RID: 867
		[Token(Token = "0x4000363")]
		private static Instruction s_Int32;

		// Token: 0x04000364 RID: 868
		[Token(Token = "0x4000364")]
		private static Instruction s_Int64;

		// Token: 0x04000365 RID: 869
		[Token(Token = "0x4000365")]
		private static Instruction s_UInt16;

		// Token: 0x04000366 RID: 870
		[Token(Token = "0x4000366")]
		private static Instruction s_UInt32;

		// Token: 0x04000367 RID: 871
		[Token(Token = "0x4000367")]
		private static Instruction s_UInt64;

		// Token: 0x04000368 RID: 872
		[Token(Token = "0x4000368")]
		private static Instruction s_Single;

		// Token: 0x04000369 RID: 873
		[Token(Token = "0x4000369")]
		private static Instruction s_Double;

		// Token: 0x020001BC RID: 444
		[Token(Token = "0x20001BC")]
		private sealed class MulInt16 : MulInstruction
		{
			// Token: 0x06000967 RID: 2407 RVA: 0x00005028 File Offset: 0x00003228
			[Token(Token = "0x6000967")]
			[Address(RVA = "0xA134A0", Offset = "0xA128A0", VA = "0x10A134A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000968 RID: 2408 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000968")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulInt16()
			{
			}
		}

		// Token: 0x020001BD RID: 445
		[Token(Token = "0x20001BD")]
		private sealed class MulInt32 : MulInstruction
		{
			// Token: 0x06000969 RID: 2409 RVA: 0x00005040 File Offset: 0x00003240
			[Token(Token = "0x6000969")]
			[Address(RVA = "0xA13600", Offset = "0xA12A00", VA = "0x10A13600", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600096A RID: 2410 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600096A")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulInt32()
			{
			}
		}

		// Token: 0x020001BE RID: 446
		[Token(Token = "0x20001BE")]
		private sealed class MulInt64 : MulInstruction
		{
			// Token: 0x0600096B RID: 2411 RVA: 0x00005058 File Offset: 0x00003258
			[Token(Token = "0x600096B")]
			[Address(RVA = "0xA13750", Offset = "0xA12B50", VA = "0x10A13750", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600096C RID: 2412 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600096C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulInt64()
			{
			}
		}

		// Token: 0x020001BF RID: 447
		[Token(Token = "0x20001BF")]
		private sealed class MulUInt16 : MulInstruction
		{
			// Token: 0x0600096D RID: 2413 RVA: 0x00005070 File Offset: 0x00003270
			[Token(Token = "0x600096D")]
			[Address(RVA = "0xA149A0", Offset = "0xA13DA0", VA = "0x10A149A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x0600096E RID: 2414 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600096E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulUInt16()
			{
			}
		}

		// Token: 0x020001C0 RID: 448
		[Token(Token = "0x20001C0")]
		private sealed class MulUInt32 : MulInstruction
		{
			// Token: 0x0600096F RID: 2415 RVA: 0x00005088 File Offset: 0x00003288
			[Token(Token = "0x600096F")]
			[Address(RVA = "0xA14B00", Offset = "0xA13F00", VA = "0x10A14B00", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000970 RID: 2416 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000970")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulUInt32()
			{
			}
		}

		// Token: 0x020001C1 RID: 449
		[Token(Token = "0x20001C1")]
		private sealed class MulUInt64 : MulInstruction
		{
			// Token: 0x06000971 RID: 2417 RVA: 0x000050A0 File Offset: 0x000032A0
			[Token(Token = "0x6000971")]
			[Address(RVA = "0xA14C60", Offset = "0xA14060", VA = "0x10A14C60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000972 RID: 2418 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000972")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulUInt64()
			{
			}
		}

		// Token: 0x020001C2 RID: 450
		[Token(Token = "0x20001C2")]
		private sealed class MulSingle : MulInstruction
		{
			// Token: 0x06000973 RID: 2419 RVA: 0x000050B8 File Offset: 0x000032B8
			[Token(Token = "0x6000973")]
			[Address(RVA = "0xA14840", Offset = "0xA13C40", VA = "0x10A14840", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000974 RID: 2420 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000974")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulSingle()
			{
			}
		}

		// Token: 0x020001C3 RID: 451
		[Token(Token = "0x20001C3")]
		private sealed class MulDouble : MulInstruction
		{
			// Token: 0x06000975 RID: 2421 RVA: 0x000050D0 File Offset: 0x000032D0
			[Token(Token = "0x6000975")]
			[Address(RVA = "0xA13090", Offset = "0xA12490", VA = "0x10A13090", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000976 RID: 2422 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000976")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public MulDouble()
			{
			}
		}
	}
}
