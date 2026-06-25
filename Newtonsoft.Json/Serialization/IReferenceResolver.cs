using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x0200008E RID: 142
	[Token(Token = "0x200008E")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IReferenceResolver
	{
		// Token: 0x060002E8 RID: 744
		[Token(Token = "0x60002E8")]
		[Address(Slot = "0")]
		string GetReference(object context, object value);

		// Token: 0x060002E9 RID: 745
		[Token(Token = "0x60002E9")]
		[Address(Slot = "1")]
		bool IsReferenced(object context, object value);
	}
}
