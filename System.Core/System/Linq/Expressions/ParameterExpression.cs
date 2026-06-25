using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a named parameter expression.</summary>
	// Token: 0x020000B1 RID: 177
	[Token(Token = "0x20000B1")]
	[DebuggerTypeProxy(typeof(Expression.ParameterExpressionProxy))]
	public class ParameterExpression : Expression
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0xFE08A0", Offset = "0xFDFCA0", VA = "0x10FE08A0")]
		internal ParameterExpression(string name)
		{
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0xFE03E0", Offset = "0xFDF7E0", VA = "0x10FE03E0")]
		internal static ParameterExpression Make(Type type, string name, bool isByRef)
		{
			return null;
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.ParameterExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D9")]
		public override Type Type
		{
			[Token(Token = "0x60004B7")]
			[Address(RVA = "0xFE0900", Offset = "0xFDFD00", VA = "0x10FE0900", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x170000DA")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x60004B8")]
			[Address(RVA = "0x81C8A0", Offset = "0x81BCA0", VA = "0x1081C8A0", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the name of the parameter or variable.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the name of the parameter.</returns>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DB")]
		public string Name
		{
			[Token(Token = "0x60004B9")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates that this ParameterExpression is to be treated as a <see langword="ByRef" /> parameter.</summary>
		/// <returns>True if this ParameterExpression is a <see langword="ByRef" /> parameter, otherwise false.</returns>
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x170000DC")]
		public bool IsByRef
		{
			[Token(Token = "0x60004BA")]
			[Address(RVA = "0x4508D0", Offset = "0x44FCD0", VA = "0x104508D0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Token(Token = "0x60004BB")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "10")]
		internal virtual bool GetIsByRef()
		{
			return default(bool);
		}

		/// <summary>Dispatches to the specific visit method for this node type. For example, <see cref="T:System.Linq.Expressions.MethodCallExpression" /> calls the <see cref="M:System.Linq.Expressions.ExpressionVisitor.VisitMethodCall(System.Linq.Expressions.MethodCallExpression)" />.</summary>
		/// <param name="visitor">The visitor to visit this node with.</param>
		/// <returns>The result of visiting this node.</returns>
		// Token: 0x060004BC RID: 1212 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BC")]
		[Address(RVA = "0xFE03B0", Offset = "0xFDF7B0", VA = "0x10FE03B0", Slot = "9")]
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return null;
		}

		// Token: 0x0400019B RID: 411
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400019B")]
		[CompilerGenerated]
		private readonly string <Name>k__BackingField;
	}
}
