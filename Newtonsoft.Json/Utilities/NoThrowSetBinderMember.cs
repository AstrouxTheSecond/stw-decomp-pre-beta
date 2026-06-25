using System;
using System.Dynamic;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x200004B")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class NoThrowSetBinderMember : SetMemberBinder
	{
		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000185")]
		[Address(RVA = "0xFFF5E0", Offset = "0xFFE9E0", VA = "0x10FFF5E0")]
		public NoThrowSetBinderMember(SetMemberBinder innerBinder)
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000186")]
		[Address(RVA = "0xFFF4D0", Offset = "0xFFE8D0", VA = "0x10FFF4D0", Slot = "9")]
		public override DynamicMetaObject FallbackSetMember(DynamicMetaObject target, DynamicMetaObject value, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] DynamicMetaObject errorSuggestion)
		{
			return null;
		}

		// Token: 0x04000161 RID: 353
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000161")]
		private readonly SetMemberBinder _innerBinder;
	}
}
