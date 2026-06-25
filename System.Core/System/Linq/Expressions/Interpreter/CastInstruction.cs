using System;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x02000233 RID: 563
	[Token(Token = "0x2000233")]
	internal abstract class CastInstruction : Instruction
	{
		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00005DC0 File Offset: 0x00003FC0
		[Token(Token = "0x1700023C")]
		public override int ConsumedStack
		{
			[Token(Token = "0x6000AAB")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00005DD8 File Offset: 0x00003FD8
		[Token(Token = "0x1700023D")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000AAC")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000AAD RID: 2733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700023E")]
		public override string InstructionName
		{
			[Token(Token = "0x6000AAD")]
			[Address(RVA = "0x9B5A70", Offset = "0x9B4E70", VA = "0x109B5A70", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AAE")]
		[Address(RVA = "0x9B55A0", Offset = "0x9B49A0", VA = "0x109B55A0")]
		public static Instruction Create(Type t)
		{
			return null;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		protected CastInstruction()
		{
		}

		// Token: 0x040003CF RID: 975
		[Token(Token = "0x40003CF")]
		private static CastInstruction s_Boolean;

		// Token: 0x040003D0 RID: 976
		[Token(Token = "0x40003D0")]
		private static CastInstruction s_Byte;

		// Token: 0x040003D1 RID: 977
		[Token(Token = "0x40003D1")]
		private static CastInstruction s_Char;

		// Token: 0x040003D2 RID: 978
		[Token(Token = "0x40003D2")]
		private static CastInstruction s_DateTime;

		// Token: 0x040003D3 RID: 979
		[Token(Token = "0x40003D3")]
		private static CastInstruction s_Decimal;

		// Token: 0x040003D4 RID: 980
		[Token(Token = "0x40003D4")]
		private static CastInstruction s_Double;

		// Token: 0x040003D5 RID: 981
		[Token(Token = "0x40003D5")]
		private static CastInstruction s_Int16;

		// Token: 0x040003D6 RID: 982
		[Token(Token = "0x40003D6")]
		private static CastInstruction s_Int32;

		// Token: 0x040003D7 RID: 983
		[Token(Token = "0x40003D7")]
		private static CastInstruction s_Int64;

		// Token: 0x040003D8 RID: 984
		[Token(Token = "0x40003D8")]
		private static CastInstruction s_SByte;

		// Token: 0x040003D9 RID: 985
		[Token(Token = "0x40003D9")]
		private static CastInstruction s_Single;

		// Token: 0x040003DA RID: 986
		[Token(Token = "0x40003DA")]
		private static CastInstruction s_String;

		// Token: 0x040003DB RID: 987
		[Token(Token = "0x40003DB")]
		private static CastInstruction s_UInt16;

		// Token: 0x040003DC RID: 988
		[Token(Token = "0x40003DC")]
		private static CastInstruction s_UInt32;

		// Token: 0x040003DD RID: 989
		[Token(Token = "0x40003DD")]
		private static CastInstruction s_UInt64;

		// Token: 0x02000234 RID: 564
		[Token(Token = "0x2000234")]
		private sealed class CastInstructionT<T> : CastInstruction
		{
			// Token: 0x06000AB0 RID: 2736 RVA: 0x00005DF0 File Offset: 0x00003FF0
			[Token(Token = "0x6000AB0")]
			[Address(RVA = "0xAF0710", Offset = "0xAEFB10", VA = "0x10AF0710", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000AB1 RID: 2737 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AB1")]
			[Address(RVA = "0xAF0A40", Offset = "0xAEFE40", VA = "0x10AF0A40")]
			public CastInstructionT()
			{
			}
		}

		// Token: 0x02000235 RID: 565
		[Token(Token = "0x2000235")]
		private abstract class CastInstructionNoT : CastInstruction
		{
			// Token: 0x06000AB2 RID: 2738 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AB2")]
			[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
			protected CastInstructionNoT(Type t)
			{
			}

			// Token: 0x06000AB3 RID: 2739 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AB3")]
			[Address(RVA = "0x9B5420", Offset = "0x9B4820", VA = "0x109B5420")]
			public new static CastInstruction Create(Type t)
			{
				return null;
			}

			// Token: 0x06000AB4 RID: 2740 RVA: 0x00005E08 File Offset: 0x00004008
			[Token(Token = "0x6000AB4")]
			[Address(RVA = "0x9B54A0", Offset = "0x9B48A0", VA = "0x109B54A0", Slot = "8")]
			public override int Run(InterpretedFrame frame)
			{
				return 0;
			}

			// Token: 0x06000AB5 RID: 2741
			[Token(Token = "0x6000AB5")]
			[Address(Slot = "10")]
			protected abstract void ConvertNull(InterpretedFrame frame);

			// Token: 0x040003DE RID: 990
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003DE")]
			private readonly Type _t;

			// Token: 0x02000236 RID: 566
			[Token(Token = "0x2000236")]
			private sealed class Ref : CastInstruction.CastInstructionNoT
			{
				// Token: 0x06000AB6 RID: 2742 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000AB6")]
				[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
				public Ref(Type t)
				{
				}

				// Token: 0x06000AB7 RID: 2743 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000AB7")]
				[Address(RVA = "0x9C2550", Offset = "0x9C1950", VA = "0x109C2550", Slot = "10")]
				protected override void ConvertNull(InterpretedFrame frame)
				{
				}
			}

			// Token: 0x02000237 RID: 567
			[Token(Token = "0x2000237")]
			private sealed class Value : CastInstruction.CastInstructionNoT
			{
				// Token: 0x06000AB8 RID: 2744 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000AB8")]
				[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
				public Value(Type t)
				{
				}

				// Token: 0x06000AB9 RID: 2745 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000AB9")]
				[Address(RVA = "0x9C26A0", Offset = "0x9C1AA0", VA = "0x109C26A0", Slot = "10")]
				protected override void ConvertNull(InterpretedFrame frame)
				{
				}
			}
		}
	}
}
