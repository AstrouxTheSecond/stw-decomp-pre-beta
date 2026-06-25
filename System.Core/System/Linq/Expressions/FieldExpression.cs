using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x02000099 RID: 153
	[Token(Token = "0x2000099")]
	internal sealed class FieldExpression : MemberExpression
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000459")]
		[Address(RVA = "0x9BE630", Offset = "0x9BDA30", VA = "0x109BE630")]
		public FieldExpression(Expression expression, FieldInfo member)
		{
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045A")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "10")]
		internal override MemberInfo GetMember()
		{
			return null;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B7")]
		public sealed override Type Type
		{
			[Token(Token = "0x600045B")]
			[Address(RVA = "0x9BE650", Offset = "0x9BDA50", VA = "0x109BE650", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000176 RID: 374
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000176")]
		private readonly FieldInfo _field;
	}
}
