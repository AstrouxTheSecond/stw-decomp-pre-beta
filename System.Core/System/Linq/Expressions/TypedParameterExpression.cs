using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x20000B3")]
	internal class TypedParameterExpression : ParameterExpression
	{
		// Token: 0x060004BF RID: 1215 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004BF")]
		[Address(RVA = "0xFE4DD0", Offset = "0xFE41D0", VA = "0x10FE4DD0")]
		internal TypedParameterExpression(Type type, string name)
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DD")]
		public sealed override Type Type
		{
			[Token(Token = "0x60004C0")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0400019C RID: 412
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400019C")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
