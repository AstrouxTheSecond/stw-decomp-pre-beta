using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Provides the <see langword="abstract" /> base class for a strongly typed non-generic read-only collection.</summary>
	// Token: 0x0200056F RID: 1391
	[Token(Token = "0x200056F")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public abstract class ReadOnlyCollectionBase : ICollection, IEnumerable
	{
		/// <summary>Gets the list of elements contained in the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.ArrayList" /> representing the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> instance itself.</returns>
		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000619")]
		protected ArrayList InnerList
		{
			[Token(Token = "0x60028B4")]
			[Address(RVA = "0x7377D0", Offset = "0x736BD0", VA = "0x107377D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> instance.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> instance.  
		///  Retrieving the value of this property is an O(1) operation.</returns>
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060028B5 RID: 10421 RVA: 0x00015D80 File Offset: 0x00013F80
		[Token(Token = "0x1700061A")]
		public virtual int Count
		{
			[Token(Token = "0x60028B5")]
			[Address(RVA = "0x737760", Offset = "0x736B60", VA = "0x10737760", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to a <see cref="T:System.Collections.ReadOnlyCollectionBase" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> object.</returns>
		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060028B6 RID: 10422 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700061B")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x60028B6")]
			[Address(RVA = "0x7376F0", Offset = "0x736AF0", VA = "0x107376F0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.ReadOnlyCollectionBase" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ReadOnlyCollectionBase" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ReadOnlyCollectionBase" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.ReadOnlyCollectionBase" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060028B7 RID: 10423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028B7")]
		[Address(RVA = "0x737680", Offset = "0x736A80", VA = "0x10737680", Slot = "4")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> instance.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> instance.</returns>
		// Token: 0x060028B8 RID: 10424 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028B8")]
		[Address(RVA = "0x737610", Offset = "0x736A10", VA = "0x10737610", Slot = "9")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.ReadOnlyCollectionBase" /> class.</summary>
		// Token: 0x060028B9 RID: 10425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028B9")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected ReadOnlyCollectionBase()
		{
		}

		// Token: 0x0400179C RID: 6044
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400179C")]
		private ArrayList list;
	}
}
