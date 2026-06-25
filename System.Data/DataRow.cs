using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a row of data in a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200002A")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class DataRow
	{
		/// <summary>Initializes a new instance of the DataRow. Constructs a row from the builder. Only for internal usage.</summary>
		/// <param name="builder">builder</param>
		// Token: 0x060002C0 RID: 704 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002C0")]
		[Address(RVA = "0x971700", Offset = "0x970B00", VA = "0x10971700")]
		protected internal DataRow(DataRowBuilder builder)
		{
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000073")]
		internal DataColumn LastChangedColumn
		{
			[Token(Token = "0x60002C1")]
			[Address(RVA = "0x971970", Offset = "0x970D70", VA = "0x10971970")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002C2")]
			[Address(RVA = "0x9722F0", Offset = "0x9716F0", VA = "0x109722F0")]
			set
			{
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000290C File Offset: 0x00000B0C
		[Token(Token = "0x17000074")]
		internal bool HasPropertyChanged
		{
			[Token(Token = "0x60002C3")]
			[Address(RVA = "0x9717C0", Offset = "0x970BC0", VA = "0x109717C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00002924 File Offset: 0x00000B24
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000075")]
		internal int RBTreeNodeId
		{
			[Token(Token = "0x60002C4")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60002C5")]
			[Address(RVA = "0x972310", Offset = "0x971710", VA = "0x10972310")]
			set
			{
			}
		}

		/// <summary>Gets or sets the custom error description for a row.</summary>
		/// <returns>The text describing an error.</returns>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000076")]
		public string RowError
		{
			[Token(Token = "0x60002C6")]
			[Address(RVA = "0x971990", Offset = "0x970D90", VA = "0x10971990")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002C7")]
			[Address(RVA = "0x972390", Offset = "0x971790", VA = "0x10972390")]
			set
			{
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002C8")]
		[Address(RVA = "0x9708A0", Offset = "0x96FCA0", VA = "0x109708A0")]
		private void RowErrorChanged()
		{
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000293C File Offset: 0x00000B3C
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000077")]
		internal long rowID
		{
			[Token(Token = "0x60002C9")]
			[Address(RVA = "0x42A210", Offset = "0x429610", VA = "0x1042A210")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60002CA")]
			[Address(RVA = "0x972540", Offset = "0x971940", VA = "0x10972540")]
			set
			{
			}
		}

		/// <summary>Gets the current state of the row with regard to its relationship to the <see cref="T:System.Data.DataRowCollection" />.</summary>
		/// <returns>One of the <see cref="T:System.Data.DataRowState" /> values.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00002954 File Offset: 0x00000B54
		[Token(Token = "0x17000078")]
		public DataRowState RowState
		{
			[Token(Token = "0x60002CB")]
			[Address(RVA = "0x9719D0", Offset = "0x970DD0", VA = "0x109719D0")]
			get
			{
				return (DataRowState)0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> for which this row has a schema.</summary>
		/// <returns>The <see cref="T:System.Data.DataTable" /> to which this row belongs.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060002CC RID: 716 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000079")]
		public DataTable Table
		{
			[Token(Token = "0x60002CC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002CD")]
		[Address(RVA = "0x96EBF0", Offset = "0x96DFF0", VA = "0x1096EBF0")]
		internal void CheckForLoops(DataRelation rel)
		{
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000296C File Offset: 0x00000B6C
		[Token(Token = "0x60002CE")]
		[Address(RVA = "0x96F990", Offset = "0x96ED90", VA = "0x1096F990")]
		internal int GetNestedParentCount()
		{
			return 0;
		}

		/// <summary>Gets or sets the data stored in the specified <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">A <see cref="T:System.Data.DataColumn" /> that contains the data.</param>
		/// <returns>An <see cref="T:System.Object" /> that contains the data.</returns>
		/// <exception cref="T:System.ArgumentException">The column does not belong to this table.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> is null.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">An attempt was made to set a value on a deleted row.</exception>
		/// <exception cref="T:System.InvalidCastException">The data types of the value and the column do not match.</exception>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700007A")]
		public object Item
		{
			[Token(Token = "0x60002CF")]
			[Address(RVA = "0x9717D0", Offset = "0x970BD0", VA = "0x109717D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60002D0")]
			[Address(RVA = "0x971F20", Offset = "0x971320", VA = "0x10971F20")]
			set
			{
			}
		}

		/// <summary>Gets the specified version of data stored in the specified <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">A <see cref="T:System.Data.DataColumn" /> that contains information about the column.</param>
		/// <param name="version">One of the <see cref="T:System.Data.DataRowVersion" /> values that specifies the row version that you want. Possible values are <see langword="Default" />, <see langword="Original" />, <see langword="Current" />, and <see langword="Proposed" />.</param>
		/// <returns>An <see cref="T:System.Object" /> that contains the data.</returns>
		/// <exception cref="T:System.ArgumentException">The column does not belong to the table.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> argument contains null.</exception>
		/// <exception cref="T:System.Data.VersionNotFoundException">The row does not have this version of data.</exception>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007B")]
		public object Item
		{
			[Token(Token = "0x60002D1")]
			[Address(RVA = "0x9718A0", Offset = "0x970CA0", VA = "0x109718A0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets all the values for this row through an array.</summary>
		/// <returns>An array of type <see cref="T:System.Object" />.</returns>
		/// <exception cref="T:System.ArgumentException">The array is larger than the number of columns in the table.</exception>
		/// <exception cref="T:System.InvalidCastException">A value in the array does not match its <see cref="P:System.Data.DataColumn.DataType" /> in its respective <see cref="T:System.Data.DataColumn" />.</exception>
		/// <exception cref="T:System.Data.ConstraintException">An edit broke a constraint.</exception>
		/// <exception cref="T:System.Data.ReadOnlyException">An edit tried to change the value of a read-only column.</exception>
		/// <exception cref="T:System.Data.NoNullAllowedException">An edit tried to put a null value in a column where <see cref="P:System.Data.DataColumn.AllowDBNull" /> of the <see cref="T:System.Data.DataColumn" /> object is <see langword="false" />.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">The row has been deleted.</exception>
		// Token: 0x1700007C RID: 124
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x1700007C")]
		public object[] ItemArray
		{
			[Token(Token = "0x60002D2")]
			[Address(RVA = "0x971B40", Offset = "0x970F40", VA = "0x10971B40")]
			set
			{
			}
		}

		/// <summary>Commits all the changes made to this row since the last time <see cref="M:System.Data.DataRow.AcceptChanges" /> was called.</summary>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to the table.</exception>
		// Token: 0x060002D3 RID: 723 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002D3")]
		[Address(RVA = "0x96E7B0", Offset = "0x96DBB0", VA = "0x1096E7B0")]
		public void AcceptChanges()
		{
		}

		/// <summary>Starts an edit operation on a <see cref="T:System.Data.DataRow" /> object.</summary>
		/// <exception cref="T:System.Data.InRowChangingEventException">The method was called inside the <see cref="E:System.Data.DataTable.RowChanging" /> event.</exception>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">The method was called upon a deleted row.</exception>
		// Token: 0x060002D4 RID: 724 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002D4")]
		[Address(RVA = "0x96EAD0", Offset = "0x96DED0", VA = "0x1096EAD0")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public void BeginEdit()
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00002984 File Offset: 0x00000B84
		[Token(Token = "0x60002D5")]
		[Address(RVA = "0x96EA10", Offset = "0x96DE10", VA = "0x1096EA10")]
		private bool BeginEditInternal()
		{
			return default(bool);
		}

		/// <summary>Cancels the current edit on the row.</summary>
		/// <exception cref="T:System.Data.InRowChangingEventException">The method was called inside the <see cref="E:System.Data.DataTable.RowChanging" /> event.</exception>
		// Token: 0x060002D6 RID: 726 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x96EAE0", Offset = "0x96DEE0", VA = "0x1096EAE0")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public void CancelEdit()
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x96EB50", Offset = "0x96DF50", VA = "0x1096EB50")]
		private void CheckColumn(DataColumn column)
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x96ECD0", Offset = "0x96E0D0", VA = "0x1096ECD0")]
		internal void CheckInTable()
		{
		}

		/// <summary>Deletes the <see cref="T:System.Data.DataRow" />.</summary>
		/// <exception cref="T:System.Data.DeletedRowInaccessibleException">The <see cref="T:System.Data.DataRow" /> has already been deleted.</exception>
		// Token: 0x060002D9 RID: 729 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002D9")]
		[Address(RVA = "0x96F1A0", Offset = "0x96E5A0", VA = "0x1096F1A0")]
		public void Delete()
		{
		}

		/// <summary>Ends the edit occurring on the row.</summary>
		/// <exception cref="T:System.Data.InRowChangingEventException">The method was called inside the <see cref="E:System.Data.DataTable.RowChanging" /> event.</exception>
		/// <exception cref="T:System.Data.ConstraintException">The edit broke a constraint.</exception>
		/// <exception cref="T:System.Data.ReadOnlyException">The row belongs to the table and the edit tried to change the value of a read-only column.</exception>
		/// <exception cref="T:System.Data.NoNullAllowedException">The edit tried to put a null value into a column where <see cref="P:System.Data.DataColumn.AllowDBNull" /> is false.</exception>
		// Token: 0x060002DA RID: 730 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x96F210", Offset = "0x96E610", VA = "0x1096F210")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x50A0", Offset = "0x44A0")]
		public void EndEdit()
		{
		}

		/// <summary>Sets the error description for a column specified by index.</summary>
		/// <param name="columnIndex">The zero-based index of the column.</param>
		/// <param name="error">The error description.</param>
		/// <exception cref="T:System.IndexOutOfRangeException">The <paramref name="columnIndex" /> argument is out of range</exception>
		// Token: 0x060002DB RID: 731 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002DB")]
		[Address(RVA = "0x9708F0", Offset = "0x96FCF0", VA = "0x109708F0")]
		public void SetColumnError(int columnIndex, string error)
		{
		}

		/// <summary>Sets the error description for a column specified as a <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to set the error description for.</param>
		/// <param name="error">The error description.</param>
		// Token: 0x060002DC RID: 732 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002DC")]
		[Address(RVA = "0x970960", Offset = "0x96FD60", VA = "0x10970960")]
		public void SetColumnError(DataColumn column, string error)
		{
		}

		/// <summary>Gets the error description of the specified <see cref="T:System.Data.DataColumn" />.</summary>
		/// <param name="column">A <see cref="T:System.Data.DataColumn" />.</param>
		/// <returns>The text of the error description.</returns>
		// Token: 0x060002DD RID: 733 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002DD")]
		[Address(RVA = "0x96F510", Offset = "0x96E910", VA = "0x1096F510")]
		public string GetColumnError(DataColumn column)
		{
			return null;
		}

		/// <summary>Clears the errors for the row. This includes the <see cref="P:System.Data.DataRow.RowError" /> and errors set with <see cref="M:System.Data.DataRow.SetColumnError(System.Int32,System.String)" />.</summary>
		// Token: 0x060002DE RID: 734 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002DE")]
		[Address(RVA = "0x96ED90", Offset = "0x96E190", VA = "0x1096ED90")]
		public void ClearErrors()
		{
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002DF")]
		[Address(RVA = "0x96ED20", Offset = "0x96E120", VA = "0x1096ED20")]
		internal void ClearError(DataColumn column)
		{
		}

		/// <summary>Gets a value that indicates whether there are errors in a row.</summary>
		/// <returns>
		///   <see langword="true" /> if the row contains an error; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000299C File Offset: 0x00000B9C
		[Token(Token = "0x1700007D")]
		public bool HasErrors
		{
			[Token(Token = "0x60002E0")]
			[Address(RVA = "0x971790", Offset = "0x970B90", VA = "0x10971790")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an array of columns that have errors.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects that contain errors.</returns>
		// Token: 0x060002E1 RID: 737 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E1")]
		[Address(RVA = "0x96F750", Offset = "0x96EB50", VA = "0x1096F750")]
		public DataColumn[] GetColumnsInError()
		{
			return null;
		}

		/// <summary>Gets the child rows of this <see cref="T:System.Data.DataRow" /> using the specified <see cref="T:System.Data.DataRelation" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> to use.</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects or an array of length zero.</returns>
		/// <exception cref="T:System.ArgumentException">The relation and row do not belong to the same table.</exception>
		/// <exception cref="T:System.ArgumentNullException">The relation is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to the table.</exception>
		/// <exception cref="T:System.Data.VersionNotFoundException">The row does not have this version of data.</exception>
		// Token: 0x060002E2 RID: 738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E2")]
		[Address(RVA = "0x96F320", Offset = "0x96E720", VA = "0x1096F320")]
		public DataRow[] GetChildRows(DataRelation relation)
		{
			return null;
		}

		/// <summary>Gets the child rows of a <see cref="T:System.Data.DataRow" /> using the specified <see cref="T:System.Data.DataRelation" />, and <see cref="T:System.Data.DataRowVersion" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> to use.</param>
		/// <param name="version">One of the <see cref="T:System.Data.DataRowVersion" /> values specifying the version of the data to get. Possible values are <see langword="Default" />, <see langword="Original" />, <see langword="Current" />, and <see langword="Proposed" />.</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects.</returns>
		/// <exception cref="T:System.ArgumentException">The relation and row do not belong to the same table.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="relation" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to the table.</exception>
		/// <exception cref="T:System.Data.VersionNotFoundException">The row does not have the requested <see cref="T:System.Data.DataRowVersion" />.</exception>
		// Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E3")]
		[Address(RVA = "0x96F340", Offset = "0x96E740", VA = "0x1096F340")]
		public DataRow[] GetChildRows(DataRelation relation, DataRowVersion version)
		{
			return null;
		}

		/// <summary>Gets the parent row of a <see cref="T:System.Data.DataRow" /> using the specified <see cref="T:System.Data.DataRelation" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> to use.</param>
		/// <returns>The parent <see cref="T:System.Data.DataRow" /> of the current row.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="relation" /> does not belong to the <see cref="T:System.Data.DataTable" />.  
		/// -or-
		///  The row is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.DataException">A child row has multiple parents.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">This row does not belong to the child table of the <see cref="T:System.Data.DataRelation" /> object.</exception>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to a table.</exception>
		// Token: 0x060002E4 RID: 740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E4")]
		[Address(RVA = "0x96FDB0", Offset = "0x96F1B0", VA = "0x1096FDB0")]
		public DataRow GetParentRow(DataRelation relation)
		{
			return null;
		}

		/// <summary>Gets the parent row of a <see cref="T:System.Data.DataRow" /> using the specified <see cref="T:System.Data.DataRelation" />, and <see cref="T:System.Data.DataRowVersion" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> to use.</param>
		/// <param name="version">One of the <see cref="T:System.Data.DataRowVersion" /> values specifying the version of the data to get.</param>
		/// <returns>The parent <see cref="T:System.Data.DataRow" /> of the current row.</returns>
		/// <exception cref="T:System.ArgumentNullException">The row is <see langword="null" />.  
		/// -or-
		///  The <paramref name="relation" /> does not belong to this table's parent relations.</exception>
		/// <exception cref="T:System.Data.DataException">A child row has multiple parents.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The relation's child table is not the table the row belongs to.</exception>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to a table.</exception>
		/// <exception cref="T:System.Data.VersionNotFoundException">The row does not have this version of data.</exception>
		// Token: 0x060002E5 RID: 741 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E5")]
		[Address(RVA = "0x96FB30", Offset = "0x96EF30", VA = "0x1096FB30")]
		public DataRow GetParentRow(DataRelation relation, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E6")]
		[Address(RVA = "0x96FA40", Offset = "0x96EE40", VA = "0x1096FA40")]
		internal DataRow GetNestedParentRow(DataRowVersion version)
		{
			return null;
		}

		/// <summary>Gets the parent rows of a <see cref="T:System.Data.DataRow" /> using the specified <see cref="T:System.Data.DataRelation" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> to use.</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects or an array of length zero.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Data.DataRelation" /> does not belong to this row's <see cref="T:System.Data.DataSet" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The row is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The relation's child table is not the table the row belongs to.</exception>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to a <see cref="T:System.Data.DataTable" />.</exception>
		// Token: 0x060002E7 RID: 743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0x96FFA0", Offset = "0x96F3A0", VA = "0x1096FFA0")]
		public DataRow[] GetParentRows(DataRelation relation)
		{
			return null;
		}

		/// <summary>Gets the parent rows of a <see cref="T:System.Data.DataRow" /> using the specified <see cref="T:System.Data.DataRelation" />, and <see cref="T:System.Data.DataRowVersion" />.</summary>
		/// <param name="relation">The <see cref="T:System.Data.DataRelation" /> to use.</param>
		/// <param name="version">One of the <see cref="T:System.Data.DataRowVersion" /> values specifying the version of the data to get.</param>
		/// <returns>An array of <see cref="T:System.Data.DataRow" /> objects or an array of length zero.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Data.DataRelation" /> does not belong to this row's <see cref="T:System.Data.DataSet" />.</exception>
		/// <exception cref="T:System.ArgumentNullException">The row is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The relation's child table is not the table the row belongs to.</exception>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to a <see cref="T:System.Data.DataTable" />.</exception>
		/// <exception cref="T:System.Data.VersionNotFoundException">The row does not have the requested <see cref="T:System.Data.DataRowVersion" />.</exception>
		// Token: 0x060002E8 RID: 744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x96FDD0", Offset = "0x96F1D0", VA = "0x1096FDD0")]
		public DataRow[] GetParentRows(DataRelation relation, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002E9")]
		[Address(RVA = "0x96F6A0", Offset = "0x96EAA0", VA = "0x1096F6A0")]
		internal object[] GetColumnValues(DataColumn[] columns)
		{
			return null;
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EA")]
		[Address(RVA = "0x96F700", Offset = "0x96EB00", VA = "0x1096F700")]
		internal object[] GetColumnValues(DataColumn[] columns, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EB")]
		[Address(RVA = "0x96F940", Offset = "0x96ED40", VA = "0x1096F940")]
		internal object[] GetKeyValues(DataKey key)
		{
			return null;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002EC")]
		[Address(RVA = "0x96F960", Offset = "0x96ED60", VA = "0x1096F960")]
		internal object[] GetKeyValues(DataKey key, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x000029B4 File Offset: 0x00000BB4
		[Token(Token = "0x60002ED")]
		[Address(RVA = "0x96F860", Offset = "0x96EC60", VA = "0x1096F860")]
		internal int GetCurrentRecordNo()
		{
			return 0;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000029CC File Offset: 0x00000BCC
		[Token(Token = "0x60002EE")]
		[Address(RVA = "0x96F8B0", Offset = "0x96ECB0", VA = "0x1096F8B0")]
		internal int GetDefaultRecord()
		{
			return 0;
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000029E4 File Offset: 0x00000BE4
		[Token(Token = "0x60002EF")]
		[Address(RVA = "0x96FAE0", Offset = "0x96EEE0", VA = "0x1096FAE0")]
		internal int GetOriginalRecordNo()
		{
			return 0;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000029FC File Offset: 0x00000BFC
		[Token(Token = "0x60002F0")]
		[Address(RVA = "0x96FFC0", Offset = "0x96F3C0", VA = "0x1096FFC0")]
		private int GetProposedRecordNo()
		{
			return 0;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002A14 File Offset: 0x00000C14
		[Token(Token = "0x60002F1")]
		[Address(RVA = "0x970010", Offset = "0x96F410", VA = "0x10970010")]
		internal int GetRecordFromVersion(DataRowVersion version)
		{
			return 0;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00002A2C File Offset: 0x00000C2C
		[Token(Token = "0x60002F2")]
		[Address(RVA = "0x96F910", Offset = "0x96ED10", VA = "0x1096F910")]
		internal DataRowVersion GetDefaultRowVersion(DataViewRowState viewState)
		{
			return (DataRowVersion)0;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00002A44 File Offset: 0x00000C44
		[Token(Token = "0x60002F3")]
		[Address(RVA = "0x9700E0", Offset = "0x96F4E0", VA = "0x109700E0")]
		internal DataViewRowState GetRecordState(int record)
		{
			return DataViewRowState.None;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00002A5C File Offset: 0x00000C5C
		[Token(Token = "0x60002F4")]
		[Address(RVA = "0x970140", Offset = "0x96F540", VA = "0x10970140")]
		internal bool HasKeyChanged(DataKey key)
		{
			return default(bool);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00002A74 File Offset: 0x00000C74
		[Token(Token = "0x60002F5")]
		[Address(RVA = "0x970210", Offset = "0x96F610", VA = "0x10970210")]
		internal bool HasKeyChanged(DataKey key, DataRowVersion version1, DataRowVersion version2)
		{
			return default(bool);
		}

		/// <summary>Gets a value that indicates whether a specified version exists.</summary>
		/// <param name="version">One of the <see cref="T:System.Data.DataRowVersion" /> values that specifies the row version.</param>
		/// <returns>
		///   <see langword="true" /> if the version exists; otherwise, <see langword="false" />.</returns>
		// Token: 0x060002F6 RID: 758 RVA: 0x00002A8C File Offset: 0x00000C8C
		[Token(Token = "0x60002F6")]
		[Address(RVA = "0x970280", Offset = "0x96F680", VA = "0x10970280")]
		public bool HasVersion(DataRowVersion version)
		{
			return default(bool);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00002AA4 File Offset: 0x00000CA4
		[Token(Token = "0x60002F7")]
		[Address(RVA = "0x970470", Offset = "0x96F870", VA = "0x10970470")]
		internal bool HaveValuesChanged(DataColumn[] columns)
		{
			return default(bool);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00002ABC File Offset: 0x00000CBC
		[Token(Token = "0x60002F8")]
		[Address(RVA = "0x970310", Offset = "0x96F710", VA = "0x10970310")]
		internal bool HaveValuesChanged(DataColumn[] columns, DataRowVersion version1, DataRowVersion version2)
		{
			return default(bool);
		}

		/// <summary>Rejects all changes made to the row since <see cref="M:System.Data.DataRow.AcceptChanges" /> was last called.</summary>
		/// <exception cref="T:System.Data.RowNotInTableException">The row does not belong to the table.</exception>
		// Token: 0x060002F9 RID: 761 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002F9")]
		[Address(RVA = "0x970490", Offset = "0x96F890", VA = "0x10970490")]
		public void RejectChanges()
		{
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002FA")]
		[Address(RVA = "0x7F4C10", Offset = "0x7F4010", VA = "0x107F4C10")]
		internal void ResetLastChangedColumn()
		{
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002FB")]
		[Address(RVA = "0x970C00", Offset = "0x970000", VA = "0x10970C00")]
		internal void SetKeyValues(DataKey key, object[] keyValues)
		{
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002FC")]
		[Address(RVA = "0x970D10", Offset = "0x970110", VA = "0x10970D10")]
		internal void SetNestedParentRow(DataRow parentRow, bool setNonNested)
		{
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002FD")]
		[Address(RVA = "0x971240", Offset = "0x970640", VA = "0x10971240")]
		internal void SetParentRowToDBNull()
		{
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002FE")]
		[Address(RVA = "0x971590", Offset = "0x970990", VA = "0x10971590")]
		internal void SetParentRowToDBNull(DataRelation relation)
		{
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00002AD4 File Offset: 0x00000CD4
		[Token(Token = "0x60002FF")]
		[Address(RVA = "0x96EE50", Offset = "0x96E250", VA = "0x1096EE50")]
		internal int CopyValuesIntoStore(ArrayList storeList, ArrayList nullbitList, int storeIndex)
		{
			return 0;
		}

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400007D")]
		private readonly DataTable _table;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400007E")]
		private readonly DataColumnCollection _columns;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007F")]
		internal int _oldRecord;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000080")]
		internal int _newRecord;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000081")]
		internal int _tempRecord;

		// Token: 0x04000082 RID: 130
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000082")]
		internal long _rowID;

		// Token: 0x04000083 RID: 131
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000083")]
		internal DataRowAction _action;

		// Token: 0x04000084 RID: 132
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000084")]
		internal bool _inChangingEvent;

		// Token: 0x04000085 RID: 133
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x4000085")]
		internal bool _inDeletingEvent;

		// Token: 0x04000086 RID: 134
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x4000086")]
		internal bool _inCascade;

		// Token: 0x04000087 RID: 135
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000087")]
		private DataColumn _lastChangedColumn;

		// Token: 0x04000088 RID: 136
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000088")]
		private int _countColumnChange;

		// Token: 0x04000089 RID: 137
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000089")]
		private DataError _error;

		// Token: 0x0400008A RID: 138
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400008A")]
		private int _rbTreeNodeId;

		// Token: 0x0400008B RID: 139
		[Token(Token = "0x400008B")]
		private static int s_objectTypeCount;

		// Token: 0x0400008C RID: 140
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400008C")]
		internal readonly int _objectID;
	}
}
