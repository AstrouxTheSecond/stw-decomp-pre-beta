using System;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using Cpp2IlInjected;

namespace System.Data.SqlTypes
{
	/// <summary>Represents XML data stored in or retrieved from a server.</summary>
	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x20000B2")]
	[Attribute(Name = "XmlSchemaProviderAttribute", RVA = "0x42D60", Offset = "0x42160")]
	[Serializable]
	public sealed class SqlXml : INullable, IXmlSerializable
	{
		/// <summary>Creates a new <see cref="T:System.Data.SqlTypes.SqlXml" /> instance.</summary>
		// Token: 0x06000A0F RID: 2575 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A0F")]
		[Address(RVA = "0x250D20", Offset = "0x250120", VA = "0x10250D20")]
		public SqlXml()
		{
		}

		/// <summary>Gets the value of the XML content of this <see cref="T:System.Data.SqlTypes.SqlXml" /> as a <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <returns>A <see cref="T:System.Xml.XmlReader" />-derived instance that contains the XML content. The actual type may vary (for example, the return value might be <see cref="T:System.Xml.XmlTextReader" />) depending on how the information is represented internally, on the server.</returns>
		/// <exception cref="T:System.Data.SqlTypes.SqlNullValueException">Attempt was made to access this property on a null instance of <see cref="T:System.Data.SqlTypes.SqlXml" />.</exception>
		// Token: 0x06000A10 RID: 2576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A10")]
		[Address(RVA = "0x2504B0", Offset = "0x24F8B0", VA = "0x102504B0")]
		public XmlReader CreateReader()
		{
			return null;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0x250700", Offset = "0x24FB00", VA = "0x10250700")]
		internal static XmlReader CreateSqlXmlReader(Stream stream, bool closeInput = false, bool throwTargetInvocationExceptions = false)
		{
			return null;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A12")]
		[Address(RVA = "0x250640", Offset = "0x24FA40", VA = "0x10250640")]
		private static Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> CreateSqlReaderDelegate()
		{
			return null;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000166")]
		private static MethodInfo CreateSqlReaderMethodInfo
		{
			[Token(Token = "0x6000A13")]
			[Address(RVA = "0x250D50", Offset = "0x250150", VA = "0x10250D50")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates whether this instance represents a null <see cref="T:System.Data.SqlTypes.SqlXml" /> value.</summary>
		/// <returns>
		///   <see langword="true" /> if <see langword="Value" /> is null. Otherwise, <see langword="false" />.</returns>
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x000066EC File Offset: 0x000048EC
		[Token(Token = "0x17000167")]
		public bool IsNull
		{
			[Token(Token = "0x6000A14")]
			[Address(RVA = "0x250E50", Offset = "0x250250", VA = "0x10250E50", Slot = "4")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A15")]
		[Address(RVA = "0x250910", Offset = "0x24FD10", VA = "0x10250910")]
		private void SetNull()
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.GetSchema" />.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchema" /> that describes the XML representation of the object that is produced by the <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" /> method and consumed by the <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" /> method.</returns>
		// Token: 0x06000A16 RID: 2582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A16")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.ReadXml(System.Xml.XmlReader)" />.</summary>
		/// <param name="r">An XmlReader.</param>
		// Token: 0x06000A17 RID: 2583 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A17")]
		[Address(RVA = "0x250930", Offset = "0x24FD30", VA = "0x10250930", Slot = "6")]
		void IXmlSerializable.ReadXml(XmlReader r)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Xml.Serialization.IXmlSerializable.WriteXml(System.Xml.XmlWriter)" />.</summary>
		/// <param name="writer">An XmlWriter</param>
		// Token: 0x06000A18 RID: 2584 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000A18")]
		[Address(RVA = "0x250AB0", Offset = "0x24FEB0", VA = "0x10250AB0", Slot = "7")]
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
		}

		/// <summary>Returns the XML Schema definition language (XSD) of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</summary>
		/// <param name="schemaSet">An <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</param>
		/// <returns>A string that indicates the XSD of the specified <see cref="T:System.Xml.Schema.XmlSchemaSet" />.</returns>
		// Token: 0x06000A19 RID: 2585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A19")]
		[Address(RVA = "0x2508C0", Offset = "0x24FCC0", VA = "0x102508C0")]
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A1A")]
		[Address(RVA = "0x250BC0", Offset = "0x24FFC0", VA = "0x10250BC0")]
		static SqlXml()
		{
		}

		// Token: 0x040003F1 RID: 1009
		[Token(Token = "0x40003F1")]
		private static readonly Func<Stream, XmlReaderSettings, XmlParserContext, XmlReader> s_sqlReaderDelegate;

		// Token: 0x040003F2 RID: 1010
		[Token(Token = "0x40003F2")]
		private static readonly XmlReaderSettings s_defaultXmlReaderSettings;

		// Token: 0x040003F3 RID: 1011
		[Token(Token = "0x40003F3")]
		private static readonly XmlReaderSettings s_defaultXmlReaderSettingsCloseInput;

		// Token: 0x040003F4 RID: 1012
		[Token(Token = "0x40003F4")]
		private static MethodInfo s_createSqlReaderMethodInfo;

		// Token: 0x040003F5 RID: 1013
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003F5")]
		private MethodInfo _createSqlReaderMethodInfo;

		// Token: 0x040003F6 RID: 1014
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003F6")]
		private bool _fNotNull;

		// Token: 0x040003F7 RID: 1015
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003F7")]
		private Stream _stream;

		// Token: 0x040003F8 RID: 1016
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003F8")]
		private bool _firstCreateReader;
	}
}
