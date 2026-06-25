using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a collection of <see cref="T:System.Data.DataColumn" /> objects for a <see cref="T:System.Data.DataTable" />.</summary>
	// Token: 0x02000015 RID: 21
	[Token(Token = "0x2000015")]
	[Attribute(Name = "DefaultEventAttribute", RVA = "0x3BC70", Offset = "0x3B070")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x3BC70", Offset = "0x3B070")]
	public sealed class DataColumnCollection : InternalDataCollectionBase
	{
		// Token: 0x060000FA RID: 250 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x962720", Offset = "0x961B20", VA = "0x10962720")]
		internal DataColumnCollection(DataTable table)
		{
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000045")]
		protected override ArrayList List
		{
			[Token(Token = "0x60000FB")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "11")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000046")]
		internal DataColumn[] ColumnsImplementingIChangeTracking
		{
			[Token(Token = "0x60000FC")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000025AC File Offset: 0x000007AC
		[Token(Token = "0x17000047")]
		internal int ColumnsImplementingIChangeTrackingCount
		{
			[Token(Token = "0x60000FD")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000FE RID: 254 RVA: 0x000025C4 File Offset: 0x000007C4
		[Token(Token = "0x17000048")]
		internal int ColumnsImplementingIRevertibleChangeTrackingCount
		{
			[Token(Token = "0x60000FE")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataColumn" /> from the collection at the specified index.</summary>
		/// <param name="index">The zero-based index of the column to return.</param>
		/// <returns>The <see cref="T:System.Data.DataColumn" /> at the specified index.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000049")]
		public DataColumn Item
		{
			[Token(Token = "0x60000FF")]
			[Address(RVA = "0x962A80", Offset = "0x961E80", VA = "0x10962A80")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataColumn" /> from the collection with the specified name.</summary>
		/// <param name="name">The <see cref="P:System.Data.DataColumn.ColumnName" /> of the column to return.</param>
		/// <returns>The <see cref="T:System.Data.DataColumn" /> in the collection with the specified <see cref="P:System.Data.DataColumn.ColumnName" />; otherwise a null value if the <see cref="T:System.Data.DataColumn" /> does not exist.</returns>
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004A")]
		public DataColumn Item
		{
			[Token(Token = "0x6000100")]
			[Address(RVA = "0x962960", Offset = "0x961D60", VA = "0x10962960")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004B")]
		internal DataColumn Item
		{
			[Token(Token = "0x6000101")]
			[Address(RVA = "0x9628D0", Offset = "0x961CD0", VA = "0x109628D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates and adds the specified <see cref="T:System.Data.DataColumn" /> object to the <see cref="T:System.Data.DataColumnCollection" />.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to add.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The column already belongs to this collection, or to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a column with the specified name. (The comparison is not case-sensitive.)</exception>
		/// <exception cref="T:System.Data.InvalidExpressionException">The expression is invalid. See the <see cref="P:System.Data.DataColumn.Expression" /> property for more information about how to create expressions.</exception>
		// Token: 0x06000102 RID: 258 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x960750", Offset = "0x95FB50", VA = "0x10960750")]
		public void Add(DataColumn column)
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x960440", Offset = "0x95F840", VA = "0x10960440")]
		internal void AddAt(int index, DataColumn column)
		{
		}

		/// <summary>Occurs when the columns collection changes, either by adding or removing a column.</summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000104 RID: 260 RVA: 0x0000206A File Offset: 0x0000026A
		// (remove) Token: 0x06000105 RID: 261 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x14000001")]
		public event CollectionChangeEventHandler CollectionChanged
		{
			[Token(Token = "0x6000104")]
			[Address(RVA = "0x9627D0", Offset = "0x961BD0", VA = "0x109627D0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000105")]
			[Address(RVA = "0x962BB0", Offset = "0x961FB0", VA = "0x10962BB0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000106 RID: 262 RVA: 0x0000206A File Offset: 0x0000026A
		// (remove) Token: 0x06000107 RID: 263 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x14000002")]
		internal event CollectionChangeEventHandler ColumnPropertyChanged
		{
			[Token(Token = "0x6000106")]
			[Address(RVA = "0x962850", Offset = "0x961C50", VA = "0x10962850")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000107")]
			[Address(RVA = "0x962C30", Offset = "0x962030", VA = "0x10962C30")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x9607E0", Offset = "0x95FBE0", VA = "0x109607E0")]
		private void ArrayAdd(DataColumn column)
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x960770", Offset = "0x95FB70", VA = "0x10960770")]
		private void ArrayAdd(int index, DataColumn column)
		{
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x960870", Offset = "0x95FC70", VA = "0x10960870")]
		private void ArrayRemove(DataColumn column)
		{
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x960B00", Offset = "0x95FF00", VA = "0x10960B00")]
		internal string AssignName()
		{
			return null;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x960C00", Offset = "0x960000", VA = "0x10960C00")]
		private void BaseAdd(DataColumn column)
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x960FC0", Offset = "0x9603C0", VA = "0x10960FC0")]
		private void BaseGroupSwitch(DataColumn[] oldArray, int oldLength, DataColumn[] newArray, int newLength)
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x961190", Offset = "0x960590", VA = "0x10961190")]
		private void BaseRemove(DataColumn column)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000025DC File Offset: 0x000007DC
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x961340", Offset = "0x960740", VA = "0x10961340")]
		internal bool CanRemove(DataColumn column, bool fThrowException)
		{
			return default(bool);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x961A90", Offset = "0x960E90", VA = "0x10961A90")]
		private void CheckIChangeTracking(DataColumn column)
		{
		}

		/// <summary>Clears the collection of any columns.</summary>
		// Token: 0x06000111 RID: 273 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x961AD0", Offset = "0x960ED0", VA = "0x10961AD0")]
		public void Clear()
		{
		}

		/// <summary>Checks whether the collection contains a column with the specified name.</summary>
		/// <param name="name">The <see cref="P:System.Data.DataColumn.ColumnName" /> of the column to look for.</param>
		/// <returns>
		///   <see langword="true" /> if a column exists with this name; otherwise, <see langword="false" />.</returns>
		// Token: 0x06000112 RID: 274 RVA: 0x000025F4 File Offset: 0x000007F4
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x961DC0", Offset = "0x9611C0", VA = "0x10961DC0")]
		public bool Contains(string name)
		{
			return default(bool);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000260C File Offset: 0x0000080C
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x961E40", Offset = "0x961240", VA = "0x10961E40")]
		internal bool Contains(string name, bool caseSensitive)
		{
			return default(bool);
		}

		/// <summary>Gets the index of the column with the specific name (the name is not case sensitive).</summary>
		/// <param name="columnName">The name of the column to find.</param>
		/// <returns>The zero-based index of the column with the specified name, or -1 if the column does not exist in the collection.</returns>
		// Token: 0x06000114 RID: 276 RVA: 0x00002624 File Offset: 0x00000824
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x962020", Offset = "0x961420", VA = "0x10962020")]
		public int IndexOf(string columnName)
		{
			return 0;
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000263C File Offset: 0x0000083C
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x961ED0", Offset = "0x9612D0", VA = "0x10961ED0")]
		internal int IndexOfCaseInsensitive(string name)
		{
			return 0;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x962110", Offset = "0x961510", VA = "0x10962110")]
		private string MakeName(int index)
		{
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x962190", Offset = "0x961590", VA = "0x10962190")]
		private void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x962220", Offset = "0x961620", VA = "0x10962220")]
		private void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x962240", Offset = "0x961640", VA = "0x10962240")]
		internal void OnColumnPropertyChanged(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x962280", Offset = "0x961680", VA = "0x10962280")]
		internal void RegisterColumnName(string name, DataColumn column)
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002654 File Offset: 0x00000854
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x9612F0", Offset = "0x9606F0", VA = "0x109612F0")]
		internal bool CanRegisterName(string name)
		{
			return default(bool);
		}

		/// <summary>Removes the specified <see cref="T:System.Data.DataColumn" /> object from the collection.</summary>
		/// <param name="column">The <see cref="T:System.Data.DataColumn" /> to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="column" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The column does not belong to this collection.  
		///  -Or-  
		///  The column is part of a relationship.  
		///  -Or-  
		///  Another column's expression depends on this column.</exception>
		// Token: 0x0600011C RID: 284 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x962520", Offset = "0x961920", VA = "0x10962520")]
		public void Remove(DataColumn column)
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x962600", Offset = "0x961A00", VA = "0x10962600")]
		internal void UnregisterName(string name)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x9606A0", Offset = "0x95FAA0", VA = "0x109606A0")]
		private void AddColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x962430", Offset = "0x961830", VA = "0x10962430")]
		private void RemoveColumnsImplementingIChangeTrackingList(DataColumn dataColumn)
		{
		}

		// Token: 0x0400004F RID: 79
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400004F")]
		private readonly DataTable _table;

		// Token: 0x04000050 RID: 80
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000050")]
		private readonly ArrayList _list;

		// Token: 0x04000051 RID: 81
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000051")]
		private int _defaultNameIndex;

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000052")]
		private DataColumn[] _delayedAddRangeColumns;

		// Token: 0x04000053 RID: 83
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000053")]
		private readonly Dictionary<string, DataColumn> _columnFromName;

		// Token: 0x04000054 RID: 84
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000054")]
		private bool _fInClear;

		// Token: 0x04000055 RID: 85
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000055")]
		private DataColumn[] _columnsImplementingIChangeTracking;

		// Token: 0x04000056 RID: 86
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000056")]
		private int _nColumnsImplementingIChangeTracking;

		// Token: 0x04000057 RID: 87
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000057")]
		private int _nColumnsImplementingIRevertibleChangeTracking;

		// Token: 0x04000058 RID: 88
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000058")]
		[CompilerGenerated]
		private CollectionChangeEventHandler CollectionChanged;

		// Token: 0x04000059 RID: 89
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000059")]
		[CompilerGenerated]
		private CollectionChangeEventHandler CollectionChanging;

		// Token: 0x0400005A RID: 90
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400005A")]
		[CompilerGenerated]
		private CollectionChangeEventHandler ColumnPropertyChanged;
	}
}
