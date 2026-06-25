using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	/// <summary>Provides the <see langword="abstract" /> base class for a collection of associated <see cref="T:System.String" /> keys and <see cref="T:System.Object" /> values that can be accessed either with the key or with the index.</summary>
	// Token: 0x02000228 RID: 552
	[Token(Token = "0x2000228")]
	[Serializable]
	public abstract class NameObjectCollectionBase : ICollection, IEnumerable, ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> class that is empty.</summary>
		// Token: 0x06000D1D RID: 3357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D1D")]
		[Address(RVA = "0x7A7630", Offset = "0x7A6A30", VA = "0x107A7630")]
		protected NameObjectCollectionBase()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> class that is empty, has the default initial capacity, and uses the specified <see cref="T:System.Collections.IEqualityComparer" /> object.</summary>
		/// <param name="equalityComparer">The <see cref="T:System.Collections.IEqualityComparer" /> object to use to determine whether two keys are equal and to generate hash codes for the keys in the collection.</param>
		// Token: 0x06000D1E RID: 3358 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D1E")]
		[Address(RVA = "0x7A7550", Offset = "0x7A6950", VA = "0x107A7550")]
		protected NameObjectCollectionBase(IEqualityComparer equalityComparer)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> class that is empty, has the specified initial capacity, and uses the specified <see cref="T:System.Collections.IEqualityComparer" /> object.</summary>
		/// <param name="capacity">The approximate number of entries that the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> object can initially contain.</param>
		/// <param name="equalityComparer">The <see cref="T:System.Collections.IEqualityComparer" /> object to use to determine whether two keys are equal and to generate hash codes for the keys in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06000D1F RID: 3359 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D1F")]
		[Address(RVA = "0x7A7520", Offset = "0x7A6920", VA = "0x107A7520")]
		protected NameObjectCollectionBase(int capacity, IEqualityComparer equalityComparer)
		{
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D20")]
		[Address(RVA = "0x69D3D0", Offset = "0x69C7D0", VA = "0x1069D3D0")]
		internal NameObjectCollectionBase(DBNull dummy)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> class that is serializable and uses the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the new <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the new <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</param>
		// Token: 0x06000D21 RID: 3361 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D21")]
		[Address(RVA = "0x7A7500", Offset = "0x7A6900", VA = "0x107A7500")]
		protected NameObjectCollectionBase(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000D22 RID: 3362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D22")]
		[Address(RVA = "0x7A6570", Offset = "0x7A5970", VA = "0x107A6570", Slot = "10")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance is invalid.</exception>
		// Token: 0x06000D23 RID: 3363 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D23")]
		[Address(RVA = "0x7A6AF0", Offset = "0x7A5EF0", VA = "0x107A6AF0", Slot = "11")]
		public virtual void OnDeserialization(object sender)
		{
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D24")]
		[Address(RVA = "0x7A70A0", Offset = "0x7A64A0", VA = "0x107A70A0")]
		private void Reset()
		{
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D25")]
		[Address(RVA = "0x7A7120", Offset = "0x7A6520", VA = "0x107A7120")]
		private void Reset(int capacity)
		{
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D26")]
		[Address(RVA = "0x7A6470", Offset = "0x7A5870", VA = "0x107A6470")]
		private NameObjectCollectionBase.NameObjectEntry FindEntry(string key)
		{
			return null;
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance is read-only.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance is read-only; otherwise, <see langword="false" />.</returns>
		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00006C30 File Offset: 0x00004E30
		[Token(Token = "0x170002A6")]
		protected bool IsReadOnly
		{
			[Token(Token = "0x6000D27")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Adds an entry with the specified key and value into the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to add. The key can be <see langword="null" />.</param>
		/// <param name="value">The <see cref="T:System.Object" /> value of the entry to add. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000D28 RID: 3368 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D28")]
		[Address(RVA = "0x7A5F90", Offset = "0x7A5390", VA = "0x107A5F90")]
		protected void BaseAdd(string name, object value)
		{
		}

		/// <summary>Removes the entries with the specified key from the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entries to remove. The key can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000D29 RID: 3369 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D29")]
		[Address(RVA = "0x7A61E0", Offset = "0x7A55E0", VA = "0x107A61E0")]
		protected void BaseRemove(string name)
		{
		}

		/// <summary>Gets the value of the first entry with the specified key from the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to get. The key can be <see langword="null" />.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the value of the first entry with the specified key, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000D2A RID: 3370 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0x7A6140", Offset = "0x7A5540", VA = "0x107A6140")]
		protected object BaseGet(string name)
		{
			return null;
		}

		/// <summary>Sets the value of the first entry with the specified key in the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance, if found; otherwise, adds an entry with the specified key and value into the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="name">The <see cref="T:System.String" /> key of the entry to set. The key can be <see langword="null" />.</param>
		/// <param name="value">The <see cref="T:System.Object" /> that represents the new value of the entry to set. The value can be <see langword="null" />.</param>
		/// <exception cref="T:System.NotSupportedException">The collection is read-only.</exception>
		// Token: 0x06000D2B RID: 3371 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0x7A63D0", Offset = "0x7A57D0", VA = "0x107A63D0")]
		protected void BaseSet(string name, object value)
		{
		}

		/// <summary>Gets the value of the entry at the specified index of the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index of the value to get.</param>
		/// <returns>An <see cref="T:System.Object" /> that represents the value of the entry at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x06000D2C RID: 3372 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2C")]
		[Address(RVA = "0x7A6160", Offset = "0x7A5560", VA = "0x107A6160")]
		protected object BaseGet(int index)
		{
			return null;
		}

		/// <summary>Gets the key of the entry at the specified index of the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <param name="index">The zero-based index of the key to get.</param>
		/// <returns>A <see cref="T:System.String" /> that represents the key of the entry at the specified index.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the valid range of indexes for the collection.</exception>
		// Token: 0x06000D2D RID: 3373 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0x7A60C0", Offset = "0x7A54C0", VA = "0x107A60C0")]
		protected string BaseGetKey(int index)
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</returns>
		// Token: 0x06000D2E RID: 3374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0x7A6510", Offset = "0x7A5910", VA = "0x107A6510", Slot = "12")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Gets the number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</summary>
		/// <returns>The number of key/value pairs contained in the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> instance.</returns>
		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00006C48 File Offset: 0x00004E48
		[Token(Token = "0x170002A7")]
		public virtual int Count
		{
			[Token(Token = "0x6000D2F")]
			[Address(RVA = "0x5FFF70", Offset = "0x5FF370", VA = "0x105FFF70", Slot = "13")]
			get
			{
				return 0;
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000D30 RID: 3376 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D30")]
		[Address(RVA = "0x7A71A0", Offset = "0x7A65A0", VA = "0x107A71A0", Slot = "4")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> object.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Specialized.NameObjectCollectionBase" /> object.</returns>
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002A8")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000D31")]
			[Address(RVA = "0x7A7400", Offset = "0x7A6800", VA = "0x107A7400", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000D32")]
		[Address(RVA = "0x7A7460", Offset = "0x7A6860", VA = "0x107A7460")]
		static NameObjectCollectionBase()
		{
		}

		// Token: 0x0400099F RID: 2463
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400099F")]
		private bool _readOnly;

		// Token: 0x040009A0 RID: 2464
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009A0")]
		private ArrayList _entriesArray;

		// Token: 0x040009A1 RID: 2465
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009A1")]
		private IEqualityComparer _keyComparer;

		// Token: 0x040009A2 RID: 2466
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009A2")]
		private Hashtable _entriesTable;

		// Token: 0x040009A3 RID: 2467
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009A3")]
		private NameObjectCollectionBase.NameObjectEntry _nullKeyEntry;

		// Token: 0x040009A4 RID: 2468
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40009A4")]
		private SerializationInfo _serializationInfo;

		// Token: 0x040009A5 RID: 2469
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009A5")]
		private int _version;

		// Token: 0x040009A6 RID: 2470
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40009A6")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x040009A7 RID: 2471
		[Token(Token = "0x40009A7")]
		private static StringComparer defaultComparer;

		// Token: 0x02000229 RID: 553
		[Token(Token = "0x2000229")]
		internal class NameObjectEntry
		{
			// Token: 0x06000D33 RID: 3379 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D33")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal NameObjectEntry(string name, object value)
			{
			}

			// Token: 0x040009A8 RID: 2472
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009A8")]
			internal string Key;

			// Token: 0x040009A9 RID: 2473
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40009A9")]
			internal object Value;
		}

		// Token: 0x0200022A RID: 554
		[Token(Token = "0x200022A")]
		[Serializable]
		internal class NameObjectKeysEnumerator : IEnumerator
		{
			// Token: 0x06000D34 RID: 3380 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D34")]
			[Address(RVA = "0x7A77D0", Offset = "0x7A6BD0", VA = "0x107A77D0")]
			internal NameObjectKeysEnumerator(NameObjectCollectionBase coll)
			{
			}

			// Token: 0x06000D35 RID: 3381 RVA: 0x00006C60 File Offset: 0x00004E60
			[Token(Token = "0x6000D35")]
			[Address(RVA = "0x7A7690", Offset = "0x7A6A90", VA = "0x107A7690", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06000D36 RID: 3382 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000D36")]
			[Address(RVA = "0x7A7750", Offset = "0x7A6B50", VA = "0x107A7750", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x170002A9 RID: 681
			// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002A9")]
			public object Current
			{
				[Token(Token = "0x6000D37")]
				[Address(RVA = "0x7A7810", Offset = "0x7A6C10", VA = "0x107A7810", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x040009AA RID: 2474
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009AA")]
			private int _pos;

			// Token: 0x040009AB RID: 2475
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40009AB")]
			private NameObjectCollectionBase _coll;

			// Token: 0x040009AC RID: 2476
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40009AC")]
			private int _version;
		}
	}
}
