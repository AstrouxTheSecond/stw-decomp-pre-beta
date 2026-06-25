using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001D7 RID: 471
	[Token(Token = "0x20001D7")]
	internal abstract class NotEqualInstruction : Instruction
	{
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x00005328 File Offset: 0x00003528
		[Token(Token = "0x17000208")]
		public override int ConsumedStack
		{
			[Token(Token = "0x60009AC")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00005340 File Offset: 0x00003540
		[Token(Token = "0x17000209")]
		public override int ProducedStack
		{
			[Token(Token = "0x60009AD")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700020A")]
		public override string InstructionName
		{
			[Token(Token = "0x60009AE")]
			[Address(RVA = "0xA16D60", Offset = "0xA16160", VA = "0x10A16D60", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009AF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private NotEqualInstruction()
		{
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009B0")]
		[Address(RVA = "0xA16690", Offset = "0xA15A90", VA = "0x10A16690")]
		public static Instruction Create(Type type, bool liftedToNull)
		{
			return null;
		}

		// Token: 0x0400037B RID: 891
		[Token(Token = "0x400037B")]
		private static Instruction s_reference;

		// Token: 0x0400037C RID: 892
		[Token(Token = "0x400037C")]
		private static Instruction s_Boolean;

		// Token: 0x0400037D RID: 893
		[Token(Token = "0x400037D")]
		private static Instruction s_SByte;

		// Token: 0x0400037E RID: 894
		[Token(Token = "0x400037E")]
		private static Instruction s_Int16;

		// Token: 0x0400037F RID: 895
		[Token(Token = "0x400037F")]
		private static Instruction s_Char;

		// Token: 0x04000380 RID: 896
		[Token(Token = "0x4000380")]
		private static Instruction s_Int32;

		// Token: 0x04000381 RID: 897
		[Token(Token = "0x4000381")]
		private static Instruction s_Int64;

		// Token: 0x04000382 RID: 898
		[Token(Token = "0x4000382")]
		private static Instruction s_Byte;

		// Token: 0x04000383 RID: 899
		[Token(Token = "0x4000383")]
		private static Instruction s_UInt16;

		// Token: 0x04000384 RID: 900
		[Token(Token = "0x4000384")]
		private static Instruction s_UInt32;

		// Token: 0x04000385 RID: 901
		[Token(Token = "0x4000385")]
		private static Instruction s_UInt64;

		// Token: 0x04000386 RID: 902
		[Token(Token = "0x4000386")]
		private static Instruction s_Single;

		// Token: 0x04000387 RID: 903
		[Token(Token = "0x4000387")]
		private static Instruction s_Double;

		// Token: 0x04000388 RID: 904
		[Token(Token = "0x4000388")]
		private static Instruction s_SByteLiftedToNull;

		// Token: 0x04000389 RID: 905
		[Token(Token = "0x4000389")]
		private static Instruction s_Int16LiftedToNull;

		// Token: 0x0400038A RID: 906
		[Token(Token = "0x400038A")]
		private static Instruction s_CharLiftedToNull;

		// Token: 0x0400038B RID: 907
		[Token(Token = "0x400038B")]
		private static Instruction s_Int32LiftedToNull;

		// Token: 0x0400038C RID: 908
		[Token(Token = "0x400038C")]
		private static Instruction s_Int64LiftedToNull;

		// Token: 0x0400038D RID: 909
		[Token(Token = "0x400038D")]
		private static Instruction s_ByteLiftedToNull;

		// Token: 0x0400038E RID: 910
		[Token(Token = "0x400038E")]
		private static Instruction s_UInt16LiftedToNull;

		// Token: 0x0400038F RID: 911
		[Token(Token = "0x400038F")]
		private static Instruction s_UInt32LiftedToNull;

		// Token: 0x04000390 RID: 912
		[Token(Token = "0x4000390")]
		private static Instruction s_UInt64LiftedToNull;

		// Token: 0x04000391 RID: 913
		[Token(Token = "0x4000391")]
		private static Instruction s_SingleLiftedToNull;

		// Token: 0x04000392 RID: 914
		[Token(Token = "0x4000392")]
		private static Instruction s_DoubleLiftedToNull;

		// Token: 0x020001D8 RID: 472
		[Token(Token = "0x20001D8")]
		private sealed class NotEqualBoolean : NotEqualInstruction
		{
			// Token: 0x060009B1 RID: 2481 RVA: 0x00005358 File Offset: 0x00003558
			[Token(Token = "0x60009B1")]
			[Address(RVA = "0xA160E0", Offset = "0xA154E0", VA = "0x10A160E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009B2 RID: 2482 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009B2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualBoolean()
			{
			}
		}

		// Token: 0x020001D9 RID: 473
		[Token(Token = "0x20001D9")]
		private sealed class NotEqualSByte : NotEqualInstruction
		{
			// Token: 0x060009B3 RID: 2483 RVA: 0x00005370 File Offset: 0x00003570
			[Token(Token = "0x60009B3")]
			[Address(RVA = "0xA173A0", Offset = "0xA167A0", VA = "0x10A173A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009B4 RID: 2484 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009B4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualSByte()
			{
			}
		}

		// Token: 0x020001DA RID: 474
		[Token(Token = "0x20001DA")]
		private sealed class NotEqualInt16 : NotEqualInstruction
		{
			// Token: 0x060009B5 RID: 2485 RVA: 0x00005388 File Offset: 0x00003588
			[Token(Token = "0x60009B5")]
			[Address(RVA = "0xA16E60", Offset = "0xA16260", VA = "0x10A16E60", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009B6 RID: 2486 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009B6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualInt16()
			{
			}
		}

		// Token: 0x020001DB RID: 475
		[Token(Token = "0x20001DB")]
		private sealed class NotEqualChar : NotEqualInstruction
		{
			// Token: 0x060009B7 RID: 2487 RVA: 0x000053A0 File Offset: 0x000035A0
			[Token(Token = "0x60009B7")]
			[Address(RVA = "0xA16400", Offset = "0xA15800", VA = "0x10A16400", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009B8 RID: 2488 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009B8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualChar()
			{
			}
		}

		// Token: 0x020001DC RID: 476
		[Token(Token = "0x20001DC")]
		private sealed class NotEqualInt32 : NotEqualInstruction
		{
			// Token: 0x060009B9 RID: 2489 RVA: 0x000053B8 File Offset: 0x000035B8
			[Token(Token = "0x60009B9")]
			[Address(RVA = "0xA17000", Offset = "0xA16400", VA = "0x10A17000", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009BA RID: 2490 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009BA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualInt32()
			{
			}
		}

		// Token: 0x020001DD RID: 477
		[Token(Token = "0x20001DD")]
		private sealed class NotEqualInt64 : NotEqualInstruction
		{
			// Token: 0x060009BB RID: 2491 RVA: 0x000053D0 File Offset: 0x000035D0
			[Token(Token = "0x60009BB")]
			[Address(RVA = "0xA171A0", Offset = "0xA165A0", VA = "0x10A171A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009BC RID: 2492 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009BC")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualInt64()
			{
			}
		}

		// Token: 0x020001DE RID: 478
		[Token(Token = "0x20001DE")]
		private sealed class NotEqualByte : NotEqualInstruction
		{
			// Token: 0x060009BD RID: 2493 RVA: 0x000053E8 File Offset: 0x000035E8
			[Token(Token = "0x60009BD")]
			[Address(RVA = "0xA16270", Offset = "0xA15670", VA = "0x10A16270", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009BE RID: 2494 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009BE")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualByte()
			{
			}
		}

		// Token: 0x020001DF RID: 479
		[Token(Token = "0x20001DF")]
		private sealed class NotEqualUInt16 : NotEqualInstruction
		{
			// Token: 0x060009BF RID: 2495 RVA: 0x00005400 File Offset: 0x00003600
			[Token(Token = "0x60009BF")]
			[Address(RVA = "0xA176F0", Offset = "0xA16AF0", VA = "0x10A176F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009C0 RID: 2496 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009C0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualUInt16()
			{
			}
		}

		// Token: 0x020001E0 RID: 480
		[Token(Token = "0x20001E0")]
		private sealed class NotEqualUInt32 : NotEqualInstruction
		{
			// Token: 0x060009C1 RID: 2497 RVA: 0x00005418 File Offset: 0x00003618
			[Token(Token = "0x60009C1")]
			[Address(RVA = "0xA17890", Offset = "0xA16C90", VA = "0x10A17890", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009C2 RID: 2498 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009C2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualUInt32()
			{
			}
		}

		// Token: 0x020001E1 RID: 481
		[Token(Token = "0x20001E1")]
		private sealed class NotEqualUInt64 : NotEqualInstruction
		{
			// Token: 0x060009C3 RID: 2499 RVA: 0x00005430 File Offset: 0x00003630
			[Token(Token = "0x60009C3")]
			[Address(RVA = "0xA17A30", Offset = "0xA16E30", VA = "0x10A17A30", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009C4 RID: 2500 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009C4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualUInt64()
			{
			}
		}

		// Token: 0x020001E2 RID: 482
		[Token(Token = "0x20001E2")]
		private sealed class NotEqualSingle : NotEqualInstruction
		{
			// Token: 0x060009C5 RID: 2501 RVA: 0x00005448 File Offset: 0x00003648
			[Token(Token = "0x60009C5")]
			[Address(RVA = "0xA17540", Offset = "0xA16940", VA = "0x10A17540", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009C6 RID: 2502 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009C6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualSingle()
			{
			}
		}

		// Token: 0x020001E3 RID: 483
		[Token(Token = "0x20001E3")]
		private sealed class NotEqualDouble : NotEqualInstruction
		{
			// Token: 0x060009C7 RID: 2503 RVA: 0x00005460 File Offset: 0x00003660
			[Token(Token = "0x60009C7")]
			[Address(RVA = "0xA165B0", Offset = "0xA159B0", VA = "0x10A165B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009C8 RID: 2504 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009C8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualDouble()
			{
			}
		}

		// Token: 0x020001E4 RID: 484
		[Token(Token = "0x20001E4")]
		private sealed class NotEqualReference : NotEqualInstruction
		{
			// Token: 0x060009C9 RID: 2505 RVA: 0x00005478 File Offset: 0x00003678
			[Token(Token = "0x60009C9")]
			[Address(RVA = "0xA17280", Offset = "0xA16680", VA = "0x10A17280", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009CA RID: 2506 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009CA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualReference()
			{
			}
		}

		// Token: 0x020001E5 RID: 485
		[Token(Token = "0x20001E5")]
		private sealed class NotEqualSByteLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009CB RID: 2507 RVA: 0x00005490 File Offset: 0x00003690
			[Token(Token = "0x60009CB")]
			[Address(RVA = "0xA172D0", Offset = "0xA166D0", VA = "0x10A172D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009CC RID: 2508 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009CC")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualSByteLiftedToNull()
			{
			}
		}

		// Token: 0x020001E6 RID: 486
		[Token(Token = "0x20001E6")]
		private sealed class NotEqualInt16LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009CD RID: 2509 RVA: 0x000054A8 File Offset: 0x000036A8
			[Token(Token = "0x60009CD")]
			[Address(RVA = "0xA16D90", Offset = "0xA16190", VA = "0x10A16D90", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009CE RID: 2510 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009CE")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualInt16LiftedToNull()
			{
			}
		}

		// Token: 0x020001E7 RID: 487
		[Token(Token = "0x20001E7")]
		private sealed class NotEqualCharLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009CF RID: 2511 RVA: 0x000054C0 File Offset: 0x000036C0
			[Token(Token = "0x60009CF")]
			[Address(RVA = "0xA16330", Offset = "0xA15730", VA = "0x10A16330", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009D0 RID: 2512 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009D0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualCharLiftedToNull()
			{
			}
		}

		// Token: 0x020001E8 RID: 488
		[Token(Token = "0x20001E8")]
		private sealed class NotEqualInt32LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009D1 RID: 2513 RVA: 0x000054D8 File Offset: 0x000036D8
			[Token(Token = "0x60009D1")]
			[Address(RVA = "0xA16F30", Offset = "0xA16330", VA = "0x10A16F30", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009D2 RID: 2514 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009D2")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualInt32LiftedToNull()
			{
			}
		}

		// Token: 0x020001E9 RID: 489
		[Token(Token = "0x20001E9")]
		private sealed class NotEqualInt64LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009D3 RID: 2515 RVA: 0x000054F0 File Offset: 0x000036F0
			[Token(Token = "0x60009D3")]
			[Address(RVA = "0xA170C0", Offset = "0xA164C0", VA = "0x10A170C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009D4 RID: 2516 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009D4")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualInt64LiftedToNull()
			{
			}
		}

		// Token: 0x020001EA RID: 490
		[Token(Token = "0x20001EA")]
		private sealed class NotEqualByteLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009D5 RID: 2517 RVA: 0x00005508 File Offset: 0x00003708
			[Token(Token = "0x60009D5")]
			[Address(RVA = "0xA161A0", Offset = "0xA155A0", VA = "0x10A161A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009D6 RID: 2518 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009D6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualByteLiftedToNull()
			{
			}
		}

		// Token: 0x020001EB RID: 491
		[Token(Token = "0x20001EB")]
		private sealed class NotEqualUInt16LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009D7 RID: 2519 RVA: 0x00005520 File Offset: 0x00003720
			[Token(Token = "0x60009D7")]
			[Address(RVA = "0xA17620", Offset = "0xA16A20", VA = "0x10A17620", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009D8 RID: 2520 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009D8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualUInt16LiftedToNull()
			{
			}
		}

		// Token: 0x020001EC RID: 492
		[Token(Token = "0x20001EC")]
		private sealed class NotEqualUInt32LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009D9 RID: 2521 RVA: 0x00005538 File Offset: 0x00003738
			[Token(Token = "0x60009D9")]
			[Address(RVA = "0xA177C0", Offset = "0xA16BC0", VA = "0x10A177C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009DA RID: 2522 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009DA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualUInt32LiftedToNull()
			{
			}
		}

		// Token: 0x020001ED RID: 493
		[Token(Token = "0x20001ED")]
		private sealed class NotEqualUInt64LiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009DB RID: 2523 RVA: 0x00005550 File Offset: 0x00003750
			[Token(Token = "0x60009DB")]
			[Address(RVA = "0xA17950", Offset = "0xA16D50", VA = "0x10A17950", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009DC RID: 2524 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009DC")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualUInt64LiftedToNull()
			{
			}
		}

		// Token: 0x020001EE RID: 494
		[Token(Token = "0x20001EE")]
		private sealed class NotEqualSingleLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009DD RID: 2525 RVA: 0x00005568 File Offset: 0x00003768
			[Token(Token = "0x60009DD")]
			[Address(RVA = "0xA17460", Offset = "0xA16860", VA = "0x10A17460", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009DE RID: 2526 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009DE")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualSingleLiftedToNull()
			{
			}
		}

		// Token: 0x020001EF RID: 495
		[Token(Token = "0x20001EF")]
		private sealed class NotEqualDoubleLiftedToNull : NotEqualInstruction
		{
			// Token: 0x060009DF RID: 2527 RVA: 0x00005580 File Offset: 0x00003780
			[Token(Token = "0x60009DF")]
			[Address(RVA = "0xA164D0", Offset = "0xA158D0", VA = "0x10A164D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x060009E0 RID: 2528 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009E0")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public NotEqualDoubleLiftedToNull()
			{
			}
		}
	}
}
