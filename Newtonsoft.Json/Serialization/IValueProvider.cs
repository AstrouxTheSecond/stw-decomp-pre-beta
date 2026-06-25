using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000091 RID: 145
	[Token(Token = "0x2000091")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IValueProvider
	{
		// Token: 0x060002ED RID: 749
		[Token(Token = "0x60002ED")]
		[Address(Slot = "0")]
		object GetValue(object target);
	}
}
