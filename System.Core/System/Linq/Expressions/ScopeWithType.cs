using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000068 RID: 104
	[Token(Token = "0x2000068")]
	internal sealed class ScopeWithType : ScopeN
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002B3")]
		[Address(RVA = "0xFE2B00", Offset = "0xFE1F00", VA = "0x10FE2B00")]
		internal ScopeWithType(IReadOnlyList<ParameterExpression> variables, IReadOnlyList<Expression> expressions, Type type)
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005B")]
		public sealed override Type Type
		{
			[Token(Token = "0x60002B4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002B5")]
		[Address(RVA = "0xFE29C0", Offset = "0xFE1DC0", VA = "0x10FE29C0", Slot = "14")]
		internal override BlockExpression Rewrite(ReadOnlyCollection<ParameterExpression> variables, Expression[] args)
		{
			return null;
		}

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CB")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
