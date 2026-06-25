using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a catch statement in a try block.</summary>
	// Token: 0x0200006B RID: 107
	[Token(Token = "0x200006B")]
	[DebuggerTypeProxy(typeof(Expression.CatchBlockProxy))]
	public sealed class CatchBlock
	{
		// Token: 0x060002CB RID: 715 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002CB")]
		[Address(RVA = "0x4525D0", Offset = "0x4519D0", VA = "0x104525D0")]
		internal CatchBlock(Type test, ParameterExpression variable, Expression body, Expression filter)
		{
		}

		/// <summary>Gets a reference to the <see cref="T:System.Exception" /> object caught by this handler.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ParameterExpression" /> object representing a reference to the <see cref="T:System.Exception" /> object caught by this handler.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		public ParameterExpression Variable
		{
			[Token(Token = "0x60002CC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the type of <see cref="T:System.Exception" /> this handler catches.</summary>
		/// <returns>The <see cref="T:System.Type" /> object representing the type of <see cref="T:System.Exception" /> this handler catches.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000062")]
		public Type Test
		{
			[Token(Token = "0x60002CD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the body of the catch block.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> object representing the catch body.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002CE RID: 718 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public Expression Body
		{
			[Token(Token = "0x60002CE")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the body of the <see cref="T:System.Linq.Expressions.CatchBlock" /> filter.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> object representing the body of the <see cref="T:System.Linq.Expressions.CatchBlock" /> filter.</returns>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000064")]
		public Expression Filter
		{
			[Token(Token = "0x60002CF")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.</returns>
		// Token: 0x060002D0 RID: 720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D0")]
		[Address(RVA = "0x452540", Offset = "0x451940", VA = "0x10452540", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="variable">The <see cref="P:System.Linq.Expressions.CatchBlock.Variable" /> property of the result.</param>
		/// <param name="filter">The <see cref="P:System.Linq.Expressions.CatchBlock.Filter" /> property of the result.</param>
		/// <param name="body">The <see cref="P:System.Linq.Expressions.CatchBlock.Body" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002D1")]
		[Address(RVA = "0x452550", Offset = "0x451950", VA = "0x10452550")]
		public CatchBlock Update(ParameterExpression variable, Expression filter, Expression body)
		{
			return null;
		}

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000D2")]
		[CompilerGenerated]
		private readonly ParameterExpression <Variable>k__BackingField;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000D3")]
		[CompilerGenerated]
		private readonly Type <Test>k__BackingField;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D4")]
		[CompilerGenerated]
		private readonly Expression <Body>k__BackingField;

		// Token: 0x040000D5 RID: 213
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000D5")]
		[CompilerGenerated]
		private readonly Expression <Filter>k__BackingField;
	}
}
