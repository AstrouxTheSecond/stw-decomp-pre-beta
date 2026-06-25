using System;
using System.Collections;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x2000044")]
	internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000152 RID: 338
		[Token(Token = "0x1700004A")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		object UnderlyingDictionary { [Token(Token = "0x6000152")] [Address(Slot = "0")] [Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")] get; }
	}
}
