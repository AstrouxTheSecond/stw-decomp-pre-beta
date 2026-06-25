using System;
using Cpp2IlInjected;

namespace Newtonsoft.Json
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IArrayPool<T>
	{
		// Token: 0x0600000E RID: 14
		[Token(Token = "0x600000E")]
		[Address(Slot = "0")]
		T[] Rent(int minimumLength);

		// Token: 0x0600000F RID: 15
		[Token(Token = "0x600000F")]
		[Address(Slot = "1")]
		void Return([Attribute(Name = "NullableAttribute", RVA = "0x10860", Offset = "0xFC60")] T[] array);
	}
}
