using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Represents a simple last-in-first-out (LIFO) non-generic collection of objects.</summary>
	// Token: 0x02000576 RID: 1398
	[Token(Token = "0x2000576")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x30F10", Offset = "0x30310")]
	[DebuggerTypeProxy(typeof(Stack.StackDebugView))]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x30F10", Offset = "0x30310")]
	[Serializable]
	public class Stack : ICollection, IEnumerable, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Stack" /> class that is empty and has the default initial capacity.</summary>
		// Token: 0x0600291C RID: 10524 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600291C")]
		[Address(RVA = "0x7397C0", Offset = "0x738BC0", VA = "0x107397C0")]
		public Stack()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Stack" /> class that is empty and has the specified initial capacity or the default initial capacity, whichever is greater.</summary>
		/// <param name="initialCapacity">The initial number of elements that the <see cref="T:System.Collections.Stack" /> can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="initialCapacity" /> is less than zero.</exception>
		// Token: 0x0600291D RID: 10525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600291D")]
		[Address(RVA = "0x739820", Offset = "0x738C20", VA = "0x10739820")]
		public Stack(int initialCapacity)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Stack" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.Stack" />.</returns>
		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x0600291E RID: 10526 RVA: 0x00016068 File Offset: 0x00014268
		[Token(Token = "0x17000636")]
		public virtual int Count
		{
			[Token(Token = "0x600291E")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Stack" />.</summary>
		/// <returns>An <see cref="T:System.Object" /> that can be used to synchronize access to the <see cref="T:System.Collections.Stack" />.</returns>
		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x0600291F RID: 10527 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000637")]
		public virtual object SyncRoot
		{
			[Token(Token = "0x600291F")]
			[Address(RVA = "0x7398D0", Offset = "0x738CD0", VA = "0x107398D0", Slot = "10")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all objects from the <see cref="T:System.Collections.Stack" />.</summary>
		// Token: 0x06002920 RID: 10528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002920")]
		[Address(RVA = "0x7391F0", Offset = "0x7385F0", VA = "0x107391F0", Slot = "11")]
		public virtual void Clear()
		{
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Collections.Stack" />.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Collections.Stack" />.</returns>
		// Token: 0x06002921 RID: 10529 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002921")]
		[Address(RVA = "0x739220", Offset = "0x738620", VA = "0x10739220", Slot = "12")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Copies the <see cref="T:System.Collections.Stack" /> to an existing one-dimensional <see cref="T:System.Array" />, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Stack" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Stack" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.Stack" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x06002922 RID: 10530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002922")]
		[Address(RVA = "0x739320", Offset = "0x738720", VA = "0x10739320", Slot = "13")]
		public virtual void CopyTo(Array array, int index)
		{
		}

		/// <summary>Returns an <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Stack" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Stack" />.</returns>
		// Token: 0x06002923 RID: 10531 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002923")]
		[Address(RVA = "0x739560", Offset = "0x738960", VA = "0x10739560", Slot = "14")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns the object at the top of the <see cref="T:System.Collections.Stack" /> without removing it.</summary>
		/// <returns>The <see cref="T:System.Object" /> at the top of the <see cref="T:System.Collections.Stack" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Stack" /> is empty.</exception>
		// Token: 0x06002924 RID: 10532 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002924")]
		[Address(RVA = "0x7395D0", Offset = "0x7389D0", VA = "0x107395D0", Slot = "15")]
		public virtual object Peek()
		{
			return null;
		}

		/// <summary>Removes and returns the object at the top of the <see cref="T:System.Collections.Stack" />.</summary>
		/// <returns>The <see cref="T:System.Object" /> removed from the top of the <see cref="T:System.Collections.Stack" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Stack" /> is empty.</exception>
		// Token: 0x06002925 RID: 10533 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002925")]
		[Address(RVA = "0x739660", Offset = "0x738A60", VA = "0x10739660", Slot = "16")]
		public virtual object Pop()
		{
			return null;
		}

		/// <summary>Inserts an object at the top of the <see cref="T:System.Collections.Stack" />.</summary>
		/// <param name="obj">The <see cref="T:System.Object" /> to push onto the <see cref="T:System.Collections.Stack" />. The value can be <see langword="null" />.</param>
		// Token: 0x06002926 RID: 10534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002926")]
		[Address(RVA = "0x739700", Offset = "0x738B00", VA = "0x10739700", Slot = "17")]
		public virtual void Push(object obj)
		{
		}

		// Token: 0x040017B4 RID: 6068
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40017B4")]
		private object[] _array;

		// Token: 0x040017B5 RID: 6069
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40017B5")]
		private int _size;

		// Token: 0x040017B6 RID: 6070
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40017B6")]
		private int _version;

		// Token: 0x040017B7 RID: 6071
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40017B7")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x02000577 RID: 1399
		[Token(Token = "0x2000577")]
		[Serializable]
		private class StackEnumerator : IEnumerator, ICloneable
		{
			// Token: 0x06002927 RID: 10535 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002927")]
			[Address(RVA = "0x739100", Offset = "0x738500", VA = "0x10739100")]
			internal StackEnumerator(Stack stack)
			{
			}

			// Token: 0x06002928 RID: 10536 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002928")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "7")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x06002929 RID: 10537 RVA: 0x00016080 File Offset: 0x00014280
			[Token(Token = "0x6002929")]
			[Address(RVA = "0x738F80", Offset = "0x738380", VA = "0x10738F80", Slot = "8")]
			public virtual bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000638 RID: 1592
			// (get) Token: 0x0600292A RID: 10538 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000638")]
			public virtual object Current
			{
				[Token(Token = "0x600292A")]
				[Address(RVA = "0x739140", Offset = "0x738540", VA = "0x10739140", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600292B RID: 10539 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600292B")]
			[Address(RVA = "0x739070", Offset = "0x738470", VA = "0x10739070", Slot = "10")]
			public virtual void Reset()
			{
			}

			// Token: 0x040017B8 RID: 6072
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40017B8")]
			private Stack _stack;

			// Token: 0x040017B9 RID: 6073
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40017B9")]
			private int _index;

			// Token: 0x040017BA RID: 6074
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40017BA")]
			private int _version;

			// Token: 0x040017BB RID: 6075
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40017BB")]
			private object currentElement;
		}

		// Token: 0x02000578 RID: 1400
		[Token(Token = "0x2000578")]
		internal class StackDebugView
		{
		}
	}
}
