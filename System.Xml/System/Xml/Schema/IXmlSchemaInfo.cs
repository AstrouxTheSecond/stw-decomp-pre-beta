using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Defines the post-schema-validation infoset of a validated XML node.</summary>
	// Token: 0x020001DC RID: 476
	[Token(Token = "0x20001DC")]
	public interface IXmlSchemaInfo
	{
		/// <summary>Gets the <see cref="T:System.Xml.Schema.XmlSchemaValidity" /> value of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaValidity" /> value of this validated XML node.</returns>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001214 RID: 4628
		[Token(Token = "0x17000509")]
		XmlSchemaValidity Validity { [Token(Token = "0x6001214")] [Address(Slot = "0")] get; }

		/// <summary>Gets a value indicating if this validated XML node was set as the result of a default being applied during XML Schema Definition Language (XSD) schema validation.</summary>
		/// <returns>
		///     <see langword="true" /> if this validated XML node was set as the result of a default being applied during schema validation; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001215 RID: 4629
		[Token(Token = "0x1700050A")]
		bool IsDefault { [Token(Token = "0x6001215")] [Address(Slot = "1")] get; }

		/// <summary>Gets a value indicating if the value for this validated XML node is nil.</summary>
		/// <returns>
		///     <see langword="true" /> if the value for this validated XML node is nil; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001216 RID: 4630
		[Token(Token = "0x1700050B")]
		bool IsNil { [Token(Token = "0x6001216")] [Address(Slot = "2")] get; }

		/// <summary>Gets the dynamic schema type for this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSimpleType" /> object that represents the dynamic schema type for this validated XML node.</returns>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001217 RID: 4631
		[Token(Token = "0x1700050C")]
		XmlSchemaSimpleType MemberType { [Token(Token = "0x6001217")] [Address(Slot = "3")] get; }

		/// <summary>Gets the static XML Schema Definition Language (XSD) schema type of this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaType" /> of this validated XML node.</returns>
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001218 RID: 4632
		[Token(Token = "0x1700050D")]
		XmlSchemaType SchemaType { [Token(Token = "0x6001218")] [Address(Slot = "4")] get; }

		/// <summary>Gets the compiled <see cref="T:System.Xml.Schema.XmlSchemaElement" /> that corresponds to this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaElement" /> that corresponds to this validated XML node.</returns>
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001219 RID: 4633
		[Token(Token = "0x1700050E")]
		XmlSchemaElement SchemaElement { [Token(Token = "0x6001219")] [Address(Slot = "5")] get; }

		/// <summary>Gets the compiled <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> that corresponds to this validated XML node.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaAttribute" /> that corresponds to this validated XML node.</returns>
		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600121A RID: 4634
		[Token(Token = "0x1700050F")]
		XmlSchemaAttribute SchemaAttribute { [Token(Token = "0x600121A")] [Address(Slot = "6")] get; }
	}
}
