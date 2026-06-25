using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics.Contracts
{
	/// <summary>Contains static methods for representing program contracts such as preconditions, postconditions, and object invariants.</summary>
	// Token: 0x020005CA RID: 1482
	[Token(Token = "0x20005CA")]
	public static class Contract
	{
		/// <summary>Determines whether all the elements in a collection exist within a function.</summary>
		/// <param name="collection">The collection from which elements of type T will be drawn to pass to <paramref name="predicate" />.</param>
		/// <param name="predicate">The function to evaluate for the existence of all the elements in <paramref name="collection" />.</param>
		/// <typeparam name="T">The type that is contained in <paramref name="collection" />.</typeparam>
		/// <returns>
		///   <see langword="true" /> if and only if <paramref name="predicate" /> returns <see langword="true" /> for all elements of type <paramref name="T" /> in <paramref name="collection" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="collection" /> or <paramref name="predicate" /> is <see langword="null" />.</exception>
		// Token: 0x06002B3F RID: 11071 RVA: 0x000170E8 File Offset: 0x000152E8
		[Token(Token = "0x6002B3F")]
		[Address(RVA = "0x4881E0", Offset = "0x4875E0", VA = "0x104881E0")]
		[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B740", Offset = "0x1AB40")]
		public static bool ForAll<T>(IEnumerable<T> collection, Predicate<T> predicate)
		{
			return default(bool);
		}
	}
}
