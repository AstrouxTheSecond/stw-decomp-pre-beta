using System;
using Cpp2IlInjected;

namespace System.Collections
{
	/// <summary>Manages a compact array of bit values, which are represented as Booleans, where <see langword="true" /> indicates that the bit is on (1) and <see langword="false" /> indicates the bit is off (0).</summary>
	// Token: 0x0200054B RID: 1355
	[Token(Token = "0x200054B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0xCBC0", Offset = "0xBFC0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0xCBC0", Offset = "0xBFC0")]
	[Serializable]
	public sealed class BitArray : ICollection, IEnumerable, ICloneable
	{
		// Token: 0x060027AB RID: 10155 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027AB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private BitArray()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.BitArray" /> class that can hold the specified number of bit values, which are initially set to <see langword="false" />.</summary>
		/// <param name="length">The number of bit values in the new <see cref="T:System.Collections.BitArray" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length" /> is less than zero.</exception>
		// Token: 0x060027AC RID: 10156 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027AC")]
		[Address(RVA = "0x9943E0", Offset = "0x9937E0", VA = "0x109943E0")]
		public BitArray(int length)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.BitArray" /> class that can hold the specified number of bit values, which are initially set to the specified value.</summary>
		/// <param name="length">The number of bit values in the new <see cref="T:System.Collections.BitArray" />.</param>
		/// <param name="defaultValue">The Boolean value to assign to each bit.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="length" /> is less than zero.</exception>
		// Token: 0x060027AD RID: 10157 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027AD")]
		[Address(RVA = "0x9942E0", Offset = "0x9936E0", VA = "0x109942E0")]
		public BitArray(int length, bool defaultValue)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Collections.BitArray" /> class that contains bit values copied from the specified array of 32-bit integers.</summary>
		/// <param name="values">An array of integers containing the values to copy, where each integer represents 32 consecutive bits.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="values" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The length of <paramref name="values" /> is greater than <see cref="F:System.Int32.MaxValue" /></exception>
		// Token: 0x060027AE RID: 10158 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027AE")]
		[Address(RVA = "0x994140", Offset = "0x993540", VA = "0x10994140")]
		public BitArray(int[] values)
		{
		}

		/// <summary>Gets or sets the value of the bit at a specific position in the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <param name="index">The zero-based index of the value to get or set.</param>
		/// <returns>The value of the bit at position <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is equal to or greater than <see cref="P:System.Collections.BitArray.Count" />.</exception>
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060027AF RID: 10159 RVA: 0x000158D0 File Offset: 0x00013AD0
		// (set) Token: 0x060027B0 RID: 10160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005CD")]
		public bool Item
		{
			[Token(Token = "0x60027AF")]
			[Address(RVA = "0x9944D0", Offset = "0x9938D0", VA = "0x109944D0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60027B0")]
			[Address(RVA = "0x994060", Offset = "0x993460", VA = "0x10994060")]
			set
			{
			}
		}

		/// <summary>Gets the value of the bit at a specific position in the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <param name="index">The zero-based index of the value to get.</param>
		/// <returns>The value of the bit at position <paramref name="index" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than or equal to the number of elements in the <see cref="T:System.Collections.BitArray" />.</exception>
		// Token: 0x060027B1 RID: 10161 RVA: 0x000158E8 File Offset: 0x00013AE8
		[Token(Token = "0x60027B1")]
		[Address(RVA = "0x993FB0", Offset = "0x9933B0", VA = "0x10993FB0")]
		public bool Get(int index)
		{
			return default(bool);
		}

		/// <summary>Sets the bit at a specific position in the <see cref="T:System.Collections.BitArray" /> to the specified value.</summary>
		/// <param name="index">The zero-based index of the bit to set.</param>
		/// <param name="value">The Boolean value to assign to the bit.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.  
		/// -or-  
		/// <paramref name="index" /> is greater than or equal to the number of elements in the <see cref="T:System.Collections.BitArray" />.</exception>
		// Token: 0x060027B2 RID: 10162 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027B2")]
		[Address(RVA = "0x994060", Offset = "0x993460", VA = "0x10994060")]
		public void Set(int index, bool value)
		{
		}

		/// <summary>Gets or sets the number of elements in the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <returns>The number of elements in the <see cref="T:System.Collections.BitArray" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The property is set to a value that is less than zero.</exception>
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060027B3 RID: 10163 RVA: 0x00015900 File Offset: 0x00013B00
		// (set) Token: 0x060027B4 RID: 10164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005CE")]
		public int Length
		{
			[Token(Token = "0x60027B3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60027B4")]
			[Address(RVA = "0x994540", Offset = "0x993940", VA = "0x10994540")]
			set
			{
			}
		}

