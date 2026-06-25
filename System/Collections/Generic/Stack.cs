using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	/// <summary>Represents a variable size last-in-first-out (LIFO) collection of instances of the same specified type.</summary>
	/// <typeparam name="T">Specifies the type of elements in the stack.</typeparam>
	// Token: 0x0200024E RID: 590
	[Token(Token = "0x200024E")]
	[DebuggerTypeProxy(typeof(StackDebugView<>))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x179D0", Offset = "0x16DD0")]
	[Serializable]
	public class Stack<T> : IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Stack`1" /> class that is empty and has the default initial capacity.</summary>
		// Token: 0x06000EAC RID: 3756 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EAC")]
		[Address(RVA = "0xB43720", Offset = "0xB42B20", VA = "0x10B43720")]
		public Stack()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Generic.Stack`1" /> class that is empty and has the specified initial capacity or the default initial capacity, whichever is greater.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Generic.Stack`1" /> can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x06000EAD RID: 3757 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EAD")]
		[Address(RVA = "0xE49400", Offset = "0xE48800", VA = "0x10E49400")]
		public Stack(int capacity)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Generic.Stack`1" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.Generic.Stack`1" />.</returns>
		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x000075D8 File Offset: 0x000057D8
		[Token(Token = "0x17000304")]
		public int Count
		{
			[Token(Token = "0x6000EAE")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />.  In the default implementation of <see cref="T:System.Collections.Generic.Stack`1" />, this property always returns the current instance.</returns>
		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000305")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6000EAF")]
			[Address(RVA = "0xE491F0", Offset = "0xE485F0", VA = "0x10E491F0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all objects from the <see cref="T:System.Collections.Generic.Stack`1" />.</summary>
		// Token: 0x06000EB0 RID: 3760 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB0")]
		[Address(RVA = "0xE484F0", Offset = "0xE478F0", VA = "0x10E484F0")]
		public void Clear()
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.ICollection" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="arrayIndex" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// <paramref name="array" /> does not have zero-based indexing.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="arrayIndex" /> to the end of the destination <paramref name="array" />.  
		/// -or-  
		/// The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06000EB1 RID: 3761 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB1")]
		[Address(RVA = "0xE48A70", Offset = "0xE47E70", VA = "0x10E48A70", Slot = "6")]
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB2")]
		[Address(RVA = "0xE48A00", Offset = "0xE47E00", VA = "0x10E48A00", Slot = "4")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x06000EB3 RID: 3763 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB3")]
		[Address(RVA = "0xE48A00", Offset = "0xE47E00", VA = "0x10E48A00", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns the object at the top of the <see cref="T:System.Collections.Generic.Stack`1" /> without removing it.</summary>
		/// <returns>The object at the top of the <see cref="T:System.Collections.Generic.Stack`1" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Generic.Stack`1" /> is empty.</exception>
		// Token: 0x06000EB4 RID: 3764 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0xE48580", Offset = "0xE47980", VA = "0x10E48580")]
		public T Peek()
		{
			return null;
		}

		/// <summary>Removes and returns the object at the top of the <see cref="T:System.Collections.Generic.Stack`1" />.</summary>
		/// <returns>The object removed from the top of the <see cref="T:System.Collections.Generic.Stack`1" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Generic.Stack`1" /> is empty.</exception>
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB5")]
		[Address(RVA = "0xE48720", Offset = "0xE47B20", VA = "0x10E48720")]
		public T Pop()
		{
			return null;
		}

		/// <summary>Inserts an object at the top of the <see cref="T:System.Collections.Generic.Stack`1" />.</summary>
		/// <param name="item">The object to push onto the <see cref="T:System.Collections.Generic.Stack`1" />. The value can be <see langword="null" /> for reference types.</param>
		// Token: 0x06000EB6 RID: 3766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB6")]
		[Address(RVA = "0xE48880", Offset = "0xE47C80", VA = "0x10E48880")]
		public void Push(T item)
		{
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB7")]
		[Address(RVA = "0xE492F0", Offset = "0xE486F0", VA = "0x10E492F0")]
		private void ThrowForEmptyStack()
		{
		}

		// Token: 0x04000A1D RID: 2589
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1D")]
		private T[] _array;

		// Token: 0x04000A1E RID: 2590
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1E")]
		private int _size;

		// Token: 0x04000A1F RID: 2591
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A1F")]
		private int _version;

		// Token: 0x04000A20 RID: 2592
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A20")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x04000A21 RID: 2593
		[Token(Token = "0x4000A21")]
		private const int DefaultCapacity = 4;

		/// <summary>Enumerates the elements of a <see cref="T:System.Collections.Generic.Stack`1" />.</summary>
		/// <typeparam name="T" />
		// Token: 0x0200024F RID: 591
		[Token(Token = "0x200024F")]
		[Serializable]
		public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x06000EB8 RID: 3768 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EB8")]
			[Address(RVA = "0xE40740", Offset = "0xE3FB40", VA = "0x10E40740")]
			internal Enumerator(Stack<T> stack)
			{
			}

			/// <summary>Releases all resources used by the <see cref="T:System.Collections.Generic.Stack`1.Enumerator" />.</summary>
			// Token: 0x06000EB9 RID: 3769 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EB9")]
			[Address(RVA = "0xE3F790", Offset = "0xE3EB90", VA = "0x10E3F790", Slot = "5")]
			public void Dispose()
			{
			}

			/// <summary>Advances the enumerator to the next element of the <see cref="T:System.Collections.Generic.Stack`1" />.</summary>
			/// <returns>
			///   <see langword="true" /> if the enumerator was successfully advanced to the next element; <see langword="false" /> if the enumerator has passed the end of the collection.</returns>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000EBA RID: 3770 RVA: 0x000075F0 File Offset: 0x000057F0
			[Token(Token = "0x6000EBA")]
			[Address(RVA = "0xE3FCF0", Offset = "0xE3F0F0", VA = "0x10E3FCF0", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the <see cref="T:System.Collections.Generic.Stack`1" /> at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000306 RID: 774
			// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000306")]
			public T Current
			{
				[Token(Token = "0x6000EBB")]
				[Address(RVA = "0xE409C0", Offset = "0xE3FDC0", VA = "0x10E409C0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000EBC RID: 3772 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EBC")]
			[Address(RVA = "0xE40610", Offset = "0xE3FA10", VA = "0x10E40610")]
			private void ThrowEnumerationNotStartedOrEnded()
			{
			}

			/// <summary>Gets the element at the current position of the enumerator.</summary>
			/// <returns>The element in the collection at the current position of the enumerator.</returns>
			/// <exception cref="T:System.InvalidOperationException">The enumerator is positioned before the first element of the collection or after the last element.</exception>
			// Token: 0x17000307 RID: 775
			// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000307")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000EBD")]
				[Address(RVA = "0xE40390", Offset = "0xE3F790", VA = "0x10E40390", Slot = "7")]
				get
				{
					return null;
				}
			}

			/// <summary>Sets the enumerator to its initial position, which is before the first element in the collection. This class cannot be inherited.</summary>
			/// <exception cref="T:System.InvalidOperationException">The collection was modified after the enumerator was created.</exception>
			// Token: 0x06000EBE RID: 3774 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000EBE")]
			[Address(RVA = "0xE400A0", Offset = "0xE3F4A0", VA = "0x10E400A0", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x04000A22 RID: 2594
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A22")]
			private readonly Stack<T> _stack;

			// Token: 0x04000A23 RID: 2595
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A23")]
			private readonly int _version;

			// Token: 0x04000A24 RID: 2596
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A24")]
			private int _index;

			// Token: 0x04000A25 RID: 2597
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000A25")]
			private T _currentElement;
		}
	}
}
