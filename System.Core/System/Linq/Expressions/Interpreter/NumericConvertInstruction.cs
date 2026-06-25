using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x020001FB RID: 507
	[Token(Token = "0x20001FB")]
	internal abstract class NumericConvertInstruction : Instruction
	{
		// Token: 0x060009FE RID: 2558 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009FE")]
		[Address(RVA = "0xA0D050", Offset = "0xA0C450", VA = "0x10A0D050")]
		protected NumericConvertInstruction(TypeCode from, TypeCode to, bool isLiftedToNull)
		{
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000056E8 File Offset: 0x000038E8
		[Token(Token = "0x60009FF")]
		[Address(RVA = "0xA18630", Offset = "0xA17A30", VA = "0x10A18630", Slot = "8")]
		public sealed override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x06000A00 RID: 2560
		[Token(Token = "0x6000A00")]
		[Address(Slot = "10")]
		protected abstract object Convert(object obj);

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000211")]
		public override string InstructionName
		{
			[Token(Token = "0x6000A01")]
			[Address(RVA = "0xA18950", Offset = "0xA17D50", VA = "0x10A18950", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00005700 File Offset: 0x00003900
		[Token(Token = "0x17000212")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000A02")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00005718 File Offset: 0x00003918
		[Token(Token = "0x17000213")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000A03")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A04")]
		[Address(RVA = "0xA18700", Offset = "0xA17B00", VA = "0x10A18700", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400039D RID: 925
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400039D")]
		internal readonly TypeCode _from;

		// Token: 0x0400039E RID: 926
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400039E")]
		internal readonly TypeCode _to;

		// Token: 0x0400039F RID: 927
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400039F")]
		private readonly bool _isLiftedToNull;

		// Token: 0x020001FC RID: 508
		[Token(Token = "0x20001FC")]
		internal sealed class Unchecked : NumericConvertInstruction
		{
			// Token: 0x17000214 RID: 532
			// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000214")]
			public override string InstructionName
			{
				[Token(Token = "0x6000A05")]
				[Address(RVA = "0xA1F380", Offset = "0xA1E780", VA = "0x10A1F380", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000A06 RID: 2566 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A06")]
			[Address(RVA = "0xA0D050", Offset = "0xA0C450", VA = "0x10A0D050")]
			public Unchecked(TypeCode from, TypeCode to, bool isLiftedToNull)
			{
			}

			// Token: 0x06000A07 RID: 2567 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A07")]
			[Address(RVA = "0xA1EE40", Offset = "0xA1E240", VA = "0x10A1EE40", Slot = "10")]
			protected override object Convert(object obj)
			{
				return null;
			}

			// Token: 0x06000A08 RID: 2568 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A08")]
			[Address(RVA = "0xA1E7A0", Offset = "0xA1DBA0", VA = "0x10A1E7A0")]
			private object ConvertInt32(int obj)
			{
				return null;
			}

			// Token: 0x06000A09 RID: 2569 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A09")]
			[Address(RVA = "0xA1E9E0", Offset = "0xA1DDE0", VA = "0x10A1E9E0")]
			private object ConvertInt64(long obj)
			{
				return null;
			}

			// Token: 0x06000A0A RID: 2570 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A0A")]
			[Address(RVA = "0xA1EC10", Offset = "0xA1E010", VA = "0x10A1EC10")]
			private object ConvertUInt64(ulong obj)
			{
				return null;
			}

			// Token: 0x06000A0B RID: 2571 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A0B")]
			[Address(RVA = "0xA1E550", Offset = "0xA1D950", VA = "0x10A1E550")]
			private object ConvertDouble(double obj)
			{
				return null;
			}
		}

		// Token: 0x020001FD RID: 509
		[Token(Token = "0x20001FD")]
		internal sealed class Checked : NumericConvertInstruction
		{
			// Token: 0x17000215 RID: 533
			// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000215")]
			public override string InstructionName
			{
				[Token(Token = "0x6000A0C")]
				[Address(RVA = "0xA0D080", Offset = "0xA0C480", VA = "0x10A0D080", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000A0D RID: 2573 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A0D")]
			[Address(RVA = "0xA0D050", Offset = "0xA0C450", VA = "0x10A0D050")]
			public Checked(TypeCode from, TypeCode to, bool isLiftedToNull)
			{
			}

			// Token: 0x06000A0E RID: 2574 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A0E")]
			[Address(RVA = "0xA0CD40", Offset = "0xA0C140", VA = "0x10A0CD40", Slot = "10")]
			protected override object Convert(object obj)
			{
				return null;
			}

			// Token: 0x06000A0F RID: 2575 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A0F")]
			[Address(RVA = "0xA0C430", Offset = "0xA0B830", VA = "0x10A0C430")]
			private object ConvertInt32(int obj)
			{
				return null;
			}

			// Token: 0x06000A10 RID: 2576 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A10")]
			[Address(RVA = "0xA0C700", Offset = "0xA0BB00", VA = "0x10A0C700")]
			private object ConvertInt64(long obj)
			{
				return null;
			}

			// Token: 0x06000A11 RID: 2577 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A11")]
			[Address(RVA = "0xA0CA50", Offset = "0xA0BE50", VA = "0x10A0CA50")]
			private object ConvertUInt64(ulong obj)
			{
				return null;
			}

			// Token: 0x06000A12 RID: 2578 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A12")]
			[Address(RVA = "0xA0C0E0", Offset = "0xA0B4E0", VA = "0x10A0C0E0")]
			private object ConvertDouble(double obj)
			{
				return null;
			}
		}

		// Token: 0x020001FE RID: 510
		[Token(Token = "0x20001FE")]
		internal sealed class ToUnderlying : NumericConvertInstruction
		{
			// Token: 0x17000216 RID: 534
			// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000216")]
			public override string InstructionName
			{
				[Token(Token = "0x6000A13")]
				[Address(RVA = "0xA1DCB0", Offset = "0xA1D0B0", VA = "0x10A1DCB0", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000A14 RID: 2580 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000A14")]
			[Address(RVA = "0xA1DC80", Offset = "0xA1D080", VA = "0x10A1DC80")]
			public ToUnderlying(TypeCode to, bool isLiftedToNull)
			{
			}

			// Token: 0x06000A15 RID: 2581 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000A15")]
			[Address(RVA = "0xA1D970", Offset = "0xA1CD70", VA = "0x10A1D970", Slot = "10")]
			protected override object Convert(object obj)
			{
				return null;
			}
		}
	}
}
