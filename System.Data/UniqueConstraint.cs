using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a restriction on a set of columns in which all values must be unique.</summary>
	// Token: 0x02000084 RID: 132
	[Token(Token = "0x2000084")]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x41CD0", Offset = "0x410D0")]
	public class UniqueConstraint : Constraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to constrain.</param>
		// Token: 0x060006F1 RID: 1777 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x252BA0", Offset = "0x251FA0", VA = "0x10252BA0")]
		public UniqueConstraint(DataColumn column)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name and array of <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="columns">The array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		// Token: 0x060006F2 RID: 1778 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F2")]
		[Address(RVA = "0x252B80", Offset = "0x251F80", VA = "0x10252B80")]
		public UniqueConstraint(string name, DataColumn[] columns)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the given array of <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="columns">The array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		// Token: 0x060006F3 RID: 1779 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F3")]
		[Address(RVA = "0x252C40", Offset = "0x252040", VA = "0x10252C40")]
		public UniqueConstraint(DataColumn[] columns)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.UniqueConstraint" /> class with the specified name, an array of <see cref="T:System.Data.DataColumn" /> objects to constrain, and a value specifying whether the constraint is a primary key.</summary>
		/// <param name="name">The name of the constraint.</param>
		/// <param name="columns">An array of <see cref="T:System.Data.DataColumn" /> objects to constrain.</param>
		/// <param name="isPrimaryKey">
		///   <see langword="true" /> to indicate that the constraint is a primary key; otherwise, <see langword="false" />.</param>
		// Token: 0x060006F4 RID: 1780 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F4")]
		[Address(RVA = "0x252C70", Offset = "0x252070", VA = "0x10252C70")]
		public UniqueConstraint(string name, DataColumn[] columns, bool isPrimaryKey)
		{
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000108")]
		internal Index ConstraintIndex
		{
			[Token(Token = "0x60006F5")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F6")]
		[Address(RVA = "0x252740", Offset = "0x251B40", VA = "0x10252740")]
		internal void ConstraintIndexClear()
		{
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F7")]
		[Address(RVA = "0x252770", Offset = "0x251B70", VA = "0x10252770")]
		internal void ConstraintIndexInitialize()
		{
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F8")]
		[Address(RVA = "0x251F70", Offset = "0x251370", VA = "0x10251F70", Slot = "16")]
		internal override void CheckState()
		{
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006F9")]
		[Address(RVA = "0x251F70", Offset = "0x251370", VA = "0x10251F70")]
		private void NonVirtualCheckState()
		{
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006FA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "13")]
		internal override void CheckCanAddToCollection(ConstraintCollection constraints)
		{
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00004544 File Offset: 0x00002744
		[Token(Token = "0x60006FB")]
		[Address(RVA = "0x251CD0", Offset = "0x2510D0", VA = "0x10251CD0", Slot = "14")]
		internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException)
		{
			return default(bool);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0000455C File Offset: 0x0000275C
		[Token(Token = "0x60006FC")]
		[Address(RVA = "0x251E20", Offset = "0x251220", VA = "0x10251E20", Slot = "10")]
		internal override bool CanEnableConstraint()
		{
			return default(bool);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00004574 File Offset: 0x00002774
		[Token(Token = "0x60006FD")]
		[Address(RVA = "0x252960", Offset = "0x251D60", VA = "0x10252960", Slot = "18")]
		internal override bool IsConstraintViolated()
		{
			return default(bool);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60006FE")]
		[Address(RVA = "0x251E80", Offset = "0x251280", VA = "0x10251E80", Slot = "15")]
		internal override void CheckConstraint(DataRow row, DataRowAction action)
		{
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0000458C File Offset: 0x0000278C
		[Token(Token = "0x60006FF")]
		[Address(RVA = "0x2527B0", Offset = "0x251BB0", VA = "0x102527B0", Slot = "9")]
		internal override bool ContainsColumn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000700")]
		[Address(RVA = "0x251F90", Offset = "0x251390", VA = "0x10251F90", Slot = "11")]
		internal override Constraint Clone(DataSet destination)
		{
			return null;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000701")]
		[Address(RVA = "0x251FC0", Offset = "0x2513C0", VA = "0x10251FC0", Slot = "12")]
		internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup)
		{
			return null;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000702")]
		[Address(RVA = "0x2523F0", Offset = "0x2517F0", VA = "0x102523F0")]
		internal UniqueConstraint Clone(DataTable table)
		{
			return null;
		}

		/// <summary>Gets the array of columns that this constraint affects.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects.</returns>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000109")]
		public virtual DataColumn[] Columns
		{
			[Token(Token = "0x6000703")]
			[Address(RVA = "0x252CA0", Offset = "0x2520A0", VA = "0x10252CA0", Slot = "19")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010A")]
		internal DataColumn[] ColumnsReference
		{
			[Token(Token = "0x6000704")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value indicating whether or not the constraint is on a primary key.</summary>
		/// <returns>
		///   <see langword="true" />, if the constraint is on a primary key; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x000045A4 File Offset: 0x000027A4
		[Token(Token = "0x1700010B")]
		public bool IsPrimaryKey
		{
			[Token(Token = "0x6000705")]
			[Address(RVA = "0x252CC0", Offset = "0x2520C0", VA = "0x10252CC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000706")]
		[Address(RVA = "0x2527D0", Offset = "0x251BD0", VA = "0x102527D0")]
		private void Create(string constraintName, DataColumn[] columns)
		{
		}

		/// <summary>Compares this constraint to a second to determine if both are identical.</summary>
		/// <param name="key2">The object to which this <see cref="T:System.Data.UniqueConstraint" /> is compared.</param>
		/// <returns>
		///   <see langword="true" />, if the contraints are equal; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000707 RID: 1799 RVA: 0x000045BC File Offset: 0x000027BC
		[Token(Token = "0x6000707")]
		[Address(RVA = "0x2528B0", Offset = "0x251CB0", VA = "0x102528B0", Slot = "0")]
		public override bool Equals(object key2)
		{
			return default(bool);
		}

		/// <summary>Gets the hash code of this instance of the <see cref="T:System.Data.UniqueConstraint" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x06000708 RID: 1800 RVA: 0x000045D4 File Offset: 0x000027D4
		[Token(Token = "0x6000708")]
		[Address(RVA = "0x252950", Offset = "0x251D50", VA = "0x10252950", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x1700010C RID: 268
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700010C")]
		internal override bool InCollection
		{
			[Token(Token = "0x6000709")]
			[Address(RVA = "0x252D40", Offset = "0x252140", VA = "0x10252D40", Slot = "7")]
			set
			{
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000045EC File Offset: 0x000027EC
		[Token(Token = "0x1700010D")]
		internal DataKey Key
		{
			[Token(Token = "0x600070A")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return default(DataKey);
			}
		}

		/// <summary>Gets the table to which this constraint belongs.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> to which the constraint belongs.</returns>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010E")]
		public override DataTable Table
		{
			[Token(Token = "0x600070B")]
			[Address(RVA = "0x252D10", Offset = "0x252110", VA = "0x10252D10", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x040002A9 RID: 681
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40002A9")]
		private DataKey _key;

		// Token: 0x040002AA RID: 682
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002AA")]
		private Index _constraintIndex;

		// Token: 0x040002AB RID: 683
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40002AB")]
		internal bool _bPrimaryKey;
	}
}
