using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Enumerates the elements of a nongeneric dictionary.</summary>
	// Token: 0x0200055F RID: 1375
	[Token(Token = "0x200055F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IDictionaryEnumerator : IEnumerator
	{
		/// <summary>Gets the key of the current dictionary entry.</summary>
		/// <returns>The key of the current element of the enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.IDictionaryEnumerator" /> is positioned before the first entry of the dictionary or after the last entry.</exception>
		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06002867 RID: 10343
		[Token(Token = "0x17000602")]
		object Key { [Token(Token = "0x6002867")] [Address(Slot = "0")] get; }

		/// <summary>Gets the value of the current dictionary entry.</summary>
		/// <returns>The value of the current element of the enumeration.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.IDictionaryEnumerator" /> is positioned before the first entry of the dictionary or after the last entry.</exception>
		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002868 RID: 10344
		[Token(Token = "0x17000603")]
		object Value { [Token(Token = "0x6002868")] [Address(Slot = "1")] get; }

		/// <summary>Gets both the key and the value of the current dictionary entry.</summary>
		/// <returns>A <see cref="T:System.Collections.DictionaryEntry" /> containing both the key and the value of the current dictionary entry.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.IDictionaryEnumerator" /> is positioned before the first entry of the dictionary or after the last entry.</exception>
		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06002869 RID: 10345
		[Token(Token = "0x17000604")]
		DictionaryEntry Entry { [Token(Token = "0x6002869")] [Address(Slot = "2")] get; }
	}
}
