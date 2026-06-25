using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Contains a cache of XML Schema definition language (XSD) schemas.</summary>
	// Token: 0x02000253 RID: 595
	[Token(Token = "0x2000253")]
	public class XmlSchemaSet
	{
		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060016E4 RID: 5860 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000678")]
		internal object InternalSyncObject
		{
			[Token(Token = "0x60016E4")]
			[Address(RVA = "0x4BA1E0", Offset = "0x4B95E0", VA = "0x104BA1E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> class.</summary>
		// Token: 0x060016E5 RID: 5861 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016E5")]
		[Address(RVA = "0x4B9E20", Offset = "0x4B9220", VA = "0x104B9E20")]
		public XmlSchemaSet()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> class with the specified <see cref="T:System.Xml.XmlNameTable" />.</summary>
		/// <param name="nameTable">The <see cref="T:System.Xml.XmlNameTable" /> object to use.</param>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.XmlNameTable" /> object passed as a parameter is <see langword="null" />.</exception>
		// Token: 0x060016E6 RID: 5862 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016E6")]
		[Address(RVA = "0x4B9E70", Offset = "0x4B9270", VA = "0x104B9E70")]
		public XmlSchemaSet(XmlNameTable nameTable)
		{
		}

		/// <summary>Specifies an event handler for receiving information about XML Schema definition language (XSD) schema validation errors.</summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060016E7 RID: 5863 RVA: 0x00002053 File Offset: 0x00000253
		// (remove) Token: 0x060016E8 RID: 5864 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x14000001")]
		public event ValidationEventHandler ValidationEventHandler
		{
			[Token(Token = "0x60016E7")]
			[Address(RVA = "0x4BA030", Offset = "0x4B9430", VA = "0x104BA030")]
			add
			{
			}
			[Token(Token = "0x60016E8")]
			[Address(RVA = "0x4BA2E0", Offset = "0x4B96E0", VA = "0x104BA2E0")]
			remove
			{
			}
		}

		/// <summary>Gets a value that indicates whether the XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> have been compiled.</summary>
		/// <returns>
		///     <see langword="true" /> if the schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> have been compiled since the last time a schema was added or removed from the <see cref="T:System.Xml.Schema.XmlSchemaSet" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x00009C18 File Offset: 0x00007E18
		[Token(Token = "0x17000679")]
		public bool IsCompiled
		{
			[Token(Token = "0x60016E9")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Sets the <see cref="T:System.Xml.XmlResolver" /> used to resolve namespaces or locations referenced in include and import elements of a schema.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlResolver" /> used to resolve namespaces or locations referenced in include and import elements of a schema.</returns>
		// Token: 0x1700067A RID: 1658
		// (set) Token: 0x060016EA RID: 5866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700067A")]
		public XmlResolver XmlResolver
		{
			[Token(Token = "0x60016EA")]
			[Address(RVA = "0x4BA350", Offset = "0x4B9750", VA = "0x104BA350")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaCompilationSettings" /> for the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaCompilationSettings" /> for the <see cref="T:System.Xml.Schema.XmlSchemaSet" />. The default is an <see cref="T:System.Xml.Schema.XmlSchemaCompilationSettings" /> instance with the <see cref="P:System.Xml.Schema.XmlSchemaCompilationSettings.EnableUpaCheck" /> property set to <see langword="true" />.</returns>
		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060016EC RID: 5868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700067B")]
		public XmlSchemaCompilationSettings CompilationSettings
		{
			[Token(Token = "0x60016EB")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60016EC")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		/// <summary>Gets the number of logical XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <returns>The number of logical schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x00009C30 File Offset: 0x00007E30
		[Token(Token = "0x1700067C")]
		public int Count
		{
			[Token(Token = "0x60016ED")]
			[Address(RVA = "0x4BA0C0", Offset = "0x4B94C0", VA = "0x104BA0C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets all the global elements in all the XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <returns>The collection of global elements.</returns>
		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700067D")]
		public XmlSchemaObjectTable GlobalElements
		{
			[Token(Token = "0x60016EE")]
			[Address(RVA = "0x4BA140", Offset = "0x4B9540", VA = "0x104BA140")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets all the global attributes in all the XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <returns>The collection of global attributes.</returns>
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700067E")]
		public XmlSchemaObjectTable GlobalAttributes
		{
			[Token(Token = "0x60016EF")]
			[Address(RVA = "0x4BA0F0", Offset = "0x4B94F0", VA = "0x104BA0F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets all of the global simple and complex types in all the XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <returns>The collection of global simple and complex types.</returns>
		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x060016F0 RID: 5872 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700067F")]
		public XmlSchemaObjectTable GlobalTypes
		{
			[Token(Token = "0x60016F0")]
			[Address(RVA = "0x4BA190", Offset = "0x4B9590", VA = "0x104BA190")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000680")]
		internal XmlSchemaObjectTable SubstitutionGroups
		{
			[Token(Token = "0x60016F1")]
			[Address(RVA = "0x4BA240", Offset = "0x4B9640", VA = "0x104BA240")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000681")]
		internal Hashtable SchemaLocations
		{
			[Token(Token = "0x60016F2")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000682")]
		internal XmlSchemaObjectTable TypeExtensions
		{
			[Token(Token = "0x60016F3")]
			[Address(RVA = "0x4BA290", Offset = "0x4B9690", VA = "0x104BA290")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds all the XML Schema definition language (XSD) schemas in the given <see cref="T:System.Xml.Schema.XmlSchemaSet" /> to the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemas">The <see cref="T:System.Xml.Schema.XmlSchemaSet" /> object.</param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">A schema in the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> is not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.Schema.XmlSchemaSet" /> object passed as a parameter is <see langword="null" />.</exception>
		// Token: 0x060016F4 RID: 5876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016F4")]
		[Address(RVA = "0x4B3420", Offset = "0x4B2820", VA = "0x104B3420")]
		public void Add(XmlSchemaSet schemas)
		{
		}

		/// <summary>Adds the given <see cref="T:System.Xml.Schema.XmlSchema" /> to the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schema">The <see cref="T:System.Xml.Schema.XmlSchema" /> object to add to the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> object if the schema is valid. If the schema is not valid and a <see cref="T:System.Xml.Schema.ValidationEventHandler" /> is specified, then <see langword="null" /> is returned and the appropriate validation event is raised. Otherwise, an <see cref="T:System.Xml.Schema.XmlSchemaException" /> is thrown.</returns>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">The schema is not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.Schema.XmlSchema" /> object passed as a parameter is <see langword="null" />.</exception>
		// Token: 0x060016F5 RID: 5877 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F5")]
		[Address(RVA = "0x4B3E00", Offset = "0x4B3200", VA = "0x104B3E00")]
		public XmlSchema Add(XmlSchema schema)
		{
			return null;
		}

		/// <summary>Removes the specified XML Schema definition language (XSD) schema and all the schemas it imports from the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaToRemove">The <see cref="T:System.Xml.Schema.XmlSchema" /> object to remove from the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Xml.Schema.XmlSchema" /> object and all its imports were successfully removed; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.Schema.XmlSchema" /> passed as a parameter is <see langword="null" />.</exception>
		// Token: 0x060016F6 RID: 5878 RVA: 0x00009C48 File Offset: 0x00007E48
		[Token(Token = "0x60016F6")]
		[Address(RVA = "0x4B7C70", Offset = "0x4B7070", VA = "0x104B7C70")]
		public bool RemoveRecursive(XmlSchema schemaToRemove)
		{
			return default(bool);
		}

		/// <summary>Indicates whether an XML Schema definition language (XSD) schema with the specified target namespace URI is in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="targetNamespace">The schema targetNamespace property.</param>
		/// <returns>
		///     <see langword="true" /> if a schema with the specified target namespace URI is in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />; otherwise, <see langword="false" />.</returns>
		// Token: 0x060016F7 RID: 5879 RVA: 0x00009C60 File Offset: 0x00007E60
		[Token(Token = "0x60016F7")]
		[Address(RVA = "0x4B4920", Offset = "0x4B3D20", VA = "0x104B4920")]
		public bool Contains(string targetNamespace)
		{
			return default(bool);
		}

		/// <summary>Compiles the XML Schema definition language (XSD) schemas added to the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> into one logical schema.</summary>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">An error occurred when validating and compiling the schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</exception>
		// Token: 0x060016F8 RID: 5880 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016F8")]
		[Address(RVA = "0x4B44A0", Offset = "0x4B38A0", VA = "0x104B44A0")]
		public void Compile()
		{
		}

		/// <summary>Reprocesses an XML Schema definition language (XSD) schema that already exists in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schema">The schema to reprocess.</param>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> object if the schema is a valid schema. If the schema is not valid and a <see cref="T:System.Xml.Schema.ValidationEventHandler" /> is specified, <see langword="null" /> is returned and the appropriate validation event is raised. Otherwise, an <see cref="T:System.Xml.Schema.XmlSchemaException" /> is thrown.</returns>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">The schema is not valid.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="T:System.Xml.Schema.XmlSchema" /> object passed as a parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The <see cref="T:System.Xml.Schema.XmlSchema" /> object passed as a parameter does not already exist in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</exception>
		// Token: 0x060016F9 RID: 5881 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016F9")]
		[Address(RVA = "0x4B92F0", Offset = "0x4B86F0", VA = "0x104B92F0")]
		public XmlSchema Reprocess(XmlSchema schema)
		{
			return null;
		}

		/// <summary>Copies all the <see cref="T:System.Xml.Schema.XmlSchema" /> objects from the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> to the given array, starting at the given index.</summary>
		/// <param name="schemas">The array to copy the objects to.</param>
		/// <param name="index">The index in the array where copying will begin.</param>
		// Token: 0x060016FA RID: 5882 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016FA")]
		[Address(RVA = "0x4B6190", Offset = "0x4B5590", VA = "0x104B6190")]
		public void CopyTo(XmlSchema[] schemas, int index)
		{
		}

		/// <summary>Returns a collection of all the XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing all the schemas that have been added to the <see cref="T:System.Xml.Schema.XmlSchemaSet" />. If no schemas have been added to the <see cref="T:System.Xml.Schema.XmlSchemaSet" />, an empty <see cref="T:System.Collections.ICollection" /> object is returned.</returns>
		// Token: 0x060016FB RID: 5883 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FB")]
		[Address(RVA = "0x4B9CD0", Offset = "0x4B90D0", VA = "0x104B9CD0")]
		public ICollection Schemas()
		{
			return null;
		}

		/// <summary>Returns a collection of all the XML Schema definition language (XSD) schemas in the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> that belong to the given namespace.</summary>
		/// <param name="targetNamespace">The schema targetNamespace property.</param>
		/// <returns>An <see cref="T:System.Collections.ICollection" /> object containing all the schemas that have been added to the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> that belong to the given namespace. If no schemas have been added to the <see cref="T:System.Xml.Schema.XmlSchemaSet" />, an empty <see cref="T:System.Collections.ICollection" /> object is returned.</returns>
		// Token: 0x060016FC RID: 5884 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FC")]
		[Address(RVA = "0x4B9B80", Offset = "0x4B8F80", VA = "0x104B9B80")]
		public ICollection Schemas(string targetNamespace)
		{
			return null;
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FD")]
		[Address(RVA = "0x4B3DB0", Offset = "0x4B31B0", VA = "0x104B3DB0")]
		private XmlSchema Add(string targetNamespace, XmlSchema schema)
		{
			return null;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60016FE")]
		[Address(RVA = "0x4B3FB0", Offset = "0x4B33B0", VA = "0x104B3FB0")]
		internal void Add(string targetNamespace, XmlReader reader, Hashtable validatedNamespaces)
		{
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60016FF")]
		[Address(RVA = "0x4B62D0", Offset = "0x4B56D0", VA = "0x104B62D0")]
		internal XmlSchema FindSchemaByNSAndUrl(Uri schemaUri, string ns, DictionaryEntry[] locationsTable)
		{
			return null;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001700")]
		[Address(RVA = "0x4B2E30", Offset = "0x4B2230", VA = "0x104B2E30")]
		private void AddSchemaToSet(XmlSchema schema)
		{
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001701")]
		[Address(RVA = "0x4B7430", Offset = "0x4B6830", VA = "0x104B7430")]
		private void ProcessNewSubstitutionGroups(XmlSchemaObjectTable substitutionGroupsTable, bool resolve)
		{
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001702")]
		[Address(RVA = "0x4B9860", Offset = "0x4B8C60", VA = "0x104B9860")]
		private void ResolveSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup, XmlSchemaObjectTable substTable)
		{
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001703")]
		[Address(RVA = "0x4B9000", Offset = "0x4B8400", VA = "0x104B9000")]
		internal XmlSchema Remove(XmlSchema schema, bool forceCompile)
		{
			return null;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001704")]
		[Address(RVA = "0x4B42F0", Offset = "0x4B36F0", VA = "0x104B42F0")]
		private void ClearTables()
		{
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x00009C78 File Offset: 0x00007E78
		[Token(Token = "0x6001705")]
		[Address(RVA = "0x4B7370", Offset = "0x4B6770", VA = "0x104B7370")]
		internal bool PreprocessSchema(ref XmlSchema schema, string targetNamespace)
		{
			return default(bool);
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001706")]
		[Address(RVA = "0x4B7210", Offset = "0x4B6610", VA = "0x104B7210")]
		internal XmlSchema ParseSchema(string targetNamespace, XmlReader reader)
		{
			return null;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001707")]
		[Address(RVA = "0x4B4980", Offset = "0x4B3D80", VA = "0x104B4980")]
		internal void CopyFromCompiledSet(XmlSchemaSet otherSet)
		{
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06001708 RID: 5896 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000683")]
		internal SchemaInfo CompiledInfo
		{
			[Token(Token = "0x6001708")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000684")]
		internal XmlReaderSettings ReaderSettings
		{
			[Token(Token = "0x6001709")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600170A")]
		[Address(RVA = "0x4B6510", Offset = "0x4B5910", VA = "0x104B6510")]
		internal XmlResolver GetResolver()
		{
			return null;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600170B")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
		internal ValidationEventHandler GetEventHandler()
		{
			return null;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600170C")]
		[Address(RVA = "0x4B6660", Offset = "0x4B5A60", VA = "0x104B6660")]
		internal SchemaNames GetSchemaNames(XmlNameTable nt)
		{
			return null;
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x00009C90 File Offset: 0x00007E90
		[Token(Token = "0x600170D")]
		[Address(RVA = "0x4B6780", Offset = "0x4B5B80", VA = "0x104B6780")]
		internal bool IsSchemaLoaded(Uri schemaUri, string targetNamespace, out XmlSchema schema)
		{
			return default(bool);
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00009CA8 File Offset: 0x00007EA8
		[Token(Token = "0x600170E")]
		[Address(RVA = "0x4B6540", Offset = "0x4B5940", VA = "0x104B6540")]
		internal bool GetSchemaByUri(Uri schemaUri, out XmlSchema schema)
		{
			return default(bool);
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600170F")]
		[Address(RVA = "0x4B66E0", Offset = "0x4B5AE0", VA = "0x104B66E0")]
		internal string GetTargetNamespace(XmlSchema schema)
		{
			return null;
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000685")]
		internal SortedList SortedSchemas
		{
			[Token(Token = "0x6001710")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001711")]
		[Address(RVA = "0x4B83A0", Offset = "0x4B77A0", VA = "0x104B83A0")]
		private void RemoveSchemaFromCaches(XmlSchema schema)
		{
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001712")]
		[Address(RVA = "0x4B8750", Offset = "0x4B7B50", VA = "0x104B8750")]
		private void RemoveSchemaFromGlobalTables(XmlSchema schema)
		{
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x00009CC0 File Offset: 0x00007EC0
		[Token(Token = "0x6001713")]
		[Address(RVA = "0x4B31A0", Offset = "0x4B25A0", VA = "0x104B31A0")]
		private bool AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item)
		{
			return default(bool);
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001714")]
		[Address(RVA = "0x4B9D70", Offset = "0x4B9170", VA = "0x104B9D70")]
		private void VerifyTables()
		{
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001715")]
		[Address(RVA = "0x4B6720", Offset = "0x4B5B20", VA = "0x104B6720")]
		private void InternalValidationCallback(object sender, ValidationEventArgs e)
		{
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001716")]
		[Address(RVA = "0x4B9D00", Offset = "0x4B9100", VA = "0x104B9D00")]
		private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
		}

		// Token: 0x04000C6E RID: 3182
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000C6E")]
		private XmlNameTable nameTable;

		// Token: 0x04000C6F RID: 3183
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000C6F")]
		private SchemaNames schemaNames;

		// Token: 0x04000C70 RID: 3184
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000C70")]
		private SortedList schemas;

		// Token: 0x04000C71 RID: 3185
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000C71")]
		private ValidationEventHandler internalEventHandler;

		// Token: 0x04000C72 RID: 3186
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000C72")]
		private ValidationEventHandler eventHandler;

		// Token: 0x04000C73 RID: 3187
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000C73")]
		private bool isCompiled;

		// Token: 0x04000C74 RID: 3188
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000C74")]
		private Hashtable schemaLocations;

		// Token: 0x04000C75 RID: 3189
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000C75")]
		private Hashtable chameleonSchemas;

		// Token: 0x04000C76 RID: 3190
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000C76")]
		private Hashtable targetNamespaces;

		// Token: 0x04000C77 RID: 3191
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000C77")]
		private bool compileAll;

		// Token: 0x04000C78 RID: 3192
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000C78")]
		private SchemaInfo cachedCompiledInfo;

		// Token: 0x04000C79 RID: 3193
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000C79")]
		private XmlReaderSettings readerSettings;

		// Token: 0x04000C7A RID: 3194
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000C7A")]
		private XmlSchema schemaForSchema;

		// Token: 0x04000C7B RID: 3195
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000C7B")]
		private XmlSchemaCompilationSettings compilationSettings;

		// Token: 0x04000C7C RID: 3196
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000C7C")]
		internal XmlSchemaObjectTable elements;

		// Token: 0x04000C7D RID: 3197
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000C7D")]
		internal XmlSchemaObjectTable attributes;

		// Token: 0x04000C7E RID: 3198
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C7E")]
		internal XmlSchemaObjectTable schemaTypes;

		// Token: 0x04000C7F RID: 3199
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000C7F")]
		internal XmlSchemaObjectTable substitutionGroups;

		// Token: 0x04000C80 RID: 3200
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C80")]
		private XmlSchemaObjectTable typeExtensions;

		// Token: 0x04000C81 RID: 3201
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000C81")]
		private object internalSyncObject;
	}
}
