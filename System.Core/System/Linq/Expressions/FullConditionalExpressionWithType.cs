using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000071 RID: 113
	[Token(Token = "0x2000071")]
	internal sealed class FullConditionalExpressionWithType : FullConditionalExpression
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0x9BE800", Offset = "0x9BDC00", VA = "0x109BE800")]
		internal FullConditionalExpressionWithType(Expression test, Expression ifTrue, Expression ifFalse, Type type)
		{
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006A")]
		public sealed override Type Type
		{
			[Token(Token = "0x60002E2")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x040000DE RID: 222
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000DE")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
