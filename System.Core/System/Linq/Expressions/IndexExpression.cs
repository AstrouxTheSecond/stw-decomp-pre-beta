using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents indexing a property or array.</summary>
	// Token: 0x0200007F RID: 127
	[Token(Token = "0x200007F")]
	[DebuggerTypeProxy(typeof(Expression.IndexExpressionProxy))]
	public sealed class IndexExpression : Expression, IArgumentProvider
	{
		// Token: 0x060003DA RID: 986 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003DA")]
		[Address(RVA = "0x9C19F0", Offset = "0x9C0DF0", VA = "0x109C19F0")]
		internal IndexExpression(Expression instance, PropertyInfo indexer, IReadOnlyList<Expression> arguments)
		{
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x1700007F")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60003DB")]
			[Address(RVA = "0x9C1AB0", Offset = "0x9C0EB0", VA = "0x109C1AB0", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.IndexExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000080")]
		public sealed override Type Type
		{
			[Token(Token = "0x60003DC")]
			[Address(RVA = "0x9C1AC0", Offset = "0x9C0EC0", VA = "0x109C1AC0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>An object to index.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> representing the object to index.</returns>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000081")]
		public Expression Object
		{
			[Token(Token = "0x60003DD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Reflection.PropertyInfo" /> for the property if the expression represents an indexed property, returns null otherwise.</summary>
		/// <returns>The <see cref="T:System.Reflection.PropertyInfo" /> for the property if the expression represents an indexed property, otherwise null.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000082")]
		public PropertyInfo Indexer
		{
			[Token(Token = "0x60003DE")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003DF")]
		[Address(RVA = "0x9C1930", Offset = "0x9C0D30", VA = "0x109C1930", Slot = "10")]
		public Expression GetArgument(int index)
		{
			return null;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x17000083")]
		public int ArgumentCount
		{
			[Token(Token = "0x60003E0")]
			[Address(RVA = "0x9C1A60", Offset = "0x9C0E60", VA = "0x109C1A60", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E1")]
		[Address(RVA = "0x9C1900", Offset = "0x9C0D00", VA = "0x109C1900", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003E2")]
		[Address(RVA = "0x9C1980", Offset = "0x9C0D80", VA = "0x109C1980")]
		internal Expression Rewrite(Expression instance, Expression[] arguments)
		{
			return null;
		}

		// Token: 0x04000146 RID: 326
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000146")]
		private IReadOnlyList<Expression> _arguments;

		// Token: 0x04000147 RID: 327
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000147")]
		[CompilerGenerated]
		private readonly Expression <Object>k__BackingField;

		// Token: 0x04000148 RID: 328
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000148")]
		[CompilerGenerated]
		private readonly PropertyInfo <Indexer>k__BackingField;
	}
}
