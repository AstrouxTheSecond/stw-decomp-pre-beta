using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000020 RID: 32
	[Token(Token = "0x2000020")]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
	public sealed class JsonObjectAttribute : JsonContainerAttribute
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000020A0 File Offset: 0x000002A0
		[Token(Token = "0x1700000E")]
		public MemberSerialization MemberSerialization
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return MemberSerialization.OptOut;
			}
		}

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400003E")]
		private MemberSerialization _memberSerialization;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400003F")]
		internal MissingMemberHandling? _missingMemberHandling;

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000040")]
		internal Required? _itemRequired;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000041")]
		internal NullValueHandling? _itemNullValueHandling;
	}
}
