using System;
using System.Collections;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Provides the collections for contained elements in the <see cref="T:System.Xml.Schema.XmlSchema" /> class (for example, Attributes, AttributeGroups, Elements, and so on).</summary>
	// Token: 0x02000248 RID: 584
	[Token(Token = "0x2000248")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	public class XmlSchemaObjectTable
	{
		// Token: 0x060016B1 RID: 5809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016B1")]
		[Address(RVA = "0x4B2000", Offset = "0x4B1400", VA = "0x104B2000")]
		internal XmlSchemaObjectTable()
		{
		}

		// Token: 0x060016B2 RID: 5810 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016B2")]
		[Address(RVA = "0x4B1BB0", Offset = "0x4B0FB0", VA = "0x104B1BB0")]
		internal void Add(XmlQualifiedName name, XmlSchemaObject value)
		{
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016B3")]
		[Address(RVA = "0x4B1DF0", Offset = "0x4B11F0", VA = "0x104B1DF0")]
		internal void Insert(XmlQualifiedName name, XmlSchemaObject value)
		{
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016B4")]
		[Address(RVA = "0x4B1F50", Offset = "0x4B1350", VA = "0x104B1F50")]
		internal void Replace(XmlQualifiedName name, XmlSchemaObject value)
		{
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016B5")]
		[Address(RVA = "0x4B1C20", Offset = "0x4B1020", VA = "0x104B1C20")]
		internal void Clear()
		{
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016B6")]
		[Address(RVA = "0x4B1EB0", Offset = "0x4B12B0", VA = "0x104B1EB0")]
		internal void Remove(XmlQualifiedName name)
		{
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x00009B10 File Offset: 0x00007D10
		[Token(Token = "0x60016B7")]
		[Address(RVA = "0x4B1CD0", Offset = "0x4B10D0", VA = "0x104B1CD0")]
		private int FindIndexByValue(XmlSchemaObject xso)
		{
			return 0;
		}

		/// <summary>Gets the number of items contained in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>The number of items contained in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x060016B8 RID: 5816 RVA: 0x00009B28 File Offset: 0x00007D28
		[Token(Token = "0x17000662")]
		public int Count
		{
			[Token(Token = "0x60016B8")]
			[Address(RVA = "0x4B2070", Offset = "0x4B1470", VA = "0x104B2070")]
			get
			{
				return 0;
			}
		}

		/// <summary>Determines if the qualified name specified exists in the collection.</summary>
		/// <param name="name">The <see cref="T:System.Xml.XmlQualifiedName" />.</param>
		/// <returns>
		///     <see langword="true" /> if the qualified name specified exists in the collection; otherwise, <see langword="false" />.</returns>
		// Token: 0x060016B9 RID: 5817 RVA: 0x00009B40 File Offset: 0x00007D40
		[Token(Token = "0x60016B9")]
		[Address(RVA = "0x4B1C80", Offset = "0x4B1080", VA = "0x104B1C80")]
		public bool Contains(XmlQualifiedName name)
		{
			return default(bool);
		}

		/// <summary>Returns the element in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> specified by qualified name.</summary>
		/// <param name="name">The <see cref="T:System.Xml.XmlQualifiedName" /> of the element to return.</param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaObject" /> of the element in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> specified by qualified name.</returns>
		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x060016BA RID: 5818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000663")]
		public XmlSchemaObject Item
		{
			[Token(Token = "0x60016BA")]
			[Address(RVA = "0x4B20C0", Offset = "0x4B14C0", VA = "0x104B20C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a collection of all the values for all the elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>A collection of all the values for all the elements in the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060016BB RID: 5819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000664")]
		public ICollection Values
		{
			[Token(Token = "0x60016BB")]
			[Address(RVA = "0x4B2120", Offset = "0x4B1520", VA = "0x104B2120")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns an enumerator that can iterate through the <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IDictionaryEnumerator" /> that can iterate through <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" />.</returns>
		// Token: 0x060016BC RID: 5820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016BC")]
		[Address(RVA = "0x4B1D70", Offset = "0x4B1170", VA = "0x104B1D70")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x04000C51 RID: 3153
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C51")]
		private Dictionary<XmlQualifiedName, XmlSchemaObject> table;

		// Token: 0x04000C52 RID: 3154
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C52")]
		private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

		// Token: 0x02000249 RID: 585
		[Token(Token = "0x2000249")]
		internal enum EnumeratorType
		{
			// Token: 0x04000C54 RID: 3156
			[Token(Token = "0x4000C54")]
			Keys,
			// Token: 0x04000C55 RID: 3157
			[Token(Token = "0x4000C55")]
			Values,
			// Token: 0x04000C56 RID: 3158
			[Token(Token = "0x4000C56")]
			DictionaryEntry
		}

		// Token: 0x0200024A RID: 586
		[Token(Token = "0x200024A")]
		internal struct XmlSchemaObjectEntry
		{
			// Token: 0x060016BD RID: 5821 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016BD")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			public XmlSchemaObjectEntry(XmlQualifiedName name, XmlSchemaObject value)
			{
			}

			// Token: 0x04000C57 RID: 3159
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000C57")]
			internal XmlQualifiedName qname;

			// Token: 0x04000C58 RID: 3160
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000C58")]
			internal XmlSchemaObject xso;
		}

		// Token: 0x0200024B RID: 587
		[Token(Token = "0x200024B")]
		internal class ValuesCollection : ICollection, IEnumerable
		{
			// Token: 0x060016BE RID: 5822 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016BE")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			internal ValuesCollection(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size)
			{
			}

			// Token: 0x17000665 RID: 1637
			// (get) Token: 0x060016BF RID: 5823 RVA: 0x00009B58 File Offset: 0x00007D58
			[Token(Token = "0x17000665")]
			public int Count
			{
				[Token(Token = "0x60016BF")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "5")]
				get
				{
					return 0;
				}
			}

			// Token: 0x17000666 RID: 1638
			// (get) Token: 0x060016C0 RID: 5824 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000666")]
			public object SyncRoot
			{
				[Token(Token = "0x60016C0")]
				[Address(RVA = "0x4A2420", Offset = "0x4A1820", VA = "0x104A2420", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x060016C1 RID: 5825 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016C1")]
			[Address(RVA = "0x4A22D0", Offset = "0x4A16D0", VA = "0x104A22D0", Slot = "4")]
			public void CopyTo(Array array, int arrayIndex)
			{
			}

			// Token: 0x060016C2 RID: 5826 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60016C2")]
			[Address(RVA = "0x4A23C0", Offset = "0x4A17C0", VA = "0x104A23C0", Slot = "7")]
			public IEnumerator GetEnumerator()
			{
				return null;
			}

			// Token: 0x04000C59 RID: 3161
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000C59")]
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04000C5A RID: 3162
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000C5A")]
			private int size;
		}

		// Token: 0x0200024C RID: 588
		[Token(Token = "0x200024C")]
		internal class XSOEnumerator : IEnumerator
		{
			// Token: 0x060016C3 RID: 5827 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016C3")]
			[Address(RVA = "0x4A2470", Offset = "0x4A1870", VA = "0x104A2470")]
			internal XSOEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
			{
			}

			// Token: 0x17000667 RID: 1639
			// (get) Token: 0x060016C4 RID: 5828 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000667")]
			public object Current
			{
				[Token(Token = "0x60016C4")]
				[Address(RVA = "0x4A2920", Offset = "0x4A1D20", VA = "0x104A2920", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x060016C5 RID: 5829 RVA: 0x00009B70 File Offset: 0x00007D70
			[Token(Token = "0x60016C5")]
			[Address(RVA = "0x4A2850", Offset = "0x4A1C50", VA = "0x104A2850", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x060016C6 RID: 5830 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016C6")]
			[Address(RVA = "0x4A2900", Offset = "0x4A1D00", VA = "0x104A2900", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x04000C5B RID: 3163
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000C5B")]
			private List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries;

			// Token: 0x04000C5C RID: 3164
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000C5C")]
			private XmlSchemaObjectTable.EnumeratorType enumType;

			// Token: 0x04000C5D RID: 3165
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000C5D")]
			protected int currentIndex;

			// Token: 0x04000C5E RID: 3166
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000C5E")]
			protected int size;

			// Token: 0x04000C5F RID: 3167
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000C5F")]
			protected XmlQualifiedName currentKey;

			// Token: 0x04000C60 RID: 3168
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000C60")]
			protected XmlSchemaObject currentValue;
		}

		// Token: 0x0200024D RID: 589
		[Token(Token = "0x200024D")]
		internal class XSODictionaryEnumerator : XmlSchemaObjectTable.XSOEnumerator, IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x060016C7 RID: 5831 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60016C7")]
			[Address(RVA = "0x4A2470", Offset = "0x4A1870", VA = "0x104A2470")]
			internal XSODictionaryEnumerator(List<XmlSchemaObjectTable.XmlSchemaObjectEntry> entries, int size, XmlSchemaObjectTable.EnumeratorType enumType)
			{
			}

			// Token: 0x17000668 RID: 1640
			// (get) Token: 0x060016C8 RID: 5832 RVA: 0x00009B88 File Offset: 0x00007D88
			[Token(Token = "0x17000668")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x60016C8")]
				[Address(RVA = "0x4A24A0", Offset = "0x4A18A0", VA = "0x104A24A0", Slot = "9")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x17000669 RID: 1641
			// (get) Token: 0x060016C9 RID: 5833 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000669")]
			public object Key
			{
				[Token(Token = "0x60016C9")]
				[Address(RVA = "0x4A25F0", Offset = "0x4A19F0", VA = "0x104A25F0", Slot = "7")]
				get
				{
					return null;
				}
			}

			// Token: 0x1700066A RID: 1642
			// (get) Token: 0x060016CA RID: 5834 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700066A")]
			public object Value
			{
				[Token(Token = "0x60016CA")]
				[Address(RVA = "0x4A2720", Offset = "0x4A1B20", VA = "0x104A2720", Slot = "8")]
				get
				{
					return null;
				}
			}
		}
	}
}
