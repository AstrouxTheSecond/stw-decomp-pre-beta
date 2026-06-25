using System;
using System.Dynamic;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200004A")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	internal class NoThrowGetBinderMember : GetMemberBinder
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0xFFF4A0", Offset = "0xFFE8A0", VA = "0x10FFF4A0")]
		public NoThrowGetBinderMember(GetMemberBinder innerBinder)
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000184")]
		[Address(RVA = "0xFFF370", Offset = "0xFFE770", VA = "0x10FFF370", Slot = "9")]
		public override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, [Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")] DynamicMetaObject errorSuggestion)
		{
			return null;
		}

		// Token: 0x04000160 RID: 352
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000160")]
		private readonly GetMemberBinder _innerBinder;
	}
}
