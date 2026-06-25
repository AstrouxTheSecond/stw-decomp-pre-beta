using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000065 RID: 101
	[Token(Token = "0x2000065")]
	internal class ScopeExpression : BlockExpression
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0xFE27B0", Offset = "0xFE1BB0", VA = "0x10FE27B0")]
		internal ScopeExpression(IReadOnlyList<ParameterExpression> variables)
		{
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0xFE2700", Offset = "0xFE1B00", VA = "0x10FE2700", Slot = "13")]
		internal override ReadOnlyCollection<ParameterExpression> GetOrMakeVariables()
		{
			return null;
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000057")]
		protected IReadOnlyList<ParameterExpression> VariablesList
		{
			[Token(Token = "0x60002A5")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0xFE2740", Offset = "0xFE1B40", VA = "0x10FE2740")]
		internal IReadOnlyList<ParameterExpression> ReuseOrValidateVariables(ReadOnlyCollection<ParameterExpression> variables)
		{
			return null;
		}

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000C8")]
		private IReadOnlyList<ParameterExpression> _variables;
	}
}
