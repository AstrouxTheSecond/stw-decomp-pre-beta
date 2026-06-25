using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Represents a first-in, first-out collection of objects.</summary>
	// Token: 0x0200056C RID: 1388
	[Token(Token = "0x200056C")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x30A00", Offset = "0x2FE00")]
	[DebuggerTypeProxy(typeof(Queue.QueueDebugView))]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x30A00", Offset = "0x2FE00")]
	[Serializable]
	public class Queue : ICollection, IEnumerable, ICloneable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Queue" /> class that is empty, has the default initial capacity, and uses the default growth factor.</summary>
		// Token: 0x0600289F RID: 10399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600289F")]
		[Address(RVA = "0x737590", Offset = "0x736990", VA = "0x10737590")]
		public Queue()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Queue" /> class that is empty, has the specified initial capacity, and uses the default growth factor.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Queue" /> can contain.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.</exception>
		// Token: 0x060028A0 RID: 10400 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028A0")]
		[Address(RVA = "0x737250", Offset = "0x736650", VA = "0x10737250")]
		public Queue(int capacity)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Queue" /> class that is empty, has the specified initial capacity, and uses the specified growth factor.</summary>
		/// <param name="capacity">The initial number of elements that the <see cref="T:System.Collections.Queue" /> can contain.</param>
		/// <param name="growFactor">The factor by which the capacity of the <see cref="T:System.Collections.Queue" /> is expanded.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="capacity" /> is less than zero.  
		/// -or-  
		/// <paramref name="growFactor" /> is less than 1.0 or greater than 10.0.</exception>
		// Token: 0x060028A1 RID: 10401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028A1")]
		[Address(RVA = "0x737400", Offset = "0x736800", VA = "0x10737400")]
		public Queue(int capacity, float growFactor)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Queue" /> class that contains elements copied from the specified collection, has the same initial capacity as the number of elements copied, and uses the default growth factor.</summary>
		/// <param name="col">The <see cref="T:System.Collections.ICollection" /> to copy elements from.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="col" /> is <see langword="null" />.</exception>
		// Token: 0x060028A2 RID: 10402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028A2")]
		[Address(RVA = "0x737270", Offset = "0x736670", VA = "0x10737270")]
		public Queue(ICollection col)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Queue" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.Queue" />.</returns>
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x060028A3 RID: 10403 RVA: 0x00015D50 File Offset: 0x00013F50
		[Token(Token = "0x17000616")]
		public virtual int Count
		{
			[Token(Token = "0x60028A3")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "9")]
			get
			{
				return 0;
			}
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Collections.Queue" />.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Collections.Queue" />.</returns>
		// Token: 0x060028A4 RID: 10404 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028A4")]
		[Address(RVA = "0x736B20", Offset = "0x735F20", VA = "0x10736B20", Slot = "10")]
		public virtual object Clone()
		{
			return null;
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.Queue" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.Queue" />.</returns>
		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060028A5 RID: 10405 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000617")]
		public virtual object SyncRoot
		{
			[Token(Token = "0x60028A5")]
			[Address(RVA = "0x7375B0", Offset = "0x7369B0", VA = "0x107375B0", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Removes all objects from the <see cref="T:System.Collections.Queue" />.</summary>
		// Token: 0x060028A6 RID: 10406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028A6")]
		[Address(RVA = "0x736AB0", Offset = "0x735EB0", VA = "0x10736AB0", Slot = "12")]
		public virtual void Clear()
		{
		}

		/// <summary>Copies the <see cref="T:System.Collections.Queue" /> elements to an existing one-dimensional <see cref="T:System.Array" />, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.Queue" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.Queue" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.ArrayTypeMismatchException">The type of the source <see cref="T:System.Collections.Queue" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060028A7 RID: 10407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028A7")]
		[Address(RVA = "0x736BF0", Offset = "0x735FF0", VA = "0x10736BF0", Slot = "13")]
		public virtual void CopyTo(Array array, int index)
		{
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.Queue" />.</summary>
		/// <param name="obj">The object to add to the <see cref="T:System.Collections.Queue" />. The value can be <see langword="null" />.</param>
		// Token: 0x060028A8 RID: 10408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028A8")]
		[Address(RVA = "0x736E40", Offset = "0x736240", VA = "0x10736E40", Slot = "14")]
		public virtual void Enqueue(object obj)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Queue" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the <see cref="T:System.Collections.Queue" />.</returns>
		// Token: 0x060028A9 RID: 10409 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028A9")]
		[Address(RVA = "0x736FD0", Offset = "0x7363D0", VA = "0x10736FD0", Slot = "15")]
		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>Removes and returns the object at the beginning of the <see cref="T:System.Collections.Queue" />.</summary>
		/// <returns>The object that is removed from the beginning of the <see cref="T:System.Collections.Queue" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Queue" /> is empty.</exception>
		// Token: 0x060028AA RID: 10410 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028AA")]
		[Address(RVA = "0x736D80", Offset = "0x736180", VA = "0x10736D80", Slot = "16")]
		public virtual object Dequeue()
		{
			return null;
		}

		/// <summary>Returns the object at the beginning of the <see cref="T:System.Collections.Queue" /> without removing it.</summary>
		/// <returns>The object at the beginning of the <see cref="T:System.Collections.Queue" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="T:System.Collections.Queue" /> is empty.</exception>
		// Token: 0x060028AB RID: 10411 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028AB")]
		[Address(RVA = "0x737050", Offset = "0x736450", VA = "0x10737050", Slot = "17")]
		public virtual object Peek()
		{
			return null;
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028AC")]
		[Address(RVA = "0x736F90", Offset = "0x736390", VA = "0x10736F90")]
		internal object GetElement(int i)
		{
			return null;
		}

		/// <summary>Copies the <see cref="T:System.Collections.Queue" /> elements to a new array.</summary>
		/// <returns>A new array containing elements copied from the <see cref="T:System.Collections.Queue" />.</returns>
		// Token: 0x060028AD RID: 10413 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60028AD")]
		[Address(RVA = "0x7371B0", Offset = "0x7365B0", VA = "0x107371B0", Slot = "18")]
		public virtual object[] ToArray()
		{
			return null;
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60028AE")]
		[Address(RVA = "0x7370F0", Offset = "0x7364F0", VA = "0x107370F0")]
		private void SetCapacity(int capacity)
		{
		}

		// Token: 0x04001791 RID: 6033
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001791")]
		private object[] _array;

		// Token: 0x04001792 RID: 6034
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001792")]
		private int _head;

		// Token: 0x04001793 RID: 6035
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001793")]
		private int _tail;

		// Token: 0x04001794 RID: 6036
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001794")]
		private int _size;

		// Token: 0x04001795 RID: 6037
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001795")]
		private int _growFactor;

		// Token: 0x04001796 RID: 6038
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001796")]
		private int _version;

		// Token: 0x04001797 RID: 6039
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001797")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x0200056D RID: 1389
		[Token(Token = "0x200056D")]
		[Serializable]
		private class QueueEnumerator : IEnumerator, ICloneable
		{
			// Token: 0x060028AF RID: 10415 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028AF")]
			[Address(RVA = "0x7369B0", Offset = "0x735DB0", VA = "0x107369B0")]
			internal QueueEnumerator(Queue q)
			{
			}

			// Token: 0x060028B0 RID: 10416 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60028B0")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "7")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x060028B1 RID: 10417 RVA: 0x00015D68 File Offset: 0x00013F68
			[Token(Token = "0x60028B1")]
			[Address(RVA = "0x736850", Offset = "0x735C50", VA = "0x10736850", Slot = "8")]
			public virtual bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x060028B2 RID: 10418 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000618")]
			public virtual object Current
			{
				[Token(Token = "0x60028B2")]
				[Address(RVA = "0x736A00", Offset = "0x735E00", VA = "0x10736A00", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x060028B3 RID: 10419 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60028B3")]
			[Address(RVA = "0x736920", Offset = "0x735D20", VA = "0x10736920", Slot = "10")]
			public virtual void Reset()
			{
			}

			// Token: 0x04001798 RID: 6040
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001798")]
			private Queue _q;

			// Token: 0x04001799 RID: 6041
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001799")]
			private int _index;

			// Token: 0x0400179A RID: 6042
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400179A")]
			private int _version;

			// Token: 0x0400179B RID: 6043
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400179B")]
			private object currentElement;
		}

		// Token: 0x0200056E RID: 1390
		[Token(Token = "0x200056E")]
		internal class QueueDebugView
		{
		}
	}
}
