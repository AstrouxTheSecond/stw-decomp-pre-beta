using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200016C RID: 364
	[Token(Token = "0x200016C")]
	internal abstract class LessThanInstruction : Instruction
	{
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00004788 File Offset: 0x00002988
		[Token(Token = "0x170001C2")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000811")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x000047A0 File Offset: 0x000029A0
		[Token(Token = "0x170001C3")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000812")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C4")]
		public override string InstructionName
		{
			[Token(Token = "0x6000813")]
			[Address(RVA = "0x6D8FF0", Offset = "0x6D83F0", VA = "0x106D8FF0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000814")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		private LessThanInstruction(object nullValue)
		{
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000815")]
		[Address(RVA = "0x6D87C0", Offset = "0x6D7BC0", VA = "0x106D87C0")]
		public static Instruction Create(Type type, bool liftedToNull = false)
		{
			return null;
		}

		// Token: 0x040002DC RID: 732
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002DC")]
		private readonly object _nullValue;

		// Token: 0x040002DD RID: 733
		[Token(Token = "0x40002DD")]
		private static Instruction s_SByte;

		// Token: 0x040002DE RID: 734
		[Token(Token = "0x40002DE")]
		private static Instruction s_Int16;

		// Token: 0x040002DF RID: 735
		[Token(Token = "0x40002DF")]
		private static Instruction s_Char;

		// Token: 0x040002E0 RID: 736
		[Token(Token = "0x40002E0")]
		private static Instruction s_Int32;

		// Token: 0x040002E1 RID: 737
		[Token(Token = "0x40002E1")]
		private static Instruction s_Int64;

		// Token: 0x040002E2 RID: 738
		[Token(Token = "0x40002E2")]
		private static Instruction s_Byte;

		// Token: 0x040002E3 RID: 739
		[Token(Token = "0x40002E3")]
		private static Instruction s_UInt16;

		// Token: 0x040002E4 RID: 740
		[Token(Token = "0x40002E4")]
		private static Instruction s_UInt32;

		// Token: 0x040002E5 RID: 741
		[Token(Token = "0x40002E5")]
		private static Instruction s_UInt64;

		// Token: 0x040002E6 RID: 742
		[Token(Token = "0x40002E6")]
		private static Instruction s_Single;

		// Token: 0x040002E7 RID: 743
		[Token(Token = "0x40002E7")]
		private static Instruction s_Double;

		// Token: 0x040002E8 RID: 744
		[Token(Token = "0x40002E8")]
		private static Instruction s_liftedToNullSByte;

		// Token: 0x040002E9 RID: 745
		[Token(Token = "0x40002E9")]
		private static Instruction s_liftedToNullInt16;

		// Token: 0x040002EA RID: 746
		[Token(Token = "0x40002EA")]
		private static Instruction s_liftedToNullChar;

		// Token: 0x040002EB RID: 747
		[Token(Token = "0x40002EB")]
		private static Instruction s_liftedToNullInt32;

		// Token: 0x040002EC RID: 748
		[Token(Token = "0x40002EC")]
		private static Instruction s_liftedToNullInt64;

		// Token: 0x040002ED RID: 749
		[Token(Token = "0x40002ED")]
		private static Instruction s_liftedToNullByte;

		// Token: 0x040002EE RID: 750
		[Token(Token = "0x40002EE")]
		private static Instruction s_liftedToNullUInt16;

		// Token: 0x040002EF RID: 751
		[Token(Token = "0x40002EF")]
		private static Instruction s_liftedToNullUInt32;

		// Token: 0x040002F0 RID: 752
		[Token(Token = "0x40002F0")]
		private static Instruction s_liftedToNullUInt64;

		// Token: 0x040002F1 RID: 753
		[Token(Token = "0x40002F1")]
		private static Instruction s_liftedToNullSingle;

		// Token: 0x040002F2 RID: 754
		[Token(Token = "0x40002F2")]
		private static Instruction s_liftedToNullDouble;

		// Token: 0x0200016D RID: 365
		[Token(Token = "0x200016D")]
		private sealed class LessThanSByte : LessThanInstruction
		{
			// Token: 0x06000816 RID: 2070 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000816")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanSByte(object nullValue)
			{
			}

			// Token: 0x06000817 RID: 2071 RVA: 0x000047B8 File Offset: 0x000029B8
			[Token(Token = "0x6000817")]
			[Address(RVA = "0x6DAC30", Offset = "0x6DA030", VA = "0x106DAC30", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200016E RID: 366
		[Token(Token = "0x200016E")]
		private sealed class LessThanInt16 : LessThanInstruction
		{
			// Token: 0x06000818 RID: 2072 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000818")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanInt16(object nullValue)
			{
			}

			// Token: 0x06000819 RID: 2073 RVA: 0x000047D0 File Offset: 0x000029D0
			[Token(Token = "0x6000819")]
			[Address(RVA = "0x6D9020", Offset = "0x6D8420", VA = "0x106D9020", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200016F RID: 367
		[Token(Token = "0x200016F")]
		private sealed class LessThanChar : LessThanInstruction
		{
			// Token: 0x0600081A RID: 2074 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600081A")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanChar(object nullValue)
			{
			}

			// Token: 0x0600081B RID: 2075 RVA: 0x000047E8 File Offset: 0x000029E8
			[Token(Token = "0x600081B")]
			[Address(RVA = "0x6D8510", Offset = "0x6D7910", VA = "0x106D8510", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000170 RID: 368
		[Token(Token = "0x2000170")]
		private sealed class LessThanInt32 : LessThanInstruction
		{
			// Token: 0x0600081C RID: 2076 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600081C")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanInt32(object nullValue)
			{
			}

			// Token: 0x0600081D RID: 2077 RVA: 0x00004800 File Offset: 0x00002A00
			[Token(Token = "0x600081D")]
			[Address(RVA = "0x6D9180", Offset = "0x6D8580", VA = "0x106D9180", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000171 RID: 369
		[Token(Token = "0x2000171")]
		private sealed class LessThanInt64 : LessThanInstruction
		{
			// Token: 0x0600081E RID: 2078 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600081E")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanInt64(object nullValue)
			{
			}

			// Token: 0x0600081F RID: 2079 RVA: 0x00004818 File Offset: 0x00002A18
			[Token(Token = "0x600081F")]
			[Address(RVA = "0x6D92E0", Offset = "0x6D86E0", VA = "0x106D92E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000172 RID: 370
		[Token(Token = "0x2000172")]
		private sealed class LessThanByte : LessThanInstruction
		{
			// Token: 0x06000820 RID: 2080 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000820")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanByte(object nullValue)
			{
			}

			// Token: 0x06000821 RID: 2081 RVA: 0x00004830 File Offset: 0x00002A30
			[Token(Token = "0x6000821")]
			[Address(RVA = "0x6D83B0", Offset = "0x6D77B0", VA = "0x106D83B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000173 RID: 371
		[Token(Token = "0x2000173")]
		private sealed class LessThanUInt16 : LessThanInstruction
		{
			// Token: 0x06000822 RID: 2082 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000822")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanUInt16(object nullValue)
			{
			}

			// Token: 0x06000823 RID: 2083 RVA: 0x00004848 File Offset: 0x00002A48
			[Token(Token = "0x6000823")]
			[Address(RVA = "0x6DAEE0", Offset = "0x6DA2E0", VA = "0x106DAEE0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000174 RID: 372
		[Token(Token = "0x2000174")]
		private sealed class LessThanUInt32 : LessThanInstruction
		{
			// Token: 0x06000824 RID: 2084 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000824")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanUInt32(object nullValue)
			{
			}

			// Token: 0x06000825 RID: 2085 RVA: 0x00004860 File Offset: 0x00002A60
			[Token(Token = "0x6000825")]
			[Address(RVA = "0x6DB040", Offset = "0x6DA440", VA = "0x106DB040", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000175 RID: 373
		[Token(Token = "0x2000175")]
		private sealed class LessThanUInt64 : LessThanInstruction
		{
			// Token: 0x06000826 RID: 2086 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000826")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanUInt64(object nullValue)
			{
			}

			// Token: 0x06000827 RID: 2087 RVA: 0x00004878 File Offset: 0x00002A78
			[Token(Token = "0x6000827")]
			[Address(RVA = "0x6DB1A0", Offset = "0x6DA5A0", VA = "0x106DB1A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000176 RID: 374
		[Token(Token = "0x2000176")]
		private sealed class LessThanSingle : LessThanInstruction
		{
			// Token: 0x06000828 RID: 2088 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000828")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanSingle(object nullValue)
			{
			}

			// Token: 0x06000829 RID: 2089 RVA: 0x00004890 File Offset: 0x00002A90
			[Token(Token = "0x6000829")]
			[Address(RVA = "0x6DAD90", Offset = "0x6DA190", VA = "0x106DAD90", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000177 RID: 375
		[Token(Token = "0x2000177")]
		private sealed class LessThanDouble : LessThanInstruction
		{
			// Token: 0x0600082A RID: 2090 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600082A")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanDouble(object nullValue)
			{
			}

			// Token: 0x0600082B RID: 2091 RVA: 0x000048A8 File Offset: 0x00002AA8
			[Token(Token = "0x600082B")]
			[Address(RVA = "0x6D8670", Offset = "0x6D7A70", VA = "0x106D8670", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}
	}
}
