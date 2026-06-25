using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	/// <summary>Used to represent the target of a <see cref="T:System.Linq.Expressions.GotoExpression" />.</summary>
	// Token: 0x02000089 RID: 137
	[Token(Token = "0x2000089")]
	public sealed class LabelTarget
	{
		// Token: 0x0600040E RID: 1038 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600040E")]
		[Address(RVA = "0x5F80F0", Offset = "0x5F74F0", VA = "0x105F80F0")]
		internal LabelTarget(Type type, string name)
		{
		}

		/// <summary>Gets the name of the label.</summary>
		/// <returns>The name of the label.</returns>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000093")]
		public string Name
		{
			[Token(Token = "0x600040F")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>The type of value that is passed when jumping to the label (or <see cref="T:System.Void" /> if no value should be passed).</summary>
		/// <returns>The <see cref="T:System.Type" /> object representing the type of the value that is passed when jumping to the label or <see cref="T:System.Void" /> if no value should be passed</returns>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000094")]
		public Type Type
		{
			[Token(Token = "0x6000410")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.</returns>
		// Token: 0x06000411 RID: 1041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000411")]
		[Address(RVA = "0xA0E750", Offset = "0xA0DB50", VA = "0x10A0E750", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400015D RID: 349
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400015D")]
		[CompilerGenerated]
		private readonly string <Name>k__BackingField;

		// Token: 0x0400015E RID: 350
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400015E")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
