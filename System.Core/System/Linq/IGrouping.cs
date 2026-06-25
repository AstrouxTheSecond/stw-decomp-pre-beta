using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Linq
{
	/// <summary>Represents a collection of objects that have a common key.</summary>
	/// <typeparam name="TKey">The type of the key of the <see cref="T:System.Linq.IGrouping`2" />.</typeparam>
	/// <typeparam name="TElement">The type of the values in the <see cref="T:System.Linq.IGrouping`2" />.</typeparam>
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x200002C")]
	public interface IGrouping<out TKey, out TElement> : IEnumerable<TElement>, IEnumerable
	{
	}
}
