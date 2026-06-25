using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	/// <summary>Infers an XML Schema Definition Language (XSD) schema from an XML document. The <see cref="T:System.Xml.Schema.XmlSchemaInference" /> class cannot be inherited.</summary>
	// Token: 0x020001DD RID: 477
	[Token(Token = "0x20001DD")]
	public sealed class XmlSchemaInference
	{
		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaInference.InferenceOption" /> value that affects schema occurrence declarations inferred from the XML document.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaInference.InferenceOption" /> object.</returns>
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600121C RID: 4636 RVA: 0x000088B0 File Offset: 0x00006AB0
		// (set) Token: 0x0600121B RID: 4635 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000510")]
		public XmlSchemaInference.InferenceOption Occurrence
		{
			[Token(Token = "0x600121C")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return XmlSchemaInference.InferenceOption.Restricted;
			}
			[Token(Token = "0x600121B")]
			[Address(RVA = "0x1A9160", Offset = "0x1A8560", VA = "0x101A9160")]
			set
			{
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaInference.InferenceOption" /> value that affects types inferred from the XML document.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaInference.InferenceOption" /> object.</returns>
		// Token: 0x17000511 RID: 1297
		// (set) Token: 0x0600121D RID: 4637 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000511")]
		public XmlSchemaInference.InferenceOption TypeInference
		{
			[Token(Token = "0x600121D")]
			[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Schema.XmlSchemaInference" /> class.</summary>
		// Token: 0x0600121E RID: 4638 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600121E")]
		[Address(RVA = "0x4B1070", Offset = "0x4B0470", VA = "0x104B1070")]
		public XmlSchemaInference()
		{
		}

		/// <summary>Infers an XML Schema Definition Language (XSD) schema from the XML document contained in the <see cref="T:System.Xml.XmlReader" /> object specified.</summary>
		/// <param name="instanceDocument">An <see cref="T:System.Xml.XmlReader" /> object containing the XML document to infer a schema from.</param>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaSet" /> object containing the inferred schemas.</returns>
		/// <exception cref="T:System.Xml.XmlException">The XML document is not well-formed.</exception>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaInferenceException">The <see cref="T:System.Xml.XmlReader" /> object is not positioned on the root node or on an element. An error occurs during the schema inference process.</exception>
		// Token: 0x0600121F RID: 4639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600121F")]
		[Address(RVA = "0x4AD990", Offset = "0x4ACD90", VA = "0x104AD990")]
		public XmlSchemaSet InferSchema(XmlReader instanceDocument)
		{
			return null;
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001220")]
		[Address(RVA = "0x4AD3C0", Offset = "0x4AC7C0", VA = "0x104AD3C0")]
		internal XmlSchemaSet InferSchema1(XmlReader instanceDocument, XmlSchemaSet schemas)
		{
			return null;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001221")]
		[Address(RVA = "0x4A88C0", Offset = "0x4A7CC0", VA = "0x104A88C0")]
		private XmlSchemaAttribute AddAttribute(string localName, string prefix, string childURI, string attrValue, bool bCreatingNewType, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, XmlSchemaObjectTable compiledAttributes)
		{
			return null;
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001222")]
		[Address(RVA = "0x4A9A10", Offset = "0x4A8E10", VA = "0x104A9A10")]
		private XmlSchema CreateXmlSchema(string targetNS)
		{
			return null;
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001223")]
		[Address(RVA = "0x4A8FF0", Offset = "0x4A83F0", VA = "0x104A8FF0")]
		private XmlSchemaElement AddElement(string localName, string prefix, string childURI, XmlSchema parentSchema, XmlSchemaObjectCollection addLocation, int positionWithinCollection)
		{
			return null;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001224")]
		[Address(RVA = "0x4ABF50", Offset = "0x4AB350", VA = "0x104ABF50")]
		internal void InferElement(XmlSchemaElement xse, bool bCreatingNewType, XmlSchema parentSchema)
		{
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001225")]
		[Address(RVA = "0x4A96A0", Offset = "0x4A8AA0", VA = "0x104A96A0")]
		private XmlSchemaSimpleContentExtension CheckSimpleContentExtension(XmlSchemaComplexType ct)
		{
			return null;
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001226")]
		[Address(RVA = "0x4AB490", Offset = "0x4AA890", VA = "0x104AB490")]
		private XmlSchemaType GetEffectiveSchemaType(XmlSchemaElement elem, bool bCreatingNewType)
		{
			return null;
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001227")]
		[Address(RVA = "0x4AA400", Offset = "0x4A9800", VA = "0x104AA400")]
		internal XmlSchemaElement FindMatchingElement(bool bCreatingNewType, XmlReader xtr, XmlSchemaComplexType ct, ref int lastUsedSeqItem, ref bool bParticleChanged, XmlSchema parentSchema, bool setMaxoccurs)
		{
			return null;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001228")]
		[Address(RVA = "0x4AEE70", Offset = "0x4AE270", VA = "0x104AEE70")]
		internal void ProcessAttributes(ref XmlSchemaElement xse, XmlSchemaType effectiveSchemaType, bool bCreatingNewType, XmlSchema parentSchema)
		{
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001229")]
		[Address(RVA = "0x4AED90", Offset = "0x4AE190", VA = "0x104AED90")]
		private void MoveAttributes(XmlSchemaSimpleContentExtension scExtension, XmlSchemaComplexType ct)
		{
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600122A")]
		[Address(RVA = "0x4AEA70", Offset = "0x4ADE70", VA = "0x104AEA70")]
		private void MoveAttributes(XmlSchemaComplexType ct, XmlSchemaSimpleContentExtension simpleContentExtension, bool bCreatingNewType)
		{
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600122B")]
		[Address(RVA = "0x4A9DF0", Offset = "0x4A91F0", VA = "0x104A9DF0")]
		internal XmlSchemaAttribute FindAttribute(ICollection attributes, string attrName)
		{
			return null;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600122C")]
		[Address(RVA = "0x4AA210", Offset = "0x4A9610", VA = "0x104AA210")]
		internal XmlSchemaElement FindGlobalElement(string namespaceURI, string localName, out XmlSchema parentSchema)
		{
			return null;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600122D")]
		[Address(RVA = "0x4AA120", Offset = "0x4A9520", VA = "0x104AA120")]
		internal XmlSchemaElement FindElement(XmlSchemaObjectCollection elements, string elementName)
		{
			return null;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600122E")]
		[Address(RVA = "0x4A9BD0", Offset = "0x4A8FD0", VA = "0x104A9BD0")]
		internal XmlSchemaAttribute FindAttributeRef(ICollection attributes, string attributeName, string nsURI)
		{
			return null;
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600122F")]
		[Address(RVA = "0x4AA000", Offset = "0x4A9400", VA = "0x104AA000")]
		internal XmlSchemaElement FindElementRef(XmlSchemaObjectCollection elements, string elementName, string nsURI)
		{
			return null;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001230")]
		[Address(RVA = "0x4AE9C0", Offset = "0x4ADDC0", VA = "0x104AE9C0")]
		internal void MakeExistingAttributesOptional(XmlSchemaComplexType ct, XmlSchemaObjectCollection attributesInInstance)
		{
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001231")]
		[Address(RVA = "0x4B05F0", Offset = "0x4AF9F0", VA = "0x104B05F0")]
		private void SwitchUseToOptional(XmlSchemaObjectCollection attributes, XmlSchemaObjectCollection attributesInInstance)
		{
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001232")]
		[Address(RVA = "0x4AF580", Offset = "0x4AE980", VA = "0x104AF580")]
		internal XmlQualifiedName RefineSimpleType(string s, ref int iTypeFlags)
		{
			return null;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x000088C8 File Offset: 0x00006AC8
		[Token(Token = "0x6001233")]
		[Address(RVA = "0x4AD9F0", Offset = "0x4ACDF0", VA = "0x104AD9F0")]
		internal static int InferSimpleType(string s, ref bool bNeedsRangeCheck)
		{
			return 0;
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000088E0 File Offset: 0x00006AE0
		[Token(Token = "0x6001234")]
		[Address(RVA = "0x4A9A90", Offset = "0x4A8E90", VA = "0x104A9A90")]
		internal static int DateTime(string s, bool bDate, bool bTime)
		{
			return 0;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001235")]
		[Address(RVA = "0x4A9790", Offset = "0x4A8B90", VA = "0x104A9790")]
		private XmlSchemaElement CreateNewElementforChoice(XmlSchemaElement copyElement)
		{
			return null;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x000088F8 File Offset: 0x00006AF8
		[Token(Token = "0x6001236")]
		[Address(RVA = "0x4AB5B0", Offset = "0x4AA9B0", VA = "0x104AB5B0")]
		private static int GetSchemaType(XmlQualifiedName qname)
		{
			return 0;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001237")]
		[Address(RVA = "0x4B0440", Offset = "0x4AF840", VA = "0x104B0440")]
		internal void SetMinMaxOccurs(XmlSchemaElement el, bool setMaxOccurs)
		{
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001238")]
		[Address(RVA = "0x4B06E0", Offset = "0x4AFAE0", VA = "0x104B06E0")]
		static XmlSchemaInference()
		{
		}

		// Token: 0x04000912 RID: 2322
		[Token(Token = "0x4000912")]
		internal static XmlQualifiedName ST_boolean;

		// Token: 0x04000913 RID: 2323
		[Token(Token = "0x4000913")]
		internal static XmlQualifiedName ST_byte;

		// Token: 0x04000914 RID: 2324
		[Token(Token = "0x4000914")]
		internal static XmlQualifiedName ST_unsignedByte;

		// Token: 0x04000915 RID: 2325
		[Token(Token = "0x4000915")]
		internal static XmlQualifiedName ST_short;

		// Token: 0x04000916 RID: 2326
		[Token(Token = "0x4000916")]
		internal static XmlQualifiedName ST_unsignedShort;

		// Token: 0x04000917 RID: 2327
		[Token(Token = "0x4000917")]
		internal static XmlQualifiedName ST_int;

		// Token: 0x04000918 RID: 2328
		[Token(Token = "0x4000918")]
		internal static XmlQualifiedName ST_unsignedInt;

		// Token: 0x04000919 RID: 2329
		[Token(Token = "0x4000919")]
		internal static XmlQualifiedName ST_long;

		// Token: 0x0400091A RID: 2330
		[Token(Token = "0x400091A")]
		internal static XmlQualifiedName ST_unsignedLong;

		// Token: 0x0400091B RID: 2331
		[Token(Token = "0x400091B")]
		internal static XmlQualifiedName ST_integer;

		// Token: 0x0400091C RID: 2332
		[Token(Token = "0x400091C")]
		internal static XmlQualifiedName ST_decimal;

		// Token: 0x0400091D RID: 2333
		[Token(Token = "0x400091D")]
		internal static XmlQualifiedName ST_float;

		// Token: 0x0400091E RID: 2334
		[Token(Token = "0x400091E")]
		internal static XmlQualifiedName ST_double;

		// Token: 0x0400091F RID: 2335
		[Token(Token = "0x400091F")]
		internal static XmlQualifiedName ST_duration;

		// Token: 0x04000920 RID: 2336
		[Token(Token = "0x4000920")]
		internal static XmlQualifiedName ST_dateTime;

		// Token: 0x04000921 RID: 2337
		[Token(Token = "0x4000921")]
		internal static XmlQualifiedName ST_time;

		// Token: 0x04000922 RID: 2338
		[Token(Token = "0x4000922")]
		internal static XmlQualifiedName ST_date;

		// Token: 0x04000923 RID: 2339
		[Token(Token = "0x4000923")]
		internal static XmlQualifiedName ST_gYearMonth;

		// Token: 0x04000924 RID: 2340
		[Token(Token = "0x4000924")]
		internal static XmlQualifiedName ST_string;

		// Token: 0x04000925 RID: 2341
		[Token(Token = "0x4000925")]
		internal static XmlQualifiedName ST_anySimpleType;

		// Token: 0x04000926 RID: 2342
		[Token(Token = "0x4000926")]
		internal static XmlQualifiedName[] SimpleTypes;

		// Token: 0x04000927 RID: 2343
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000927")]
		private XmlSchema rootSchema;

		// Token: 0x04000928 RID: 2344
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000928")]
		private XmlSchemaSet schemaSet;

		// Token: 0x04000929 RID: 2345
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000929")]
		private XmlReader xtr;

		// Token: 0x0400092A RID: 2346
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400092A")]
		private NameTable nametable;

		// Token: 0x0400092B RID: 2347
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400092B")]
		private string TargetNamespace;

		// Token: 0x0400092C RID: 2348
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400092C")]
		private XmlNamespaceManager NamespaceManager;

		// Token: 0x0400092D RID: 2349
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400092D")]
		private ArrayList schemaList;

		// Token: 0x0400092E RID: 2350
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400092E")]
		private XmlSchemaInference.InferenceOption occurrence;

		// Token: 0x0400092F RID: 2351
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400092F")]
		private XmlSchemaInference.InferenceOption typeInference;

		/// <summary>Affects occurrence and type information inferred by the <see cref="T:System.Xml.Schema.XmlSchemaInference" /> class for elements and attributes in an XML document. </summary>
		// Token: 0x020001DE RID: 478
		[Token(Token = "0x20001DE")]
		public enum InferenceOption
		{
			/// <summary>Indicates that a more restrictive schema declaration should be inferred for a particular element or attribute.</summary>
			// Token: 0x04000931 RID: 2353
			[Token(Token = "0x4000931")]
			Restricted,
			/// <summary>Indicates that a less restrictive schema declaration should be inferred for a particular element or attribute.</summary>
			// Token: 0x04000932 RID: 2354
			[Token(Token = "0x4000932")]
			Relaxed
		}
	}
}
