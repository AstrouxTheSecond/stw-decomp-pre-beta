using System;
using System.Collections;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	internal interface IWrappedCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000136 RID: 310
		[Token(Token = "0x17000047")]
		[Attribute(Name = "NullableAttribute", RVA = "0x13F70", Offset = "0x13370")]
		object UnderlyingCollection { [Token(Token = "0x6000136")] [Address(Slot = "0")] [Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")] get; }
	}
}