		/// <summary>Copies the entire <see cref="T:System.Collections.BitArray" /> to a compatible one-dimensional <see cref="T:System.Array" />, starting at the specified index of the target array.</summary>
		/// <param name="array">The one-dimensional <see cref="T:System.Array" /> that is the destination of the elements copied from <see cref="T:System.Collections.BitArray" />. The <see cref="T:System.Array" /> must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is less than zero.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="array" /> is multidimensional.  
		/// -or-  
		/// The number of elements in the source <see cref="T:System.Collections.BitArray" /> is greater than the available space from <paramref name="index" /> to the end of the destination <paramref name="array" />.</exception>
		/// <exception cref="T:System.InvalidCastException">The type of the source <see cref="T:System.Collections.BitArray" /> cannot be cast automatically to the type of the destination <paramref name="array" />.</exception>
		// Token: 0x060027B5 RID: 10165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027B5")]
		[Address(RVA = "0x993BD0", Offset = "0x992FD0", VA = "0x10993BD0", Slot = "4")]
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>Gets the number of elements contained in the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <returns>The number of elements contained in the <see cref="T:System.Collections.BitArray" />.</returns>
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x00015918 File Offset: 0x00013B18
		[Token(Token = "0x170005CF")]
		public int Count
		{
			[Token(Token = "0x60027B6")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Creates a shallow copy of the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <returns>A shallow copy of the <see cref="T:System.Collections.BitArray" />.</returns>
		// Token: 0x060027B7 RID: 10167 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60027B7")]
		[Address(RVA = "0x993B70", Offset = "0x992F70", VA = "0x10993B70", Slot = "8")]
		public object Clone()
		{
			return null;
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <returns>An object that can be used to synchronize access to the <see cref="T:System.Collections.BitArray" />.</returns>
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005D0")]
		public object SyncRoot
		{
			[Token(Token = "0x60027B8")]
			[Address(RVA = "0x9944E0", Offset = "0x9938E0", VA = "0x109944E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an enumerator that iterates through the <see cref="T:System.Collections.BitArray" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for the entire <see cref="T:System.Collections.BitArray" />.</returns>
		// Token: 0x060027B9 RID: 10169 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60027B9")]
		[Address(RVA = "0x993F50", Offset = "0x993350", VA = "0x10993F50", Slot = "7")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x060027BA RID: 10170 RVA: 0x00015930 File Offset: 0x00013B30
		[Token(Token = "0x60027BA")]
		[Address(RVA = "0x993F30", Offset = "0x993330", VA = "0x10993F30")]
		private static int GetArrayLength(int n, int div)
		{
			return 0;
		}

		// Token: 0x0400174B RID: 5963
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400174B")]
		private int[] m_array;

		// Token: 0x0400174C RID: 5964
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400174C")]
		private int m_length;

		// Token: 0x0400174D RID: 5965
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400174D")]
		private int _version;

		// Token: 0x0400174E RID: 5966
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400174E")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x0200054C RID: 1356
		[Token(Token = "0x200054C")]
		[Serializable]
		private class BitArrayEnumeratorSimple : IEnumerator, ICloneable
		{
			// Token: 0x060027BB RID: 10171 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027BB")]
			[Address(RVA = "0x993A60", Offset = "0x992E60", VA = "0x10993A60")]
			internal BitArrayEnumeratorSimple(BitArray bitarray)
			{
			}

			// Token: 0x060027BC RID: 10172 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x60027BC")]
			[Address(RVA = "0x423E20", Offset = "0x423220", VA = "0x10423E20", Slot = "7")]
			public object Clone()
			{
				return null;
			}

			// Token: 0x060027BD RID: 10173 RVA: 0x00015948 File Offset: 0x00013B48
			[Token(Token = "0x60027BD")]
			[Address(RVA = "0x993940", Offset = "0x992D40", VA = "0x10993940", Slot = "8")]
			public virtual bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170005D1 RID: 1489
			// (get) Token: 0x060027BE RID: 10174 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170005D1")]
			public virtual object Current
			{
				[Token(Token = "0x60027BE")]
				[Address(RVA = "0x993AA0", Offset = "0x992EA0", VA = "0x10993AA0", Slot = "9")]
				get
				{
					return null;
				}
			}

			// Token: 0x060027BF RID: 10175 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60027BF")]
			[Address(RVA = "0x9939E0", Offset = "0x992DE0", VA = "0x109939E0", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x0400174F RID: 5967
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400174F")]
			private BitArray bitarray;

			// Token: 0x04001750 RID: 5968
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001750")]
			private int index;

			// Token: 0x04001751 RID: 5969
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001751")]
			private int version;

			// Token: 0x04001752 RID: 5970
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001752")]
			private bool currentElement;
		}
	}
}
