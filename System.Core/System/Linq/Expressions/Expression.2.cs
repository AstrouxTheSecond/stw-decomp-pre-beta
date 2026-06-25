using System;
using System.Diagnostics.CodeAnalysis;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a strongly typed lambda expression as a data structure in the form of an expression tree. This class cannot be inherited.</summary>
	/// <typeparam name="TDelegate">The type of the delegate that the <see cref="T:System.Linq.Expressions.Expression`1" /> represents.</typeparam>
	// Token: 0x0200008B RID: 139
	[Token(Token = "0x200008B")]
	public class Expression<TDelegate> : LambdaExpression
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000424")]
		[Address(RVA = "0xAF1B80", Offset = "0xAF0F80", VA = "0x10AF1B80")]
		internal Expression(Expression body)
		{
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A1")]
		internal sealed override Type TypeCore
		{
			[Token(Token = "0x6000425")]
			[Address(RVA = "0xAF1C00", Offset = "0xAF1000", VA = "0x10AF1C00", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A2")]
		internal override Type PublicType
		{
			[Token(Token = "0x6000426")]
			[Address(RVA = "0xAF1BA0", Offset = "0xAF0FA0", VA = "0x10AF1BA0", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Compiles the lambda expression described by the expression tree into executable code and produces a delegate that represents the lambda expression.</summary>
		/// <returns>A delegate of type <paramref name="TDelegate" /> that represents the compiled lambda expression described by the <see cref="T:System.Linq.Expressions.Expression`1" />.</returns>
		// Token: 0x06000427 RID: 1063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000427")]
		[Address(RVA = "0xAF1B10", Offset = "0xAF0F10", VA = "0x10AF1B10")]
		public new TDelegate Compile()
		{
			return null;
		}

		/// <summary>Compiles the lambda expression described by the expression tree into interpreted or compiled code and produces a delegate that represents the lambda expression.</summary>
		/// <param name="preferInterpretation">
		///   <see langword="true" /> to indicate that the expression should be compiled to an interpreted form, if it is available; <see langword="false" /> otherwise.</param>
		/// <returns>A delegate that represents the compiled lambda expression described by the <see cref="T:System.Linq.Expressions.Expression`1" />.</returns>
		// Token: 0x06000428 RID: 1064 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000428")]
		[Address(RVA = "0xAF1A60", Offset = "0xAF0E60", VA = "0x10AF1A60")]
		public new TDelegate Compile(bool preferInterpretation)
		{
			return null;
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000429")]
		[Address(RVA = "0xAF1B40", Offset = "0xAF0F40", VA = "0x10AF1B40", Slot = "18")]
		[ExcludeFromCodeCoverage]
		internal virtual Expression<TDelegate> Rewrite(Expression body, ParameterExpression[] parameters)
		{
			return null;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600042A")]
		[Address(RVA = "0xAF1A20", Offset = "0xAF0E20", VA = "0x10AF1A20", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}
	}
}
