using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E6 RID: 486
	[Token(Token = "0x20001E6")]
	internal sealed class Preprocessor : BaseProcessor
	{
		// Token: 0x0600125D RID: 4701 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600125D")]
		[Address(RVA = "0x1DBDC0", Offset = "0x1DB1C0", VA = "0x101DBDC0")]
		public Preprocessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x000089E8 File Offset: 0x00006BE8
		[Token(Token = "0x600125E")]
		[Address(RVA = "0x1D2110", Offset = "0x1D1510", VA = "0x101D2110")]
		public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals)
		{
			return default(bool);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600125F")]
		[Address(RVA = "0x1D11C0", Offset = "0x1D05C0", VA = "0x101D11C0")]
		private void Cleanup(XmlSchema schema)
		{
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001260")]
		[Address(RVA = "0x1D1130", Offset = "0x1D0530", VA = "0x101D1130")]
		private void CleanupRedefine(XmlSchemaExternal include)
		{
		}

		// Token: 0x17000518 RID: 1304
		// (set) Token: 0x06001261 RID: 4705 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000518")]
		internal XmlResolver XmlResolver
		{
			[Token(Token = "0x6001261")]
			[Address(RVA = "0x1DBE80", Offset = "0x1DB280", VA = "0x101DBE80")]
			set
			{
			}
		}

		// Token: 0x17000519 RID: 1305
		// (set) Token: 0x06001262 RID: 4706 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000519")]
		internal XmlReaderSettings ReaderSettings
		{
			[Token(Token = "0x6001262")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		// Token: 0x1700051A RID: 1306
		// (set) Token: 0x06001263 RID: 4707 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700051A")]
		internal Hashtable SchemaLocations
		{
			[Token(Token = "0x6001263")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			set
			{
			}
		}

		// Token: 0x1700051B RID: 1307
		// (set) Token: 0x06001264 RID: 4708 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700051B")]
		internal Hashtable ChameleonSchemas
		{
			[Token(Token = "0x6001264")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			set
			{
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700051C")]
		internal XmlSchema RootSchema
		{
			[Token(Token = "0x6001265")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001266")]
		[Address(RVA = "0x1D0AE0", Offset = "0x1CFEE0", VA = "0x101D0AE0")]
		private void BuildSchemaList(XmlSchema schema)
		{
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001267")]
		[Address(RVA = "0x1D2D40", Offset = "0x1D2140", VA = "0x101D2D40")]
		private void LoadExternals(XmlSchema schema)
		{
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001268")]
		[Address(RVA = "0x1D2640", Offset = "0x1D1A40", VA = "0x101D2640")]
		internal static XmlSchema GetBuildInSchema()
		{
			return null;
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001269")]
		[Address(RVA = "0x1D0900", Offset = "0x1CFD00", VA = "0x101D0900")]
		private void BuildRefNamespaces(XmlSchema schema)
		{
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600126A")]
		[Address(RVA = "0x1D3820", Offset = "0x1D2C20", VA = "0x101D3820")]
		private void ParseUri(string uri, string code, XmlSchemaObject sourceSchemaObject)
		{
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600126B")]
		[Address(RVA = "0x1D99A0", Offset = "0x1D8DA0", VA = "0x101D99A0")]
		private void Preprocess(XmlSchema schema, string targetNamespace, ArrayList imports)
		{
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600126C")]
		[Address(RVA = "0x1D12C0", Offset = "0x1D06C0", VA = "0x101D12C0")]
		private void CopyIncludedComponents(XmlSchema includedSchema, XmlSchema schema)
		{
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600126D")]
		[Address(RVA = "0x1D7D80", Offset = "0x1D7180", VA = "0x101D7D80")]
		private void PreprocessRedefine(RedefineEntry redefineEntry)
		{
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600126E")]
		[Address(RVA = "0x1D2B90", Offset = "0x1D1F90", VA = "0x101D2B90")]
		private void GetIncludedSet(XmlSchema schema, ArrayList includesList)
		{
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600126F")]
		[Address(RVA = "0x1D2CB0", Offset = "0x1D20B0", VA = "0x101D2CB0")]
		internal static XmlSchema GetParentSchema(XmlSchemaObject currentSchemaObject)
		{
			return null;
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001270")]
		[Address(RVA = "0x1DB560", Offset = "0x1DA960", VA = "0x101DB560")]
		private void SetSchemaDefaults(XmlSchema schema)
		{
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00008A00 File Offset: 0x00006C00
		[Token(Token = "0x6001271")]
		[Address(RVA = "0x1D1EC0", Offset = "0x1D12C0", VA = "0x101D1EC0")]
		private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name, XmlSchemaGroup redefined)
		{
			return 0;
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001272")]
		[Address(RVA = "0x1D0FD0", Offset = "0x1D03D0", VA = "0x101D0FD0")]
		private void CheckRefinedGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001273")]
		[Address(RVA = "0x1D0C30", Offset = "0x1D0030", VA = "0x101D0C30")]
		private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001274")]
		[Address(RVA = "0x1D1050", Offset = "0x1D0450", VA = "0x101D1050")]
		private void CheckRefinedSimpleType(XmlSchemaSimpleType stype)
		{
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001275")]
		[Address(RVA = "0x1D0D50", Offset = "0x1D0150", VA = "0x101D0D50")]
		private void CheckRefinedComplexType(XmlSchemaComplexType ctype)
		{
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001276")]
		[Address(RVA = "0x1D3D50", Offset = "0x1D3150", VA = "0x101D3D50")]
		private void PreprocessAttribute(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001277")]
		[Address(RVA = "0x1D5E00", Offset = "0x1D5200", VA = "0x101D5E00")]
		private void PreprocessLocalAttribute(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001278")]
		[Address(RVA = "0x1D3A60", Offset = "0x1D2E60", VA = "0x101D3A60")]
		private void PreprocessAttributeContent(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001279")]
		[Address(RVA = "0x1D3C40", Offset = "0x1D3040", VA = "0x101D3C40")]
		private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600127A")]
		[Address(RVA = "0x1D57E0", Offset = "0x1D4BE0", VA = "0x101D57E0")]
		private void PreprocessElement(XmlSchemaElement element)
		{
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600127B")]
		[Address(RVA = "0x1D5FA0", Offset = "0x1D53A0", VA = "0x101D5FA0")]
		private void PreprocessLocalElement(XmlSchemaElement element)
		{
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600127C")]
		[Address(RVA = "0x1D4FB0", Offset = "0x1D43B0", VA = "0x101D4FB0")]
		private void PreprocessElementContent(XmlSchemaElement element)
		{
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600127D")]
		[Address(RVA = "0x1D5B00", Offset = "0x1D4F00", VA = "0x101D5B00")]
		private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint)
		{
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600127E")]
		[Address(RVA = "0x1D92A0", Offset = "0x1D86A0", VA = "0x101D92A0")]
		private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local)
		{
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600127F")]
		[Address(RVA = "0x1D4680", Offset = "0x1D3A80", VA = "0x101D4680")]
		private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local)
		{
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001280")]
		[Address(RVA = "0x1D5970", Offset = "0x1D4D70", VA = "0x101D5970")]
		private void PreprocessGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001281")]
		[Address(RVA = "0x1D62A0", Offset = "0x1D56A0", VA = "0x101D62A0")]
		private void PreprocessNotation(XmlSchemaNotation notation)
		{
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001282")]
		[Address(RVA = "0x1D6500", Offset = "0x1D5900", VA = "0x101D6500")]
		private void PreprocessParticle(XmlSchemaParticle particle)
		{
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001283")]
		[Address(RVA = "0x1D3E30", Offset = "0x1D3230", VA = "0x101D3E30")]
		private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent)
		{
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001284")]
		[Address(RVA = "0x1DB640", Offset = "0x1DAA40", VA = "0x101DB640")]
		private void ValidateIdAttribute(XmlSchemaObject xso)
		{
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001285")]
		[Address(RVA = "0x1DB920", Offset = "0x1DAD20", VA = "0x101DB920")]
		private void ValidateNameAttribute(XmlSchemaObject xso)
		{
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001286")]
		[Address(RVA = "0x1DBBA0", Offset = "0x1DAFA0", VA = "0x101DBBA0")]
		private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value)
		{
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001287")]
		[Address(RVA = "0x1DB4F0", Offset = "0x1DA8F0", VA = "0x101DB4F0")]
		private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location)
		{
			return null;
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001288")]
		[Address(RVA = "0x1D2D10", Offset = "0x1D2110", VA = "0x101D2D10")]
		private object GetSchemaEntity(Uri ruri)
		{
			return null;
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001289")]
		[Address(RVA = "0x1D2A90", Offset = "0x1D1E90", VA = "0x101D2A90")]
		private XmlSchema GetChameleonSchema(string targetNamespace, XmlSchema schema)
		{
			return null;
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600128A")]
		[Address(RVA = "0x1DB540", Offset = "0x1DA940", VA = "0x101DB540")]
		private void SetParent(XmlSchemaObject child, XmlSchemaObject parent)
		{
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600128B")]
		[Address(RVA = "0x1D3970", Offset = "0x1D2D70", VA = "0x101D3970")]
		private void PreprocessAnnotation(XmlSchemaObject schemaObject)
		{
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600128C")]
		[Address(RVA = "0x1D39F0", Offset = "0x1D2DF0", VA = "0x101D39F0")]
		private void PreprocessAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x04000955 RID: 2389
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000955")]
		private string Xmlns;

		// Token: 0x04000956 RID: 2390
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000956")]
		private string NsXsi;

		// Token: 0x04000957 RID: 2391
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000957")]
		private string targetNamespace;

		// Token: 0x04000958 RID: 2392
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000958")]
		private XmlSchema rootSchema;

		// Token: 0x04000959 RID: 2393
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000959")]
		private XmlSchema currentSchema;

		// Token: 0x0400095A RID: 2394
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400095A")]
		private XmlSchemaForm elementFormDefault;

		// Token: 0x0400095B RID: 2395
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400095B")]
		private XmlSchemaForm attributeFormDefault;

		// Token: 0x0400095C RID: 2396
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400095C")]
		private XmlSchemaDerivationMethod blockDefault;

		// Token: 0x0400095D RID: 2397
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400095D")]
		private XmlSchemaDerivationMethod finalDefault;

		// Token: 0x0400095E RID: 2398
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400095E")]
		private Hashtable schemaLocations;

		// Token: 0x0400095F RID: 2399
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400095F")]
		private Hashtable chameleonSchemas;

		// Token: 0x04000960 RID: 2400
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000960")]
		private Hashtable referenceNamespaces;

		// Token: 0x04000961 RID: 2401
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000961")]
		private Hashtable processedExternals;

		// Token: 0x04000962 RID: 2402
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000962")]
		private SortedList lockList;

		// Token: 0x04000963 RID: 2403
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000963")]
		private XmlReaderSettings readerSettings;

		// Token: 0x04000964 RID: 2404
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000964")]
		private XmlSchema rootSchemaForRedefine;

		// Token: 0x04000965 RID: 2405
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000965")]
		private ArrayList redefinedList;

		// Token: 0x04000966 RID: 2406
		[Token(Token = "0x4000966")]
		private static XmlSchema builtInSchemaForXmlNS;

		// Token: 0x04000967 RID: 2407
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000967")]
		private XmlResolver xmlResolver;
	}
}
