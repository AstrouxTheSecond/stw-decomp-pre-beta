using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a collection of objects that can be individually accessed by index.</summary>
	/// <typeparam name="T">The type of elements in the list.</typeparam>
	// Token: 0x020005B5 RID: 1461
	[Token(Token = "0x20005B5")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x35140", Offset = "0x34540")]
	[Attribute(Name = "TypeDependencyAttribute", RVA = "0x35140", Offset = "0x34540")]
	public interface IList<T> : ICollection<!0>, IEnumerable<!0>, IEnumerable
	{
		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <returns>The element at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.Generic.IList`1" /> is read-only.</exception>
		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002ACE RID: 10958
		// (set) Token: 0x06002ACF RID: 10959
		[Token(Token = "0x1700068E")]
		T Item { [Token(Token = "0x6002ACE")] [Address(Slot = "0")] get; [Token(Token = "0x6002ACF")] [Address(Slot = "1")] set; }

		/// <summary>Determines the index of a specific item in the <see cref="T:System.Collections.Generic.IList`1" />.</summary>
		/// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.IList`1" />.</param>
		/// <returns>The index of <paramref name="item" /> if found in the list; otherwise, -1.</returns>
		// Token: 0x06002AD0 RID: 10960
		[Token(Token = "0x6002AD0")]
		[Address(Slot = "2")]
		int IndexOf(T item);

		/// <summary>Inserts an item to the <see cref="T:System.Collections.Generic.IList`1" /> at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert into the <see cref="T:System.Collections.Generic.IList`1" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IList`1" /> is read-only.</exception>
		// Token: 0x06002AD1 RID: 10961
		[Token(Token = "0x6002AD1")]
		[Address(Slot = "3")]
		void Insert(int index, T item);

		/// <summary>Removes the <see cref="T:System.Collections.Generic.IList`1" /> item at the specified index.</summary>
		/// <param name="index">The zero-based index of the item to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1" />.</exception>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IList`1" /> is read-only.</exception>
		// Token: 0x06002AD2 RID: 10962
		[Token(Token = "0x6002AD2")]
		[Address(Slot = "4")]
		void RemoveAt(int index);
	}
}
