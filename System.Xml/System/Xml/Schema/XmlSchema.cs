using System;
using System.Collections;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>An in-memory representation of an XML Schema, as specified in the World Wide Web Consortium (W3C) XML Schema Part 1: Structures and XML Schema Part 2: Datatypes specifications.</summary>
	// Token: 0x0200020C RID: 524
	[Token(Token = "0x200020C")]
	[XmlRoot]
	public class XmlSchema : XmlSchemaObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchema" /> class.</summary>
		// Token: 0x060014A6 RID: 5286 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014A6")]
		[Address(RVA = "0x76CD20", Offset = "0x76C120", VA = "0x1076CD20")]
		public XmlSchema()
		{
		}

		/// <summary>Reads an XML Schema from the supplied <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <param name="reader">The <see langword="XmlReader" /> containing the XML Schema to read. </param>
		/// <param name="validationEventHandler">The validation event handler that receives information about the XML Schema syntax errors. </param>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchema" /> object representing the XML Schema.</returns>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">An <see cref="T:System.Xml.Schema.XmlSchemaException" /> is raised if no <see cref="T:System.Xml.Schema.ValidationEventHandler" /> is specified.</exception>
		// Token: 0x060014A7 RID: 5287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014A7")]
		[Address(RVA = "0x76CB80", Offset = "0x76BF80", VA = "0x1076CB80")]
		public static XmlSchema Read(XmlReader reader, ValidationEventHandler validationEventHandler)
		{
			return null;
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x00009480 File Offset: 0x00007680
		[Token(Token = "0x60014A8")]
		[Address(RVA = "0x76C5C0", Offset = "0x76B9C0", VA = "0x1076C5C0")]
		internal bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel)
		{
			return default(bool);
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014A9")]
		[Address(RVA = "0x76C550", Offset = "0x76B950", VA = "0x1076C550")]
		internal void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
		}

		/// <summary>Gets or sets the form for attributes declared in the target namespace of the schema.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaForm" /> value that indicates if attributes from the target namespace are required to be qualified with the namespace prefix. The default is <see cref="F:System.Xml.Schema.XmlSchemaForm.None" />.</returns>
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060014AA RID: 5290 RVA: 0x00009498 File Offset: 0x00007698
		// (set) Token: 0x060014AB RID: 5291 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000587")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x47830", Offset = "0x46C30")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x47830", Offset = "0x46C30")]
		public XmlSchemaForm AttributeFormDefault
		{
			[Token(Token = "0x60014AA")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return XmlSchemaForm.None;
			}
			[Token(Token = "0x60014AB")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="blockDefault" /> attribute which sets the default value of the <see langword="block" /> attribute on element and complex types in the <see langword="targetNamespace" /> of the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> value representing the different methods for preventing derivation. The default value is <see langword="XmlSchemaDerivationMethod.None" />.</returns>
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060014AC RID: 5292 RVA: 0x000094B0 File Offset: 0x000076B0
		// (set) Token: 0x060014AD RID: 5293 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000588")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x479A0", Offset = "0x46DA0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x479A0", Offset = "0x46DA0")]
		public XmlSchemaDerivationMethod BlockDefault
		{
			[Token(Token = "0x60014AC")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x60014AD")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see langword="finalDefault" /> attribute which sets the default value of the <see langword="final" /> attribute on elements and complex types in the target namespace of the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> value representing the different methods for preventing derivation. The default value is <see langword="XmlSchemaDerivationMethod.None" />.</returns>
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060014AE RID: 5294 RVA: 0x000094C8 File Offset: 0x000076C8
		// (set) Token: 0x060014AF RID: 5295 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000589")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x47AF0", Offset = "0x46EF0")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x47AF0", Offset = "0x46EF0")]
		public XmlSchemaDerivationMethod FinalDefault
		{
			[Token(Token = "0x60014AE")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return XmlSchemaDerivationMethod.Empty;
			}
			[Token(Token = "0x60014AF")]
			[Address(RVA = "0x1CA1C0", Offset = "0x1C95C0", VA = "0x101CA1C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the form for elements declared in the target namespace of the schema.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaForm" /> value that indicates if elements from the target namespace are required to be qualified with the namespace prefix. The default is <see cref="F:System.Xml.Schema.XmlSchemaForm.None" />.</returns>
		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x000094E0 File Offset: 0x000076E0
		// (set) Token: 0x060014B1 RID: 5297 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700058A")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x47C30", Offset = "0x47030")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x47C30", Offset = "0x47030")]
		public XmlSchemaForm ElementFormDefault
		{
			[Token(Token = "0x60014B0")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return XmlSchemaForm.None;
			}
			[Token(Token = "0x60014B1")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets or sets the Uniform Resource Identifier (URI) of the schema target namespace.</summary>
		/// <returns>The schema target namespace.</returns>
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700058B")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x47D90", Offset = "0x47190")]
		public string TargetNamespace
		{
			[Token(Token = "0x60014B2")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014B3")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the version of the schema.</summary>
		/// <returns>The version of the schema. The default value is <see langword="String.Empty" />.</returns>
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700058C")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x47E10", Offset = "0x47210")]
		public string Version
		{
			[Token(Token = "0x60014B4")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014B5")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		/// <summary>Gets the collection of included and imported schemas.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of the included and imported schemas.</returns>
		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700058D")]
		public XmlSchemaObjectCollection Includes
		{
			[Token(Token = "0x60014B6")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the collection of schema elements in the schema and is used to add new element types at the <see langword="schema" /> element level.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of schema elements in the schema.</returns>
		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700058E")]
		public XmlSchemaObjectCollection Items
		{
			[Token(Token = "0x60014B7")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x000094F8 File Offset: 0x000076F8
		// (set) Token: 0x060014B9 RID: 5305 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700058F")]
		[XmlIgnore]
		internal bool IsCompiledBySet
		{
			[Token(Token = "0x60014B8")]
			[Address(RVA = "0x3008F0", Offset = "0x2FFCF0", VA = "0x103008F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60014B9")]
			[Address(RVA = "0x39EB10", Offset = "0x39DF10", VA = "0x1039EB10")]
			set
			{
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x00009510 File Offset: 0x00007710
		// (set) Token: 0x060014BB RID: 5307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000590")]
		[XmlIgnore]
		internal bool IsPreprocessed
		{
			[Token(Token = "0x60014BA")]
			[Address(RVA = "0x39EAE0", Offset = "0x39DEE0", VA = "0x1039EAE0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60014BB")]
			[Address(RVA = "0x39EB20", Offset = "0x39DF20", VA = "0x1039EB20")]
			set
			{
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x00009528 File Offset: 0x00007728
		// (set) Token: 0x060014BD RID: 5309 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000591")]
		[XmlIgnore]
		internal bool IsRedefined
		{
			[Token(Token = "0x60014BC")]
			[Address(RVA = "0x390230", Offset = "0x38F630", VA = "0x10390230")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60014BD")]
			[Address(RVA = "0x390430", Offset = "0x38F830", VA = "0x10390430")]
			set
			{
			}
		}

		/// <summary>Gets the post-schema-compilation value for all the attributes in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the attributes in the schema.</returns>
		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000592")]
		[XmlIgnore]
		public XmlSchemaObjectTable Attributes
		{
			[Token(Token = "0x60014BE")]
			[Address(RVA = "0x76CEA0", Offset = "0x76C2A0", VA = "0x1076CEA0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-schema-compilation value of all the global attribute groups in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the global attribute groups in the schema.</returns>
		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000593")]
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			[Token(Token = "0x60014BF")]
			[Address(RVA = "0x76CE50", Offset = "0x76C250", VA = "0x1076CE50")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-schema-compilation value of all schema types in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of all schema types in the schema.</returns>
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000594")]
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			[Token(Token = "0x60014C0")]
			[Address(RVA = "0x76D0C0", Offset = "0x76C4C0", VA = "0x1076D0C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-schema-compilation value for all the elements in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the elements in the schema.</returns>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000595")]
		[XmlIgnore]
		public XmlSchemaObjectTable Elements
		{
			[Token(Token = "0x60014C1")]
			[Address(RVA = "0x76CF50", Offset = "0x76C350", VA = "0x1076CF50")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the string ID.</summary>
		/// <returns>The ID of the string. The default value is <see langword="String.Empty" />.</returns>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014C3 RID: 5315 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000596")]
		[Attribute(Name = "XmlAttributeAttribute", RVA = "0x48710", Offset = "0x47B10")]
		public string Id
		{
			[Token(Token = "0x60014C2")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014C3")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			set
			{
			}
		}

		/// <summary>Gets the post-schema-compilation value of all the groups in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the groups in the schema.</returns>
		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000597")]
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			[Token(Token = "0x60014C4")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the post-schema-compilation value for all notations in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all notations in the schema.</returns>
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060014C5 RID: 5317 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000598")]
		[XmlIgnore]
		public XmlSchemaObjectTable Notations
		{
			[Token(Token = "0x60014C5")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000599")]
		[XmlIgnore]
		internal XmlSchemaObjectTable IdentityConstraints
		{
			[Token(Token = "0x60014C6")]
			[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060014C7 RID: 5319 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014C8 RID: 5320 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700059A")]
		[XmlIgnore]
		internal Uri BaseUri
		{
			[Token(Token = "0x60014C7")]
			[Address(RVA = "0x1C6F00", Offset = "0x1C6300", VA = "0x101C6F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014C8")]
			[Address(RVA = "0x1C85C0", Offset = "0x1C79C0", VA = "0x101C85C0")]
			set
			{
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x00009540 File Offset: 0x00007740
		[Token(Token = "0x1700059B")]
		[XmlIgnore]
		internal int SchemaId
		{
			[Token(Token = "0x60014C9")]
			[Address(RVA = "0x76D050", Offset = "0x76C450", VA = "0x1076D050")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x00009558 File Offset: 0x00007758
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700059C")]
		[XmlIgnore]
		internal bool IsChameleon
		{
			[Token(Token = "0x60014CA")]
			[Address(RVA = "0x1C6740", Offset = "0x1C5B40", VA = "0x101C6740")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60014CB")]
			[Address(RVA = "0x76D110", Offset = "0x76C510", VA = "0x1076D110")]
			set
			{
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700059D")]
		[XmlIgnore]
		internal Hashtable Ids
		{
			[Token(Token = "0x60014CC")]
			[Address(RVA = "0x1AAB30", Offset = "0x1A9F30", VA = "0x101AAB30")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700059E")]
		[XmlIgnore]
		internal XmlDocument Document
		{
			[Token(Token = "0x60014CD")]
			[Address(RVA = "0x76CEF0", Offset = "0x76C2F0", VA = "0x1076CEF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x00009570 File Offset: 0x00007770
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700059F")]
		[XmlIgnore]
		internal int ErrorCount
		{
			[Token(Token = "0x60014CE")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60014CF")]
			[Address(RVA = "0x1DD4C0", Offset = "0x1DC8C0", VA = "0x101DD4C0")]
			set
			{
			}
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014D0")]
		[Address(RVA = "0x76C4B0", Offset = "0x76B8B0", VA = "0x1076C4B0")]
		internal new XmlSchema Clone()
		{
			return null;
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60014D1")]
		[Address(RVA = "0x76C720", Offset = "0x76BB20", VA = "0x1076C720")]
		internal XmlSchema DeepClone()
		{
			return null;
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170005A0")]
		[XmlIgnore]
		internal override string IdAttribute
		{
			[Token(Token = "0x60014D2")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0", Slot = "7")]
			get
			{
				return null;
			}
			[Token(Token = "0x60014D3")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x060014D4 RID: 5332 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014D4")]
		[Address(RVA = "0x39EB30", Offset = "0x39DF30", VA = "0x1039EB30")]
		internal void SetIsCompiled(bool isCompiled)
		{
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014D5")]
		[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70", Slot = "9")]
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014D6")]
		[Address(RVA = "0x76C480", Offset = "0x76B880", VA = "0x1076C480", Slot = "10")]
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005A1")]
		internal ArrayList ImportedSchemas
		{
			[Token(Token = "0x60014D7")]
			[Address(RVA = "0x76D000", Offset = "0x76C400", VA = "0x1076D000")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170005A2")]
		internal ArrayList ImportedNamespaces
		{
			[Token(Token = "0x60014D8")]
			[Address(RVA = "0x76CFA0", Offset = "0x76C3A0", VA = "0x1076CFA0")]
			get
			{
				return null;
			}
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60014D9")]
		[Address(RVA = "0x76C9C0", Offset = "0x76BDC0", VA = "0x1076C9C0")]
		internal void GetExternalSchemasList(IList extList, XmlSchema schema)
		{
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60014DA")]
		[Address(RVA = "0x76CCF0", Offset = "0x76C0F0", VA = "0x1076CCF0")]
		static XmlSchema()
		{
		}

		// Token: 0x04000B74 RID: 2932
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B74")]
		private XmlSchemaForm attributeFormDefault;

		// Token: 0x04000B75 RID: 2933
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B75")]
		private XmlSchemaForm elementFormDefault;

		// Token: 0x04000B76 RID: 2934
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B76")]
		private XmlSchemaDerivationMethod blockDefault;

		// Token: 0x04000B77 RID: 2935
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000B77")]
		private XmlSchemaDerivationMethod finalDefault;

		// Token: 0x04000B78 RID: 2936
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B78")]
		private string targetNs;

		// Token: 0x04000B79 RID: 2937
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B79")]
		private string version;

		// Token: 0x04000B7A RID: 2938
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B7A")]
		private XmlSchemaObjectCollection includes;

		// Token: 0x04000B7B RID: 2939
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B7B")]
		private XmlSchemaObjectCollection items;

		// Token: 0x04000B7C RID: 2940
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B7C")]
		private string id;

		// Token: 0x04000B7D RID: 2941
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000B7D")]
		private XmlAttribute[] moreAttributes;

		// Token: 0x04000B7E RID: 2942
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B7E")]
		private bool isCompiled;

		// Token: 0x04000B7F RID: 2943
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B7F")]
		private bool isCompiledBySet;

		// Token: 0x04000B80 RID: 2944
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B80")]
		private bool isPreprocessed;

		// Token: 0x04000B81 RID: 2945
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B81")]
		private bool isRedefined;

		// Token: 0x04000B82 RID: 2946
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000B82")]
		private int errorCount;

		// Token: 0x04000B83 RID: 2947
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B83")]
		private XmlSchemaObjectTable attributes;

		// Token: 0x04000B84 RID: 2948
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000B84")]
		private XmlSchemaObjectTable attributeGroups;

		// Token: 0x04000B85 RID: 2949
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B85")]
		private XmlSchemaObjectTable elements;

		// Token: 0x04000B86 RID: 2950
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000B86")]
		private XmlSchemaObjectTable types;

		// Token: 0x04000B87 RID: 2951
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000B87")]
		private XmlSchemaObjectTable groups;

		// Token: 0x04000B88 RID: 2952
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000B88")]
		private XmlSchemaObjectTable notations;

		// Token: 0x04000B89 RID: 2953
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000B89")]
		private XmlSchemaObjectTable identityConstraints;

		// Token: 0x04000B8A RID: 2954
		[Token(Token = "0x4000B8A")]
		private static int globalIdCounter;

		// Token: 0x04000B8B RID: 2955
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000B8B")]
		private ArrayList importedSchemas;

		// Token: 0x04000B8C RID: 2956
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000B8C")]
		private ArrayList importedNamespaces;

		// Token: 0x04000B8D RID: 2957
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000B8D")]
		private int schemaId;

		// Token: 0x04000B8E RID: 2958
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000B8E")]
		private Uri baseUri;

		// Token: 0x04000B8F RID: 2959
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000B8F")]
		private bool isChameleon;

		// Token: 0x04000B90 RID: 2960
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000B90")]
		private Hashtable ids;

		// Token: 0x04000B91 RID: 2961
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000B91")]
		private XmlDocument document;
	}
}
