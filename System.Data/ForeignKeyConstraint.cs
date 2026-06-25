using System;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents an action restriction enforced on a set of columns in a primary key/foreign key relationship when a value or row is either deleted or updated.</summary>
	// Token: 0x02000065 RID: 101
	[Token(Token = "0x2000065")]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x41CD0", Offset = "0x410D0")]
	public class ForeignKeyConstraint : Constraint
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ForeignKeyConstraint" /> class with the specified arrays of parent and child <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="parentColumns">An array of parent <see cref="T:System.Data.DataColumn" /> in the constraint.</param>
		/// <param name="childColumns">An array of child <see cref="T:System.Data.DataColumn" /> in the constraint.</param>
		/// <exception cref="T:System.ArgumentNullException">One or both of the columns is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The columns have different data types.  
		///  -Or -  
		///  The tables don't belong to the same <see cref="T:System.Data.DataSet" />.</exception>
		// Token: 0x060005DA RID: 1498 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x782600", Offset = "0x781A00", VA = "0x10782600")]
		public ForeignKeyConstraint(DataColumn[] parentColumns, DataColumn[] childColumns)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ForeignKeyConstraint" /> class with the specified name, and arrays of parent and child <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="constraintName">The name of the <see cref="T:System.Data.ForeignKeyConstraint" />. If <see langword="null" /> or empty string, a default name will be given when added to the constraints collection.</param>
		/// <param name="parentColumns">An array of parent <see cref="T:System.Data.DataColumn" /> in the constraint.</param>
		/// <param name="childColumns">An array of child <see cref="T:System.Data.DataColumn" /> in the constraint.</param>
		/// <exception cref="T:System.ArgumentNullException">One or both of the columns is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The columns have different data types.  
		///  -Or -  
		///  The tables don't belong to the same <see cref="T:System.Data.DataSet" />.</exception>
		// Token: 0x060005DB RID: 1499 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x782640", Offset = "0x781A40", VA = "0x10782640")]
		public ForeignKeyConstraint(string constraintName, DataColumn[] parentColumns, DataColumn[] childColumns)
		{
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00003AF4 File Offset: 0x00001CF4
		[Token(Token = "0x170000DD")]
		internal DataKey ChildKey
		{
			[Token(Token = "0x60005DC")]
			[Address(RVA = "0x7826A0", Offset = "0x781AA0", VA = "0x107826A0")]
			get
			{
				return default(DataKey);
			}
		}

		/// <summary>Gets the child columns of this constraint.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects that are the child columns of the constraint.</returns>
		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DE")]
		public virtual DataColumn[] Columns
		{
			[Token(Token = "0x60005DD")]
			[Address(RVA = "0x7826C0", Offset = "0x781AC0", VA = "0x107826C0", Slot = "19")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the child table of this constraint.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that is the child table in the constraint.</returns>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000DF")]
		public override DataTable Table
		{
			[Token(Token = "0x60005DE")]
			[Address(RVA = "0x782760", Offset = "0x781B60", VA = "0x10782760", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0x780A00", Offset = "0x77FE00", VA = "0x10780A00", Slot = "13")]
		internal override void CheckCanAddToCollection(ConstraintCollection constraints)
		{
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00003B0C File Offset: 0x00001D0C
		[Token(Token = "0x60005E0")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "14")]
		internal override bool CanBeRemovedFromCollection(ConstraintCollection constraints, bool fThrowException)
		{
			return default(bool);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00003B24 File Offset: 0x00001D24
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x7822E0", Offset = "0x7816E0", VA = "0x107822E0")]
		internal bool IsKeyNull(object[] values)
		{
			return default(bool);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00003B3C File Offset: 0x00001D3C
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x782020", Offset = "0x781420", VA = "0x10782020", Slot = "18")]
		internal override bool IsConstraintViolated()
		{
			return default(bool);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00003B54 File Offset: 0x00001D54
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x77FA80", Offset = "0x77EE80", VA = "0x1077FA80", Slot = "10")]
		internal override bool CanEnableConstraint()
		{
			return default(bool);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x77FC60", Offset = "0x77F060", VA = "0x1077FC60")]
		internal void CascadeCommit(DataRow row)
		{
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005E5")]
		[Address(RVA = "0x77FDC0", Offset = "0x77F1C0", VA = "0x1077FDC0")]
		internal void CascadeDelete(DataRow row)
		{
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005E6")]
		[Address(RVA = "0x7802E0", Offset = "0x77F6E0", VA = "0x107802E0")]
		internal void CascadeRollback(DataRow row)
		{
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005E7")]
		[Address(RVA = "0x7804F0", Offset = "0x77F8F0", VA = "0x107804F0")]
		internal void CascadeUpdate(DataRow row)
		{
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005E8")]
		[Address(RVA = "0x780B50", Offset = "0x77FF50", VA = "0x10780B50")]
		internal void CheckCanClearParentTable(DataTable table)
		{
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x780C40", Offset = "0x780040", VA = "0x10780C40")]
		internal void CheckCanRemoveParentRow(DataRow row)
		{
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x780CE0", Offset = "0x7800E0", VA = "0x10780CE0")]
		internal void CheckCascade(DataRow row, DataRowAction action)
		{
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x780F40", Offset = "0x780340", VA = "0x10780F40", Slot = "15")]
		internal override void CheckConstraint(DataRow childRow, DataRowAction action)
		{
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x782380", Offset = "0x781780", VA = "0x10782380")]
		private void NonVirtualCheckState()
		{
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x781200", Offset = "0x780600", VA = "0x10781200", Slot = "16")]
		internal override void CheckState()
		{
		}

		/// <summary>Indicates the action that should take place across this constraint when <see cref="M:System.Data.DataTable.AcceptChanges" /> is invoked.</summary>
		/// <returns>One of the <see cref="T:System.Data.AcceptRejectRule" /> values. Possible values include <see langword="None" />, and <see langword="Cascade" />. The default is <see langword="None" />.</returns>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00003B6C File Offset: 0x00001D6C
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000E0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x41EF0", Offset = "0x412F0")]
		public virtual AcceptRejectRule AcceptRejectRule
		{
			[Token(Token = "0x60005EE")]
			[Address(RVA = "0x782680", Offset = "0x781A80", VA = "0x10782680", Slot = "20")]
			get
			{
				return AcceptRejectRule.None;
			}
			[Token(Token = "0x60005EF")]
			[Address(RVA = "0x7827A0", Offset = "0x781BA0", VA = "0x107827A0", Slot = "21")]
			set
			{
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x00003B84 File Offset: 0x00001D84
		[Token(Token = "0x60005F0")]
		[Address(RVA = "0x781CD0", Offset = "0x7810D0", VA = "0x10781CD0", Slot = "9")]
		internal override bool ContainsColumn(DataColumn column)
		{
			return default(bool);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x251F90", Offset = "0x251390", VA = "0x10251F90", Slot = "11")]
		internal override Constraint Clone(DataSet destination)
		{
			return null;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F2")]
		[Address(RVA = "0x781210", Offset = "0x780610", VA = "0x10781210", Slot = "12")]
		internal override Constraint Clone(DataSet destination, bool ignorNSforTableLookup)
		{
			return null;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F3")]
		[Address(RVA = "0x781830", Offset = "0x780C30", VA = "0x10781830")]
		internal ForeignKeyConstraint Clone(DataTable destination)
		{
			return null;
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60005F4")]
		[Address(RVA = "0x781D10", Offset = "0x781110", VA = "0x10781D10")]
		private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns)
		{
		}

		/// <summary>Gets or sets the action that occurs across this constraint when a row is deleted.</summary>
		/// <returns>One of the <see cref="T:System.Data.Rule" /> values. The default is <see langword="Cascade" />.</returns>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00003B9C File Offset: 0x00001D9C
		// (set) Token: 0x060005F6 RID: 1526 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000E1")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x42070", Offset = "0x41470")]
		public virtual Rule DeleteRule
		{
			[Token(Token = "0x60005F5")]
			[Address(RVA = "0x7826E0", Offset = "0x781AE0", VA = "0x107826E0", Slot = "22")]
			get
			{
				return Rule.None;
			}
			[Token(Token = "0x60005F6")]
			[Address(RVA = "0x782810", Offset = "0x781C10", VA = "0x10782810", Slot = "23")]
			set
			{
			}
		}

		/// <summary>Gets a value indicating whether the current <see cref="T:System.Data.ForeignKeyConstraint" /> is identical to the specified object.</summary>
		/// <param name="key">The object to which this <see cref="T:System.Data.ForeignKeyConstraint" /> is compared. Two <see cref="T:System.Data.ForeignKeyConstraint" /> are equal if they constrain the same columns.</param>
		/// <returns>
		///   <see langword="true" />, if the objects are identical; otherwise, <see langword="false" />.</returns>
		// Token: 0x060005F7 RID: 1527 RVA: 0x00003BB4 File Offset: 0x00001DB4
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0x781E90", Offset = "0x781290", VA = "0x10781E90", Slot = "0")]
		public override bool Equals(object key)
		{
			return default(bool);
		}

		/// <summary>Gets the hash code of this instance of the <see cref="T:System.Data.ForeignKeyConstraint" /> object.</summary>
		/// <returns>A 32-bit signed integer hash code.</returns>
		// Token: 0x060005F8 RID: 1528 RVA: 0x00003BCC File Offset: 0x00001DCC
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x252950", Offset = "0x251D50", VA = "0x10252950", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		/// <summary>The parent columns of this constraint.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects that are the parent columns of the constraint.</returns>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E2")]
		public virtual DataColumn[] RelatedColumns
		{
			[Token(Token = "0x60005F9")]
			[Address(RVA = "0x782720", Offset = "0x781B20", VA = "0x10782720", Slot = "24")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E3")]
		internal DataColumn[] RelatedColumnsReference
		{
			[Token(Token = "0x60005FA")]
			[Address(RVA = "0x782700", Offset = "0x781B00", VA = "0x10782700")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00003BE4 File Offset: 0x00001DE4
		[Token(Token = "0x170000E4")]
		internal DataKey ParentKey
		{
			[Token(Token = "0x60005FB")]
			[Address(RVA = "0x782700", Offset = "0x781B00", VA = "0x10782700")]
			get
			{
				return default(DataKey);
			}
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x781F70", Offset = "0x781370", VA = "0x10781F70")]
		internal DataRelation FindParentRelation()
		{
			return null;
		}

		/// <summary>Gets the parent table of this constraint.</summary>
		/// <returns>The parent <see cref="T:System.Data.DataTable" /> of this constraint.</returns>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E5")]
		public virtual DataTable RelatedTable
		{
			[Token(Token = "0x60005FD")]
			[Address(RVA = "0x782740", Offset = "0x781B40", VA = "0x10782740", Slot = "25")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the action that occurs across this constraint on when a row is updated.</summary>
		/// <returns>One of the <see cref="T:System.Data.Rule" /> values. The default is <see langword="Cascade" />.</returns>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00003BFC File Offset: 0x00001DFC
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000E6")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x422E0", Offset = "0x416E0")]
		public virtual Rule UpdateRule
		{
			[Token(Token = "0x60005FE")]
			[Address(RVA = "0x782780", Offset = "0x781B80", VA = "0x10782780", Slot = "26")]
			get
			{
				return Rule.None;
			}
			[Token(Token = "0x60005FF")]
			[Address(RVA = "0x782880", Offset = "0x781C80", VA = "0x10782880", Slot = "27")]
			set
			{
			}
		}

		// Token: 0x04000220 RID: 544
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000220")]
		internal Rule _deleteRule;

		// Token: 0x04000221 RID: 545
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000221")]
		internal Rule _updateRule;

		// Token: 0x04000222 RID: 546
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000222")]
		internal AcceptRejectRule _acceptRejectRule;

		// Token: 0x04000223 RID: 547
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000223")]
		private DataKey _childKey;

		// Token: 0x04000224 RID: 548
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000224")]
		private DataKey _parentKey;
	}
}
