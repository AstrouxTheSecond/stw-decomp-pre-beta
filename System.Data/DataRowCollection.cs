using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a collection of rows for a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x0200002F RID: 47
	[Token(Token = "0x200002F")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public sealed class DataRowCollection : InternalDataCollectionBase
	{
		// Token: 0x06000306 RID: 774 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000306")]
		[Address(RVA = "0x2C2870", Offset = "0x2C1C70", VA = "0x102C2870")]
		internal DataRowCollection(DataTable table)
		{
		}

		/// <summary>Gets the total number of <see cref="T:System.Data.DataRow" /> objects in this collection.</summary>
		/// <returns>The total number of <see cref="T:System.Data.DataRow" /> objects in this collection.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00002AEC File Offset: 0x00000CEC
		[Token(Token = "0x1700007E")]
		public override int Count
		{
			[Token(Token = "0x6000307")]
			[Address(RVA = "0x2C2910", Offset = "0x2C1D10", VA = "0x102C2910", Slot = "8")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the row at the specified index.</summary>
		/// <param name="index">The zero-based index of the row to return.</param>
		/// <returns>The specified <see cref="T:System.Data.DataRow" />.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007F")]
		public DataRow Item
		{
			[Token(Token = "0x6000308")]
			[Address(RVA = "0x2C2960", Offset = "0x2C1D60", VA = "0x102C2960")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Data.DataRow" /> to the <see cref="T:System.Data.DataRowCollection" /> object.</summary>
		/// <param name="row">The <see cref="T:System.Data.DataRow" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The row is null.</exception>
		/// <exception cref="T:System.ArgumentException">The row either belongs to another table or already belongs to this table.</exception>
		/// <exception cref="T:System.Data.ConstraintException">The addition invalidates a constraint.</exception>
		/// <exception cref="T:System.Data.NoNullAllowedException">The addition tries to put a null in a <see cref="T:System.Data.DataColumn" /> where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is false.</exception>
		// Token: 0x06000309 RID: 777 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000309")]
		[Address(RVA = "0x2C2350", Offset = "0x2C1750", VA = "0x102C2350")]
		public void Add(DataRow row)
		{
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600030A")]
		[Address(RVA = "0x2C25B0", Offset = "0x2C19B0", VA = "0x102C25B0")]
		internal void DiffInsertAt(DataRow row, int pos)
		{
		}

		/// <summary>Gets the index of the specified <see cref="T:System.Data.DataRow" /> object.</summary>
		/// <param name="row">The <see langword="DataRow" /> to search for.</param>
		/// <returns>The zero-based index of the row, or -1 if the row is not found in the collection.</returns>
		// Token: 0x0600030B RID: 779 RVA: 0x00002B04 File Offset: 0x00000D04
		[Token(Token = "0x600030B")]
		[Address(RVA = "0x2C27F0", Offset = "0x2C1BF0", VA = "0x102C27F0")]
		public int IndexOf(DataRow row)
		{
			return 0;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600030C")]
		[Address(RVA = "0x2C2290", Offset = "0x2C1690", VA = "0x102C2290")]
		internal DataRow AddWithColumnEvents(params object[] values)
		{
			return null;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600030D")]
		[Address(RVA = "0x2C2380", Offset = "0x2C1780", VA = "0x102C2380")]
		internal void ArrayAdd(DataRow row)
		{
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600030E")]
		[Address(RVA = "0x2C2430", Offset = "0x2C1830", VA = "0x102C2430")]
		internal void ArrayInsert(DataRow row, int pos)
		{
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600030F")]
		[Address(RVA = "0x2C23E0", Offset = "0x2C17E0", VA = "0x102C23E0")]
		internal void ArrayClear()
		{
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000310")]
		[Address(RVA = "0x2C2490", Offset = "0x2C1890", VA = "0x102C2490")]
		internal void ArrayRemove(DataRow row)
		{
		}

		/// <summary>Copies all the <see cref="T:System.Data.DataRow" /> objects from the collection into the given array, starting at the given destination array index.</summary>
		/// <param name="ar">The one-dimensional array that is the destination of the elements copied from the <see langword="DataRowCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in the array at which copying begins.</param>
		// Token: 0x06000311 RID: 785 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000311")]
		[Address(RVA = "0x2C2560", Offset = "0x2C1960", VA = "0x102C2560", Slot = "9")]
		public override void CopyTo(Array ar, int index)
		{
		}

		/// <summary>Copies all the <see cref="T:System.Data.DataRow" /> objects from the collection into the given array, starting at the given destination array index.</summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the <see langword="DataRowCollection" />. The array must have zero-based indexing.</param>
		/// <param name="index">The zero-based index in the array at which copying begins.</param>
		// Token: 0x06000312 RID: 786 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000312")]
		[Address(RVA = "0x2C2510", Offset = "0x2C1910", VA = "0x102C2510")]
		public void CopyTo(DataRow[] array, int index)
		{
		}

		/// <summary>Gets an <see cref="T:System.Collections.IEnumerator" /> for this collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for this collection.</returns>
		// Token: 0x06000313 RID: 787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000313")]
		[Address(RVA = "0x2C27A0", Offset = "0x2C1BA0", VA = "0x102C27A0", Slot = "10")]
		public override IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x0400009A RID: 154
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400009A")]
		private readonly DataTable _table;

		// Token: 0x0400009B RID: 155
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400009B")]
		private readonly DataRowCollection.DataRowTree _list;

		// Token: 0x0400009C RID: 156
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400009C")]
		internal int _nullInList;

		// Token: 0x02000030 RID: 48
		[Token(Token = "0x2000030")]
		private sealed class DataRowTree : RBTree<DataRow>
		{
			// Token: 0x06000314 RID: 788 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x6000314")]
			[Address(RVA = "0x2C2E80", Offset = "0x2C2280", VA = "0x102C2E80")]
			internal DataRowTree()
			{
			}

			// Token: 0x06000315 RID: 789 RVA: 0x00002B1C File Offset: 0x00000D1C
			[Token(Token = "0x6000315")]
			[Address(RVA = "0x2C2E00", Offset = "0x2C2200", VA = "0x102C2E00", Slot = "5")]
			protected override int CompareNode(DataRow record1, DataRow record2)
			{
				return 0;
			}

			// Token: 0x06000316 RID: 790 RVA: 0x00002B34 File Offset: 0x00000D34
			[Token(Token = "0x6000316")]
			[Address(RVA = "0x2C2E40", Offset = "0x2C2240", VA = "0x102C2E40", Slot = "6")]
			protected override int CompareSateliteTreeNode(DataRow record1, DataRow record2)
			{
				return 0;
			}
		}
	}
}
