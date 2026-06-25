using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a parent/child relationship between two <see cref="T:System.Data.DataTable" /> objects.</summary>
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	[TypeConverter]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x3E000", Offset = "0x3D400")]
	[TypeConverter(typeof(RelationshipConverter))]
	public class DataRelation
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataRelation" /> class using the specified name, parent and child <see cref="T:System.Data.DataColumn" /> objects, and a value that indicates whether to create constraints.</summary>
		/// <param name="relationName">The name of the relation. If <see langword="null" /> or an empty string (""), a default name will be given when the created object is added to the <see cref="T:System.Data.DataRelationCollection" />.</param>
		/// <param name="parentColumn">The parent <see cref="T:System.Data.DataColumn" /> in the relation.</param>
		/// <param name="childColumn">The child <see cref="T:System.Data.DataColumn" /> in the relation.</param>
		/// <param name="createConstraints">A value that indicates whether constraints are created. <see langword="true" />, if constraints are created. Otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">One or both of the <see cref="T:System.Data.DataColumn" /> objects contains <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The columns have different data types  
		///  -Or-  
		///  The tables do not belong to the same <see cref="T:System.Data.DataSet" />.</exception>
		// Token: 0x06000266 RID: 614 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000266")]
		[Address(RVA = "0x96D700", Offset = "0x96CB00", VA = "0x1096D700")]
		public DataRelation(string relationName, DataColumn parentColumn, DataColumn childColumn, bool createConstraints)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataRelation" /> class using the specified <see cref="T:System.Data.DataRelation" /> name and matched arrays of parent and child <see cref="T:System.Data.DataColumn" /> objects.</summary>
		/// <param name="relationName">The name of the relation. If <see langword="null" /> or an empty string (""), a default name will be given when the created object is added to the <see cref="T:System.Data.DataRelationCollection" />.</param>
		/// <param name="parentColumns">An array of parent <see cref="T:System.Data.DataColumn" /> objects.</param>
		/// <param name="childColumns">An array of child <see cref="T:System.Data.DataColumn" /> objects.</param>
		/// <exception cref="T:System.ArgumentNullException">One or both of the <see cref="T:System.Data.DataColumn" /> objects contains <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The <see cref="T:System.Data.DataColumn" /> objects have different data types  
		///  -Or-  
		///  One or both of the arrays are not composed of distinct columns from the same table.  
		///  -Or-  
		///  The tables do not belong to the same <see cref="T:System.Data.DataSet" />.</exception>
		// Token: 0x06000267 RID: 615 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x96D8F0", Offset = "0x96CCF0", VA = "0x1096D8F0")]
		public DataRelation(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataRelation" /> class using the specified name, matched arrays of parent and child <see cref="T:System.Data.DataColumn" /> objects, and value that indicates whether to create constraints.</summary>
		/// <param name="relationName">The name of the relation. If <see langword="null" /> or an empty string (""), a default name will be given when the created object is added to the <see cref="T:System.Data.DataRelationCollection" />.</param>
		/// <param name="parentColumns">An array of parent <see cref="T:System.Data.DataColumn" /> objects.</param>
		/// <param name="childColumns">An array of child <see cref="T:System.Data.DataColumn" /> objects.</param>
		/// <param name="createConstraints">A value that indicates whether to create constraints. <see langword="true" />, if constraints are created. Otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">One or both of the <see cref="T:System.Data.DataColumn" /> objects is <see langword="null" />.</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The columns have different data types  
		///  -Or-  
		///  The tables do not belong to the same <see cref="T:System.Data.DataSet" />.</exception>
		// Token: 0x06000268 RID: 616 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000268")]
		[Address(RVA = "0x96D880", Offset = "0x96CC80", VA = "0x1096D880")]
		public DataRelation(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints)
		{
		}

		/// <summary>Gets the child <see cref="T:System.Data.DataColumn" /> objects of this relation.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects.</returns>
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000056")]
		public virtual DataColumn[] ChildColumns
		{
			[Token(Token = "0x6000269")]
			[Address(RVA = "0x96D930", Offset = "0x96CD30", VA = "0x1096D930", Slot = "4")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000057")]
		internal DataColumn[] ChildColumnsReference
		{
			[Token(Token = "0x600026A")]
			[Address(RVA = "0x96D910", Offset = "0x96CD10", VA = "0x1096D910")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600026B RID: 619 RVA: 0x000027BC File Offset: 0x000009BC
		[Token(Token = "0x17000058")]
		internal DataKey ChildKey
		{
			[Token(Token = "0x600026B")]
			[Address(RVA = "0x96D910", Offset = "0x96CD10", VA = "0x1096D910")]
			get
			{
				return default(DataKey);
			}
		}

		/// <summary>Gets the child table of this relation.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that is the child table of the relation.</returns>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		public virtual DataTable ChildTable
		{
			[Token(Token = "0x600026C")]
			[Address(RVA = "0x96D970", Offset = "0x96CD70", VA = "0x1096D970", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataSet" /> to which the <see cref="T:System.Data.DataRelation" /> belongs.</summary>
		/// <returns>A <see cref="T:System.Data.DataSet" /> to which the <see cref="T:System.Data.DataRelation" /> belongs.</returns>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005A")]
		public virtual DataSet DataSet
		{
			[Token(Token = "0x600026D")]
			[Address(RVA = "0x96D9B0", Offset = "0x96CDB0", VA = "0x1096D9B0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000027D4 File Offset: 0x000009D4
		[Token(Token = "0x600026E")]
		[Address(RVA = "0x96D1E0", Offset = "0x96C5E0", VA = "0x1096D1E0")]
		private static bool IsKeyNull(object[] values)
		{
			return default(bool);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026F")]
		[Address(RVA = "0x96CD80", Offset = "0x96C180", VA = "0x1096CD80")]
		internal static DataRow[] GetChildRows(DataKey parentKey, DataKey childKey, DataRow parentRow, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000270")]
		[Address(RVA = "0x96CFB0", Offset = "0x96C3B0", VA = "0x1096CFB0")]
		internal static DataRow[] GetParentRows(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000271")]
		[Address(RVA = "0x96CE40", Offset = "0x96C240", VA = "0x1096CE40")]
		internal static DataRow GetParentRow(DataKey parentKey, DataKey childKey, DataRow childRow, DataRowVersion version)
		{
			return null;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000272")]
		[Address(RVA = "0x770970", Offset = "0x76FD70", VA = "0x10770970")]
		internal void SetDataSet(DataSet dataSet)
		{
		}

		/// <summary>Gets an array of <see cref="T:System.Data.DataColumn" /> objects that are the parent columns of this <see cref="T:System.Data.DataRelation" />.</summary>
		/// <returns>An array of <see cref="T:System.Data.DataColumn" /> objects that are the parent columns of this <see cref="T:System.Data.DataRelation" />.</returns>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005B")]
		public virtual DataColumn[] ParentColumns
		{
			[Token(Token = "0x6000273")]
			[Address(RVA = "0x96DA40", Offset = "0x96CE40", VA = "0x1096DA40", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005C")]
		internal DataColumn[] ParentColumnsReference
		{
			[Token(Token = "0x6000274")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000275 RID: 629 RVA: 0x000027EC File Offset: 0x000009EC
		[Token(Token = "0x1700005D")]
		internal DataKey ParentKey
		{
			[Token(Token = "0x6000275")]
			[Address(RVA = "0x96DA80", Offset = "0x96CE80", VA = "0x1096DA80")]
			get
			{
				return default(DataKey);
			}
		}

		/// <summary>Gets the parent <see cref="T:System.Data.DataTable" /> of this <see cref="T:System.Data.DataRelation" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that is the parent table of this relation.</returns>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000276 RID: 630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		public virtual DataTable ParentTable
		{
			[Token(Token = "0x6000276")]
			[Address(RVA = "0x96DAA0", Offset = "0x96CEA0", VA = "0x1096DAA0", Slot = "8")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the name used to retrieve a <see cref="T:System.Data.DataRelation" /> from the <see cref="T:System.Data.DataRelationCollection" />.</summary>
		/// <returns>The name of the a <see cref="T:System.Data.DataRelation" />.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <see langword="null" /> or empty string ("") was passed into a <see cref="T:System.Data.DataColumn" /> that is a <see cref="T:System.Data.DataRelation" />.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The <see cref="T:System.Data.DataRelation" /> belongs to a collection that already contains a <see cref="T:System.Data.DataRelation" /> with the same name.</exception>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000277 RID: 631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005F")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public virtual string RelationName
		{
			[Token(Token = "0x6000277")]
			[Address(RVA = "0x96DAE0", Offset = "0x96CEE0", VA = "0x1096DAE0", Slot = "9")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x96BC70", Offset = "0x96B070", VA = "0x1096BC70")]
		internal void CheckNamespaceValidityForNestedRelations(string ns)
		{
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000279")]
		[Address(RVA = "0x96BE90", Offset = "0x96B290", VA = "0x1096BE90")]
		internal void CheckNestedRelations()
		{
		}

		/// <summary>Gets or sets a value that indicates whether <see cref="T:System.Data.DataRelation" /> objects are nested.</summary>
		/// <returns>
		///   <see langword="true" />, if <see cref="T:System.Data.DataRelation" /> objects are nested; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600027A RID: 634 RVA: 0x00002804 File Offset: 0x00000A04
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000060")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C540", Offset = "0x3B940")]
		public virtual bool Nested
		{
			[Token(Token = "0x600027A")]
			[Address(RVA = "0x96DA20", Offset = "0x96CE20", VA = "0x1096DA20", Slot = "10")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600027B")]
			[Address(RVA = "0x96DB00", Offset = "0x96CF00", VA = "0x1096DB00", Slot = "11")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.UniqueConstraint" /> that guarantees that values in the parent column of a <see cref="T:System.Data.DataRelation" /> are unique.</summary>
		/// <returns>A <see cref="T:System.Data.UniqueConstraint" /> that makes sure that values in a parent column are unique.</returns>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		public virtual UniqueConstraint ParentKeyConstraint
		{
			[Token(Token = "0x600027C")]
			[Address(RVA = "0x96DA60", Offset = "0x96CE60", VA = "0x1096DA60", Slot = "12")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600027D")]
		[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
		internal void SetParentKeyConstraint(UniqueConstraint value)
		{
		}

		/// <summary>Gets the <see cref="T:System.Data.ForeignKeyConstraint" /> for the relation.</summary>
		/// <returns>A <see langword="ForeignKeyConstraint" />.</returns>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000062")]
		public virtual ForeignKeyConstraint ChildKeyConstraint
		{
			[Token(Token = "0x600027E")]
			[Address(RVA = "0x96D950", Offset = "0x96CD50", VA = "0x1096D950", Slot = "13")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection that stores customized properties.</summary>
		/// <returns>A <see cref="T:System.Data.PropertyCollection" /> that contains customized properties.</returns>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public PropertyCollection ExtendedProperties
		{
			[Token(Token = "0x600027F")]
			[Address(RVA = "0x96D9D0", Offset = "0x96CDD0", VA = "0x1096D9D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000281C File Offset: 0x00000A1C
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000064")]
		internal bool CheckMultipleNested
		{
			[Token(Token = "0x6000280")]
			[Address(RVA = "0x39ED20", Offset = "0x39E120", VA = "0x1039ED20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000281")]
			[Address(RVA = "0x39ED40", Offset = "0x39E140", VA = "0x1039ED40")]
			set
			{
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000282")]
		[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
		internal void SetChildKeyConstraint(ForeignKeyConstraint value)
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000283")]
		[Address(RVA = "0x96C2A0", Offset = "0x96B6A0", VA = "0x1096C2A0")]
		internal void CheckState()
		{
		}

		/// <summary>This method supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <exception cref="T:System.Data.DataException">The parent and child tables belong to different <see cref="T:System.Data.DataSet" /> objects.  
		///  -Or-  
		///  One or more pairs of parent and child <see cref="T:System.Data.DataColumn" /> objects have mismatched data types.  
		///  -Or-  
		///  The parent and child <see cref="T:System.Data.DataColumn" /> objects are identical.</exception>
		// Token: 0x06000284 RID: 644 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000284")]
		[Address(RVA = "0x96C170", Offset = "0x96B570", VA = "0x1096C170")]
		protected void CheckStateForProperty()
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000285")]
		[Address(RVA = "0x96CB20", Offset = "0x96BF20", VA = "0x1096CB20")]
		private void Create(string relationName, DataColumn[] parentColumns, DataColumn[] childColumns, bool createConstraints)
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x96C540", Offset = "0x96B940", VA = "0x1096C540")]
		internal DataRelation Clone(DataSet destination)
		{
			return null;
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="pcevent">Parameter reference.</param>
		// Token: 0x06000287 RID: 647 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x96D280", Offset = "0x96C680", VA = "0x1096D280")]
		protected internal void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
		}

		/// <summary>This member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <param name="name">Parameter reference.</param>
		// Token: 0x06000288 RID: 648 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000288")]
		[Address(RVA = "0x96D310", Offset = "0x96C710", VA = "0x1096D310")]
		protected internal void RaisePropertyChanging(string name)
		{
		}

		/// <summary>Gets the <see cref="P:System.Data.DataRelation.RelationName" />, if one exists.</summary>
		/// <returns>The value of the <see cref="P:System.Data.DataRelation.RelationName" /> property.</returns>
		// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x357860", Offset = "0x356C60", VA = "0x10357860", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x96D3E0", Offset = "0x96C7E0", VA = "0x1096D3E0")]
		internal void ValidateMultipleNestedRelations()
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00002834 File Offset: 0x00000A34
		[Token(Token = "0x600028B")]
		[Address(RVA = "0x96D070", Offset = "0x96C470", VA = "0x1096D070")]
		private bool IsAutoGenerated(DataColumn col)
		{
			return default(bool);
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000284C File Offset: 0x00000A4C
		[Token(Token = "0x17000065")]
		internal int ObjectID
		{
			[Token(Token = "0x600028C")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return 0;
			}
		}

		// Token: 0x04000062 RID: 98
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000062")]
		private DataSet _dataSet;

		// Token: 0x04000063 RID: 99
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000063")]
		internal PropertyCollection _extendedProperties;

		// Token: 0x04000064 RID: 100
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000064")]
		internal string _relationName;

		// Token: 0x04000065 RID: 101
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000065")]
		private DataKey _childKey;

		// Token: 0x04000066 RID: 102
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000066")]
		private DataKey _parentKey;

		// Token: 0x04000067 RID: 103
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000067")]
		private UniqueConstraint _parentKeyConstraint;

		// Token: 0x04000068 RID: 104
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000068")]
		private ForeignKeyConstraint _childKeyConstraint;

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000069")]
		internal bool _nested;

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x400006A")]
		internal bool _createConstraints;

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x26")]
		[Token(Token = "0x400006B")]
		private bool _checkMultipleNested;

		// Token: 0x0400006C RID: 108
		[Token(Token = "0x400006C")]
		private static int s_objectTypeCount;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400006D")]
		private readonly int _objectID;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400006E")]
		[CompilerGenerated]
		private PropertyChangedEventHandler PropertyChanging;
	}
}
