using System;
using System.Reflection;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008B RID: 139
	[Token(Token = "0x200008B")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public class ExpressionValueProvider : IValueProvider
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x43D560", Offset = "0x43C960", VA = "0x1043D560")]
		public ExpressionValueProvider(MemberInfo memberInfo)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0x43D380", Offset = "0x43C780", VA = "0x1043D380", Slot = "4")]
		public object GetValue(object target)
		{
			return null;
		}

		// Token: 0x040001DF RID: 479
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001DF")]
		private readonly MemberInfo _memberInfo;

		// Token: 0x040001E0 RID: 480
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001E0")]
		[Attribute(Name = "NullableAttribute", RVA = "0x32980", Offset = "0x31D80")]
		private Func<object, object> _getter;
	}
}
