using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Returns detailed information about the schema exception.</summary>
	// Token: 0x02000227 RID: 551
	[Token(Token = "0x2000227")]
	[Serializable]
	public class XmlSchemaException : SystemException
	{
		/// <summary>Constructs a new <see langword="XmlSchemaException" /> object with the given <see langword="SerializationInfo" /> and <see langword="StreamingContext" /> information that contains all the properties of the <see langword="XmlSchemaException" />.</summary>
		/// <param name="info">SerializationInfo.</param>
		/// <param name="context">StreamingContext.</param>
		// Token: 0x060015F6 RID: 5622 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015F6")]
		[Address(RVA = "0x4A7DC0", Offset = "0x4A71C0", VA = "0x104A7DC0")]
		protected XmlSchemaException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Streams all the <see langword="XmlSchemaException" /> properties into the <see langword="SerializationInfo" /> class for the given <see langword="StreamingContext" />.</summary>
		/// <param name="info">The <see langword="SerializationInfo" />. </param>
		/// <param name="context">The <see langword="StreamingContext" /> information. </param>
		// Token: 0x060015F7 RID: 5623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015F7")]
		[Address(RVA = "0x4A75D0", Offset = "0x4A69D0", VA = "0x104A75D0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class.</summary>
		// Token: 0x060015F8 RID: 5624 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015F8")]
		[Address(RVA = "0x4A80A0", Offset = "0x4A74A0", VA = "0x104A80A0")]
		public XmlSchemaException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		// Token: 0x060015F9 RID: 5625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015F9")]
		[Address(RVA = "0x4A78E0", Offset = "0x4A6CE0", VA = "0x104A78E0")]
		public XmlSchemaException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message and original <see cref="T:System.Exception" /> object that caused this exception specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		/// <param name="innerException">The original T:System.Exception object that caused this exception.</param>
		// Token: 0x060015FA RID: 5626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015FA")]
		[Address(RVA = "0x4A7CE0", Offset = "0x4A70E0", VA = "0x104A7CE0")]
		public XmlSchemaException(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaException" /> class with the exception message specified, and the original <see cref="T:System.Exception" /> object, line number, and line position of the XML that cause this exception specified.</summary>
		/// <param name="message">A <see langword="string" /> description of the error condition.</param>
		/// <param name="innerException">The original T:System.Exception object that caused this exception.</param>
		/// <param name="lineNumber">The line number of the XML that caused this exception.</param>
		/// <param name="linePosition">The line position of the XML that caused this exception.</param>
		// Token: 0x060015FB RID: 5627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015FB")]
		[Address(RVA = "0x4A7A40", Offset = "0x4A6E40", VA = "0x104A7A40")]
		public XmlSchemaException(string message, Exception innerException, int lineNumber, int linePosition)
		{
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015FC")]
		[Address(RVA = "0x4A8040", Offset = "0x4A7440", VA = "0x104A8040")]
		internal XmlSchemaException(string res, string[] args)
		{
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015FD")]
		[Address(RVA = "0x4A77B0", Offset = "0x4A6BB0", VA = "0x104A77B0")]
		internal XmlSchemaException(string res, string arg)
		{
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015FE")]
		[Address(RVA = "0x4A7C10", Offset = "0x4A7010", VA = "0x104A7C10")]
		internal XmlSchemaException(string res, string arg, string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60015FF")]
		[Address(RVA = "0x4A7750", Offset = "0x4A6B50", VA = "0x104A7750")]
		internal XmlSchemaException(string res, string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001600")]
		[Address(RVA = "0x4A7880", Offset = "0x4A6C80", VA = "0x104A7880")]
		internal XmlSchemaException(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001601")]
		[Address(RVA = "0x4A76E0", Offset = "0x4A6AE0", VA = "0x104A76E0")]
		internal XmlSchemaException(string res, XmlSchemaObject source)
		{
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001602")]
		[Address(RVA = "0x4A7B20", Offset = "0x4A6F20", VA = "0x104A7B20")]
		internal XmlSchemaException(string res, string arg, XmlSchemaObject source)
		{
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001603")]
		[Address(RVA = "0x4A79C0", Offset = "0x4A6DC0", VA = "0x104A79C0")]
		internal XmlSchemaException(string res, string[] args, XmlSchemaObject source)
		{
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001604")]
		[Address(RVA = "0x4A8150", Offset = "0x4A7550", VA = "0x104A8150")]
		internal XmlSchemaException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source)
		{
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001605")]
		[Address(RVA = "0x4A74E0", Offset = "0x4A68E0", VA = "0x104A74E0")]
		internal static string CreateMessage(string res, string[] args)
		{
			return null;
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000623")]
		internal string GetRes
		{
			[Token(Token = "0x6001606")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001607 RID: 5639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000624")]
		internal string[] Args
		{
			[Token(Token = "0x6001607")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) location of the schema that caused the exception.</summary>
		/// <returns>The URI location of the schema that caused the exception.</returns>
		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000625")]
		public string SourceUri
		{
			[Token(Token = "0x6001608")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the line number indicating where the error occurred.</summary>
		/// <returns>The line number indicating where the error occurred.</returns>
		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x00009960 File Offset: 0x00007B60
		[Token(Token = "0x17000626")]
		public int LineNumber
		{
			[Token(Token = "0x6001609")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the line position indicating where the error occurred.</summary>
		/// <returns>The line position indicating where the error occurred.</returns>
		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x00009978 File Offset: 0x00007B78
		[Token(Token = "0x17000627")]
		public int LinePosition
		{
			[Token(Token = "0x600160A")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return 0;
			}
		}

		/// <summary>The <see langword="XmlSchemaObject" /> that produced the <see langword="XmlSchemaException" />.</summary>
		/// <returns>A valid object instance represents a structural validation error in the XML Schema Object Model (SOM).</returns>
		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x0600160B RID: 5643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000628")]
		public XmlSchemaObject SourceSchemaObject
		{
			[Token(Token = "0x600160B")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600160C")]
		[Address(RVA = "0x4A7690", Offset = "0x4A6A90", VA = "0x104A7690")]
		internal void SetSource(string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600160D")]
		[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
		internal void SetSchemaObject(XmlSchemaObject source)
		{
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600160E")]
		[Address(RVA = "0x4A76B0", Offset = "0x4A6AB0", VA = "0x104A76B0")]
		internal void SetSource(XmlSchemaObject source)
		{
		}

		/// <summary>Gets the description of the error condition of this exception.</summary>
		/// <returns>The description of the error condition of this exception.</returns>
		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x0600160F RID: 5647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000629")]
		public override string Message
		{
			[Token(Token = "0x600160F")]
			[Address(RVA = "0x4A81B0", Offset = "0x4A75B0", VA = "0x104A81B0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000C08 RID: 3080
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000C08")]
		private string res;

		// Token: 0x04000C09 RID: 3081
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000C09")]
		private string[] args;

		// Token: 0x04000C0A RID: 3082
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000C0A")]
		private string sourceUri;

		// Token: 0x04000C0B RID: 3083
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000C0B")]
		private int lineNumber;

		// Token: 0x04000C0C RID: 3084
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000C0C")]
		private int linePosition;

		// Token: 0x04000C0D RID: 3085
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000C0D")]
		[NonSerialized]
		private XmlSchemaObject sourceSchemaObject;

		// Token: 0x04000C0E RID: 3086
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000C0E")]
		private string message;
	}
}
