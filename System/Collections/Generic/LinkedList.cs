using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a doubly linked list.</summary>
	/// <typeparam name="T">Specifies the element type of the linked list.</typeparam>
	// Token: 0x02000236 RID: 566
	[Token(Token = "0x2000236")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x16E80", Offset = "0x16280")]
	[DebuggerTypeProxy(typeof(ICollectionDebugView<>))]
	[Serializable]
	public class LinkedList<T> : ICollection<!0>, IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<T>, ISerializable, IDeserializationCallback
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.LinkedList`1" /> class that is empty.</summary>
		// Token: 0x06000D90 RID: 3472 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D90")]
		[Address(RVA = "0x4BAF50", Offset = "0x4BA350", VA = "0x104BAF50")]
		public LinkedList()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.LinkedList`1" /> class that is serializable with the specified <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object containing the information required to serialize the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object containing the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		// Token: 0x06000D91 RID: 3473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D91")]
		[Address(RVA = "0xD2DC00", Offset = "0xD2D000", VA = "0x10D2DC00")]
		protected LinkedList(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the number of nodes actually contained in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>The number of nodes actually contained in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00006E58 File Offset: 0x00005058
		[Token(Token = "0x170002C3")]
		public int Count
		{
			[Token(Token = "0x6000D92")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "16")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the first node of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>The first <see cref="T:System.Collections.Generic.LinkedListNode`1" /> of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C4")]
		public LinkedListNode<T> First
		{
			[Token(Token = "0x6000D93")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the last node of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>The last <see cref="T:System.Collections.Generic.LinkedListNode`1" /> of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C5")]
		public LinkedListNode<T> Last
		{
			[Token(Token = "0x6000D94")]
			[Address(RVA = "0xD2DC30", Offset = "0xD2D030", VA = "0x10D2DC30")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00006E70 File Offset: 0x00005070
		[Token(Token = "0x170002C6")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x6000D95")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "5")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D96")]
		[Address(RVA = "0xAF0FA0", Offset = "0xAF03A0", VA = "0x10AF0FA0", Slot = "6")]
		void ICollection<!0>.Add(T value)
		{
		}

		/// <summary>Adds a new node containing the specified value at the start of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <param name="value">The value to add at the start of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <returns>The new <see cref="T:System.Collections.Generic.LinkedListNode`1" /> containing <paramref name="value" />.</returns>
		// Token: 0x06000D97 RID: 3479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D97")]
		[Address(RVA = "0xD2CE80", Offset = "0xD2C280", VA = "0x10D2CE80")]
		public LinkedListNode<T> AddFirst(T value)
		{
			return null;
		}

		/// <summary>Adds the specified new node at the start of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <param name="node">The new <see cref="T:System.Collections.Generic.LinkedListNode`1" /> to add at the start of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="node" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="node" /> belongs to another <see cref="T:System.Collections.Generic.LinkedList`1" />.</exception>
		// Token: 0x06000D98 RID: 3480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D98")]
		[Address(RVA = "0xD2CE10", Offset = "0xD2C210", VA = "0x10D2CE10")]
		public void AddFirst(LinkedListNode<T> node)
		{
		}

		/// <summary>Adds a new node containing the specified value at the end of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <param name="value">The value to add at the end of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <returns>The new <see cref="T:System.Collections.Generic.LinkedListNode`1" /> containing <paramref name="value" />.</returns>
		// Token: 0x06000D99 RID: 3481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D99")]
		[Address(RVA = "0xD2CF00", Offset = "0xD2C300", VA = "0x10D2CF00")]
		public LinkedListNode<T> AddLast(T value)
		{
			return null;
		}

		/// <summary>Removes all nodes from the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		// Token: 0x06000D9A RID: 3482 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D9A")]
		[Address(RVA = "0xD2CF80", Offset = "0xD2C380", VA = "0x10D2CF80", Slot = "7")]
		public void Clear()
		{
		}

		/// <summary>Determines whether a value is in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.LinkedList`1" />. The value can be <see langword="null" /> for reference types.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="value" /> is found in the <see cref="T:System.Collections.Generic.LinkedList`1" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000D9B RID: 3483 RVA: 0x00006E88 File Offset: 0x00005088
		[Token(Token = "0x6000D9B")]
		[Address(RVA = "0xD2CFE0", Offset = "0xD2C3E0", VA = "0x10D2CFE0", Slot = "8")]
		public bool Contains(T value)
		{
			return default(bool);
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.Generic.LinkedList`1" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.LinkedList`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">The number of elements in the source <see cref="T:System.Collections.Generic.LinkedList`1" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x06000D9C RID: 3484 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D9C")]
		[Address(RVA = "0xD2D010", Offset = "0xD2C410", VA = "0x10D2D010", Slot = "9")]
		public void CopyTo(T[] array, int index)
		{
		}

		/// <summary>Finds the first node that contains the specified value.</summary>
		/// <param name="value">The value to locate in the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <returns>The first <see cref="T:System.Collections.Generic.LinkedListNode`1" /> that contains the specified value, if found; otherwise, <see langword="null" />.</returns>
		// Token: 0x06000D9D RID: 3485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D9D")]
		[Address(RVA = "0xD2D180", Offset = "0xD2C580", VA = "0x10D2D180")]
		public LinkedListNode<T> Find(T value)
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.LinkedList`1.Enumerator" /> for the <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x06000D9E RID: 3486 RVA: 0x00006EA0 File Offset: 0x000050A0
		[Token(Token = "0x6000D9E")]
		[Address(RVA = "0xD2D220", Offset = "0xD2C620", VA = "0x10D2D220")]
		public LinkedList<T>.Enumerator GetEnumerator()
		{
			return default(LinkedList<T>.Enumerator);
		}

		// Token: 0x06000D9F RID: 3487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D9F")]
		[Address(RVA = "0xD2D710", Offset = "0xD2CB10", VA = "0x10D2D710", Slot = "11")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Removes the first occurrence of the specified value from the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <param name="value">The value to remove from the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <returns>
		///   <see langword="true" /> if the element containing <paramref name="value" /> is successfully removed; otherwise, <see langword="false" />.  This method also returns <see langword="false" /> if <paramref name="value" /> was not found in the original <see cref="T:System.Collections.Generic.LinkedList`1" />.</returns>
		// Token: 0x06000DA0 RID: 3488 RVA: 0x00006EB8 File Offset: 0x000050B8
		[Token(Token = "0x6000DA0")]
		[Address(RVA = "0xD2D6C0", Offset = "0xD2CAC0", VA = "0x10D2D6C0", Slot = "10")]
		public bool Remove(T value)
		{
			return default(bool);
		}

		/// <summary>Removes the specified node from the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <param name="node">The <see cref="T:System.Collections.Generic.LinkedListNode`1" /> to remove from the <see cref="T:System.Collections.Generic.LinkedList`1" />.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="node" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">
		///   <paramref name="node" /> is not in the current <see cref="T:System.Collections.Generic.LinkedList`1" />.</exception>
		// Token: 0x06000DA1 RID: 3489 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA1")]
		[Address(RVA = "0xD2D680", Offset = "0xD2CA80", VA = "0x10D2D680")]
		public void Remove(LinkedListNode<T> node)
		{
		}

		/// <summary>Removes the node at the end of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Generic.LinkedList`1" /> is empty.</exception>
		// Token: 0x06000DA2 RID: 3490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA2")]
		[Address(RVA = "0xD2D600", Offset = "0xD2CA00", VA = "0x10D2D600")]
		public void RemoveLast()
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Generic.LinkedList`1" /> instance.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Generic.LinkedList`1" /> instance.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.LinkedList`1" /> instance.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x06000DA3 RID: 3491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA3")]
		[Address(RVA = "0xD2D260", Offset = "0xD2C660", VA = "0x10D2D260", Slot = "19")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
		/// <param name="sender">The source of the deserialization event.</param>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.LinkedList`1" /> instance is invalid.</exception>
		// Token: 0x06000DA4 RID: 3492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA4")]
		[Address(RVA = "0xD2D460", Offset = "0xD2C860", VA = "0x10D2D460", Slot = "20")]
		public virtual void OnDeserialization(object sender)
		{
		}

		// Token: 0x06000DA5 RID: 3493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA5")]
		[Address(RVA = "0xD2D380", Offset = "0xD2C780", VA = "0x10D2D380")]
		private void InternalInsertNodeBefore(LinkedListNode<T> node, LinkedListNode<T> newNode)
		{
		}

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA6")]
		[Address(RVA = "0xD2D3C0", Offset = "0xD2C7C0", VA = "0x10D2D3C0")]
		private void InternalInsertNodeToEmptyList(LinkedListNode<T> newNode)
		{
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA7")]
		[Address(RVA = "0xD2D3F0", Offset = "0xD2C7F0", VA = "0x10D2D3F0")]
		internal void InternalRemoveNode(LinkedListNode<T> node)
		{
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA8")]
		[Address(RVA = "0xD2DAE0", Offset = "0xD2CEE0", VA = "0x10D2DAE0")]
		internal void ValidateNewNode(LinkedListNode<T> node)
		{
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DA9")]
		[Address(RVA = "0xD2DB70", Offset = "0xD2CF70", VA = "0x10D2DB70")]
		internal void ValidateNode(LinkedListNode<T> node)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.LinkedList`1" />, this property always returns the current instance.</returns>
		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C7")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000DAA")]
			[Address(RVA = "0xD2DA80", Offset = "0xD2CE80", VA = "0x10D2DA80", Slot = "15")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000DAB RID: 3499 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DAB")]
		[Address(RVA = "0xD2D780", Offset = "0xD2CB80", VA = "0x10D2D780", Slot = "13")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the linked list as a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the linked list as a collection.</returns>
		// Token: 0x06000DAC RID: 3500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DAC")]
		[Address(RVA = "0xD2D710", Offset = "0xD2CB10", VA = "0x10D2D710", Slot = "12")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x040009C3 RID: 2499
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C3")]
		internal LinkedListNode<T> head;

		// Token: 0x040009C4 RID: 2500
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C4")]
		internal int count;

		// Token: 0x040009C5 RID: 2501
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C5")]
		internal int version;

		// Token: 0x040009C6 RID: 2502
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C6")]
		private object _syncRoot;

		// Token: 0x040009C7 RID: 2503
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009C7")]
		private SerializationInfo _siInfo;

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
		/// <typeparam name="T" />
		// Token: 0x02000237 RID: 567
		[Token(Token = "0x2000237")]
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator, ISerializable, IDeserializationCallback
		{
			// Token: 0x06000DAD RID: 3501 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DAD")]
			[Address(RVA = "0xD24E70", Offset = "0xD24270", VA = "0x10D24E70")]
			internal Enumerator(LinkedList<T> list)
			{
			}

			// Token: 0x06000DAE RID: 3502 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DAE")]
			[Address(RVA = "0xD24EA0", Offset = "0xD242A0", VA = "0x10D24EA0")]
			private Enumerator(SerializationInfo info, StreamingContext context)
			{
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.LinkedList`1" /> at the current position of the enumerator.</returns>
			// Token: 0x170002C8 RID: 712
			// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002C8")]
			public T Current
			{
				[Token(Token = "0x6000DAF")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				get
				{
					return null;
				}
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x170002C9 RID: 713
			// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002C9")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000DB0")]
				[Address(RVA = "0xD24D00", Offset = "0xD24100", VA = "0x10D24D00", Slot = "7")]
				get
				{
					return null;
				}
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.LinkedList`1" />.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000DB1 RID: 3505 RVA: 0x00006ED0 File Offset: 0x000050D0
			[Token(Token = "0x6000DB1")]
			[Address(RVA = "0xD24B90", Offset = "0xD23F90", VA = "0x10D24B90", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection. This class cannot be inherited.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000DB2 RID: 3506 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DB2")]
			[Address(RVA = "0xD24C80", Offset = "0xD24080", VA = "0x10D24C80", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.LinkedList`1.Enumerator" />.</summary>
			// Token: 0x06000DB3 RID: 3507 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DB3")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and returns the data needed to serialize the <see cref="T:System.Collections.Generic.LinkedList`1" /> instance.</summary>
			/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object that contains the information required to serialize the <see cref="T:System.Collections.Generic.LinkedList`1" /> instance.</param>
			/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object that contains the source and destination of the serialized stream associated with the <see cref="T:System.Collections.Generic.LinkedList`1" /> instance.</param>
			/// <exception cref="T:System.ArgumentNullException">
			///   <paramref name="info" /> is <see langword="null" />.</exception>
			// Token: 0x06000DB4 RID: 3508 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DB4")]
			[Address(RVA = "0xD24E20", Offset = "0xD24220", VA = "0x10D24E20", Slot = "9")]
			void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
			{
			}

			/// <summary>Implements the <see cref="T:System.Runtime.Serialization.ISerializable" /> interface and raises the deserialization event when the deserialization is complete.</summary>
			/// <param name="sender">The source of the deserialization event.</param>
			/// <exception cref="T:System.Runtime.Serialization.SerializationException">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object associated with the current <see cref="T:System.Collections.Generic.LinkedList`1" /> instance is invalid.</exception>
			// Token: 0x06000DB5 RID: 3509 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DB5")]
			[Address(RVA = "0xD24DD0", Offset = "0xD241D0", VA = "0x10D24DD0", Slot = "10")]
			void IDeserializationCallback.OnDeserialization(object sender)
			{
			}

			// Token: 0x040009C8 RID: 2504
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009C8")]
			private LinkedList<T> _list;

			// Token: 0x040009C9 RID: 2505
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009C9")]
			private LinkedListNode<T> _node;

			// Token: 0x040009CA RID: 2506
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009CA")]
			private int _version;

			// Token: 0x040009CB RID: 2507
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009CB")]
			private T _current;

			// Token: 0x040009CC RID: 2508
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009CC")]
			private int _index;
		}
	}
}
