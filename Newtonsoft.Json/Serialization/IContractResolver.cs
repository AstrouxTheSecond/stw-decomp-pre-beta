using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008D RID: 141
	[Token(Token = "0x200008D")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IContractResolver
	{
		// Token: 0x060002E7 RID: 743
		[Token(Token = "0x60002E7")]
		[Address(Slot = "0")]
		JsonContract ResolveContract(Type type);
	}
}
