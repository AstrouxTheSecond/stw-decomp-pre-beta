using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the collection of tables for the <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x0200003E RID: 62
	[Token(Token = "0x200003E")]
	[Attribute(Name = "DefaultEventAttribute", RVA = "0x41500", Offset = "0x40900")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x41500", Offset = "0x40900")]
	public sealed class DataTableCollection : InternalDataCollectionBase
	{
		// Token: 0x0600045F RID: 1119 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600045F")]
		[Address(RVA = "0x76F080", Offset = "0x76E480", VA = "0x1076F080")]
		internal DataTableCollection(DataSet dataSet)
		{
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BA")]
		protected override ArrayList List
		{
			[Token(Token = "0x6000460")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000030D4 File Offset: 0x000012D4
		[Token(Token = "0x170000BB")]
		internal int ObjectID
		{
			[Token(Token = "0x6000461")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> object at the specified index.</summary>
		/// <param name="index">The zero-based index of the <see cref="T:System.Data.DataTable" /> to find.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> with the specified index; otherwise <see langword="null" /> if the <see cref="T:System.Data.DataTable" /> does not exist.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BC")]
		public DataTable Item
		{
			[Token(Token = "0x6000462")]
			[Address(RVA = "0x76F330", Offset = "0x76E730", VA = "0x1076F330")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> object with the specified name.</summary>
		/// <param name="name">The name of the <see langword="DataTable" /> to find.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> with the specified name; otherwise <see langword="null" /> if the <see cref="T:System.Data.DataTable" /> does not exist.</returns>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BD")]
		public DataTable Item
		{
			[Token(Token = "0x6000463")]
			[Address(RVA = "0x76F250", Offset = "0x76E650", VA = "0x1076F250")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataTable" /> object with the specified name in the specified namespace.</summary>
		/// <param name="name">The name of the <see langword="DataTable" /> to find.</param>
		/// <param name="tableNamespace">The name of the <see cref="T:System.Data.DataTable" /> namespace to look in.</param>
		/// <returns>A <see cref="T:System.Data.DataTable" /> with the specified name; otherwise <see langword="null" /> if the <see cref="T:System.Data.DataTable" /> does not exist.</returns>
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000BE")]
		public DataTable Item
		{
			[Token(Token = "0x6000464")]
			[Address(RVA = "0x76F170", Offset = "0x76E570", VA = "0x1076F170")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000465")]
		[Address(RVA = "0x76E3E0", Offset = "0x76D7E0", VA = "0x1076E3E0")]
		internal DataTable GetTable(string name, string ns)
		{
			return null;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000466")]
		[Address(RVA = "0x76E2C0", Offset = "0x76D6C0", VA = "0x1076E2C0")]
		internal DataTable GetTableSmart(string name, string ns)
		{
			return null;
		}

		/// <summary>Adds the specified <see langword="DataTable" /> to the collection.</summary>
		/// <param name="table">The <see langword="DataTable" /> object to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The value specified for the table is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The table already belongs to this collection, or belongs to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">A table in the collection has the same name. The comparison is not case sensitive.</exception>
		// Token: 0x06000467 RID: 1127 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000467")]
		[Address(RVA = "0x76D260", Offset = "0x76C660", VA = "0x1076D260")]
		public void Add(DataTable table)
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000468")]
		[Address(RVA = "0x76D480", Offset = "0x76C880", VA = "0x1076D480")]
		private void ArrayAdd(DataTable table)
		{
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000469")]
		[Address(RVA = "0x76D4B0", Offset = "0x76C8B0", VA = "0x1076D4B0")]
		internal string AssignName()
		{
			return null;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600046A")]
		[Address(RVA = "0x76D560", Offset = "0x76C960", VA = "0x1076D560")]
		private void BaseAdd(DataTable table)
		{
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600046B")]
		[Address(RVA = "0x76D740", Offset = "0x76CB40", VA = "0x1076D740")]
		private void BaseGroupSwitch(DataTable[] oldArray, int oldLength, DataTable[] newArray, int newLength)
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600046C")]
		[Address(RVA = "0x76D890", Offset = "0x76CC90", VA = "0x1076D890")]
		private void BaseRemove(DataTable table)
		{
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000030EC File Offset: 0x000012EC
		[Token(Token = "0x600046D")]
		[Address(RVA = "0x76DA40", Offset = "0x76CE40", VA = "0x1076DA40")]
		internal bool CanRemove(DataTable table, bool fThrowException)
		{
			return default(bool);
		}

		/// <summary>Clears the collection of all <see cref="T:System.Data.DataTable" /> objects.</summary>
		// Token: 0x0600046E RID: 1134 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600046E")]
		[Address(RVA = "0x76DDB0", Offset = "0x76D1B0", VA = "0x1076DDB0")]
		public void Clear()
		{
		}

		/// <summary>Gets a value that indicates whether a <see cref="T:System.Data.DataTable" /> object with the specified name exists in the collection.</summary>
		/// <param name="name">The name of the <see cref="T:System.Data.DataTable" /> to find.</param>
		/// <returns>
		///   <see langword="true" /> if the specified table exists; otherwise <see langword="false" />.</returns>
		// Token: 0x0600046F RID: 1135 RVA: 0x00003104 File Offset: 0x00001304
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x76E190", Offset = "0x76D590", VA = "0x1076E190")]
		public bool Contains(string name)
		{
			return default(bool);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0000311C File Offset: 0x0000131C
		[Token(Token = "0x6000470")]
		[Address(RVA = "0x76E040", Offset = "0x76D440", VA = "0x1076E040")]
		internal bool Contains(string name, string tableNamespace, bool checkProperty, bool caseSensitive)
		{
			return default(bool);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00003134 File Offset: 0x00001334
		[Token(Token = "0x6000471")]
		[Address(RVA = "0x76E1B0", Offset = "0x76D5B0", VA = "0x1076E1B0")]
		internal bool Contains(string name, bool caseSensitive)
		{
			return default(bool);
		}

		/// <summary>Gets the index of the specified <see cref="T:System.Data.DataTable" /> object.</summary>
		/// <param name="table">The <see langword="DataTable" /> to search for.</param>
		/// <returns>The zero-based index of the table, or -1 if the table is not found in the collection.</returns>
		// Token: 0x06000472 RID: 1138 RVA: 0x0000314C File Offset: 0x0000134C
		[Token(Token = "0x6000472")]
		[Address(RVA = "0x76E4E0", Offset = "0x76D8E0", VA = "0x1076E4E0")]
		public int IndexOf(DataTable table)
		{
			return 0;
		}

		/// <summary>Gets the index in the collection of the <see cref="T:System.Data.DataTable" /> object with the specified name.</summary>
		/// <param name="tableName">The name of the <see langword="DataTable" /> object to look for.</param>
		/// <returns>The zero-based index of the <see langword="DataTable" /> with the specified name, or -1 if the table does not exist in the collection.  
		///
		///  Returns -1 when two or more tables have the same name but different namespaces. The call does not succeed if there is any ambiguity when matching a table name to exactly one table.</returns>
		// Token: 0x06000473 RID: 1139 RVA: 0x00003164 File Offset: 0x00001364
		[Token(Token = "0x6000473")]
		[Address(RVA = "0x76E5A0", Offset = "0x76D9A0", VA = "0x1076E5A0")]
		public int IndexOf(string tableName)
		{
			return 0;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0000317C File Offset: 0x0000137C
		[Token(Token = "0x6000474")]
		[Address(RVA = "0x76E5C0", Offset = "0x76D9C0", VA = "0x1076E5C0")]
		internal int IndexOf(string tableName, string tableNamespace, bool chekforNull)
		{
			return 0;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000475")]
		[Address(RVA = "0x76EED0", Offset = "0x76E2D0", VA = "0x1076EED0")]
		internal void ReplaceFromInference(List<DataTable> tableList)
		{
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00003194 File Offset: 0x00001394
		[Token(Token = "0x6000476")]
		[Address(RVA = "0x76E7C0", Offset = "0x76DBC0", VA = "0x1076E7C0")]
		internal int InternalIndexOf(string tableName)
		{
			return 0;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000031AC File Offset: 0x000013AC
		[Token(Token = "0x6000477")]
		[Address(RVA = "0x76E650", Offset = "0x76DA50", VA = "0x1076E650")]
		internal int InternalIndexOf(string tableName, string tableNamespace)
		{
			return 0;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000478")]
		[Address(RVA = "0x76E9A0", Offset = "0x76DDA0", VA = "0x1076E9A0")]
		private string MakeName(int index)
		{
			return null;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000479")]
		[Address(RVA = "0x76EA20", Offset = "0x76DE20", VA = "0x1076EA20")]
		private void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600047A")]
		[Address(RVA = "0x76EAB0", Offset = "0x76DEB0", VA = "0x1076EAB0")]
		private void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600047B")]
		[Address(RVA = "0x76EB40", Offset = "0x76DF40", VA = "0x1076EB40")]
		internal void RegisterName(string name, string tbNamespace)
		{
		}

		/// <summary>Removes the specified <see cref="T:System.Data.DataTable" /> object from the collection.</summary>
		/// <param name="table">The <see langword="DataTable" /> to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">The value specified for the table is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The table does not belong to this collection.  
		///  -or-  
		///  The table is part of a relationship.</exception>
		// Token: 0x0600047C RID: 1148 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600047C")]
		[Address(RVA = "0x76ED20", Offset = "0x76E120", VA = "0x1076ED20")]
		public void Remove(DataTable table)
		{
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600047D")]
		[Address(RVA = "0x76EF30", Offset = "0x76E330", VA = "0x1076EF30")]
		internal void UnregisterName(string name)
		{
		}

		// Token: 0x0400011E RID: 286
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400011E")]
		private readonly DataSet _dataSet;

		// Token: 0x0400011F RID: 287
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400011F")]
		private readonly ArrayList _list;

		// Token: 0x04000120 RID: 288
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000120")]
		private int _defaultNameIndex;

		// Token: 0x04000121 RID: 289
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000121")]
		private DataTable[] _delayedAddRangeTables;

		// Token: 0x04000122 RID: 290
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000122")]
		private CollectionChangeEventHandler _onCollectionChangedDelegate;

		// Token: 0x04000123 RID: 291
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000123")]
		private CollectionChangeEventHandler _onCollectionChangingDelegate;

		// Token: 0x04000124 RID: 292
		[Token(Token = "0x4000124")]
		private static int s_objectTypeCount;

		// Token: 0x04000125 RID: 293
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000125")]
		private readonly int _objectID;
	}
}
