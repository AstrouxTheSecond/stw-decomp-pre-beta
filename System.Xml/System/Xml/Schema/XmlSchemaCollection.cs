using System;
using System.Collections;
using System.Threading;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Contains a cache of XML Schema definition language (XSD) and XML-Data Reduced (XDR) schemas. The <see cref="T:System.Xml.Schema.XmlSchemaCollection" /> class class is obsolete. Use <see cref="T:System.Xml.Schema.XmlSchemaSet" /> instead.</summary>
	// Token: 0x02000217 RID: 535
	[Token(Token = "0x2000217")]
	[Obsolete]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x4CDA0", Offset = "0x4C1A0")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x4CDA0", Offset = "0x4C1A0")]
	public sealed class XmlSchemaCollection : ICollection, IEnumerable
	{
		/// <summary>Initializes a new instance of the <see langword="XmlSchemaCollection" /> class with the specified <see cref="T:System.Xml.XmlNameTable" />. The <see langword="XmlNameTable" /> is used when loading schemas.</summary>
		/// <param name="nametable">The <see langword="XmlNameTable" /> to use. </param>
		// Token: 0x06001541 RID: 5441 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001541")]
		[Address(RVA = "0x4A4260", Offset = "0x4A3660", VA = "0x104A4260")]
		public XmlSchemaCollection(XmlNameTable nametable)
		{
		}

		/// <summary>Gets the number of namespaces defined in this collection.</summary>
		/// <returns>The number of namespaces defined in this collection.</returns>
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x00009690 File Offset: 0x00007890
		[Token(Token = "0x170005D2")]
		public int Count
		{
			[Token(Token = "0x6001542")]
			[Address(RVA = "0x4A41C0", Offset = "0x4A35C0", VA = "0x104A41C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the default <see langword="XmlNameTable" /> used by the <see langword="XmlSchemaCollection" /> when loading new schemas.</summary>
		/// <returns>An <see langword="XmlNameTable" />.</returns>
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005D3")]
		public XmlNameTable NameTable
		{
			[Token(Token = "0x6001543")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005D4")]
		internal XmlResolver XmlResolver
		{
			[Token(Token = "0x6001544")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchema" /> associated with the given namespace URI.</summary>
		/// <param name="ns">The namespace URI associated with the schema you want to return. This will typically be the <see langword="targetNamespace" /> of the schema. </param>
		/// <returns>The <see langword="XmlSchema" /> associated with the namespace URI; <see langword="null" /> if there is no loaded schema associated with the given namespace or if the namespace is associated with an XDR schema.</returns>
		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005D5")]
		public XmlSchema Item
		{
			[Token(Token = "0x6001545")]
			[Address(RVA = "0x4A4320", Offset = "0x4A3720", VA = "0x104A4320")]
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollection.GetEnumerator" />.</summary>
		/// <returns>Returns the <see cref="T:System.Collections.IEnumerator" /> for the collection.</returns>
		// Token: 0x06001546 RID: 5446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001546")]
		[Address(RVA = "0x4A41F0", Offset = "0x4A35F0", VA = "0x104A41F0", Slot = "7")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Provides support for the "for each" style iteration over the collection of schemas.</summary>
		/// <returns>An enumerator for iterating over all schemas in the current collection.</returns>
		// Token: 0x06001547 RID: 5447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001547")]
		[Address(RVA = "0x4A3ED0", Offset = "0x4A32D0", VA = "0x104A3ED0")]
		public XmlSchemaCollectionEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Schema.XmlSchemaCollection.CopyTo(System.Xml.Schema.XmlSchema[],System.Int32)" />.</summary>
		/// <param name="array">The array to copy the objects to. </param>
		/// <param name="index">The index in <paramref name="array" /> where copying will begin. </param>
		// Token: 0x06001548 RID: 5448 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001548")]
		[Address(RVA = "0x4A4040", Offset = "0x4A3440", VA = "0x104A4040", Slot = "4")]
		void ICollection.CopyTo(Array array, int index)
		{
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaCollection.System#Collections#ICollection#SyncRoot" />.</summary>
		/// <returns>Returns a <see cref="P:System.Collections.ICollection.SyncRoot" /> object that can be used to synchronize access to the collection.</returns>
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005D6")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x6001549")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Xml.Schema.XmlSchemaCollection.Count" />.</summary>
		/// <returns>Returns the count of the items in the collection.</returns>
		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x000096A8 File Offset: 0x000078A8
		[Token(Token = "0x170005D7")]
		int ICollection.Count
		{
			[Token(Token = "0x600154A")]
			[Address(RVA = "0x4A41C0", Offset = "0x4A35C0", VA = "0x104A41C0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600154B")]
		[Address(RVA = "0x4A3F40", Offset = "0x4A3340", VA = "0x104A3F40")]
		internal SchemaInfo GetSchemaInfo(string ns)
		{
			return null;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600154C")]
		[Address(RVA = "0x4A3FC0", Offset = "0x4A33C0", VA = "0x104A3FC0")]
		internal SchemaNames GetSchemaNames(XmlNameTable nt)
		{
			return null;
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600154D")]
		[Address(RVA = "0x4A3B70", Offset = "0x4A2F70", VA = "0x104A3B70")]
		internal XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile)
		{
			return null;
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600154E")]
		[Address(RVA = "0x4A3DB0", Offset = "0x4A31B0", VA = "0x104A3DB0")]
		private XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile, XmlResolver resolver)
		{
			return null;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600154F")]
		[Address(RVA = "0x4A3C80", Offset = "0x4A3080", VA = "0x104A3C80")]
		private void Add(string ns, XmlSchemaCollectionNode node)
		{
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06001551 RID: 5457 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005D8")]
		internal ValidationEventHandler EventHandler
		{
			[Token(Token = "0x6001550")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
			[Token(Token = "0x6001551")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		// Token: 0x04000BB6 RID: 2998
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000BB6")]
		private Hashtable collection;

		// Token: 0x04000BB7 RID: 2999
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000BB7")]
		private XmlNameTable nameTable;

		// Token: 0x04000BB8 RID: 3000
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BB8")]
		private SchemaNames schemaNames;

		// Token: 0x04000BB9 RID: 3001
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000BB9")]
		private ReaderWriterLock wLock;

		// Token: 0x04000BBA RID: 3002
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BBA")]
		private int timeout;

		// Token: 0x04000BBB RID: 3003
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000BBB")]
		private bool isThreadSafe;

		// Token: 0x04000BBC RID: 3004
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BBC")]
		private ValidationEventHandler validationEventHandler;

		// Token: 0x04000BBD RID: 3005
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000BBD")]
		private XmlResolver xmlResolver;
	}
}
