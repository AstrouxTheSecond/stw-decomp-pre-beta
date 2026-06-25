using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Describes a lambda expression. This captures a block of code that is similar to a .NET method body.</summary>
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	[DebuggerTypeProxy(typeof(Expression.LambdaExpressionProxy))]
	public abstract class LambdaExpression : Expression, IParameterProvider
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000412")]
		[Address(RVA = "0xA0E930", Offset = "0xA0DD30", VA = "0x10A0E930")]
		internal LambdaExpression(Expression body)
		{
		}

		/// <summary>Gets the static type of the expression that this <see cref="T:System.Linq.Expressions.Expression" /> represents.</summary>
		/// <returns>The <see cref="P:System.Linq.Expressions.LambdaExpression.Type" /> that represents the static type of the expression.</returns>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000095")]
		public sealed override Type Type
		{
			[Token(Token = "0x6000413")]
			[Address(RVA = "0x451A00", Offset = "0x450E00", VA = "0x10451A00", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000414 RID: 1044
		[Token(Token = "0x17000096")]
		internal abstract Type TypeCore { [Token(Token = "0x6000414")] [Address(Slot = "12")] get; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000415 RID: 1045
		[Token(Token = "0x17000097")]
		internal abstract Type PublicType { [Token(Token = "0x6000415")] [Address(Slot = "13")] get; }

		/// <summary>Returns the node type of this <see cref="T:System.Linq.Expressions.Expression" />.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.ExpressionType" /> that represents this expression.</returns>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00002CA0 File Offset: 0x00000EA0
		[Token(Token = "0x17000098")]
		public sealed override ExpressionType NodeType
		{
			[Token(Token = "0x6000416")]
			[Address(RVA = "0x820550", Offset = "0x81F950", VA = "0x10820550", Slot = "4")]
			get
			{
				return ExpressionType.Add;
			}
		}

		/// <summary>Gets the name of the lambda expression.</summary>
		/// <returns>The name of the lambda expression.</returns>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000099")]
		public string Name
		{
			[Token(Token = "0x6000417")]
			[Address(RVA = "0xA0E990", Offset = "0xA0DD90", VA = "0x10A0E990")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009A")]
		internal virtual string NameCore
		{
			[Token(Token = "0x6000418")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "14")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the body of the lambda expression.</summary>
		/// <returns>An <see cref="T:System.Linq.Expressions.Expression" /> that represents the body of the lambda expression.</returns>
		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009B")]
		public Expression Body
		{
			[Token(Token = "0x6000419")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the return type of the lambda expression.</summary>
		/// <returns>The <see cref="T:System.Type" /> object representing the type of the lambda expression.</returns>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009C")]
		public Type ReturnType
		{
			[Token(Token = "0x600041A")]
			[Address(RVA = "0xA0E9F0", Offset = "0xA0DDF0", VA = "0x10A0E9F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value that indicates if the lambda expression will be compiled with the tail call optimization.</summary>
		/// <returns>True if the lambda expression will be compiled with the tail call optimization, otherwise false.</returns>
		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x1700009D")]
		public bool TailCall
		{
			[Token(Token = "0x600041B")]
			[Address(RVA = "0x7F7EE0", Offset = "0x7F72E0", VA = "0x107F7EE0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00002CD0 File Offset: 0x00000ED0
		[Token(Token = "0x1700009E")]
		internal virtual bool TailCallCore
		{
			[Token(Token = "0x600041C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041D")]
		[Address(RVA = "0xA0E910", Offset = "0xA0DD10", VA = "0x10A0E910", Slot = "10")]
		[ExcludeFromCodeCoverage]
		ParameterExpression IParameterProvider.GetParameter(int index)
		{
			return null;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600041E")]
		[Address(RVA = "0xA0E8D0", Offset = "0xA0DCD0", VA = "0x10A0E8D0", Slot = "16")]
		[ExcludeFromCodeCoverage]
		internal virtual ParameterExpression GetParameter(int index)
		{
			return null;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[Token(Token = "0x1700009F")]
		[ExcludeFromCodeCoverage]
		int IParameterProvider.ParameterCount
		{
			[Token(Token = "0x600041F")]
			[Address(RVA = "0x48D040", Offset = "0x48C440", VA = "0x1048D040", Slot = "11")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00002D00 File Offset: 0x00000F00
		[Token(Token = "0x170000A0")]
		[ExcludeFromCodeCoverage]
		internal virtual int ParameterCount
		{
			[Token(Token = "0x6000420")]
			[Address(RVA = "0xA0E9B0", Offset = "0xA0DDB0", VA = "0x10A0E9B0", Slot = "17")]
			get
			{
				return 0;
			}
		}

		/// <summary>Produces a delegate that represents the lambda expression.</summary>
		/// <returns>A <see cref="T:System.Delegate" /> that contains the compiled version of the lambda expression.</returns>
		// Token: 0x06000421 RID: 1057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000421")]
		[Address(RVA = "0xA0E7A0", Offset = "0xA0DBA0", VA = "0x10A0E7A0")]
		public Delegate Compile()
		{
			return null;
		}

		/// <summary>Produces an interpreted or compiled delegate that represents the lambda expression. </summary>
		/// <param name="preferInterpretation">
		///   <see langword="true" /> to indicate that the expression should be compiled to an interpreted form, if it's available; otherwise, <see langword="false" />.</param>
		/// <returns>A delegate that represents the compiled lambda expression described by the <see cref="T:System.Linq.Expressions.LambdaExpression" /> object.</returns>
		// Token: 0x06000422 RID: 1058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000422")]
		[Address(RVA = "0xA0E7A0", Offset = "0xA0DBA0", VA = "0x10A0E7A0")]
		public Delegate Compile(bool preferInterpretation)
		{
			return null;
		}

		/// <summary>Produces a delegate that represents the lambda expression.</summary>
		/// <param name="debugInfoGenerator">Debugging information generator used by the compiler to mark sequence points and annotate local variables.</param>
		/// <returns>A delegate containing the compiled version of the lambda.</returns>
		// Token: 0x06000423 RID: 1059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000423")]
		[Address(RVA = "0xA0E7A0", Offset = "0xA0DBA0", VA = "0x10A0E7A0")]
		public Delegate Compile(DebugInfoGenerator debugInfoGenerator)
		{
			return null;
		}

		// Token: 0x0400015F RID: 351
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400015F")]
		private readonly Expression _body;
	}
}
