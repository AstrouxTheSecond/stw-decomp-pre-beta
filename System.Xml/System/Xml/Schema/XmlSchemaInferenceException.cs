using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Returns information about errors encountered by the <see cref="T:System.Xml.Schema.XmlSchemaInference" /> class while inferring a schema from an XML document.</summary>
	// Token: 0x020001DF RID: 479
	[Token(Token = "0x20001DF")]
	[Serializable]
	public class XmlSchemaInferenceException : XmlSchemaException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInferenceException" /> class with the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> objects specified that contain all the properties of the <see cref="T:System.Xml.Schema.XmlSchemaInferenceException" />.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x06001239 RID: 4665 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001239")]
		[Address(RVA = "0x27AA30", Offset = "0x279E30", VA = "0x1027AA30")]
		protected XmlSchemaInferenceException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Streams all the <see cref="T:System.Xml.Schema.XmlSchemaInferenceException" /> object properties into the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object specified for the <see cref="T:System.Runtime.Serialization.StreamingContext" /> object specified.</summary>
		/// <param name="info">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object.</param>
		/// <param name="context">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> object.</param>
		// Token: 0x0600123A RID: 4666 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600123A")]
		[Address(RVA = "0x4A75D0", Offset = "0x4A69D0", VA = "0x104A75D0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInferenceException" /> class.</summary>
		// Token: 0x0600123B RID: 4667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600123B")]
		[Address(RVA = "0x4A80A0", Offset = "0x4A74A0", VA = "0x104A80A0")]
		public XmlSchemaInferenceException()
		{
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600123C")]
		[Address(RVA = "0x4A8790", Offset = "0x4A7B90", VA = "0x104A8790")]
		internal XmlSchemaInferenceException(string res, string arg)
		{
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600123D")]
		[Address(RVA = "0x4A8860", Offset = "0x4A7C60", VA = "0x104A8860")]
		internal XmlSchemaInferenceException(string res, int lineNumber, int linePosition)
		{
		}
	}
}
