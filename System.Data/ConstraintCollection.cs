using System;
using System.Collections;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a collection of constraints for a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[Attribute(Name = "DefaultEventAttribute", RVA = "0x3BC70", Offset = "0x3B070")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x3BC70", Offset = "0x3B070")]
	public sealed class ConstraintCollection : InternalDataCollectionBase
	{
		// Token: 0x06000033 RID: 51 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000033")]
		[Address(RVA = "0x95F9E0", Offset = "0x95EDE0", VA = "0x1095F9E0")]
		internal ConstraintCollection(DataTable table)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000A")]
		protected override ArrayList List
		{
			[Token(Token = "0x6000034")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.Constraint" /> from the collection at the specified index.</summary>
		/// <param name="index">The index of the constraint to return.</param>
		/// <returns>The <see cref="T:System.Data.Constraint" /> at the specified index.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000B")]
		public Constraint Item
		{
			[Token(Token = "0x6000035")]
			[Address(RVA = "0x95FB30", Offset = "0x95EF30", VA = "0x1095FB30")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000C")]
		internal DataTable Table
		{
			[Token(Token = "0x6000036")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.Constraint" /> from the collection with the specified name.</summary>
		/// <param name="name">The <see cref="P:System.Data.Constraint.ConstraintName" /> of the constraint to return.</param>
		/// <returns>The <see cref="T:System.Data.Constraint" /> with the specified name; otherwise a null value if the <see cref="T:System.Data.Constraint" /> does not exist.</returns>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000D")]
		public Constraint Item
		{
			[Token(Token = "0x6000037")]
			[Address(RVA = "0x95FA60", Offset = "0x95EE60", VA = "0x1095FA60")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds the specified <see cref="T:System.Data.Constraint" /> object to the collection.</summary>
		/// <param name="constraint">The <see langword="Constraint" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="constraint" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">The constraint already belongs to this collection, or belongs to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a constraint with the same name. (The comparison is not case-sensitive.)</exception>
		// Token: 0x06000038 RID: 56 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x95DCB0", Offset = "0x95D0B0", VA = "0x1095DCB0")]
		public void Add(Constraint constraint)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x95DD50", Offset = "0x95D150", VA = "0x1095DD50")]
		internal void Add(Constraint constraint, bool addUniqueWhenAddingForeign)
		{
		}

		/// <summary>Constructs a new <see cref="T:System.Data.UniqueConstraint" /> with the specified name, array of <see cref="T:System.Data.DataColumn" /> objects, and value that indicates whether the column is a primary key, and adds it to the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Data.UniqueConstraint" />.</param>
		/// <param name="columns">An array of <see cref="T:System.Data.DataColumn" /> objects to which the constraint applies.</param>
		/// <param name="primaryKey">Specifies whether the column should be the primary key. If <see langword="true" />, the column will be a primary key column.</param>
		/// <returns>A new <see langword="UniqueConstraint" />.</returns>
		/// <exception cref="T:System.ArgumentException">The constraint already belongs to this collection.  
		///  -Or-  
		///  The constraint belongs to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a constraint with the specified name. (The comparison is not case-sensitive.)</exception>
		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x95DCD0", Offset = "0x95D0D0", VA = "0x1095DCD0")]
		public Constraint Add(string name, DataColumn[] columns, bool primaryKey)
		{
			return null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x95DBC0", Offset = "0x95CFC0", VA = "0x1095DBC0")]
		private void AddUniqueConstraint(UniqueConstraint constraint)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x95DB40", Offset = "0x95CF40", VA = "0x1095DB40")]
		private void AddForeignKeyConstraint(ForeignKeyConstraint constraint)
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002114 File Offset: 0x00000314
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x95E370", Offset = "0x95D770", VA = "0x1095E370")]
		private bool AutoGenerated(Constraint constraint)
		{
			return default(bool);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x95E2D0", Offset = "0x95D6D0", VA = "0x1095E2D0")]
		private void ArrayAdd(Constraint constraint)
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x95E310", Offset = "0x95D710", VA = "0x1095E310")]
		private void ArrayRemove(Constraint constraint)
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x95E350", Offset = "0x95D750", VA = "0x1095E350")]
		internal string AssignName()
		{
			return null;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x95E410", Offset = "0x95D810", VA = "0x1095E410")]
		private void BaseAdd(Constraint constraint)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x95E4F0", Offset = "0x95D8F0", VA = "0x1095E4F0")]
		private void BaseGroupSwitch(Constraint[] oldArray, int oldLength, Constraint[] newArray, int newLength)
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x95E670", Offset = "0x95DA70", VA = "0x1095E670")]
		private void BaseRemove(Constraint constraint)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000212C File Offset: 0x0000032C
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x95E910", Offset = "0x95DD10", VA = "0x1095E910")]
		internal bool CanRemove(Constraint constraint, bool fThrowException)
		{
			return default(bool);
		}

		/// <summary>Clears the collection of any <see cref="T:System.Data.Constraint" /> objects.</summary>
		// Token: 0x06000045 RID: 69 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x95E940", Offset = "0x95DD40", VA = "0x1095E940")]
		public void Clear()
		{
		}

		/// <summary>Indicates whether the <see cref="T:System.Data.Constraint" /> object specified by name exists in the collection.</summary>
		/// <param name="name">The <see cref="P:System.Data.Constraint.ConstraintName" /> of the constraint.</param>
		/// <returns>
		///   <see langword="true" /> if the collection contains the specified constraint; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000046 RID: 70 RVA: 0x00002144 File Offset: 0x00000344
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x95EE20", Offset = "0x95E220", VA = "0x1095EE20")]
		public bool Contains(string name)
		{
			return default(bool);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000215C File Offset: 0x0000035C
		[Token(Token = "0x6000047")]
		[Address(RVA = "0x95EE40", Offset = "0x95E240", VA = "0x1095EE40")]
		internal bool Contains(string name, bool caseSensitive)
		{
			return default(bool);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000048")]
		[Address(RVA = "0x95EF40", Offset = "0x95E340", VA = "0x1095EF40")]
		internal Constraint FindConstraint(Constraint constraint)
		{
			return null;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000049")]
		[Address(RVA = "0x95F1E0", Offset = "0x95E5E0", VA = "0x1095F1E0")]
		internal UniqueConstraint FindKeyConstraint(DataColumn[] columns)
		{
			return null;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004A")]
		[Address(RVA = "0x95F2F0", Offset = "0x95E6F0", VA = "0x1095F2F0")]
		internal UniqueConstraint FindKeyConstraint(DataColumn column)
		{
			return null;
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004B")]
		[Address(RVA = "0x95F0B0", Offset = "0x95E4B0", VA = "0x1095F0B0")]
		internal ForeignKeyConstraint FindForeignKeyConstraint(DataColumn[] parentColumns, DataColumn[] childColumns)
		{
			return null;
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002174 File Offset: 0x00000374
		[Token(Token = "0x600004C")]
		[Address(RVA = "0x95EDB0", Offset = "0x95E1B0", VA = "0x1095EDB0")]
		private static bool CompareArrays(DataColumn[] a1, DataColumn[] a2)
		{
			return default(bool);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x0000218C File Offset: 0x0000038C
		[Token(Token = "0x600004D")]
		[Address(RVA = "0x95F400", Offset = "0x95E800", VA = "0x1095F400")]
		internal int InternalIndexOf(string constraintName)
		{
			return 0;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600004E")]
		[Address(RVA = "0x95F570", Offset = "0x95E970", VA = "0x1095F570")]
		private string MakeName(int index)
		{
			return null;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600004F")]
		[Address(RVA = "0x391800", Offset = "0x390C00", VA = "0x10391800")]
		private void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000050")]
		[Address(RVA = "0x95F5F0", Offset = "0x95E9F0", VA = "0x1095F5F0")]
		internal void RegisterName(string name)
		{
		}

		/// <summary>Removes the specified <see cref="T:System.Data.Constraint" /> from the collection.</summary>
		/// <param name="constraint">The <see cref="T:System.Data.Constraint" /> to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="constraint" /> argument is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The constraint does not belong to the collection.</exception>
		// Token: 0x06000051 RID: 81 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000051")]
		[Address(RVA = "0x95F7B0", Offset = "0x95EBB0", VA = "0x1095F7B0")]
		public void Remove(Constraint constraint)
		{
		}

		// Token: 0x06000052 RID: 82 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000052")]
		[Address(RVA = "0x95F900", Offset = "0x95ED00", VA = "0x1095F900")]
		internal void UnregisterName(string name)
		{
		}

		// Token: 0x04000017 RID: 23
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000017")]
		private readonly DataTable _table;

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000018")]
		private readonly ArrayList _list;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000019")]
		private int _defaultNameIndex;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400001A")]
		private CollectionChangeEventHandler _onCollectionChanged;

		// Token: 0x0400001B RID: 27
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400001B")]
		private Constraint[] _delayLoadingConstraints;

		// Token: 0x0400001C RID: 28
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400001C")]
		private bool _fLoadForeignKeyConstraintsOnly;
	}
}
