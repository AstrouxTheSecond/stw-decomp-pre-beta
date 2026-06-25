using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200022B RID: 555
	[Token(Token = "0x200022B")]
	internal abstract class NullableMethodCallInstruction : Instruction
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000A95 RID: 2709 RVA: 0x00005CB8 File Offset: 0x00003EB8
		[Token(Token = "0x17000237")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A95")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[Token(Token = "0x17000238")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A96")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000239")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A97")]
			[Address(RVA = "0xA18600", Offset = "0xA17A00", VA = "0x10A18600", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A98")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		private NullableMethodCallInstruction()
		{
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A99")]
		[Address(RVA = "0xA18390", Offset = "0xA17790", VA = "0x10A18390")]
		public static Instruction Create(string method, int argCount, MethodInfo mi)
		{
			return null;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A9A")]
		[Address(RVA = "0xA18330", Offset = "0xA17730", VA = "0x10A18330")]
		public static Instruction CreateGetValue()
		{
			return null;
		}

		// Token: 0x040003C8 RID: 968
		[Token(Token = "0x40003C8")]
		private static NullableMethodCallInstruction s_hasValue;

		// Token: 0x040003C9 RID: 969
		[Token(Token = "0x40003C9")]
		private static NullableMethodCallInstruction s_value;

		// Token: 0x040003CA RID: 970
		[Token(Token = "0x40003CA")]
		private static NullableMethodCallInstruction s_equals;

		// Token: 0x040003CB RID: 971
		[Token(Token = "0x40003CB")]
		private static NullableMethodCallInstruction s_getHashCode;

		// Token: 0x040003CC RID: 972
		[Token(Token = "0x40003CC")]
		private static NullableMethodCallInstruction s_getValueOrDefault1;

		// Token: 0x040003CD RID: 973
		[Token(Token = "0x40003CD")]
		private static NullableMethodCallInstruction s_toString;

		// Token: 0x0200022C RID: 556
		[Token(Token = "0x200022C")]
		private sealed class HasValue : NullableMethodCallInstruction
		{
			// Token: 0x06000A9B RID: 2715 RVA: 0x00005CE8 File Offset: 0x00003EE8
			[Token(Token = "0x6000A9B")]
			[Address(RVA = "0xA0D860", Offset = "0xA0CC60", VA = "0x10A0D860", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A9C RID: 2716 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A9C")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public HasValue()
			{
			}
		}

		// Token: 0x0200022D RID: 557
		[Token(Token = "0x200022D")]
		private sealed class GetValue : NullableMethodCallInstruction
		{
			// Token: 0x06000A9D RID: 2717 RVA: 0x00005D00 File Offset: 0x00003F00
			[Token(Token = "0x6000A9D")]
			[Address(RVA = "0xA0D7F0", Offset = "0xA0CBF0", VA = "0x10A0D7F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000A9E RID: 2718 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A9E")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public GetValue()
			{
			}
		}

		// Token: 0x0200022E RID: 558
		[Token(Token = "0x200022E")]
		private sealed class GetValueOrDefault : NullableMethodCallInstruction
		{
			// Token: 0x06000A9F RID: 2719 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A9F")]
			[Address(RVA = "0xA0D7B0", Offset = "0xA0CBB0", VA = "0x10A0D7B0")]
			public GetValueOrDefault(MethodInfo mi)
			{
			}

			// Token: 0x06000AA0 RID: 2720 RVA: 0x00005D18 File Offset: 0x00003F18
			[Token(Token = "0x6000AA0")]
			[Address(RVA = "0xA0D760", Offset = "0xA0CB60", VA = "0x10A0D760", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x040003CE RID: 974
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003CE")]
			private readonly Type defaultValueType;
		}

		// Token: 0x0200022F RID: 559
		[Token(Token = "0x200022F")]
		private sealed class GetValueOrDefault1 : NullableMethodCallInstruction
		{
			// Token: 0x1700023A RID: 570
			// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00005D30 File Offset: 0x00003F30
			[Token(Token = "0x1700023A")]
			public override int ConsumedStack
			{
				[Token(Token = "0x6000AA1")]
				[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000AA2 RID: 2722 RVA: 0x00005D48 File Offset: 0x00003F48
			[Token(Token = "0x6000AA2")]
			[Address(RVA = "0xA0D720", Offset = "0xA0CB20", VA = "0x10A0D720", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000AA3 RID: 2723 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AA3")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public GetValueOrDefault1()
			{
			}
		}

		// Token: 0x02000230 RID: 560
		[Token(Token = "0x2000230")]
		private sealed class EqualsClass : NullableMethodCallInstruction
		{
			// Token: 0x1700023B RID: 571
			// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00005D60 File Offset: 0x00003F60
			[Token(Token = "0x1700023B")]
			public override int ConsumedStack
			{
				[Token(Token = "0x6000AA4")]
				[Address(RVA = "0x383DA0", Offset = "0x3831A0", VA = "0x10383DA0", Slot = "4")]
				get
				{
					return 0;
				}
			}

			// Token: 0x06000AA5 RID: 2725 RVA: 0x00005D78 File Offset: 0x00003F78
			[Token(Token = "0x6000AA5")]
			[Address(RVA = "0xA0D0B0", Offset = "0xA0C4B0", VA = "0x10A0D0B0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000AA6 RID: 2726 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AA6")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public EqualsClass()
			{
			}
		}

		// Token: 0x02000231 RID: 561
		[Token(Token = "0x2000231")]
		private sealed class ToStringClass : NullableMethodCallInstruction
		{
			// Token: 0x06000AA7 RID: 2727 RVA: 0x00005D90 File Offset: 0x00003F90
			[Token(Token = "0x6000AA7")]
			[Address(RVA = "0xA1D8F0", Offset = "0xA1CCF0", VA = "0x10A1D8F0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000AA8 RID: 2728 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AA8")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public ToStringClass()
			{
			}
		}

		// Token: 0x02000232 RID: 562
		[Token(Token = "0x2000232")]
		private sealed class GetHashCodeClass : NullableMethodCallInstruction
		{
			// Token: 0x06000AA9 RID: 2729 RVA: 0x00005DA8 File Offset: 0x00003FA8
			[Token(Token = "0x6000AA9")]
			[Address(RVA = "0xA0D6C0", Offset = "0xA0CAC0", VA = "0x10A0D6C0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000AAA RID: 2730 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AAA")]
			[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
			public GetHashCodeClass()
			{
			}
		}
	}
}
