using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Supports cloning, which creates a new instance of a class with the same value as an existing instance.</summary>
	// Token: 0x020000FC RID: 252
	[Token(Token = "0x20000FC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface ICloneable
	{
		/// <summary>Creates a new object that is a copy of the current instance.</summary>
		/// <returns>A new object that is a copy of this instance.</returns>
		// Token: 0x060008F0 RID: 2288
		[Token(Token = "0x60008F0")]
		[Address(Slot = "0")]
		object Clone();
	}
}
