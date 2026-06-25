using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008F RID: 143
	[Token(Token = "0x200008F")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ISerializationBinder
	{
		// Token: 0x060002EA RID: 746
		[Token(Token = "0x60002EA")]
		[Address(Slot = "0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		void BindToName([Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")] Type serializedType, out string assemblyName, out string typeName);
	}
}
