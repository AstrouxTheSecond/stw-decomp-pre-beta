using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Represents a control expression that handles multiple selections by passing control to <see cref="T:System.Linq.Expressions.SwitchCase" />.</summary>
	// Token: 0x020000BA RID: 186
	[Token(Token = "0x20000BA")]
	[DebuggerTypeProxy(typeof(Expression.SwitchExpressionProxy))]
	public sealed class SwitchExpression : Expression
	{
		/// <summary>Gets the test for the switch.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> object representing the test for the switch.</returns>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000120")]
		public Expression SwitchValue
		{
			[Token(Token = "0x600054D")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Linq.Expressions.SwitchCase" /> objects for the switch.</summary>
		/// <returns>The collection of <see cref="T:System.Linq.Expressions.SwitchCase" /> objects.</returns>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000121")]
		public ReadOnlyCollection<SwitchCase> Cases
		{
			[Token(Token = "0x600054E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the test for the switch.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.Expression" /> object representing the test for the switch.</returns>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000122")]
		public Expression DefaultBody
		{
			[Token(Token = "0x600054F")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the equality comparison method, if any.</summary>
		/// <returns>The <see cref="T:System.Reflection.MethodInfo" /> object representing the equality comparison method.</returns>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000123")]
		public MethodInfo Comparison
		{
			[Token(Token = "0x6000550")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x040001A3 RID: 419
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001A3")]
		[CompilerGenerated]
		private readonly Expression <SwitchValue>k__BackingField;

		// Token: 0x040001A4 RID: 420
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001A4")]
		[CompilerGenerated]
		private readonly ReadOnlyCollection<SwitchCase> <Cases>k__BackingField;

		// Token: 0x040001A5 RID: 421
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A5")]
		[CompilerGenerated]
		private readonly Expression <DefaultBody>k__BackingField;

		// Token: 0x040001A6 RID: 422
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001A6")]
		[CompilerGenerated]
		private readonly MethodInfo <Comparison>k__BackingField;
	}
}
