using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Represents the exception thrown when XML Schema Definition Language (XSD) schema validation errors and warnings are encountered in an XML document being validated. </summary>
	// Token: 0x02000260 RID: 608
	[Token(Token = "0x2000260")]
	[Serializable]
	public class XmlSchemaValidationException : XmlSchemaException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects specified.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x0600176C RID: 5996 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600176C")]
		[Address(RVA = "0x27AA30", Offset = "0x279E30", VA = "0x1027AA30")]
		protected XmlSchemaValidationException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Constructs a new <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> object with the given <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> information that contains all the properties of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" />.</summary>
		/// <param name="info">
		///       <see cref="T:System.Runtime.Serialization.SerializationInfo" />
		///     </param>
		/// <param name="context">
		///       <see cref="T:System.Runtime.Serialization.StreamingContext" />
		///     </param>
		// Token: 0x0600176D RID: 5997 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600176D")]
		[Address(RVA = "0x27A9E0", Offset = "0x279DE0", VA = "0x1027A9E0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaValidationException" /> class.</summary>
		// Token: 0x0600176E RID: 5998 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600176E")]
		[Address(RVA = "0x27AA50", Offset = "0x279E50", VA = "0x1027AA50")]
		public XmlSchemaValidationException()
		{
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600176F")]
		[Address(RVA = "0x27AA70", Offset = "0x279E70", VA = "0x1027AA70")]
		internal XmlSchemaValidationException(string res, string arg, string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001770")]
		[Address(RVA = "0x27AB10", Offset = "0x279F10", VA = "0x1027AB10")]
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, int lineNumber, int linePosition)
		{
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001771")]
		[Address(RVA = "0x27AA00", Offset = "0x279E00", VA = "0x1027AA00")]
		internal XmlSchemaValidationException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition)
		{
		}
	}
}
