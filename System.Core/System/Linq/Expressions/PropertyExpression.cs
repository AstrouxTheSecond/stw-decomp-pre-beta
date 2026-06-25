using System;
using System.Reflection;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x0200009A RID: 154
	[Token(Token = "0x200009A")]
	internal sealed class PropertyExpression : MemberExpression
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600045C")]
		[Address(RVA = "0x9BE630", Offset = "0x9BDA30", VA = "0x109BE630")]
		public PropertyExpression(Expression expression, PropertyInfo member)
		{
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045D")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "10")]
		internal override MemberInfo GetMember()
		{
			return null;
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		public sealed override Type Type
		{
			[Token(Token = "0x600045E")]
			[Address(RVA = "0xFE0950", Offset = "0xFDFD50", VA = "0x10FE0950", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000177 RID: 375
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000177")]
		private readonly PropertyInfo _property;
	}
}
