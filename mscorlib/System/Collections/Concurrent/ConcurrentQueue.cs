using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Collections.Concurrent
{
	/// <summary>Represents a thread-safe first in-first out (FIFO) collection.</summary>
	/// <typeparam name="T">The type of the elements contained in the queue.</typeparam>
	// Token: 0x02000584 RID: 1412
	[Token(Token = "0x2000584")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x32C30", Offset = "0x32030")]
	[DebuggerTypeProxy(typeof(IProducerConsumerCollectionDebugView<>))]
	[Serializable]
	public class ConcurrentQueue<T> : IEnumerable<!0>, IEnumerable, ICollection, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" /> class.</summary>
		// Token: 0x060029C3 RID: 10691 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029C3")]
		[Address(RVA = "0xF50730", Offset = "0xF4FB30", VA = "0x10F50730")]
		public ConcurrentQueue()
		{
		}

		/// <summary>Copies the elements of the <see cref="T:System.Collections.ICollection" /> to an <see cref="T:System.Array" />, starting at a particular <see cref="T:System.Array" /> index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Collections.Concurrent.ConcurrentBag`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is a null reference (Nothing in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional. -or- <paramref name="array" /> does not have zero-based indexing. -or- <paramref name="index" /> is equal to or greater than the length of the <paramref name="array" /> -or- The number of elements in the source <see cref="T:System.Collections.ICollection" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />. -or- The type of the source <see cref="T:System.Collections.ICollection" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060029C4 RID: 10692 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029C4")]
		[Address(RVA = "0xF4FB50", Offset = "0xF4EF50", VA = "0x10F4FB50", Slot = "6")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.ICollection" />. This property is not supported.</summary>
		/// <returns>Returns null  (Nothing in Visual Basic).</returns>
		/// <exception cref="T:System.NotSupportedException">The SyncRoot property is not supported.</exception>
		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x060029C5 RID: 10693 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700065F")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x60029C5")]
			[Address(RVA = "0xF4FD10", Offset = "0xF4F110", VA = "0x10F4FD10", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an enumerator that iterates through a collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060029C6 RID: 10694 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029C6")]
		[Address(RVA = "0xF4FDB0", Offset = "0xF4F1B0", VA = "0x10F4FDB0", Slot = "5")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Copies the elements stored in the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" /> to a new array.</summary>
		/// <returns>A new array containing a snapshot of elements copied from the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />.</returns>
		// Token: 0x060029C7 RID: 10695 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029C7")]
		[Address(RVA = "0xF50060", Offset = "0xF4F460", VA = "0x10F50060", Slot = "10")]
		public T[] ToArray()
		{
			return null;
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />.</returns>
		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x060029C8 RID: 10696 RVA: 0x000164E8 File Offset: 0x000146E8
		[Token(Token = "0x17000660")]
		public int Count
		{
			[Token(Token = "0x60029C8")]
			[Address(RVA = "0xF507E0", Offset = "0xF4FBE0", VA = "0x10F507E0", Slot = "9")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x00016500 File Offset: 0x00014700
		[Token(Token = "0x60029C9")]
		[Address(RVA = "0xF4F5A0", Offset = "0xF4E9A0", VA = "0x10F4F5A0")]
		private static int GetCount(ConcurrentQueue<T>.Segment s, int head, int tail)
		{
			return 0;
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x00016518 File Offset: 0x00014718
		[Token(Token = "0x60029CA")]
		[Address(RVA = "0xF4F650", Offset = "0xF4EA50", VA = "0x10F4F650")]
		private static long GetCount(ConcurrentQueue<T>.Segment head, int headHead, ConcurrentQueue<T>.Segment tail, int tailTail)
		{
			return 0L;
		}

		/// <summary>Copies the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" /> elements to an existing one-dimensional <see cref="T:System.Array" />, starting at the specified array index.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is a null reference (Nothing in Visual Basic).</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="index" /> is equal to or greater than the length of the <paramref name="array" /> -or- The number of elements in the source <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		// Token: 0x060029CB RID: 10699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029CB")]
		[Address(RVA = "0xF4EA70", Offset = "0xF4DE70", VA = "0x10F4EA70", Slot = "11")]
		public void CopyTo(T[] array, int index)
		{
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />.</summary>
		/// <returns>An enumerator for the contents of the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />.</returns>
		// Token: 0x060029CC RID: 10700 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029CC")]
		[Address(RVA = "0xF4F820", Offset = "0xF4EC20", VA = "0x10F4F820", Slot = "4")]
		public IEnumerator<T> GetEnumerator()
		{
			return null;
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029CD")]
		[Address(RVA = "0xF4FA10", Offset = "0xF4EE10", VA = "0x10F4FA10")]
		private void SnapForObservation(out ConcurrentQueue<T>.Segment head, out int headHead, out ConcurrentQueue<T>.Segment tail, out int tailTail)
		{
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029CE")]
		[Address(RVA = "0xF4F950", Offset = "0xF4ED50", VA = "0x10F4F950")]
		private T GetItemWhenAvailable(ConcurrentQueue<T>.Segment segment, int i)
		{
			return null;
		}

		// Token: 0x060029CF RID: 10703 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60029CF")]
		[Address(RVA = "0xF4F4C0", Offset = "0xF4E8C0", VA = "0x10F4F4C0")]
		private IEnumerator<T> Enumerate(ConcurrentQueue<T>.Segment head, int headHead, ConcurrentQueue<T>.Segment tail, int tailTail)
		{
			return null;
		}

		/// <summary>Adds an object to the end of the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />.</summary>
		/// <param name="item">The object to add to the end of the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" />. The value can be a null reference (Nothing in Visual Basic) for reference types.</param>
		// Token: 0x060029D0 RID: 10704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029D0")]
		[Address(RVA = "0xF4F3F0", Offset = "0xF4E7F0", VA = "0x10F4F3F0")]
		public void Enqueue(T item)
		{
		}

		// Token: 0x060029D1 RID: 10705 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60029D1")]
		[Address(RVA = "0xF4EF80", Offset = "0xF4E380", VA = "0x10F4EF80")]
		private void EnqueueSlow(T item)
		{
		}

		/// <summary>Tries to remove and return the object at the beginning of the concurrent queue.</summary>
		/// <param name="result">When this method returns, if the operation was successful, <paramref name="result" /> contains the object removed. If no object was available to be removed, the value is unspecified.</param>
		/// <returns>
		///   <see langword="true" /> if an element was removed and returned from the beginning of the <see cref="T:System.Collections.Concurrent.ConcurrentQueue`1" /> successfully; otherwise, <see langword="false" />.</returns>
		// Token: 0x060029D2 RID: 10706 RVA: 0x00016530 File Offset: 0x00014730
		[Token(Token = "0x60029D2")]
		[Address(RVA = "0xF50620", Offset = "0xF4FA20", VA = "0x10F50620")]
		public bool TryDequeue(out T result)
		{
			return default(bool);
		}

		// Token: 0x060029D3 RID: 10707 RVA: 0x00016548 File Offset: 0x00014748
		[Token(Token = "0x60029D3")]
		[Address(RVA = "0xF50480", Offset = "0xF4F880", VA = "0x10F50480")]
		private bool TryDequeueSlow(out T item)
		{
			return default(bool);
		}

		// Token: 0x040017DA RID: 6106
		[Token(Token = "0x40017DA")]
		private const int InitialSegmentLength = 32;

		// Token: 0x040017DB RID: 6107
		[Token(Token = "0x40017DB")]
		private const int MaxSegmentLength = 1048576;

		// Token: 0x040017DC RID: 6108
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DC")]
		private object _crossSegmentLock;

		// Token: 0x040017DD RID: 6109
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DD")]
		private ConcurrentQueue<T>.Segment _tail;

		// Token: 0x040017DE RID: 6110
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40017DE")]
		private ConcurrentQueue<T>.Segment _head;

		// Token: 0x02000585 RID: 1413
		[Token(Token = "0x2000585")]
		[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x340D0", Offset = "0x334D0")]
		private sealed class Segment
		{
			// Token: 0x060029D4 RID: 10708 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029D4")]
			[Address(RVA = "0xF51070", Offset = "0xF50470", VA = "0x10F51070")]
			public Segment(int boundedLength)
			{
			}

			// Token: 0x17000661 RID: 1633
			// (get) Token: 0x060029D5 RID: 10709 RVA: 0x00016560 File Offset: 0x00014760
			[Token(Token = "0x17000661")]
			internal int Capacity
			{
				[Token(Token = "0x60029D5")]
				[Address(RVA = "0x3A7500", Offset = "0x3A6900", VA = "0x103A7500")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000662 RID: 1634
			// (get) Token: 0x060029D6 RID: 10710 RVA: 0x00016578 File Offset: 0x00014778
			[Token(Token = "0x17000662")]
			internal int FreezeOffset
			{
				[Token(Token = "0x60029D6")]
				[Address(RVA = "0xF51110", Offset = "0xF50510", VA = "0x10F51110")]
				get
				{
					return 0;
				}
			}

			// Token: 0x060029D7 RID: 10711 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029D7")]
			[Address(RVA = "0xF50A70", Offset = "0xF4FE70", VA = "0x10F50A70")]
			internal void EnsureFrozenForEnqueues()
			{
			}

			// Token: 0x060029D8 RID: 10712 RVA: 0x00016590 File Offset: 0x00014790
			[Token(Token = "0x60029D8")]
			[Address(RVA = "0xF50C60", Offset = "0xF50060", VA = "0x10F50C60")]
			public bool TryDequeue(out T item)
			{
				return default(bool);
			}

			// Token: 0x060029D9 RID: 10713 RVA: 0x000165A8 File Offset: 0x000147A8
			[Token(Token = "0x60029D9")]
			[Address(RVA = "0xF50EE0", Offset = "0xF502E0", VA = "0x10F50EE0")]
			public bool TryEnqueue(T item)
			{
				return default(bool);
			}

			// Token: 0x040017DF RID: 6111
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017DF")]
			internal readonly ConcurrentQueue<T>.Segment.Slot[] _slots;

			// Token: 0x040017E0 RID: 6112
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E0")]
			internal readonly int _slotsMask;

			// Token: 0x040017E1 RID: 6113
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E1")]
			internal PaddedHeadAndTail _headAndTail;

			// Token: 0x040017E2 RID: 6114
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E2")]
			internal bool _preservedForObservation;

			// Token: 0x040017E3 RID: 6115
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E3")]
			internal bool _frozenForEnqueues;

			// Token: 0x040017E4 RID: 6116
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E4")]
			internal ConcurrentQueue<T>.Segment _nextSegment;

			// Token: 0x02000586 RID: 1414
			[Token(Token = "0x2000586")]
			[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x34130", Offset = "0x33530")]
			[StructLayout(3)]
			internal struct Slot
			{
				// Token: 0x040017E5 RID: 6117
				[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
				[Token(Token = "0x40017E5")]
				public T Item;

				// Token: 0x040017E6 RID: 6118
				[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
				[Token(Token = "0x40017E6")]
				public int SequenceNumber;
			}
		}

		// Token: 0x02000587 RID: 1415
		[Token(Token = "0x2000587")]
		[CompilerGenerated]
		private sealed class <Enumerate>d__27 : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x060029DA RID: 10714 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029DA")]
			[Address(RVA = "0x3B9630", Offset = "0x3B8A30", VA = "0x103B9630")]
			[DebuggerHidden]
			public <Enumerate>d__27(int <>1__state)
			{
			}

			// Token: 0x060029DB RID: 10715 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029DB")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060029DC RID: 10716 RVA: 0x000165C0 File Offset: 0x000147C0
			[Token(Token = "0x60029DC")]
			[Address(RVA = "0xE86B70", Offset = "0xE85F70", VA = "0x10E86B70", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000663 RID: 1635
			// (get) Token: 0x060029DD RID: 10717 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000663")]
			T IEnumerator<!0>.Current
			{
				[Token(Token = "0x60029DD")]
				[Address(RVA = "0x1CA190", Offset = "0x1C9590", VA = "0x101CA190", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060029DE RID: 10718 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60029DE")]
			[Address(RVA = "0xE871C0", Offset = "0xE865C0", VA = "0x10E871C0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000664 RID: 1636
			// (get) Token: 0x060029DF RID: 10719 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000664")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60029DF")]
				[Address(RVA = "0xE87210", Offset = "0xE86610", VA = "0x10E87210", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040017E7 RID: 6119
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E7")]
			private int <>1__state;

			// Token: 0x040017E8 RID: 6120
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E8")]
			private T <>2__current;

			// Token: 0x040017E9 RID: 6121
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017E9")]
			public ConcurrentQueue<T>.Segment head;

			// Token: 0x040017EA RID: 6122
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017EA")]
			public ConcurrentQueue<T>.Segment tail;

			// Token: 0x040017EB RID: 6123
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017EB")]
			public int tailTail;

			// Token: 0x040017EC RID: 6124
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017EC")]
			public int headHead;

			// Token: 0x040017ED RID: 6125
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017ED")]
			public ConcurrentQueue<T> <>4__this;

			// Token: 0x040017EE RID: 6126
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017EE")]
			private int <i>5__1;

			// Token: 0x040017EF RID: 6127
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017EF")]
			private int <headTail>5__2;

			// Token: 0x040017F0 RID: 6128
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017F0")]
			private int <i>5__3;

			// Token: 0x040017F1 RID: 6129
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017F1")]
			private int <i>5__4;

			// Token: 0x040017F2 RID: 6130
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017F2")]
			private ConcurrentQueue<T>.Segment <s>5__5;

			// Token: 0x040017F3 RID: 6131
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017F3")]
			private int <i>5__6;

			// Token: 0x040017F4 RID: 6132
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017F4")]
			private int <sTail>5__7;

			// Token: 0x040017F5 RID: 6133
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40017F5")]
			private int <i>5__8;
		}
	}
}
