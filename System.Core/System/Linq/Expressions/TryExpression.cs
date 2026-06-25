using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a try/catch/finally/fault block.</summary>
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x20000BC")]
	[DebuggerTypeProxy(typeof(Expression.TryExpressionProxy))]
	public sealed class TryExpression : Expression
	{
		// Token: 0x06000553 RID: 1363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000553")]
		[Address(RVA = "0xFE4BA0", Offset = "0xFE3FA0", VA = "0x10FE4BA0")]
		internal TryExpression(Type type, Expression body, Expression @finally, Expression fault, ReadOnlyCollection<CatchBlock> handlers)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.TryExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000125")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000554")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x17000126")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000555")]
			[Address(RVA = "0x244BF0", Offset = "0x243FF0", VA = "0x10244BF0", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.Expression" /> representing the body of the try block.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> representing the body of the try block.</returns>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000127")]
		public Expression Body
		{
			[Token(Token = "0x6000556")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Linq.Expressions.CatchBlock" /> expressions associated with the try block.</summary>
		/// <returns>The collection of <see cref="T:System.Linq.Expressions.CatchBlock" /> expressions associated with the try block.</returns>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000128")]
		public ReadOnlyCollection<CatchBlock> Handlers
		{
			[Token(Token = "0x6000557")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.Expression" /> representing the finally block.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> representing the finally block.</returns>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000129")]
		public Expression Finally
		{
			[Token(Token = "0x6000558")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.Expression" /> representing the fault block.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> representing the fault block.</returns>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012A")]
		public Expression Fault
		{
			[Token(Token = "0x6000559")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055A")]
		[Address(RVA = "0xFE4AA0", Offset = "0xFE3EA0", VA = "0x10FE4AA0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		/// <summary>Creates a new expression that is like this one, but using the supplied children. If all of the children are the same, it will return this expression.</summary>
		/// <param name="body">The <see cref="P:System.Linq.Expressions.TryExpression.Body" /> property of the result.</param>
		/// <param name="handlers">The <see cref="P:System.Linq.Expressions.TryExpression.Handlers" /> property of the result.</param>
		/// <param name="finally">The <see cref="P:System.Linq.Expressions.TryExpression.Finally" /> property of the result.</param>
		/// <param name="fault">The <see cref="P:System.Linq.Expressions.TryExpression.Fault" /> property of the result.</param>
		/// <returns>This expression if no children are changed or an expression with the updated children.</returns>
		// Token: 0x0600055B RID: 1371 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600055B")]
		[Address(RVA = "0xFE4AD0", Offset = "0xFE3ED0", VA = "0x10FE4AD0")]
		public TryExpression Update(Expression body, IEnumerable<CatchBlock> handlers, Expression @finally, Expression fault)
		{
			return null;
		}

		// Token: 0x040001A9 RID: 425
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A9")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;

		// Token: 0x040001AA RID: 426
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001AA")]
		[CompilerGenerated]
		private readonly Expression <Body>k__BackingField;

		// Token: 0x040001AB RID: 427
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001AB")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<CatchBlock> <Handlers>k__BackingField;

		// Token: 0x040001AC RID: 428
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001AC")]
		[CompilerGenerated]
		private readonly Expression <Finally>k__BackingField;

		// Token: 0x040001AD RID: 429
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001AD")]
		[CompilerGenerated]
		private readonly Expression <Fault>k__BackingField;
	}
}
