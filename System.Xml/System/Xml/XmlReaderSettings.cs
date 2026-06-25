using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Specifies a set of features to support on the <see cref="T:System.Xml.XmlReader" /> object created by the <see cref="Overload:System.Xml.XmlReader.Create" /> method. </summary>
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x200006A")]
	public sealed class XmlReaderSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlReaderSettings" /> class.</summary>
		// Token: 0x0600040A RID: 1034 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x1F1E10", Offset = "0x1F1210", VA = "0x101F1E10")]
		public XmlReaderSettings()
		{
		}

		/// <summary>Gets or sets whether asynchronous <see cref="T:System.Xml.XmlReader" /> methods can be used on a particular <see cref="T:System.Xml.XmlReader" /> instance.</summary>
		/// <returns>
		///     <see langword="true" /> if asynchronous methods can be used; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x000035E8 File Offset: 0x000017E8
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F3")]
		public bool Async
		{
			[Token(Token = "0x600040B")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600040C")]
			[Address(RVA = "0x1F1FB0", Offset = "0x1F13B0", VA = "0x101F1FB0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.XmlNameTable" /> used for atomized string comparisons.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNameTable" /> that stores all the atomized strings used by all <see cref="T:System.Xml.XmlReader" /> instances created using this <see cref="T:System.Xml.XmlReaderSettings" /> object.The default is <see langword="null" />. The created <see cref="T:System.Xml.XmlReader" /> instance will use a new empty <see cref="T:System.Xml.NameTable" /> if this value is <see langword="null" />.</returns>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F4")]
		public XmlNameTable NameTable
		{
			[Token(Token = "0x600040D")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600040E")]
			[Address(RVA = "0x1F23B0", Offset = "0x1F17B0", VA = "0x101F23B0")]
			set
			{
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x00003600 File Offset: 0x00001800
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F5")]
		internal bool IsXmlResolverSet
		{
			[Token(Token = "0x600040F")]
			[Address(RVA = "0x1F1F30", Offset = "0x1F1330", VA = "0x101F1F30")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000410")]
			[Address(RVA = "0x1F2220", Offset = "0x1F1620", VA = "0x101F2220")]
			[CompilerGenerated]
			set
			{
			}
		}

		/// <summary>Sets the <see cref="T:System.Xml.XmlResolver" /> used to access external documents.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlResolver" /> used to access external documents. If set to <see langword="null" />, an <see cref="T:System.Xml.XmlException" /> is thrown when the <see cref="T:System.Xml.XmlReader" /> tries to access an external resource. The default is a new <see cref="T:System.Xml.XmlUrlResolver" /> with no credentials.  Starting with the .NET Framework 4.5.2, this setting has a default value of <see langword="null" />.</returns>
		// Token: 0x170000F6 RID: 246
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F6")]
		public XmlResolver XmlResolver
		{
			[Token(Token = "0x6000411")]
			[Address(RVA = "0x1F2520", Offset = "0x1F1920", VA = "0x101F2520")]
			set
			{
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000412")]
		[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
		internal XmlResolver GetXmlResolver()
		{
			return null;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000413")]
		[Address(RVA = "0x1F1C60", Offset = "0x1F1060", VA = "0x101F1C60")]
		internal XmlResolver GetXmlResolver_CheckConfig()
		{
			return null;
		}

		/// <summary>Gets or sets line number offset of the <see cref="T:System.Xml.XmlReader" /> object.</summary>
		/// <returns>The line number offset. The default is 0.</returns>
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00003618 File Offset: 0x00001818
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F7")]
		public int LineNumberOffset
		{
			[Token(Token = "0x6000414")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000415")]
			[Address(RVA = "0x1F2230", Offset = "0x1F1630", VA = "0x101F2230")]
			set
			{
			}
		}

		/// <summary>Gets or sets line position offset of the <see cref="T:System.Xml.XmlReader" /> object.</summary>
		/// <returns>The line position offset. The default is 0.</returns>
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00003630 File Offset: 0x00001830
		// (set) Token: 0x06000417 RID: 1047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F8")]
		public int LinePositionOffset
		{
			[Token(Token = "0x6000416")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000417")]
			[Address(RVA = "0x1F2270", Offset = "0x1F1670", VA = "0x101F2270")]
			set
			{
			}
		}

		/// <summary>Gets or sets the level of conformance which the <see cref="T:System.Xml.XmlReader" /> will comply.</summary>
		/// <returns>One of the enumeration values that specifies the level of conformance that the XML reader will enforce. The default is <see cref="F:System.Xml.ConformanceLevel.Document" />.</returns>
		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x00003648 File Offset: 0x00001848
		// (set) Token: 0x06000419 RID: 1049 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F9")]
		public ConformanceLevel ConformanceLevel
		{
			[Token(Token = "0x6000418")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return ConformanceLevel.Auto;
			}
			[Token(Token = "0x6000419")]
			[Address(RVA = "0x1F2080", Offset = "0x1F1480", VA = "0x101F2080")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether to do character checking.</summary>
		/// <returns>
		///     <see langword="true" /> to do character checking; otherwise <see langword="false" />. The default is <see langword="true" />.If the <see cref="T:System.Xml.XmlReader" /> is processing text data, it always checks that the XML names and text content are valid, regardless of the property setting. Setting <see cref="P:System.Xml.XmlReaderSettings.CheckCharacters" /> to <see langword="false" /> turns off character checking for character entity references.</returns>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00003660 File Offset: 0x00001860
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FA")]
		public bool CheckCharacters
		{
			[Token(Token = "0x600041A")]
			[Address(RVA = "0x1F1EE0", Offset = "0x1F12E0", VA = "0x101F1EE0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600041B")]
			[Address(RVA = "0x1F2000", Offset = "0x1F1400", VA = "0x101F2000")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating the maximum allowable number of characters in an XML document. A zero (0) value means no limits on the size of the XML document. A non-zero value specifies the maximum size, in characters.</summary>
		/// <returns>The maximum allowable number of characters in an XML document. The default is 0.</returns>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00003678 File Offset: 0x00001878
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FB")]
		public long MaxCharactersInDocument
		{
			[Token(Token = "0x600041C")]
			[Address(RVA = "0x1F1F50", Offset = "0x1F1350", VA = "0x101F1F50")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600041D")]
			[Address(RVA = "0x1F2330", Offset = "0x1F1730", VA = "0x101F2330")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating the maximum allowable number of characters in a document that result from expanding entities.</summary>
		/// <returns>The maximum allowable number of characters from expanded entities. The default is 0.</returns>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00003690 File Offset: 0x00001890
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FC")]
		public long MaxCharactersFromEntities
		{
			[Token(Token = "0x600041E")]
			[Address(RVA = "0x1F1F40", Offset = "0x1F1340", VA = "0x101F1F40")]
			get
			{
				return 0L;
			}
			[Token(Token = "0x600041F")]
			[Address(RVA = "0x1F22B0", Offset = "0x1F16B0", VA = "0x101F22B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether to ignore insignificant white space.</summary>
		/// <returns>
		///     <see langword="true" /> to ignore white space; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x000036A8 File Offset: 0x000018A8
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FD")]
		public bool IgnoreWhitespace
		{
			[Token(Token = "0x6000420")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000421")]
			[Address(RVA = "0x1F21E0", Offset = "0x1F15E0", VA = "0x101F21E0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether to ignore processing instructions.</summary>
		/// <returns>
		///     <see langword="true" /> to ignore processing instructions; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x000036C0 File Offset: 0x000018C0
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FE")]
		public bool IgnoreProcessingInstructions
		{
			[Token(Token = "0x6000422")]
			[Address(RVA = "0x1EF4C0", Offset = "0x1EE8C0", VA = "0x101EF4C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000423")]
			[Address(RVA = "0x1F21A0", Offset = "0x1F15A0", VA = "0x101F21A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether to ignore comments.</summary>
		/// <returns>
		///     <see langword="true" /> to ignore comments; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x000036D8 File Offset: 0x000018D8
		// (set) Token: 0x06000425 RID: 1061 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FF")]
		public bool IgnoreComments
		{
			[Token(Token = "0x6000424")]
			[Address(RVA = "0x1F1F10", Offset = "0x1F1310", VA = "0x101F1F10")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000425")]
			[Address(RVA = "0x1F2160", Offset = "0x1F1560", VA = "0x101F2160")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value that determines the processing of DTDs.</summary>
		/// <returns>One of the enumeration values that determines the processing of DTDs. The default is <see cref="F:System.Xml.DtdProcessing.Prohibit" />.</returns>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x000036F0 File Offset: 0x000018F0
		// (set) Token: 0x06000427 RID: 1063 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000100")]
		public DtdProcessing DtdProcessing
		{
			[Token(Token = "0x6000426")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return DtdProcessing.Prohibit;
			}
			[Token(Token = "0x6000427")]
			[Address(RVA = "0x1F20F0", Offset = "0x1F14F0", VA = "0x101F20F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether the underlying stream or <see cref="T:System.IO.TextReader" /> should be closed when the reader is closed.</summary>
		/// <returns>
		///     <see langword="true" /> to close the underlying stream or <see cref="T:System.IO.TextReader" /> when the reader is closed; otherwise <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00003708 File Offset: 0x00001908
		// (set) Token: 0x06000429 RID: 1065 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000101")]
		public bool CloseInput
		{
			[Token(Token = "0x6000428")]
			[Address(RVA = "0x1F1EF0", Offset = "0x1F12F0", VA = "0x101F1EF0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000429")]
			[Address(RVA = "0x1F2040", Offset = "0x1F1440", VA = "0x101F2040")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Xml.XmlReader" /> will perform validation or type assignment when reading.</summary>
		/// <returns>One of the <see cref="T:System.Xml.ValidationType" /> values that indicates whether XmlReader will perform validation or type assignment when reading. The default is <see langword="ValidationType.None" />.</returns>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00003720 File Offset: 0x00001920
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000102")]
		public ValidationType ValidationType
		{
			[Token(Token = "0x600042A")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			get
			{
				return ValidationType.None;
			}
			[Token(Token = "0x600042B")]
			[Address(RVA = "0x1F24B0", Offset = "0x1F18B0", VA = "0x101F24B0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a value indicating the schema validation settings. This setting applies to <see cref="T:System.Xml.XmlReader" /> objects that validate schemas (<see cref="P:System.Xml.XmlReaderSettings.ValidationType" /> property set to <see langword="ValidationType.Schema" />).</summary>
		/// <returns>A bitwise combination of enumeration values that specify validation options. <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ProcessIdentityConstraints" /> and <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.AllowXmlAttributes" /> are enabled by default. <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ProcessInlineSchema" />, <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ProcessSchemaLocation" />, and <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ReportValidationWarnings" /> are disabled by default.</returns>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00003738 File Offset: 0x00001938
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000103")]
		public XmlSchemaValidationFlags ValidationFlags
		{
			[Token(Token = "0x600042C")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return XmlSchemaValidationFlags.None;
			}
			[Token(Token = "0x600042D")]
			[Address(RVA = "0x1F2440", Offset = "0x1F1840", VA = "0x101F2440")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> to use when performing schema validation.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSet" /> to use when performing schema validation. The default is an empty <see cref="T:System.Xml.Schema.XmlSchemaSet" /> object.</returns>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000104")]
		public XmlSchemaSet Schemas
		{
			[Token(Token = "0x600042E")]
			[Address(RVA = "0x1F1F60", Offset = "0x1F1360", VA = "0x101F1F60")]
			get
			{
				return null;
			}
			[Token(Token = "0x600042F")]
			[Address(RVA = "0x1F2400", Offset = "0x1F1800", VA = "0x101F2400")]
			set
			{
			}
		}

		/// <summary>Creates a copy of the <see cref="T:System.Xml.XmlReaderSettings" /> instance.</summary>
		/// <returns>The cloned <see cref="T:System.Xml.XmlReaderSettings" /> object.</returns>
		// Token: 0x06000430 RID: 1072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000430")]
		[Address(RVA = "0x1F17D0", Offset = "0x1F0BD0", VA = "0x101F17D0")]
		public XmlReaderSettings Clone()
		{
			return null;
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000431")]
		[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
		internal ValidationEventHandler GetEventHandler()
		{
			return null;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x1F18C0", Offset = "0x1F0CC0", VA = "0x101F18C0")]
		internal XmlReader CreateReader(Stream input, Uri baseUri, string baseUriString, XmlParserContext inputContext)
		{
			return null;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x1F19F0", Offset = "0x1F0DF0", VA = "0x101F19F0")]
		internal XmlReader CreateReader(TextReader input, string baseUriString, XmlParserContext inputContext)
		{
			return null;
		}

		// Token: 0x17000105 RID: 261
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000105")]
		internal bool ReadOnly
		{
			[Token(Token = "0x6000434")]
			[Address(RVA = "0x1F23F0", Offset = "0x1F17F0", VA = "0x101F23F0")]
			set
			{
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000435")]
		[Address(RVA = "0x1F1740", Offset = "0x1F0B40", VA = "0x101F1740")]
		private void CheckReadOnly(string propertyName)
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000436")]
		[Address(RVA = "0x1F1D50", Offset = "0x1F1150", VA = "0x101F1D50")]
		private void Initialize()
		{
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000437")]
		[Address(RVA = "0x1F1C90", Offset = "0x1F1090", VA = "0x101F1C90")]
		private void Initialize(XmlResolver resolver)
		{
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000438")]
		[Address(RVA = "0x1F1820", Offset = "0x1F0C20", VA = "0x101F1820")]
		private static XmlResolver CreateDefaultResolver()
		{
			return null;
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000439")]
		[Address(RVA = "0x1F1640", Offset = "0x1F0A40", VA = "0x101F1640")]
		internal XmlReader AddValidation(XmlReader reader)
		{
			return null;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600043A")]
		[Address(RVA = "0x1F1860", Offset = "0x1F0C60", VA = "0x101F1860")]
		private XmlValidatingReaderImpl CreateDtdValidatingReader(XmlReader baseReader)
		{
			return null;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x600043B")]
		[Address(RVA = "0x1F1B60", Offset = "0x1F0F60", VA = "0x101F1B60")]
		internal static bool EnableLegacyXmlSettings()
		{
			return default(bool);
		}

		// Token: 0x04000268 RID: 616
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000268")]
		private bool useAsync;

		// Token: 0x04000269 RID: 617
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000269")]
		private XmlNameTable nameTable;

		// Token: 0x0400026A RID: 618
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400026A")]
		private XmlResolver xmlResolver;

		// Token: 0x0400026B RID: 619
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400026B")]
		private int lineNumberOffset;

		// Token: 0x0400026C RID: 620
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400026C")]
		private int linePositionOffset;

		// Token: 0x0400026D RID: 621
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400026D")]
		private ConformanceLevel conformanceLevel;

		// Token: 0x0400026E RID: 622
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400026E")]
		private bool checkCharacters;

		// Token: 0x0400026F RID: 623
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400026F")]
		private long maxCharactersInDocument;

		// Token: 0x04000270 RID: 624
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000270")]
		private long maxCharactersFromEntities;

		// Token: 0x04000271 RID: 625
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000271")]
		private bool ignoreWhitespace;

		// Token: 0x04000272 RID: 626
		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x4000272")]
		private bool ignorePIs;

		// Token: 0x04000273 RID: 627
		[FieldOffset(Offset = "0x3A")]
		[Token(Token = "0x4000273")]
		private bool ignoreComments;

		// Token: 0x04000274 RID: 628
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000274")]
		private DtdProcessing dtdProcessing;

		// Token: 0x04000275 RID: 629
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000275")]
		private ValidationType validationType;

		// Token: 0x04000276 RID: 630
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000276")]
		private XmlSchemaValidationFlags validationFlags;

		// Token: 0x04000277 RID: 631
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000277")]
		private XmlSchemaSet schemas;

		// Token: 0x04000278 RID: 632
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000278")]
		private ValidationEventHandler valEventHandler;

		// Token: 0x04000279 RID: 633
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000279")]
		private bool closeInput;

		// Token: 0x0400027A RID: 634
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x400027A")]
		private bool isReadOnly;

		// Token: 0x0400027B RID: 635
		[FieldOffset(Offset = "0x52")]
		[Token(Token = "0x400027B")]
		[CompilerGenerated]
		private bool <IsXmlResolverSet>k__BackingField;

		// Token: 0x0400027C RID: 636
		[Token(Token = "0x400027C")]
		private static bool? s_enableLegacyXmlSettings;
	}
}
