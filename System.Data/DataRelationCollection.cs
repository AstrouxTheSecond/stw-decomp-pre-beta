using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the collection of <see cref="T:System.Data.DataRelation" /> objects for this <see cref="T:System.Data.DataSet" />.</summary>
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000026")]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x3F4E0", Offset = "0x3E8E0")]
	[Attribute(Name = "DefaultEventAttribute", RVA = "0x3F4E0", Offset = "0x3E8E0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x3F4E0", Offset = "0x3E8E0")]
	public abstract class DataRelationCollection : InternalDataCollectionBase
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00002864 File Offset: 0x00000A64
		[Token(Token = "0x17000066")]
		internal int ObjectID
		{
			[Token(Token = "0x600028D")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataRelation" /> object at the specified index.</summary>
		/// <param name="index">The zero-based index to find.</param>
		/// <returns>The <see cref="T:System.Data.DataRelation" />, or a null value if the specified <see cref="T:System.Data.DataRelation" /> does not exist.</returns>
		/// <exception cref="T:System.IndexOutOfRangeException">The index value is greater than the number of items in the collection.</exception>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600028E RID: 654
		[Token(Token = "0x17000067")]
		public abstract DataRelation Item { [Token(Token = "0x600028E")] [Address(Slot = "12")] get; }

		/// <summary>Gets the <see cref="T:System.Data.DataRelation" /> object specified by name.</summary>
		/// <param name="name">The name of the relation to find.</param>
		/// <returns>The named <see cref="T:System.Data.DataRelation" />, or a null value if the specified <see cref="T:System.Data.DataRelation" /> does not exist.</returns>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600028F RID: 655
		[Token(Token = "0x17000068")]
		public abstract DataRelation Item { [Token(Token = "0x600028F")] [Address(Slot = "13")] get; }

		/// <summary>Adds a <see cref="T:System.Data.DataRelation" /> to the <see cref="T:System.Data.DataRelationCollection" />.</summary>
		/// <param name="relation">The <see langword="DataRelation" /> to add to the collection.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="relation" /> parameter is a null value.</exception>
		/// <exception cref="T:System.ArgumentException">The relation already belongs to this collection, or it belongs to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a relation with the specified name. (The comparison is not case sensitive.)</exception>
		/// <exception cref="T:System.Data.InvalidConstraintException">The relation has entered an invalid state since it was created.</exception>
		// Token: 0x06000290 RID: 656 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x96AB30", Offset = "0x969F30", VA = "0x1096AB30")]
		public void Add(DataRelation relation)
		{
		}

		/// <summary>Performs verification on the table.</summary>
		/// <param name="relation">The relation to check.</param>
		/// <exception cref="T:System.ArgumentNullException">The relation is null.</exception>
		/// <exception cref="T:System.ArgumentException">The relation already belongs to this collection, or it belongs to another collection.</exception>
		/// <exception cref="T:System.Data.DuplicateNameException">The collection already has a relation with the same name. (The comparison is not case sensitive.)</exception>
		// Token: 0x06000291 RID: 657 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x96A8D0", Offset = "0x969CD0", VA = "0x1096A8D0", Slot = "14")]
		protected virtual void AddCore(DataRelation relation)
		{
		}

		/// <summary>Occurs when the collection has changed.</summary>
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000292 RID: 658 RVA: 0x0000206A File Offset: 0x0000026A
		// (remove) Token: 0x06000293 RID: 659 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x14000003")]
		public event CollectionChangeEventHandler CollectionChanged
		{
			[Token(Token = "0x6000292")]
			[Address(RVA = "0x96B980", Offset = "0x96AD80", VA = "0x1096B980")]
			add
			{
			}
			[Token(Token = "0x6000293")]
			[Address(RVA = "0x96BA20", Offset = "0x96AE20", VA = "0x1096BA20")]
			remove
			{
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000294")]
		[Address(RVA = "0x96AD50", Offset = "0x96A150", VA = "0x1096AD50")]
		internal string AssignName()
		{
			return null;
		}

		/// <summary>Clears the collection of any relations.</summary>
		// Token: 0x06000295 RID: 661 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x96AD70", Offset = "0x96A170", VA = "0x1096AD70", Slot = "15")]
		public virtual void Clear()
		{
		}

		/// <summary>Verifies whether a <see cref="T:System.Data.DataRelation" /> with the specific name (case insensitive) exists in the collection.</summary>
		/// <param name="name">The name of the relation to find.</param>
		/// <returns>
		///   <see langword="true" />, if a relation with the specified name exists; otherwise <see langword="false" />.</returns>
		// Token: 0x06000296 RID: 662 RVA: 0x0000287C File Offset: 0x00000A7C
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x96AF70", Offset = "0x96A370", VA = "0x1096AF70", Slot = "16")]
		public virtual bool Contains(string name)
		{
			return default(bool);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00002894 File Offset: 0x00000A94
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x96AF90", Offset = "0x96A390", VA = "0x1096AF90")]
		internal int InternalIndexOf(string name)
		{
			return 0;
		}

		/// <summary>This method supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		/// <returns>The referenced DataSet.</returns>
		// Token: 0x06000298 RID: 664
		[Token(Token = "0x6000298")]
		[Address(Slot = "17")]
		protected abstract DataSet GetDataSet();

		// Token: 0x06000299 RID: 665 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x96B110", Offset = "0x96A510", VA = "0x1096B110")]
		private string MakeName(int index)
		{
			return null;
		}

		/// <summary>Raises the <see cref="E:System.Data.DataRelationCollection.CollectionChanged" /> event.</summary>
		/// <param name="ccevent">A <see cref="T:System.ComponentModel.CollectionChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x0600029A RID: 666 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x96B190", Offset = "0x96A590", VA = "0x1096B190", Slot = "18")]
		protected virtual void OnCollectionChanged(CollectionChangeEventArgs ccevent)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataRelationCollection.CollectionChanged" /> event.</summary>
		/// <param name="ccevent">A <see cref="T:System.ComponentModel.CollectionChangeEventArgs" /> that contains the event data.</param>
		// Token: 0x0600029B RID: 667 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x96B220", Offset = "0x96A620", VA = "0x1096B220", Slot = "19")]
		protected virtual void OnCollectionChanging(CollectionChangeEventArgs ccevent)
		{
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x96B2B0", Offset = "0x96A6B0", VA = "0x1096B2B0")]
		internal void RegisterName(string name)
		{
		}

		/// <summary>Removes the specified relation from the collection.</summary>
		/// <param name="relation">The relation to remove.</param>
		/// <exception cref="T:System.ArgumentNullException">The relation is a null value.</exception>
		/// <exception cref="T:System.ArgumentException">The relation does not belong to the collection.</exception>
		// Token: 0x0600029D RID: 669 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x96B610", Offset = "0x96AA10", VA = "0x1096B610")]
		public void Remove(DataRelation relation)
		{
		}

		/// <summary>Removes the relation at the specified index from the collection.</summary>
		/// <param name="index">The index of the relation to remove.</param>
		/// <exception cref="T:System.ArgumentException">The collection does not have a relation at the specified index.</exception>
		// Token: 0x0600029E RID: 670 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600029E")]
		[Address(RVA = "0x96B410", Offset = "0x96A810", VA = "0x1096B410")]
		public void RemoveAt(int index)
		{
		}

		/// <summary>Performs a verification on the specified <see cref="T:System.Data.DataRelation" /> object.</summary>
		/// <param name="relation">The <see langword="DataRelation" /> object to verify.</param>
		/// <exception cref="T:System.ArgumentNullException">The collection does not have a relation at the specified index.</exception>
		/// <exception cref="T:System.ArgumentException">The specified relation does not belong to this collection, or it belongs to another collection.</exception>
		// Token: 0x0600029F RID: 671 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x96B490", Offset = "0x96A890", VA = "0x1096B490", Slot = "20")]
		protected virtual void RemoveCore(DataRelation relation)
		{
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x96B7B0", Offset = "0x96ABB0", VA = "0x1096B7B0")]
		internal void UnregisterName(string name)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DataRelationCollection" /> class.</summary>
		// Token: 0x060002A1 RID: 673 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x96B910", Offset = "0x96AD10", VA = "0x1096B910")]
		protected DataRelationCollection()
		{
		}

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400006F")]
		private DataRelation _inTransition;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000070")]
		private int _defaultNameIndex;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000071")]
		private CollectionChangeEventHandler _onCollectionChangedDelegate;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000072")]
		private CollectionChangeEventHandler _onCollectionChangingDelegate;

		// Token: 0x04000073 RID: 115
		[Token(Token = "0x4000073")]
		private static int s_objectTypeCount;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000074")]
		private readonly int _objectID;

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x2000027")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		internal sealed class DataTableRelationCollection : DataRelationCollection
		{
			// Token: 0x060002A2 RID: 674 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002A2")]
			[Address(RVA = "0x9734C0", Offset = "0x9728C0", VA = "0x109734C0")]
			internal DataTableRelationCollection(DataTable table, bool fParentCollection)
			{
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x060002A3 RID: 675 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000069")]
			protected override ArrayList List
			{
				[Token(Token = "0x60002A3")]
				[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "11")]
				get
				{
					return null;
				}
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002A4")]
			[Address(RVA = "0x973190", Offset = "0x972590", VA = "0x10973190")]
			private void EnsureDataSet()
			{
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002A5")]
			[Address(RVA = "0x9731F0", Offset = "0x9725F0", VA = "0x109731F0", Slot = "17")]
			protected override DataSet GetDataSet()
			{
				return null;
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x060002A6 RID: 678 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700006A")]
			public override DataRelation Item
			{
				[Token(Token = "0x60002A6")]
				[Address(RVA = "0x973690", Offset = "0x972A90", VA = "0x10973690", Slot = "12")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x060002A7 RID: 679 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700006B")]
			public override DataRelation Item
			{
				[Token(Token = "0x60002A7")]
				[Address(RVA = "0x9735C0", Offset = "0x9729C0", VA = "0x109735C0", Slot = "13")]
				get
				{
					return null;
				}
			}

			// Token: 0x14000004 RID: 4
			// (add) Token: 0x060002A8 RID: 680 RVA: 0x0000206A File Offset: 0x0000026A
			// (remove) Token: 0x060002A9 RID: 681 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x14000004")]
			internal event CollectionChangeEventHandler RelationPropertyChanged
			{
				[Token(Token = "0x60002A8")]
				[Address(RVA = "0x973540", Offset = "0x972940", VA = "0x10973540")]
				[CompilerGenerated]
				add
				{
				}
				[Token(Token = "0x60002A9")]
				[Address(RVA = "0x973770", Offset = "0x972B70", VA = "0x10973770")]
				[CompilerGenerated]
				remove
				{
				}
			}

			// Token: 0x060002AA RID: 682 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002AA")]
			[Address(RVA = "0x973030", Offset = "0x972430", VA = "0x10973030")]
			private void AddCache(DataRelation relation)
			{
			}

			// Token: 0x060002AB RID: 683 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002AB")]
			[Address(RVA = "0x973080", Offset = "0x972480", VA = "0x10973080", Slot = "14")]
			protected override void AddCore(DataRelation relation)
			{
			}

			// Token: 0x060002AC RID: 684 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002AC")]
			[Address(RVA = "0x973250", Offset = "0x972650", VA = "0x10973250")]
			private void RemoveCache(DataRelation relation)
			{
			}

			// Token: 0x060002AD RID: 685 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002AD")]
			[Address(RVA = "0x973320", Offset = "0x972720", VA = "0x10973320", Slot = "20")]
			protected override void RemoveCore(DataRelation relation)
			{
			}

			// Token: 0x04000075 RID: 117
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000075")]
			private readonly DataTable _table;

			// Token: 0x04000076 RID: 118
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000076")]
			private readonly ArrayList _relations;

			// Token: 0x04000077 RID: 119
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000077")]
			private readonly bool _fParentCollection;

			// Token: 0x04000078 RID: 120
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000078")]
			[CompilerGenerated]
			private CollectionChangeEventHandler RelationPropertyChanged;
		}

		// Token: 0x02000028 RID: 40
		[Token(Token = "0x2000028")]
		[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
		internal sealed class DataSetRelationCollection : DataRelationCollection
		{
			// Token: 0x060002AE RID: 686 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002AE")]
			[Address(RVA = "0x972E00", Offset = "0x972200", VA = "0x10972E00")]
			internal DataSetRelationCollection(DataSet dataSet)
			{
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x060002AF RID: 687 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700006C")]
			protected override ArrayList List
			{
				[Token(Token = "0x60002AF")]
				[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "11")]
				get
				{
					return null;
				}
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002B0")]
			[Address(RVA = "0x972B30", Offset = "0x971F30", VA = "0x10972B30", Slot = "15")]
			public override void Clear()
			{
			}

			// Token: 0x060002B1 RID: 689 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60002B1")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "17")]
			protected override DataSet GetDataSet()
			{
				return null;
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x060002B2 RID: 690 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700006D")]
			public override DataRelation Item
			{
				[Token(Token = "0x60002B2")]
				[Address(RVA = "0x972E80", Offset = "0x972280", VA = "0x10972E80", Slot = "12")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x060002B3 RID: 691 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700006E")]
			public override DataRelation Item
			{
				[Token(Token = "0x60002B3")]
				[Address(RVA = "0x972F60", Offset = "0x972360", VA = "0x10972F60", Slot = "13")]
				get
				{
					return null;
				}
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002B4")]
			[Address(RVA = "0x972570", Offset = "0x971970", VA = "0x10972570", Slot = "14")]
			protected override void AddCore(DataRelation relation)
			{
			}

			// Token: 0x060002B5 RID: 693 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60002B5")]
			[Address(RVA = "0x972B70", Offset = "0x971F70", VA = "0x10972B70", Slot = "20")]
			protected override void RemoveCore(DataRelation relation)
			{
			}

			// Token: 0x04000079 RID: 121
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000079")]
			private readonly DataSet _dataSet;

			// Token: 0x0400007A RID: 122
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400007A")]
			private readonly ArrayList _relations;

			// Token: 0x0400007B RID: 123
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x400007B")]
			private DataRelation[] _delayLoadingRelations;
		}
	}
}
