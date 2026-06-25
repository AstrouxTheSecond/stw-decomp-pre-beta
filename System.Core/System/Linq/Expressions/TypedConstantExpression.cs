using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000073 RID: 115
	[Token(Token = "0x2000073")]
	internal class TypedConstantExpression : ConstantExpression
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0xFE4DB0", Offset = "0xFE41B0", VA = "0x10FE4DB0")]
		internal TypedConstantExpression(object value, Type type)
		{
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006E")]
		public sealed override Type Type
		{
			[Token(Token = "0x60002E9")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x040000E0 RID: 224
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000E0")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
