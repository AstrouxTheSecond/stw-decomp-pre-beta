using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions.Interpreter
{
	// Token: 0x0200023A RID: 570
	[Token(Token = "0x200023A")]
	internal sealed class QuoteInstruction : Instruction
	{
		// Token: 0x06000ABE RID: 2750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ABE")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public QuoteInstruction(Expression operand, Dictionary<ParameterExpression, LocalVariable> hoistedVariables)
		{
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00005E50 File Offset: 0x00004050
		[Token(Token = "0x1700023F")]
		public override int ProducedStack
		{
			[Token(Token = "0x6000ABF")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000240")]
		public override string InstructionName
		{
			[Token(Token = "0x6000AC0")]
			[Address(RVA = "0xA19B40", Offset = "0xA18F40", VA = "0x10A19B40", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00005E68 File Offset: 0x00004068
		[Token(Token = "0x6000AC1")]
		[Address(RVA = "0xA19A60", Offset = "0xA18E60", VA = "0x10A19A60", Slot = "8")]
		public override int Run(InterpretedFrame frame)
		{
			return 0;
		}

		// Token: 0x040003E1 RID: 993
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003E1")]
		private readonly Expression _operand;

		// Token: 0x040003E2 RID: 994
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003E2")]
		private readonly Dictionary<ParameterExpression, LocalVariable> _hoistedVariables;

		// Token: 0x0200023B RID: 571
		[Token(Token = "0x200023B")]
		private sealed class ExpressionQuoter : ExpressionVisitor
		{
			// Token: 0x06000AC2 RID: 2754 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AC2")]
			[Address(RVA = "0xA0D660", Offset = "0xA0CA60", VA = "0x10A0D660")]
			internal ExpressionQuoter(Dictionary<ParameterExpression, LocalVariable> hoistedVariables, InterpretedFrame frame)
			{
			}

			// Token: 0x06000AC3 RID: 2755 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AC3")]
			[Address(RVA = "0x5A1870", Offset = "0x5A0C70", VA = "0x105A1870", Slot = "15")]
			protected internal override Expression VisitLambda<T>(Expression<T> node)
			{
				return null;
			}

			// Token: 0x06000AC4 RID: 2756 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AC4")]
			[Address(RVA = "0xA0D280", Offset = "0xA0C680", VA = "0x10A0D280", Slot = "6")]
			protected internal override Expression VisitBlock(BlockExpression node)
			{
				return null;
			}

			// Token: 0x06000AC5 RID: 2757 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AC5")]
			[Address(RVA = "0xA0D3A0", Offset = "0xA0C7A0", VA = "0x10A0D3A0", Slot = "23")]
			protected override CatchBlock VisitCatchBlock(CatchBlock node)
			{
				return null;
			}

			// Token: 0x06000AC6 RID: 2758 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AC6")]
			[Address(RVA = "0xA0D4D0", Offset = "0xA0C8D0", VA = "0x10A0D4D0", Slot = "22")]
			protected internal override Expression VisitParameter(ParameterExpression node)
			{
				return null;
			}

			// Token: 0x06000AC7 RID: 2759 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000AC7")]
			[Address(RVA = "0xA0D190", Offset = "0xA0C590", VA = "0x10A0D190")]
			private IStrongBox GetBox(ParameterExpression variable)
			{
				return null;
			}

			// Token: 0x040003E3 RID: 995
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40003E3")]
			private readonly Dictionary<ParameterExpression, LocalVariable> _variables;

			// Token: 0x040003E4 RID: 996
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40003E4")]
			private readonly InterpretedFrame _frame;

			// Token: 0x040003E5 RID: 997
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40003E5")]
			private readonly Stack<HashSet<ParameterExpression>> _shadowedVars;
		}
	}
}
