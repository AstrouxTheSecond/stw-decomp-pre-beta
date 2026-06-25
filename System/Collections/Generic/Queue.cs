using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a first-in, first-out collection of objects.</summary>
	/// <typeparam name="T">Specifies the type of elements in the queue.</typeparam>
	// Token: 0x02000239 RID: 569
	[Token(Token = "0x2000239")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x16EF0", Offset = "0x162F0")]
	[DebuggerTypeProxy(typeof(QueueDebugView<>))]
	[Serializable]
	public class Queue<T> : IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Queue`1" /> class that is empty and has the default initial capacity.</summary>
		// Token: 0x06000DBA RID: 3514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBA")]
		[Address(RVA = "0xB43720", Offset = "0xB42B20", VA = "0x10B43720")]
		public Queue()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Queue`1" /> class that is empty and has the specified initial capacity.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Generic.Queue`1" /> can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06000DBB RID: 3515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBB")]
		[Address(RVA = "0xDC5330", Offset = "0xDC4730", VA = "0x10DC5330")]
		public Queue(int capacity)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.Generic.Queue`1" />.</returns>
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00006EE8 File Offset: 0x000050E8
		[Token(Token = "0x170002CC")]
		public int Count
		{
			[Token(Token = "0x6000DBC")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "9")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.Queue`1" />, this property always returns the current instance.</returns>
		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002CD")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000DBD")]
			[Address(RVA = "0xDC50E0", Offset = "0xDC44E0", VA = "0x10DC50E0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all objects from the <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
		// Token: 0x06000DBE RID: 3518 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBE")]
		[Address(RVA = "0xDC3910", Offset = "0xDC2D10", VA = "0x10DC3910")]
		public void Clear()
		{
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
		// Token: 0x06000DBF RID: 3519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DBF")]
		[Address(RVA = "0xDC4870", Offset = "0xDC3C70", VA = "0x10DC4870", Slot = "6")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
		/// <param name="item">The object to add to the <see cref="T:System.Collections.Generic.Queue`1" />. The value can be <see langword="null" /> for reference types.</param>
		// Token: 0x06000DC0 RID: 3520 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0xDC3C90", Offset = "0xDC3090", VA = "0x10DC3C90")]
		public void Enqueue(T item)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.Queue`1.Enumerator" /> for the <see cref="T:System.Collections.Generic.Queue`1" />.</returns>
		// Token: 0x06000DC1 RID: 3521 RVA: 0x00006F00 File Offset: 0x00005100
		[Token(Token = "0x6000DC1")]
		[Address(RVA = "0xDC3EC0", Offset = "0xDC32C0", VA = "0x10DC3EC0")]
		public Queue<T>.Enumerator GetEnumerator()
		{
			return default(Queue<T>.Enumerator);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC2")]
		[Address(RVA = "0xDC4220", Offset = "0xDC3620", VA = "0x10DC4220", Slot = "4")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000DC3 RID: 3523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC3")]
		[Address(RVA = "0xDC4220", Offset = "0xDC3620", VA = "0x10DC4220", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Removes and returns the object at the beginning of the <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
		/// <returns>The object that is removed from the beginning of the <see cref="T:System.Collections.Generic.Queue`1" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Generic.Queue`1" /> is empty.</exception>
		// Token: 0x06000DC4 RID: 3524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC4")]
		[Address(RVA = "0xDC3A30", Offset = "0xDC2E30", VA = "0x10DC3A30")]
		public T Dequeue()
		{
			return null;
		}

		/// <summary>Returns the object at the beginning of the <see cref="T:System.Collections.Generic.Queue`1" /> without removing it.</summary>
		/// <returns>The object at the beginning of the <see cref="T:System.Collections.Generic.Queue`1" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Generic.Queue`1" /> is empty.</exception>
		// Token: 0x06000DC5 RID: 3525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000DC5")]
		[Address(RVA = "0xDC3FF0", Offset = "0xDC33F0", VA = "0x10DC3FF0")]
		public T Peek()
		{
			return null;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DC6")]
		[Address(RVA = "0xDC40F0", Offset = "0xDC34F0", VA = "0x10DC40F0")]
		private void SetCapacity(int capacity)
		{
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DC7")]
		[Address(RVA = "0xDC3F60", Offset = "0xDC3360", VA = "0x10DC3F60")]
		private void MoveNext(ref int index)
		{
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000DC8")]
		[Address(RVA = "0xDC51A0", Offset = "0xDC45A0", VA = "0x10DC51A0")]
		private void ThrowForEmptyQueue()
		{
		}

		// Token: 0x040009D1 RID: 2513
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D1")]
		private T[] _array;

		// Token: 0x040009D2 RID: 2514
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D2")]
		private int _head;

		// Token: 0x040009D3 RID: 2515
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D3")]
		private int _tail;

		// Token: 0x040009D4 RID: 2516
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D4")]
		private int _size;

		// Token: 0x040009D5 RID: 2517
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D5")]
		private int _version;

		// Token: 0x040009D6 RID: 2518
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009D6")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x040009D7 RID: 2519
		[Token(Token = "0x40009D7")]
		private const int MinimumGrow = 4;

		// Token: 0x040009D8 RID: 2520
		[Token(Token = "0x40009D8")]
		private const int GrowFactor = 200;

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
		/// <typeparam name="T" />
		// Token: 0x0200023A RID: 570
		[Token(Token = "0x200023A")]
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x06000DC9 RID: 3529 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DC9")]
			[Address(RVA = "0xDC1D10", Offset = "0xDC1110", VA = "0x10DC1D10")]
			internal Enumerator(Queue<T> q)
			{
			}

			/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.Queue`1.Enumerator" />.</summary>
			// Token: 0x06000DCA RID: 3530 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DCA")]
			[Address(RVA = "0xDBF160", Offset = "0xDBE560", VA = "0x10DBF160", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.Queue`1" />.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000DCB RID: 3531 RVA: 0x00006F18 File Offset: 0x00005118
			[Token(Token = "0x6000DCB")]
			[Address(RVA = "0xDBF630", Offset = "0xDBEA30", VA = "0x10DBF630", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.Queue`1" /> at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x170002CE RID: 718
			// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002CE")]
			public T Current
			{
				[Token(Token = "0x6000DCC")]
				[Address(RVA = "0xDC1D80", Offset = "0xDC1180", VA = "0x10DC1D80", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000DCD RID: 3533 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DCD")]
			[Address(RVA = "0xDC1B30", Offset = "0xDC0F30", VA = "0x10DC1B30")]
			private void ThrowEnumerationNotStartedOrEnded()
			{
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x170002CF RID: 719
			// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170002CF")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000DCE")]
				[Address(RVA = "0xDC1250", Offset = "0xDC0650", VA = "0x10DC1250", Slot = "7")]
				get
				{
					return null;
				}
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000DCF RID: 3535 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000DCF")]
			[Address(RVA = "0xDC0B30", Offset = "0xDBFF30", VA = "0x10DC0B30", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x040009D9 RID: 2521
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009D9")]
			private readonly Queue<T> _q;

			// Token: 0x040009DA RID: 2522
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009DA")]
			private readonly int _version;

			// Token: 0x040009DB RID: 2523
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009DB")]
			private int _index;

			// Token: 0x040009DC RID: 2524
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40009DC")]
			private T _currentElement;
		}
	}
}
