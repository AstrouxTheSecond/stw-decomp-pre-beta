using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides a mechanism for retrieving an object to control formatting.</summary>
	// Token: 0x02000103 RID: 259
	[Token(Token = "0x2000103")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IFormatProvider
	{
		/// <summary>Returns an object that provides formatting services for the specified type.</summary>
		/// <param name="formatType">An object that specifies the type of format object to return.</param>
		/// <returns>An instance of the object specified by <paramref name="formatType" />, if the <see cref="T:System.IFormatProvider" /> implementation can supply that type of object; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000907 RID: 2311
		[Token(Token = "0x6000907")]
		[Address(Slot = "0")]
		object GetFormat(Type formatType);
	}
}
