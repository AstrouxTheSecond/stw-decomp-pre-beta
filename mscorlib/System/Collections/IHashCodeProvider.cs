using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Supplies a hash code for an object, using a custom hash function.</summary>
	// Token: 0x02000563 RID: 1379
	[Token(Token = "0x2000563")]
	[Obsolete]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x30790", Offset = "0x2FB90")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x30790", Offset = "0x2FB90")]
	public interface IHashCodeProvider
	{
		/// <summary>Returns a hash code for the specified object.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> for which a hash code is to be returned.</param>
		/// <returns>A hash code for the specified object.</returns>
		/// <exception cref="T:System.ArgumentNullException">The type of <paramref name="obj" /> is a reference type and <paramref name="obj" /> is <see langword="null" />.</exception>
		// Token: 0x06002870 RID: 10352
		[Token(Token = "0x6002870")]
		[Address(Slot = "0")]
		int GetHashCode(object obj);
	}
}
