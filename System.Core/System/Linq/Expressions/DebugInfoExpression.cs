using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Emits or clears a sequence point for debug information. This allows the debugger to highlight the correct source code when debugging.</summary>
	// Token: 0x02000074 RID: 116
	[Token(Token = "0x2000074")]
	[DebuggerTypeProxy(typeof(Expression.DebugInfoExpressionProxy))]
	public class DebugInfoExpression : Expression
	{
		/// <summary>Gets the start line of this <see cref="T:System.Linq.Expressions.DebugInfoExpression" />.</summary>
		/// <returns>The number of the start line of the code that was used to generate the wrapped expression.</returns>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x1700006F")]
		[ExcludeFromCodeCoverage]
		public virtual int StartLine
		{
			[Token(Token = "0x60002EA")]
			[Address(RVA = "0x4530A0", Offset = "0x4524A0", VA = "0x104530A0", Slot = "10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the end line of this <see cref="T:System.Linq.Expressions.DebugInfoExpression" />.</summary>
		/// <returns>The number of the end line of the code that was used to generate the wrapped expression.</returns>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x17000070")]
		[ExcludeFromCodeCoverage]
		public virtual int EndLine
		{
			[Token(Token = "0x60002EB")]
			[Address(RVA = "0x453020", Offset = "0x452420", VA = "0x10453020", Slot = "11")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Linq.Expressions.SymbolDocumentInfo" /> that represents the source file.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.SymbolDocumentInfo" /> that represents the source file.</returns>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000071")]
		public SymbolDocumentInfo Document
		{
			[Token(Token = "0x60002EC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the value to indicate if the <see cref="T:System.Linq.Expressions.DebugInfoExpression" /> is for clearing a sequence point.</summary>
		/// <returns>True if the <see cref="T:System.Linq.Expressions.DebugInfoExpression" /> is for clearing a sequence point, otherwise false.</returns>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x17000072")]
		[ExcludeFromCodeCoverage]
		public virtual bool IsClear
		{
			[Token(Token = "0x60002ED")]
			[Address(RVA = "0x453060", Offset = "0x452460", VA = "0x10453060", Slot = "12")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x040000E1 RID: 225
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000E1")]
		[CompilerGenerated]
		private readonly SymbolDocumentInfo <Document>k__BackingField;
	}
}
