using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	/// <summary>Represents a writer that provides a fast, non-cached, forward-only way of generating streams or files containing XML data that conforms to the W3C Extensible Markup Language (XML) 1.0 and the Namespaces in XML recommendations. Starting with the .NET Framework 2.0, we recommend that you use the <see cref="T:System.Xml.XmlWriter" /> class instead.</summary>
	// Token: 0x0200007E RID: 126
	[Token(Token = "0x200007E")]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x4460", Offset = "0x3860")]
	public class XmlTextWriter : XmlWriter
	{
		// Token: 0x060005E1 RID: 1505 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x67C880", Offset = "0x67BC80", VA = "0x1067C880")]
		internal XmlTextWriter()
		{
		}

		/// <summary>Creates an instance of the <see langword="XmlTextWriter" /> class using the specified stream and encoding.</summary>
		/// <param name="w">The stream to which you want to write. </param>
		/// <param name="encoding">The encoding to generate. If encoding is <see langword="null" /> it writes out the stream as UTF-8 and omits the encoding attribute from the <see langword="ProcessingInstruction" />. </param>
		/// <exception cref="T:System.ArgumentException">The encoding is not supported or the stream cannot be written to. </exception>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="w" /> is <see langword="null" />. </exception>
		// Token: 0x060005E2 RID: 1506 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x67C7E0", Offset = "0x67BBE0", VA = "0x1067C7E0")]
		public XmlTextWriter(Stream w, Encoding encoding)
		{
		}

		/// <summary>Creates an instance of the <see cref="T:System.Xml.XmlTextWriter" /> class using the specified file.</summary>
		/// <param name="filename">The filename to write to. If the file exists, it truncates it and overwrites it with the new content. </param>
		/// <param name="encoding">The encoding to generate. If encoding is <see langword="null" /> it writes the file out as UTF-8, and omits the encoding attribute from the <see langword="ProcessingInstruction" />. </param>
		/// <exception cref="T:System.ArgumentException">The encoding is not supported; the filename is empty, contains only white space, or contains one or more invalid characters. </exception>
		/// <exception cref="T:System.UnauthorizedAccessException">Access is denied. </exception>
		/// <exception cref="T:System.ArgumentNullException">The filename is <see langword="null" />. </exception>
		/// <exception cref="T:System.IO.DirectoryNotFoundException">The directory to write to is not found. </exception>
		/// <exception cref="T:System.IO.IOException">The filename includes an incorrect or invalid syntax for file name, directory name, or volume label syntax. </exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have the required permission. </exception>
		// Token: 0x060005E3 RID: 1507 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x67C700", Offset = "0x67BB00", VA = "0x1067C700")]
		public XmlTextWriter(string filename, Encoding encoding)
		{
		}

		/// <summary>Creates an instance of the <see langword="XmlTextWriter" /> class using the specified <see cref="T:System.IO.TextWriter" />.</summary>
		/// <param name="w">The <see langword="TextWriter" /> to write to. It is assumed that the <see langword="TextWriter" /> is already set to the correct encoding. </param>
		// Token: 0x060005E4 RID: 1508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x67C670", Offset = "0x67BA70", VA = "0x1067C670")]
		public XmlTextWriter(TextWriter w)
		{
		}

		/// <summary>Gets the underlying stream object.</summary>
		/// <returns>The stream to which the <see langword="XmlTextWriter" /> is writing or <see langword="null" /> if the <see langword="XmlTextWriter" /> was constructed using a <see cref="T:System.IO.TextWriter" /> that does not inherit from the <see cref="T:System.IO.StreamWriter" /> class.</returns>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700017D")]
		public Stream BaseStream
		{
			[Token(Token = "0x60005E5")]
			[Address(RVA = "0x67C9D0", Offset = "0x67BDD0", VA = "0x1067C9D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a value indicating whether to do namespace support.</summary>
		/// <returns>
		///     <see langword="true" /> to support namespaces; otherwise, <see langword="false" />.The default is <see langword="true" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">You can only change this property when in the <see langword="WriteState.Start" /> state. </exception>
		// Token: 0x1700017E RID: 382
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700017E")]
		public bool Namespaces
		{
			[Token(Token = "0x60005E6")]
			[Address(RVA = "0x67CAD0", Offset = "0x67BED0", VA = "0x1067CAD0")]
			set
			{
			}
		}

		/// <summary>Indicates how the output is formatted.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Formatting" /> values. The default is <see langword="Formatting.None" /> (no special formatting).</returns>
		// Token: 0x1700017F RID: 383
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700017F")]
		public Formatting Formatting
		{
			[Token(Token = "0x60005E7")]
			[Address(RVA = "0x67CAB0", Offset = "0x67BEB0", VA = "0x1067CAB0")]
			set
			{
			}
		}

		/// <summary>Gets or sets which character to use to quote attribute values.</summary>
		/// <returns>The character to use to quote attribute values. This must be a single quote (&amp;#39;) or a double quote (&amp;#34;). The default is a double quote.</returns>
		/// <exception cref="T:System.ArgumentException">Setting this property to something other than either a single or double quote. </exception>
		// Token: 0x17000180 RID: 384
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000180")]
		public char QuoteChar
		{
			[Token(Token = "0x60005E8")]
			[Address(RVA = "0x67CB40", Offset = "0x67BF40", VA = "0x1067CB40")]
			set
			{
			}
		}

		/// <summary>Writes the XML declaration with the version "1.0".</summary>
		/// <exception cref="T:System.InvalidOperationException">This is not the first write method called after the constructor. </exception>
		// Token: 0x060005E9 RID: 1513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x67B6B0", Offset = "0x67AAB0", VA = "0x1067B6B0", Slot = "5")]
		public override void WriteStartDocument()
		{
		}

		/// <summary>Writes the XML declaration with the version "1.0" and the standalone attribute.</summary>
		/// <param name="standalone">If <see langword="true" />, it writes "standalone=yes"; if <see langword="false" />, it writes "standalone=no". </param>
		/// <exception cref="T:System.InvalidOperationException">This is not the first write method called after the constructor. </exception>
		// Token: 0x060005EA RID: 1514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x67B680", Offset = "0x67AA80", VA = "0x1067B680", Slot = "6")]
		public override void WriteStartDocument(bool standalone)
		{
		}

		/// <summary>Closes any open elements or attributes and puts the writer back in the Start state.</summary>
		/// <exception cref="T:System.ArgumentException">The XML document is invalid. </exception>
		// Token: 0x060005EB RID: 1515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x67A6A0", Offset = "0x679AA0", VA = "0x1067A6A0", Slot = "7")]
		public override void WriteEndDocument()
		{
		}

		/// <summary>Writes the DOCTYPE declaration with the specified name and optional attributes.</summary>
		/// <param name="name">The name of the DOCTYPE. This must be non-empty. </param>
		/// <param name="pubid">If non-null it also writes PUBLIC "pubid" "sysid" where <paramref name="pubid" /> and <paramref name="sysid" /> are replaced with the value of the given arguments. </param>
		/// <param name="sysid">If <paramref name="pubid" /> is null and <paramref name="sysid" /> is non-null it writes SYSTEM "sysid" where <paramref name="sysid" /> is replaced with the value of this argument. </param>
		/// <param name="subset">If non-null it writes [subset] where subset is replaced with the value of this argument. </param>
		/// <exception cref="T:System.InvalidOperationException">This method was called outside the prolog (after the root element). </exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="name" /> is <see langword="null" /> or <see langword="String.Empty" />-or- the value for <paramref name="name" /> would result in invalid XML. </exception>
		// Token: 0x060005EC RID: 1516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x67A230", Offset = "0x679630", VA = "0x1067A230", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		/// <summary>Writes the specified start tag and associates it with the given namespace and prefix.</summary>
		/// <param name="prefix">The namespace prefix of the element. </param>
		/// <param name="localName">The local name of the element. </param>
		/// <param name="ns">The namespace URI to associate with the element. If this namespace is already in scope and has an associated prefix then the writer automatically writes that prefix also. </param>
		/// <exception cref="T:System.InvalidOperationException">The writer is closed. </exception>
		// Token: 0x060005ED RID: 1517 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x67B6D0", Offset = "0x67AAD0", VA = "0x1067B6D0", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		/// <summary>Closes one element and pops the corresponding namespace scope.</summary>
		// Token: 0x060005EE RID: 1518 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x67A800", Offset = "0x679C00", VA = "0x1067A800", Slot = "10")]
		public override void WriteEndElement()
		{
		}

		/// <summary>Closes one element and pops the corresponding namespace scope.</summary>
		// Token: 0x060005EF RID: 1519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EF")]
		[Address(RVA = "0x67AC90", Offset = "0x67A090", VA = "0x1067AC90", Slot = "11")]
		public override void WriteFullEndElement()
		{
		}

		/// <summary>Writes the start of an attribute.</summary>
		/// <param name="prefix">
		///       <see langword="Namespace" /> prefix of the attribute. </param>
		/// <param name="localName">
		///       <see langword="LocalName" /> of the attribute. </param>
		/// <param name="ns">
		///       <see langword="NamespaceURI" /> of the attribute </param>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="localName" /> is either <see langword="null" /> or <see langword="String.Empty" />. </exception>
		// Token: 0x060005F0 RID: 1520 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F0")]
		[Address(RVA = "0x67B040", Offset = "0x67A440", VA = "0x1067B040", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		/// <summary>Closes the previous <see cref="M:System.Xml.XmlTextWriter.WriteStartAttribute(System.String,System.String,System.String)" /> call.</summary>
		// Token: 0x060005F1 RID: 1521 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x67A5D0", Offset = "0x6799D0", VA = "0x1067A5D0", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		/// <summary>Writes out a &lt;![CDATA[...]]&gt; block containing the specified text.</summary>
		/// <param name="text">Text to place inside the CDATA block. </param>
		/// <exception cref="T:System.ArgumentException">The text would result in a non-well formed XML document. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.XmlTextWriter.WriteState" /> is <see langword="Closed" />. </exception>
		// Token: 0x060005F2 RID: 1522 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F2")]
		[Address(RVA = "0x679CD0", Offset = "0x6790D0", VA = "0x10679CD0", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		/// <summary>Writes out a comment &lt;!--...--&gt; containing the specified text.</summary>
		/// <param name="text">Text to place inside the comment. </param>
		/// <exception cref="T:System.ArgumentException">The text would result in a non-well formed XML document </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.XmlTextWriter.WriteState" /> is <see langword="Closed" />. </exception>
		// Token: 0x060005F3 RID: 1523 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F3")]
		[Address(RVA = "0x67A070", Offset = "0x679470", VA = "0x1067A070", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		/// <summary>Writes out a processing instruction with a space between the name and text as follows: &lt;?name text?&gt;.</summary>
		/// <param name="name">Name of the processing instruction. </param>
		/// <param name="text">Text to include in the processing instruction. </param>
		/// <exception cref="T:System.ArgumentException">The text would result in a non-well formed XML document.
		///         <paramref name="name" /> is either <see langword="null" /> or <see langword="String.Empty" />.This method is being used to create an XML declaration after <see cref="M:System.Xml.XmlTextWriter.WriteStartDocument" /> has already been called. </exception>
		// Token: 0x060005F4 RID: 1524 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F4")]
		[Address(RVA = "0x67ACB0", Offset = "0x67A0B0", VA = "0x1067ACB0", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		/// <summary>Writes out an entity reference as <see langword="&amp;name;" />.</summary>
		/// <param name="name">Name of the entity reference. </param>
		/// <exception cref="T:System.ArgumentException">The text would result in a non-well formed XML document or <paramref name="name" /> is either <see langword="null" /> or <see langword="String.Empty" />. </exception>
		// Token: 0x060005F5 RID: 1525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F5")]
		[Address(RVA = "0x67AB90", Offset = "0x679F90", VA = "0x1067AB90", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		/// <summary>Forces the generation of a character entity for the specified Unicode character value.</summary>
		/// <param name="ch">Unicode character for which to generate a character entity. </param>
		/// <exception cref="T:System.ArgumentException">The character is in the surrogate pair character range, <see langword="0xd800" /> - <see langword="0xdfff" />; or the text would result in a non-well formed XML document. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.XmlTextWriter.WriteState" /> is <see langword="Closed" />. </exception>
		// Token: 0x060005F6 RID: 1526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F6")]
		[Address(RVA = "0x679E70", Offset = "0x679270", VA = "0x10679E70", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		/// <summary>Writes out the given white space.</summary>
		/// <param name="ws">The string of white space characters. </param>
		/// <exception cref="T:System.ArgumentException">The string contains non-white space characters. </exception>
		// Token: 0x060005F7 RID: 1527 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0x67BD10", Offset = "0x67B110", VA = "0x1067BD10", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		/// <summary>Writes the given text content.</summary>
		/// <param name="text">Text to write. </param>
		/// <exception cref="T:System.ArgumentException">The text string contains an invalid surrogate pair. </exception>
		// Token: 0x060005F8 RID: 1528 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F8")]
		[Address(RVA = "0x67BB20", Offset = "0x67AF20", VA = "0x1067BB20", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		/// <summary>Generates and writes the surrogate character entity for the surrogate character pair.</summary>
		/// <param name="lowChar">The low surrogate. This must be a value between <see langword="0xDC00" /> and <see langword="0xDFFF" />. </param>
		/// <param name="highChar">The high surrogate. This must be a value between <see langword="0xD800" /> and <see langword="0xDBFF" />. </param>
		/// <exception cref="T:System.Exception">An invalid surrogate character pair was passed. </exception>
		// Token: 0x060005F9 RID: 1529 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F9")]
		[Address(RVA = "0x67BC20", Offset = "0x67B020", VA = "0x1067BC20", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		/// <summary>Writes text one buffer at a time.</summary>
		/// <param name="buffer">Character array containing the text to write. </param>
		/// <param name="index">The position in the buffer indicating the start of the text to write. </param>
		/// <param name="count">The number of characters to write. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="buffer" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> or <paramref name="count" /> is less than zero. -or-The buffer length minus <paramref name="index" /> is less than <paramref name="count" />; the call results in surrogate pair characters being split or an invalid surrogate pair being written.</exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.XmlTextWriter.WriteState" /> is Closed. </exception>
		// Token: 0x060005FA RID: 1530 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FA")]
		[Address(RVA = "0x679F70", Offset = "0x679370", VA = "0x10679F70", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		/// <summary>Writes raw markup manually from a character buffer.</summary>
		/// <param name="buffer">Character array containing the text to write. </param>
		/// <param name="index">The position within the buffer indicating the start of the text to write. </param>
		/// <param name="count">The number of characters to write. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="buffer" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> or <paramref name="count" /> is less than zero.-or-The buffer length minus <paramref name="index" /> is less than <paramref name="count" />. </exception>
		// Token: 0x060005FB RID: 1531 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FB")]
		[Address(RVA = "0x67AF40", Offset = "0x67A340", VA = "0x1067AF40", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		/// <summary>Writes raw markup manually from a string.</summary>
		/// <param name="data">String containing the text to write. </param>
		// Token: 0x060005FC RID: 1532 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FC")]
		[Address(RVA = "0x67AE50", Offset = "0x67A250", VA = "0x1067AE50", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		/// <summary>Encodes the specified binary bytes as base64 and writes out the resulting text.</summary>
		/// <param name="buffer">Byte array to encode. </param>
		/// <param name="index">The position within the buffer indicating the start of the bytes to write. </param>
		/// <param name="count">The number of bytes to write. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="buffer" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> or <paramref name="count" /> is less than zero. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.XmlTextWriter.WriteState" /> is <see langword="Closed" />. </exception>
		// Token: 0x060005FD RID: 1533 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FD")]
		[Address(RVA = "0x679AB0", Offset = "0x678EB0", VA = "0x10679AB0", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		/// <summary>Encodes the specified binary bytes as binhex and writes out the resulting text.</summary>
		/// <param name="buffer">Byte array to encode. </param>
		/// <param name="index">The position in the buffer indicating the start of the bytes to write. </param>
		/// <param name="count">The number of bytes to write. </param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="buffer" /> is <see langword="null" />. </exception>
		/// <exception cref="T:System.ArgumentException">The buffer length minus <paramref name="index" /> is less than <paramref name="count" />. </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///         <paramref name="index" /> or <paramref name="count" /> is less than zero. </exception>
		/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Xml.XmlTextWriter.WriteState" /> is Closed. </exception>
		// Token: 0x060005FE RID: 1534 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005FE")]
		[Address(RVA = "0x679BE0", Offset = "0x678FE0", VA = "0x10679BE0", Slot = "26")]
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
		}

		/// <summary>Gets the state of the writer.</summary>
		/// <returns>One of the <see cref="T:System.Xml.WriteState" /> values.</returns>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00004440 File Offset: 0x00002640
		[Token(Token = "0x17000181")]
		public override WriteState WriteState
		{
			[Token(Token = "0x60005FF")]
			[Address(RVA = "0x67CA40", Offset = "0x67BE40", VA = "0x1067CA40", Slot = "27")]
			get
			{
				return WriteState.Start;
			}
		}

		/// <summary>Closes this stream and the underlying stream.</summary>
		// Token: 0x06000600 RID: 1536 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000600")]
		[Address(RVA = "0x678500", Offset = "0x677900", VA = "0x10678500", Slot = "28")]
		public override void Close()
		{
		}

		/// <summary>Flushes whatever is in the buffer to the underlying streams and also flushes the underlying stream.</summary>
		// Token: 0x06000601 RID: 1537 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000601")]
		[Address(RVA = "0x6786D0", Offset = "0x677AD0", VA = "0x106786D0", Slot = "29")]
		public override void Flush()
		{
		}

		/// <summary>Returns the closest prefix defined in the current namespace scope for the namespace URI.</summary>
		/// <param name="ns">Namespace URI whose prefix you want to find. </param>
		/// <returns>The matching prefix. Or <see langword="null" /> if no matching namespace URI is found in the current scope.</returns>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="ns" /> is either <see langword="null" /> or <see langword="String.Empty" />. </exception>
		// Token: 0x06000602 RID: 1538 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000602")]
		[Address(RVA = "0x679050", Offset = "0x678450", VA = "0x10679050", Slot = "30")]
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000603")]
		[Address(RVA = "0x679580", Offset = "0x678980", VA = "0x10679580")]
		private void StartDocument(int standalone)
		{
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000604")]
		[Address(RVA = "0x678050", Offset = "0x677450", VA = "0x10678050")]
		private void AutoComplete(XmlTextWriter.Token token)
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000605")]
		[Address(RVA = "0x678000", Offset = "0x677400", VA = "0x10678000")]
		private void AutoCompleteAll()
		{
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x678A30", Offset = "0x677E30", VA = "0x10678A30")]
		private void InternalWriteEndElement(bool longFormat)
		{
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x67A820", Offset = "0x679C20", VA = "0x1067A820")]
		private void WriteEndStartTag(bool empty)
		{
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x67A570", Offset = "0x679970", VA = "0x1067A570")]
		private void WriteEndAttributeQuote()
		{
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x678970", Offset = "0x677D70", VA = "0x10678970")]
		private void Indent(bool beforeEndElement)
		{
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x6791D0", Offset = "0x6785D0", VA = "0x106791D0")]
		private void PushNamespace(string prefix, string ns, bool declared)
		{
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x677E20", Offset = "0x677220", VA = "0x10677E20")]
		private void AddNamespace(string prefix, string ns, bool declared)
		{
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x677F40", Offset = "0x677340", VA = "0x10677F40")]
		private void AddToNamespaceHashtable(int namespaceIndex)
		{
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x679110", Offset = "0x678510", VA = "0x10679110")]
		private void PopNamespaces(int indexFrom, int indexTo)
		{
		}

		// Token: 0x0600060E RID: 1550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600060E")]
		[Address(RVA = "0x678700", Offset = "0x677B00", VA = "0x10678700")]
		private string GeneratePrefix()
		{
			return null;
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060F")]
		[Address(RVA = "0x678DA0", Offset = "0x6781A0", VA = "0x10678DA0")]
		private void InternalWriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00004458 File Offset: 0x00002658
		[Token(Token = "0x6000610")]
		[Address(RVA = "0x678F80", Offset = "0x678380", VA = "0x10678F80")]
		private int LookupNamespace(string prefix)
		{
			return 0;
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00004470 File Offset: 0x00002670
		[Token(Token = "0x6000611")]
		[Address(RVA = "0x678E80", Offset = "0x678280", VA = "0x10678E80")]
		private int LookupNamespaceInCurrentScope(string prefix)
		{
			return 0;
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x678620", Offset = "0x677A20", VA = "0x10678620")]
		private string FindPrefix(string ns)
		{
			return null;
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x679800", Offset = "0x678C00", VA = "0x10679800")]
		private void ValidateName(string name, bool isNCName)
		{
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000614")]
		[Address(RVA = "0x6787D0", Offset = "0x677BD0", VA = "0x106787D0")]
		private void HandleSpecialAttribute()
		{
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000615")]
		[Address(RVA = "0x6799B0", Offset = "0x678DB0", VA = "0x106799B0")]
		private void VerifyPrefixXml(string prefix, string ns)
		{
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000616")]
		[Address(RVA = "0x6794D0", Offset = "0x6788D0", VA = "0x106794D0")]
		private void PushStack()
		{
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000617")]
		[Address(RVA = "0x6786B0", Offset = "0x677AB0", VA = "0x106786B0")]
		private void FlushEncoders()
		{
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000618")]
		[Address(RVA = "0x67BE70", Offset = "0x67B270", VA = "0x1067BE70")]
		static XmlTextWriter()
		{
		}

		// Token: 0x04000352 RID: 850
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000352")]
		private TextWriter textWriter;

		// Token: 0x04000353 RID: 851
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000353")]
		private XmlTextEncoder xmlEncoder;

		// Token: 0x04000354 RID: 852
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000354")]
		private Encoding encoding;

		// Token: 0x04000355 RID: 853
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000355")]
		private Formatting formatting;

		// Token: 0x04000356 RID: 854
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000356")]
		private bool indented;

		// Token: 0x04000357 RID: 855
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000357")]
		private int indentation;

		// Token: 0x04000358 RID: 856
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000358")]
		private char indentChar;

		// Token: 0x04000359 RID: 857
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000359")]
		private XmlTextWriter.TagInfo[] stack;

		// Token: 0x0400035A RID: 858
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400035A")]
		private int top;

		// Token: 0x0400035B RID: 859
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400035B")]
		private XmlTextWriter.State[] stateTable;

		// Token: 0x0400035C RID: 860
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400035C")]
		private XmlTextWriter.State currentState;

		// Token: 0x0400035D RID: 861
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400035D")]
		private XmlTextWriter.Token lastToken;

		// Token: 0x0400035E RID: 862
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400035E")]
		private XmlTextWriterBase64Encoder base64Encoder;

		// Token: 0x0400035F RID: 863
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400035F")]
		private char quoteChar;

		// Token: 0x04000360 RID: 864
		[FieldOffset(Offset = "0x42")]
		[Token(Token = "0x4000360")]
		private char curQuoteChar;

		// Token: 0x04000361 RID: 865
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000361")]
		private bool namespaces;

		// Token: 0x04000362 RID: 866
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000362")]
		private XmlTextWriter.SpecialAttr specialAttr;

		// Token: 0x04000363 RID: 867
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000363")]
		private string prefixForXmlNs;

		// Token: 0x04000364 RID: 868
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000364")]
		private bool flush;

		// Token: 0x04000365 RID: 869
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000365")]
		private XmlTextWriter.Namespace[] nsStack;

		// Token: 0x04000366 RID: 870
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000366")]
		private int nsTop;

		// Token: 0x04000367 RID: 871
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000367")]
		private Dictionary<string, int> nsHashtable;

		// Token: 0x04000368 RID: 872
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000368")]
		private bool useNsHashtable;

		// Token: 0x04000369 RID: 873
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000369")]
		private XmlCharType xmlCharType;

		// Token: 0x0400036A RID: 874
		[Token(Token = "0x400036A")]
		private static string[] stateName;

		// Token: 0x0400036B RID: 875
		[Token(Token = "0x400036B")]
		private static string[] tokenName;

		// Token: 0x0400036C RID: 876
		[Token(Token = "0x400036C")]
		private static readonly XmlTextWriter.State[] stateTableDefault;

		// Token: 0x0400036D RID: 877
		[Token(Token = "0x400036D")]
		private static readonly XmlTextWriter.State[] stateTableDocument;

		// Token: 0x0200007F RID: 127
		[Token(Token = "0x200007F")]
		private enum NamespaceState
		{
			// Token: 0x0400036F RID: 879
			[Token(Token = "0x400036F")]
			Uninitialized,
			// Token: 0x04000370 RID: 880
			[Token(Token = "0x4000370")]
			NotDeclaredButInScope,
			// Token: 0x04000371 RID: 881
			[Token(Token = "0x4000371")]
			DeclaredButNotWrittenOut,
			// Token: 0x04000372 RID: 882
			[Token(Token = "0x4000372")]
			DeclaredAndWrittenOut
		}

		// Token: 0x02000080 RID: 128
		[Token(Token = "0x2000080")]
		private struct TagInfo
		{
			// Token: 0x06000619 RID: 1561 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000619")]
			[Address(RVA = "0x6778B0", Offset = "0x676CB0", VA = "0x106778B0")]
			internal void Init(int nsTop)
			{
			}

			// Token: 0x04000373 RID: 883
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000373")]
			internal string name;

			// Token: 0x04000374 RID: 884
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000374")]
			internal string prefix;

			// Token: 0x04000375 RID: 885
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000375")]
			internal string defaultNs;

			// Token: 0x04000376 RID: 886
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000376")]
			internal XmlTextWriter.NamespaceState defaultNsState;

			// Token: 0x04000377 RID: 887
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000377")]
			internal XmlSpace xmlSpace;

			// Token: 0x04000378 RID: 888
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000378")]
			internal string xmlLang;

			// Token: 0x04000379 RID: 889
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000379")]
			internal int prevNsTop;

			// Token: 0x0400037A RID: 890
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x400037A")]
			internal int prefixCount;

			// Token: 0x0400037B RID: 891
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400037B")]
			internal bool mixed;
		}

		// Token: 0x02000081 RID: 129
		[Token(Token = "0x2000081")]
		private struct Namespace
		{
			// Token: 0x0600061A RID: 1562 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600061A")]
			[Address(RVA = "0x676D60", Offset = "0x676160", VA = "0x10676D60")]
			internal void Set(string prefix, string ns, bool declared)
			{
			}

			// Token: 0x0400037C RID: 892
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400037C")]
			internal string prefix;

			// Token: 0x0400037D RID: 893
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x400037D")]
			internal string ns;

			// Token: 0x0400037E RID: 894
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400037E")]
			internal bool declared;

			// Token: 0x0400037F RID: 895
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400037F")]
			internal int prevNsIndex;
		}

		// Token: 0x02000082 RID: 130
		[Token(Token = "0x2000082")]
		private enum SpecialAttr
		{
			// Token: 0x04000381 RID: 897
			[Token(Token = "0x4000381")]
			None,
			// Token: 0x04000382 RID: 898
			[Token(Token = "0x4000382")]
			XmlSpace,
			// Token: 0x04000383 RID: 899
			[Token(Token = "0x4000383")]
			XmlLang,
			// Token: 0x04000384 RID: 900
			[Token(Token = "0x4000384")]
			XmlNs
		}

		// Token: 0x02000083 RID: 131
		[Token(Token = "0x2000083")]
		private enum State
		{
			// Token: 0x04000386 RID: 902
			[Token(Token = "0x4000386")]
			Start,
			// Token: 0x04000387 RID: 903
			[Token(Token = "0x4000387")]
			Prolog,
			// Token: 0x04000388 RID: 904
			[Token(Token = "0x4000388")]
			PostDTD,
			// Token: 0x04000389 RID: 905
			[Token(Token = "0x4000389")]
			Element,
			// Token: 0x0400038A RID: 906
			[Token(Token = "0x400038A")]
			Attribute,
			// Token: 0x0400038B RID: 907
			[Token(Token = "0x400038B")]
			Content,
			// Token: 0x0400038C RID: 908
			[Token(Token = "0x400038C")]
			AttrOnly,
			// Token: 0x0400038D RID: 909
			[Token(Token = "0x400038D")]
			Epilog,
			// Token: 0x0400038E RID: 910
			[Token(Token = "0x400038E")]
			Error,
			// Token: 0x0400038F RID: 911
			[Token(Token = "0x400038F")]
			Closed
		}

		// Token: 0x02000084 RID: 132
		[Token(Token = "0x2000084")]
		private enum Token
		{
			// Token: 0x04000391 RID: 913
			[Token(Token = "0x4000391")]
			PI,
			// Token: 0x04000392 RID: 914
			[Token(Token = "0x4000392")]
			Doctype,
			// Token: 0x04000393 RID: 915
			[Token(Token = "0x4000393")]
			Comment,
			// Token: 0x04000394 RID: 916
			[Token(Token = "0x4000394")]
			CData,
			// Token: 0x04000395 RID: 917
			[Token(Token = "0x4000395")]
			StartElement,
			// Token: 0x04000396 RID: 918
			[Token(Token = "0x4000396")]
			EndElement,
			// Token: 0x04000397 RID: 919
			[Token(Token = "0x4000397")]
			LongEndElement,
			// Token: 0x04000398 RID: 920
			[Token(Token = "0x4000398")]
			StartAttribute,
			// Token: 0x04000399 RID: 921
			[Token(Token = "0x4000399")]
			EndAttribute,
			// Token: 0x0400039A RID: 922
			[Token(Token = "0x400039A")]
			Content,
			// Token: 0x0400039B RID: 923
			[Token(Token = "0x400039B")]
			Base64,
			// Token: 0x0400039C RID: 924
			[Token(Token = "0x400039C")]
			RawData,
			// Token: 0x0400039D RID: 925
			[Token(Token = "0x400039D")]
			Whitespace,
			// Token: 0x0400039E RID: 926
			[Token(Token = "0x400039E")]
			Empty
		}
	}
}
