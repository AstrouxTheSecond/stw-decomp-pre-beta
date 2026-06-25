using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Delimits a section of a one-dimensional array.</summary>
	/// <typeparam name="T">The type of the elements in the array segment.</typeparam>
	// Token: 0x020000AF RID: 175
	[Token(Token = "0x20000AF")]
	[Serializable]
	public struct ArraySegment<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ArraySegment`1" /> structure that delimits all the elements in the specified array.</summary>
		/// <param name="array">The array to wrap.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		// Token: 0x06000498 RID: 1176 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000498")]
		[Address(RVA = "0x3AFB40", Offset = "0x3AEF40", VA = "0x103AFB40")]
		public ArraySegment(T[] array)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ArraySegment`1" /> structure that delimits the specified range of the elements in the specified array.</summary>
		/// <param name="array">The array containing the range of elements to delimit.</param>
		/// <param name="offset">The zero-based index of the first element in the range.</param>
		/// <param name="count">The number of elements in the range.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="offset" /> or <paramref name="count" /> is less than 0.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="offset" /> and <paramref name="count" /> do not specify a valid range in <paramref name="array" />.</exception>
		// Token: 0x06000499 RID: 1177 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000499")]
		[Address(RVA = "0x3AF900", Offset = "0x3AED00", VA = "0x103AF900")]
		public ArraySegment(T[] array, int offset, int count)
		{
		}

		/// <summary>Gets the original array containing the range of elements that the array segment delimits.</summary>
		/// <returns>The original array that was passed to the constructor, and that contains the range delimited by the <see cref="T:System.ArraySegment`1" />.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000084")]
		public T[] Array
		{
			[Token(Token = "0x600049A")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the position of the first element in the range delimited by the array segment, relative to the start of the original array.</summary>
		/// <returns>The position of the first element in the range delimited by the <see cref="T:System.ArraySegment`1" />, relative to the start of the original array.</returns>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00003E28 File Offset: 0x00002028
		[Token(Token = "0x17000085")]
		public int Offset
		{
			[Token(Token = "0x600049B")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the number of elements in the range delimited by the array segment.</summary>
		/// <returns>The number of elements in the range delimited by the <see cref="T:System.ArraySegment`1" />.</returns>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00003E40 File Offset: 0x00002040
		[Token(Token = "0x17000086")]
		public int Count
		{
			[Token(Token = "0x600049C")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "19")]
			get
			{
				return 0;
			}
		}

		/// <summary>Returns the hash code for the current instance.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x0600049D RID: 1181 RVA: 0x00003E58 File Offset: 0x00002058
		[Token(Token = "0x600049D")]
		[Address(RVA = "0x3AE840", Offset = "0x3ADC40", VA = "0x103AE840", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>Determines whether the specified object is equal to the current instance.</summary>
		/// <param name="obj">The object to be compared with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the specified object is a <see cref="T:System.ArraySegment`1" /> structure and is equal to the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600049E RID: 1182 RVA: 0x00003E70 File Offset: 0x00002070
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x3AE750", Offset = "0x3ADB50", VA = "0x103AE750", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		/// <summary>Determines whether the specified <see cref="T:System.ArraySegment`1" /> structure is equal to the current instance.</summary>
		/// <param name="obj">The structure to compare with the current instance.</param>
		/// <returns>
		///   <see langword="true" /> if the specified <see cref="T:System.ArraySegment`1" /> structure is equal to the current instance; otherwise, <see langword="false" />.</returns>
		// Token: 0x0600049F RID: 1183 RVA: 0x00003E88 File Offset: 0x00002088
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x3AE720", Offset = "0x3ADB20", VA = "0x103AE720")]
		public bool Equals(ArraySegment<T> obj)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.ArraySegment`1" /> structures are equal.</summary>
		/// <param name="a">The  structure on the left side of the equality operator.</param>
		/// <param name="b">The structure on the right side of the equality operator.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004A0 RID: 1184 RVA: 0x00003EA0 File Offset: 0x000020A0
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x3AFC20", Offset = "0x3AF020", VA = "0x103AFC20")]
		public static bool operator ==(ArraySegment<T> a, ArraySegment<T> b)
		{
			return default(bool);
		}

		/// <summary>Indicates whether two <see cref="T:System.ArraySegment`1" /> structures are unequal.</summary>
		/// <param name="a">The structure on the left side of the inequality operator.</param>
		/// <param name="b">The structure on the right side of the inequality operator.</param>
		/// <returns>
		///   <see langword="true" /> if <paramref name="a" /> is not equal to <paramref name="b" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060004A1 RID: 1185 RVA: 0x00003EB8 File Offset: 0x000020B8
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x3AFC60", Offset = "0x3AF060", VA = "0x103AFC60")]
		public static bool operator !=(ArraySegment<T> a, ArraySegment<T> b)
		{
			return default(bool);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000087")]
		T IList<!0>.Item
		{
			[Token(Token = "0x60004A2")]
			[Address(RVA = "0x3AF300", Offset = "0x3AE700", VA = "0x103AF300", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x60004A3")]
			[Address(RVA = "0x3AF480", Offset = "0x3AE880", VA = "0x103AF480", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00003ED0 File Offset: 0x000020D0
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0x3AF020", Offset = "0x3AE420", VA = "0x103AF020", Slot = "6")]
		int IList<!0>.IndexOf(T item)
		{
			return 0;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x3AF100", Offset = "0x3AE500", VA = "0x103AF100", Slot = "7")]
		void IList<!0>.Insert(int index, T item)
		{
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0x3AF1F0", Offset = "0x3AE5F0", VA = "0x103AF1F0", Slot = "8")]
		void IList<!0>.RemoveAt(int index)
		{
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000088")]
		T IReadOnlyList<!0>.Item
		{
			[Token(Token = "0x60004A7")]
			[Address(RVA = "0x3AF540", Offset = "0x3AE940", VA = "0x103AF540", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00003EE8 File Offset: 0x000020E8
		[Token(Token = "0x17000089")]
		bool ICollection<!0>.IsReadOnly
		{
			[Token(Token = "0x60004A8")]
			[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "10")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0x3AE880", Offset = "0x3ADC80", VA = "0x103AE880", Slot = "11")]
		void ICollection<!0>.Add(T item)
		{
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AA")]
		[Address(RVA = "0x3AE920", Offset = "0x3ADD20", VA = "0x103AE920", Slot = "12")]
		void ICollection<!0>.Clear()
		{
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00003F00 File Offset: 0x00002100
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x3AEA90", Offset = "0x3ADE90", VA = "0x103AEA90", Slot = "13")]
		bool ICollection<!0>.Contains(T item)
		{
			return default(bool);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0x3AEBE0", Offset = "0x3ADFE0", VA = "0x103AEBE0", Slot = "14")]
		void ICollection<!0>.CopyTo(T[] array, int arrayIndex)
		{
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00003F18 File Offset: 0x00002118
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0x3AECB0", Offset = "0x3AE0B0", VA = "0x103AECB0", Slot = "15")]
		bool ICollection<!0>.Remove(T item)
		{
			return default(bool);
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0x3AEE20", Offset = "0x3AE220", VA = "0x103AEE20", Slot = "16")]
		IEnumerator<T> IEnumerable<!0>.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator that iterates through an array segment.</summary>
		/// <returns>An enumerator that can be used to iterate through the array segment.</returns>
		// Token: 0x060004AF RID: 1199 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0x3AF6C0", Offset = "0x3AEAC0", VA = "0x103AF6C0", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x040001EA RID: 490
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001EA")]
		private T[] _array;

		// Token: 0x040001EB RID: 491
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001EB")]
		private int _offset;

		// Token: 0x040001EC RID: 492
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001EC")]
		private int _count;

		// Token: 0x020000B0 RID: 176
		[Token(Token = "0x20000B0")]
		[Serializable]
		private sealed class ArraySegmentEnumerator : IEnumerator<T>, IDisposable, IEnumerator
		{
			// Token: 0x060004B0 RID: 1200 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60004B0")]
			[Address(RVA = "0x3AE540", Offset = "0x3AD940", VA = "0x103AE540")]
			internal ArraySegmentEnumerator(ArraySegment<T> arraySegment)
			{
			}

			// Token: 0x060004B1 RID: 1201 RVA: 0x00003F30 File Offset: 0x00002130
			[Token(Token = "0x60004B1")]
			[Address(RVA = "0x3AE480", Offset = "0x3AD880", VA = "0x103AE480", Slot = "6")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700008A")]
			public T Current
			{
				[Token(Token = "0x60004B2")]
				[Address(RVA = "0x3AE580", Offset = "0x3AD980", VA = "0x103AE580", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700008B")]
			object IEnumerator.Current
			{
				[Token(Token = "0x60004B3")]
				[Address(RVA = "0x3AE4E0", Offset = "0x3AD8E0", VA = "0x103AE4E0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x060004B4 RID: 1204 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60004B4")]
			[Address(RVA = "0x3AE4A0", Offset = "0x3AD8A0", VA = "0x103AE4A0", Slot = "8")]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x060004B5 RID: 1205 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60004B5")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			public void Dispose()
			{
			}

			// Token: 0x040001ED RID: 493
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001ED")]
			private T[] _array;

			// Token: 0x040001EE RID: 494
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001EE")]
			private int _start;

			// Token: 0x040001EF RID: 495
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001EF")]
			private int _end;

			// Token: 0x040001F0 RID: 496
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40001F0")]
			private int _current;
		}
	}
}
