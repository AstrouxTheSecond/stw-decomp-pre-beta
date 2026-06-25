using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Defines methods to support the comparison of objects for structural equality.</summary>
	// Token: 0x02000566 RID: 1382
	[Token(Token = "0x2000566")]
	public interface IStructuralEquatable
	{
		/// <summary>Determines whether an object is structurally equal to the current instance.</summary>
		/// <param name="other">The object to compare with the current instance.</param>
		/// <param name="comparer">An object that determines whether the current instance and <paramref name="other" /> are equal.</param>
		/// <returns>
		///   <see langword="true" /> if the two objects are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600287D RID: 10365
		[Token(Token = "0x600287D")]
		[Address(Slot = "0")]
		bool Equals(object other, IEqualityComparer comparer);

		/// <summary>Returns a hash code for the current instance.</summary>
		/// <param name="comparer">An object that computes the hash code of the current object.</param>
		/// <returns>The hash code for the current instance.</returns>
		// Token: 0x0600287E RID: 10366
		[Token(Token = "0x600287E")]
		[Address(Slot = "1")]
		int GetHashCode(IEqualityComparer comparer);
	}
}
