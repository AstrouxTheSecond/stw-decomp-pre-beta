using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Linq.Expressions
{
	// Token: 0x020000B0 RID: 176
	[Token(Token = "0x20000B0")]
	internal sealed class NewValueTypeExpression : NewExpression
	{
		// Token: 0x060004B3 RID: 1203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0xFE0310", Offset = "0xFDF710", VA = "0x10FE0310")]
		internal NewValueTypeExpression(Type type, ReadOnlyCollection<Expression> arguments, ReadOnlyCollection<MemberInfo> members)
		{
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000D8")]
		public sealed override Type Type
		{
			[Token(Token = "0x60004B4")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "5")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0400019A RID: 410
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400019A")]
		[CompilerGenerated]
		private readonly Type <Type>k__BackingField;
	}
}
