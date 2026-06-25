using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000178 RID: 376
	[Token(Token = "0x2000178")]
	internal abstract class LessThanOrEqualInstruction : Instruction
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x000048C0 File Offset: 0x00002AC0
		[Token(Token = "0x170001C5")]
		public override int ConsumedStack
		{
			[Token(Token = "0x600082C")]
			[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x000048D8 File Offset: 0x00002AD8
		[Token(Token = "0x170001C6")]
		public override int ProducedStack
		{
			[Token(Token = "0x600082D")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001C7")]
		public override string InstructionName
		{
			[Token(Token = "0x600082E")]
			[Address(RVA = "0x6DA0B0", Offset = "0x6D94B0", VA = "0x106DA0B0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600082F")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		private LessThanOrEqualInstruction(object nullValue)
		{
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000830")]
		[Address(RVA = "0x6D9880", Offset = "0x6D8C80", VA = "0x106D9880")]
		public static Instruction Create(Type type, bool liftedToNull = false)
		{
			return null;
		}

		// Token: 0x040002F3 RID: 755
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002F3")]
		private readonly object _nullValue;

		// Token: 0x040002F4 RID: 756
		[Token(Token = "0x40002F4")]
		private static Instruction s_SByte;

		// Token: 0x040002F5 RID: 757
		[Token(Token = "0x40002F5")]
		private static Instruction s_Int16;

		// Token: 0x040002F6 RID: 758
		[Token(Token = "0x40002F6")]
		private static Instruction s_Char;

		// Token: 0x040002F7 RID: 759
		[Token(Token = "0x40002F7")]
		private static Instruction s_Int32;

		// Token: 0x040002F8 RID: 760
		[Token(Token = "0x40002F8")]
		private static Instruction s_Int64;

		// Token: 0x040002F9 RID: 761
		[Token(Token = "0x40002F9")]
		private static Instruction s_Byte;

		// Token: 0x040002FA RID: 762
		[Token(Token = "0x40002FA")]
		private static Instruction s_UInt16;

		// Token: 0x040002FB RID: 763
		[Token(Token = "0x40002FB")]
		private static Instruction s_UInt32;

		// Token: 0x040002FC RID: 764
		[Token(Token = "0x40002FC")]
		private static Instruction s_UInt64;

		// Token: 0x040002FD RID: 765
		[Token(Token = "0x40002FD")]
		private static Instruction s_Single;

		// Token: 0x040002FE RID: 766
		[Token(Token = "0x40002FE")]
		private static Instruction s_Double;

		// Token: 0x040002FF RID: 767
		[Token(Token = "0x40002FF")]
		private static Instruction s_liftedToNullSByte;

		// Token: 0x04000300 RID: 768
		[Token(Token = "0x4000300")]
		private static Instruction s_liftedToNullInt16;

		// Token: 0x04000301 RID: 769
		[Token(Token = "0x4000301")]
		private static Instruction s_liftedToNullChar;

		// Token: 0x04000302 RID: 770
		[Token(Token = "0x4000302")]
		private static Instruction s_liftedToNullInt32;

		// Token: 0x04000303 RID: 771
		[Token(Token = "0x4000303")]
		private static Instruction s_liftedToNullInt64;

		// Token: 0x04000304 RID: 772
		[Token(Token = "0x4000304")]
		private static Instruction s_liftedToNullByte;

		// Token: 0x04000305 RID: 773
		[Token(Token = "0x4000305")]
		private static Instruction s_liftedToNullUInt16;

		// Token: 0x04000306 RID: 774
		[Token(Token = "0x4000306")]
		private static Instruction s_liftedToNullUInt32;

		// Token: 0x04000307 RID: 775
		[Token(Token = "0x4000307")]
		private static Instruction s_liftedToNullUInt64;

		// Token: 0x04000308 RID: 776
		[Token(Token = "0x4000308")]
		private static Instruction s_liftedToNullSingle;

		// Token: 0x04000309 RID: 777
		[Token(Token = "0x4000309")]
		private static Instruction s_liftedToNullDouble;

		// Token: 0x02000179 RID: 377
		[Token(Token = "0x2000179")]
		private sealed class LessThanOrEqualSByte : LessThanOrEqualInstruction
		{
			// Token: 0x06000831 RID: 2097 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000831")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualSByte(object nullValue)
			{
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x000048F0 File Offset: 0x00002AF0
			[Token(Token = "0x6000832")]
			[Address(RVA = "0x6DA530", Offset = "0x6D9930", VA = "0x106DA530", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200017A RID: 378
		[Token(Token = "0x200017A")]
		private sealed class LessThanOrEqualInt16 : LessThanOrEqualInstruction
		{
			// Token: 0x06000833 RID: 2099 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000833")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualInt16(object nullValue)
			{
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x00004908 File Offset: 0x00002B08
			[Token(Token = "0x6000834")]
			[Address(RVA = "0x6DA0E0", Offset = "0x6D94E0", VA = "0x106DA0E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200017B RID: 379
		[Token(Token = "0x200017B")]
		private sealed class LessThanOrEqualChar : LessThanOrEqualInstruction
		{
			// Token: 0x06000835 RID: 2101 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000835")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualChar(object nullValue)
			{
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x00004920 File Offset: 0x00002B20
			[Token(Token = "0x6000836")]
			[Address(RVA = "0x6D95D0", Offset = "0x6D89D0", VA = "0x106D95D0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200017C RID: 380
		[Token(Token = "0x200017C")]
		private sealed class LessThanOrEqualInt32 : LessThanOrEqualInstruction
		{
			// Token: 0x06000837 RID: 2103 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000837")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualInt32(object nullValue)
			{
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x00004938 File Offset: 0x00002B38
			[Token(Token = "0x6000838")]
			[Address(RVA = "0x6DA240", Offset = "0x6D9640", VA = "0x106DA240", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200017D RID: 381
		[Token(Token = "0x200017D")]
		private sealed class LessThanOrEqualInt64 : LessThanOrEqualInstruction
		{
			// Token: 0x06000839 RID: 2105 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000839")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualInt64(object nullValue)
			{
			}

			// Token: 0x0600083A RID: 2106 RVA: 0x00004950 File Offset: 0x00002B50
			[Token(Token = "0x600083A")]
			[Address(RVA = "0x6DA3A0", Offset = "0x6D97A0", VA = "0x106DA3A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200017E RID: 382
		[Token(Token = "0x200017E")]
		private sealed class LessThanOrEqualByte : LessThanOrEqualInstruction
		{
			// Token: 0x0600083B RID: 2107 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600083B")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualByte(object nullValue)
			{
			}

			// Token: 0x0600083C RID: 2108 RVA: 0x00004968 File Offset: 0x00002B68
			[Token(Token = "0x600083C")]
			[Address(RVA = "0x6D9470", Offset = "0x6D8870", VA = "0x106D9470", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x0200017F RID: 383
		[Token(Token = "0x200017F")]
		private sealed class LessThanOrEqualUInt16 : LessThanOrEqualInstruction
		{
			// Token: 0x0600083D RID: 2109 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600083D")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualUInt16(object nullValue)
			{
			}

			// Token: 0x0600083E RID: 2110 RVA: 0x00004980 File Offset: 0x00002B80
			[Token(Token = "0x600083E")]
			[Address(RVA = "0x6DA7E0", Offset = "0x6D9BE0", VA = "0x106DA7E0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000180 RID: 384
		[Token(Token = "0x2000180")]
		private sealed class LessThanOrEqualUInt32 : LessThanOrEqualInstruction
		{
			// Token: 0x0600083F RID: 2111 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600083F")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualUInt32(object nullValue)
			{
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x00004998 File Offset: 0x00002B98
			[Token(Token = "0x6000840")]
			[Address(RVA = "0x6DA940", Offset = "0x6D9D40", VA = "0x106DA940", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000181 RID: 385
		[Token(Token = "0x2000181")]
		private sealed class LessThanOrEqualUInt64 : LessThanOrEqualInstruction
		{
			// Token: 0x06000841 RID: 2113 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000841")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualUInt64(object nullValue)
			{
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x000049B0 File Offset: 0x00002BB0
			[Token(Token = "0x6000842")]
			[Address(RVA = "0x6DAAA0", Offset = "0x6D9EA0", VA = "0x106DAAA0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000182 RID: 386
		[Token(Token = "0x2000182")]
		private sealed class LessThanOrEqualSingle : LessThanOrEqualInstruction
		{
			// Token: 0x06000843 RID: 2115 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000843")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualSingle(object nullValue)
			{
			}

			// Token: 0x06000844 RID: 2116 RVA: 0x000049C8 File Offset: 0x00002BC8
			[Token(Token = "0x6000844")]
			[Address(RVA = "0x6DA690", Offset = "0x6D9A90", VA = "0x106DA690", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}

		// Token: 0x02000183 RID: 387
		[Token(Token = "0x2000183")]
		private sealed class LessThanOrEqualDouble : LessThanOrEqualInstruction
		{
			// Token: 0x06000845 RID: 2117 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000845")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			public LessThanOrEqualDouble(object nullValue)
			{
			}

			// Token: 0x06000846 RID: 2118 RVA: 0x000049E0 File Offset: 0x00002BE0
			[Token(Token = "0x6000846")]
			[Address(RVA = "0x6D9730", Offset = "0x6D8B30", VA = "0x106D9730", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}
		}
	}
}
