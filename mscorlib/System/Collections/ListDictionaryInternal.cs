using System;
using Cpp2IlInjected;

namespace System.Collections
{
	// Token: 0x02000567 RID: 1383
	[Token(Token = "0x2000567")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal class ListDictionaryInternal : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600287F RID: 10367 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600287F")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ListDictionaryInternal()
		{
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002881 RID: 10369 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000609")]
		public object Item
		{
			[Token(Token = "0x6002880")]
			[Address(RVA = "0x735930", Offset = "0x734D30", VA = "0x10735930", Slot = "4")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002881")]
			[Address(RVA = "0x735AE0", Offset = "0x734EE0", VA = "0x10735AE0", Slot = "5")]
			set
			{
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002882 RID: 10370 RVA: 0x00015CA8 File Offset: 0x00013EA8
		[Token(Token = "0x1700060A")]
		public int Count
		{
			[Token(Token = "0x6002882")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0", Slot = "15")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002883 RID: 10371 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700060B")]
		public ICollection Keys
		{
			[Token(Token = "0x6002883")]
			[Address(RVA = "0x7359E0", Offset = "0x734DE0", VA = "0x107359E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06002884 RID: 10372 RVA: 0x00015CC0 File Offset: 0x00013EC0
		[Token(Token = "0x1700060C")]
		public bool IsReadOnly
		{
			[Token(Token = "0x6002884")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "11")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06002885 RID: 10373 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700060D")]
		public object SyncRoot
		{
			[Token(Token = "0x6002885")]
			[Address(RVA = "0x735A30", Offset = "0x734E30", VA = "0x10735A30", Slot = "16")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06002886 RID: 10374 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700060E")]
		public ICollection Values
		{
			[Token(Token = "0x6002886")]
			[Address(RVA = "0x735A90", Offset = "0x734E90", VA = "0x10735A90", Slot = "7")]
			get
			{
				return null;
			}
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002887")]
		[Address(RVA = "0x7352D0", Offset = "0x7346D0", VA = "0x107352D0", Slot = "9")]
		public void Add(object key, object value)
		{
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002888")]
		[Address(RVA = "0x735520", Offset = "0x734920", VA = "0x10735520", Slot = "10")]
		public void Clear()
		{
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x00015CD8 File Offset: 0x00013ED8
		[Token(Token = "0x6002889")]
		[Address(RVA = "0x735540", Offset = "0x734940", VA = "0x10735540", Slot = "8")]
		public bool Contains(object key)
		{
			return default(bool);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600288A")]
		[Address(RVA = "0x7355F0", Offset = "0x7349F0", VA = "0x107355F0", Slot = "14")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600288B")]
		[Address(RVA = "0x735790", Offset = "0x734B90", VA = "0x10735790", Slot = "12")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600288C")]
		[Address(RVA = "0x7358D0", Offset = "0x734CD0", VA = "0x107358D0", Slot = "17")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600288D")]
		[Address(RVA = "0x7357F0", Offset = "0x734BF0", VA = "0x107357F0", Slot = "13")]
		public void Remove(object key)
		{
		}

		// Token: 0x0400177F RID: 6015
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400177F")]
		private ListDictionaryInternal.DictionaryNode head;

		// Token: 0x04001780 RID: 6016
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001780")]
		private int version;

		// Token: 0x04001781 RID: 6017
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001781")]
		private int count;

		// Token: 0x04001782 RID: 6018
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001782")]
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x02000568 RID: 1384
		[Token(Token = "0x2000568")]
		private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x0600288E RID: 10382 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600288E")]
			[Address(RVA = "0x735EF0", Offset = "0x7352F0", VA = "0x10735EF0")]
			public NodeEnumerator(ListDictionaryInternal list)
			{
			}

			// Token: 0x1700060F RID: 1551
			// (get) Token: 0x0600288F RID: 10383 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x1700060F")]
			public object Current
			{
				[Token(Token = "0x600288F")]
				[Address(RVA = "0x735F30", Offset = "0x735330", VA = "0x10735F30", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000610 RID: 1552
			// (get) Token: 0x06002890 RID: 10384 RVA: 0x00015CF0 File Offset: 0x00013EF0
			[Token(Token = "0x17000610")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x6002890")]
				[Address(RVA = "0x736060", Offset = "0x735460", VA = "0x10736060", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x06002891 RID: 10385 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000611")]
			public object Key
			{
				[Token(Token = "0x6002891")]
				[Address(RVA = "0x736150", Offset = "0x735550", VA = "0x10736150", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x17000612 RID: 1554
			// (get) Token: 0x06002892 RID: 10386 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000612")]
			public object Value
			{
				[Token(Token = "0x6002892")]
				[Address(RVA = "0x736220", Offset = "0x735620", VA = "0x10736220", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002893 RID: 10387 RVA: 0x00015D08 File Offset: 0x00013F08
			[Token(Token = "0x6002893")]
			[Address(RVA = "0x735DD0", Offset = "0x7351D0", VA = "0x10735DD0", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06002894 RID: 10388 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002894")]
			[Address(RVA = "0x735E70", Offset = "0x735270", VA = "0x10735E70", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x04001783 RID: 6019
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001783")]
			private ListDictionaryInternal list;

			// Token: 0x04001784 RID: 6020
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001784")]
			private ListDictionaryInternal.DictionaryNode current;

			// Token: 0x04001785 RID: 6021
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001785")]
			private int version;

			// Token: 0x04001786 RID: 6022
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4001786")]
			private bool start;
		}

		// Token: 0x02000569 RID: 1385
		[Token(Token = "0x2000569")]
		private class NodeKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x06002895 RID: 10389 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002895")]
			[Address(RVA = "0x6D72C0", Offset = "0x6D66C0", VA = "0x106D72C0")]
			public NodeKeyValueCollection(ListDictionaryInternal list, bool isKeys)
			{
			}

			// Token: 0x06002896 RID: 10390 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6002896")]
			[Address(RVA = "0x7362F0", Offset = "0x7356F0", VA = "0x107362F0", Slot = "4")]
			void ICollection.CopyTo(Array array, int index)
			{
			}

			// Token: 0x17000613 RID: 1555
			// (get) Token: 0x06002897 RID: 10391 RVA: 0x00015D20 File Offset: 0x00013F20
			[Token(Token = "0x17000613")]
			int ICollection.Count
			{
				[Token(Token = "0x6002897")]
				[Address(RVA = "0x736470", Offset = "0x735870", VA = "0x10736470", Slot = "5")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000614 RID: 1556
			// (get) Token: 0x06002898 RID: 10392 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000614")]
			object ICollection.SyncRoot
			{
				[Token(Token = "0x6002898")]
				[Address(RVA = "0x7364A0", Offset = "0x7358A0", VA = "0x107364A0", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x06002899 RID: 10393 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x6002899")]
			[Address(RVA = "0x736510", Offset = "0x735910", VA = "0x10736510", Slot = "7")]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x04001787 RID: 6023
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001787")]
			private ListDictionaryInternal list;

			// Token: 0x04001788 RID: 6024
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001788")]
			private bool isKeys;

			// Token: 0x0200056A RID: 1386
			[Token(Token = "0x200056A")]
			private class NodeKeyValueEnumerator : IEnumerator
			{
				// Token: 0x0600289A RID: 10394 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600289A")]
				[Address(RVA = "0x7366A0", Offset = "0x735AA0", VA = "0x107366A0")]
				public NodeKeyValueEnumerator(ListDictionaryInternal list, bool isKeys)
				{
				}

				// Token: 0x17000615 RID: 1557
				// (get) Token: 0x0600289B RID: 10395 RVA: 0x00002082 File Offset: 0x00000282
				[Token(Token = "0x17000615")]
				public object Current
				{
					[Token(Token = "0x600289B")]
					[Address(RVA = "0x7366E0", Offset = "0x735AE0", VA = "0x107366E0", Slot = "5")]
					get
					{
						return null;
					}
				}

				// Token: 0x0600289C RID: 10396 RVA: 0x00015D38 File Offset: 0x00013F38
				[Token(Token = "0x600289C")]
				[Address(RVA = "0x736580", Offset = "0x735980", VA = "0x10736580", Slot = "4")]
				public bool MoveNext()
				{
					return default(bool);
				}

				// Token: 0x0600289D RID: 10397 RVA: 0x00002050 File Offset: 0x00000250
				[Token(Token = "0x600289D")]
				[Address(RVA = "0x736620", Offset = "0x735A20", VA = "0x10736620", Slot = "6")]
				public void Reset()
				{
				}

				// Token: 0x04001789 RID: 6025
				[FieldOffset(Offset = "0x8")]
				[Token(Token = "0x4001789")]
				private ListDictionaryInternal list;

				// Token: 0x0400178A RID: 6026
				[FieldOffset(Offset = "0xC")]
				[Token(Token = "0x400178A")]
				private ListDictionaryInternal.DictionaryNode current;

				// Token: 0x0400178B RID: 6027
				[FieldOffset(Offset = "0x10")]
				[Token(Token = "0x400178B")]
				private int version;

				// Token: 0x0400178C RID: 6028
				[FieldOffset(Offset = "0x14")]
				[Token(Token = "0x400178C")]
				private bool isKeys;

				// Token: 0x0400178D RID: 6029
				[FieldOffset(Offset = "0x15")]
				[Token(Token = "0x400178D")]
				private bool start;
			}
		}

		// Token: 0x0200056B RID: 1387
		[Token(Token = "0x200056B")]
		[Serializable]
		private class DictionaryNode
		{
			// Token: 0x0600289E RID: 10398 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600289E")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DictionaryNode()
			{
			}

			// Token: 0x0400178E RID: 6030
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400178E")]
			public object key;

			// Token: 0x0400178F RID: 6031
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400178F")]
			public object value;

			// Token: 0x04001790 RID: 6032
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001790")]
			public ListDictionaryInternal.DictionaryNode next;
		}
	}
}
