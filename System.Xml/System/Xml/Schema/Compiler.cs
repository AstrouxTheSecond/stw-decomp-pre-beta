using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001F7 RID: 503
	[Token(Token = "0x20001F7")]
	internal sealed class Compiler : BaseProcessor
	{
		// Token: 0x060013AD RID: 5037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013AD")]
		[Address(RVA = "0x3D0A20", Offset = "0x3CFE20", VA = "0x103D0A20")]
		public Compiler(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchema schemaForSchema, XmlSchemaCompilationSettings compilationSettings)
		{
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00009060 File Offset: 0x00007260
		[Token(Token = "0x60013AE")]
		[Address(RVA = "0x3CA530", Offset = "0x3C9930", VA = "0x103CA530")]
		public bool Execute(XmlSchemaSet schemaSet, SchemaInfo schemaCompiledInfo)
		{
			return default(bool);
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013AF")]
		[Address(RVA = "0x3CE810", Offset = "0x3CDC10", VA = "0x103CE810")]
		internal void Prepare(XmlSchema schema, bool cleanup)
		{
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B0")]
		[Address(RVA = "0x3D08D0", Offset = "0x3CFCD0", VA = "0x103D08D0")]
		private void UpdateSForSSimpleTypes()
		{
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B1")]
		[Address(RVA = "0x3CDDA0", Offset = "0x3CD1A0", VA = "0x103CDDA0")]
		private void Output(SchemaInfo schemaInfo)
		{
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B2")]
		[Address(RVA = "0x3CA8E0", Offset = "0x3C9CE0", VA = "0x103CA8E0")]
		internal void ImportAllCompiledSchemas(XmlSchemaSet schemaSet)
		{
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00009078 File Offset: 0x00007278
		[Token(Token = "0x60013B3")]
		[Address(RVA = "0x3C8B20", Offset = "0x3C7F20", VA = "0x103C8B20")]
		internal bool Compile()
		{
			return default(bool);
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B4")]
		[Address(RVA = "0x3C27B0", Offset = "0x3C1BB0", VA = "0x103C27B0")]
		private void CleanupAttribute(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B5")]
		[Address(RVA = "0x3C2760", Offset = "0x3C1B60", VA = "0x103C2760")]
		private void CleanupAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B6")]
		[Address(RVA = "0x3C2890", Offset = "0x3C1C90", VA = "0x103C2890")]
		private void CleanupComplexType(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B7")]
		[Address(RVA = "0x3C3060", Offset = "0x3C2460", VA = "0x103C3060")]
		private void CleanupSimpleType(XmlSchemaSimpleType simpleType)
		{
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B8")]
		[Address(RVA = "0x3C2C40", Offset = "0x3C2040", VA = "0x103C2C40")]
		private void CleanupElement(XmlSchemaElement element)
		{
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013B9")]
		[Address(RVA = "0x3C27E0", Offset = "0x3C1BE0", VA = "0x103C27E0")]
		private void CleanupAttributes(XmlSchemaObjectCollection attributes)
		{
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013BA")]
		[Address(RVA = "0x3C2DA0", Offset = "0x3C21A0", VA = "0x103C2DA0")]
		private void CleanupGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013BB")]
		[Address(RVA = "0x3C2DE0", Offset = "0x3C21E0", VA = "0x103C2DE0")]
		private void CleanupParticle(XmlSchemaParticle particle)
		{
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013BC")]
		[Address(RVA = "0x3D0090", Offset = "0x3CF490", VA = "0x103D0090")]
		private void ProcessSubstitutionGroups()
		{
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013BD")]
		[Address(RVA = "0x3C86E0", Offset = "0x3C7AE0", VA = "0x103C86E0")]
		private void CompileSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup)
		{
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013BE")]
		[Address(RVA = "0x3D0650", Offset = "0x3CFA50", VA = "0x103D0650")]
		private void RecursivelyCheckRedefinedGroups(XmlSchemaGroup redefinedGroup, XmlSchemaGroup baseGroup)
		{
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013BF")]
		[Address(RVA = "0x3D05F0", Offset = "0x3CF9F0", VA = "0x103D05F0")]
		private void RecursivelyCheckRedefinedAttributeGroups(XmlSchemaAttributeGroup attributeGroup, XmlSchemaAttributeGroup baseAttributeGroup)
		{
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C0")]
		[Address(RVA = "0x3C6440", Offset = "0x3C5840", VA = "0x103C6440")]
		private void CompileGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C1")]
		[Address(RVA = "0x3C8070", Offset = "0x3C7470", VA = "0x103C8070")]
		private void CompileSimpleType(XmlSchemaSimpleType simpleType)
		{
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013C2")]
		[Address(RVA = "0x3C3D40", Offset = "0x3C3140", VA = "0x103C3D40")]
		private XmlSchemaSimpleType[] CompileBaseMemberTypes(XmlSchemaSimpleType simpleType)
		{
			return null;
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C3")]
		[Address(RVA = "0x3C2680", Offset = "0x3C1A80", VA = "0x103C2680")]
		private void CheckUnionType(XmlSchemaSimpleType unionMember, ArrayList memberTypeDefinitions, XmlSchemaSimpleType parentType)
		{
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C4")]
		[Address(RVA = "0x3C51B0", Offset = "0x3C45B0", VA = "0x103C51B0")]
		private void CompileComplexType(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C5")]
		[Address(RVA = "0x3C7AA0", Offset = "0x3C6EA0", VA = "0x103C7AA0")]
		private void CompileSimpleContentExtension(XmlSchemaComplexType complexType, XmlSchemaSimpleContentExtension simpleExtension)
		{
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C6")]
		[Address(RVA = "0x3C7C90", Offset = "0x3C7090", VA = "0x103C7C90")]
		private void CompileSimpleContentRestriction(XmlSchemaComplexType complexType, XmlSchemaSimpleContentRestriction simpleRestriction)
		{
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C7")]
		[Address(RVA = "0x3C4130", Offset = "0x3C3530", VA = "0x103C4130")]
		private void CompileComplexContentExtension(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentExtension complexExtension)
		{
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C8")]
		[Address(RVA = "0x3C4480", Offset = "0x3C3880", VA = "0x103C4480")]
		private void CompileComplexContentRestriction(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentRestriction complexRestriction)
		{
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013C9")]
		[Address(RVA = "0x3C21F0", Offset = "0x3C15F0", VA = "0x103C21F0")]
		private void CheckParticleDerivation(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013CA")]
		[Address(RVA = "0x3C25F0", Offset = "0x3C19F0", VA = "0x103C25F0")]
		private void CheckParticleDerivation(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle)
		{
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CB")]
		[Address(RVA = "0x3C58E0", Offset = "0x3C4CE0", VA = "0x103C58E0")]
		private XmlSchemaParticle CompileContentTypeParticle(XmlSchemaParticle particle)
		{
			return null;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CC")]
		[Address(RVA = "0x3C11A0", Offset = "0x3C05A0", VA = "0x103C11A0")]
		private XmlSchemaParticle CannonicalizeParticle(XmlSchemaParticle particle, bool root)
		{
			return null;
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CD")]
		[Address(RVA = "0x3C0A40", Offset = "0x3BFE40", VA = "0x103C0A40")]
		private XmlSchemaParticle CannonicalizeElement(XmlSchemaElement element)
		{
			return null;
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CE")]
		[Address(RVA = "0x3C0C60", Offset = "0x3C0060", VA = "0x103C0C60")]
		private XmlSchemaParticle CannonicalizeGroupRef(XmlSchemaGroupRef groupRef, bool root)
		{
			return null;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013CF")]
		[Address(RVA = "0x3C0250", Offset = "0x3BF650", VA = "0x103C0250")]
		private XmlSchemaParticle CannonicalizeAll(XmlSchemaAll all, bool root)
		{
			return null;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013D0")]
		[Address(RVA = "0x3C04B0", Offset = "0x3BF8B0", VA = "0x103C04B0")]
		private XmlSchemaParticle CannonicalizeChoice(XmlSchemaChoice choice, bool root)
		{
			return null;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013D1")]
		[Address(RVA = "0x3C16E0", Offset = "0x3C0AE0", VA = "0x103C16E0")]
		private XmlSchemaParticle CannonicalizeSequence(XmlSchemaSequence sequence, bool root)
		{
			return null;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013D2")]
		[Address(RVA = "0x3C1380", Offset = "0x3C0780", VA = "0x103C1380")]
		private XmlSchemaParticle CannonicalizePointlessRoot(XmlSchemaParticle particle)
		{
			return null;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00009090 File Offset: 0x00007290
		[Token(Token = "0x60013D3")]
		[Address(RVA = "0x3CCA40", Offset = "0x3CBE40", VA = "0x103CCA40")]
		private bool IsValidRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle)
		{
			return default(bool);
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x000090A8 File Offset: 0x000072A8
		[Token(Token = "0x60013D4")]
		[Address(RVA = "0x3CADF0", Offset = "0x3CA1F0", VA = "0x103CADF0")]
		private bool IsElementFromElement(XmlSchemaElement derivedElement, XmlSchemaElement baseElement)
		{
			return default(bool);
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000090C0 File Offset: 0x000072C0
		[Token(Token = "0x60013D5")]
		[Address(RVA = "0x3CAC20", Offset = "0x3CA020", VA = "0x103CAC20")]
		private bool IsElementFromAny(XmlSchemaElement derivedElement, XmlSchemaAny baseAny)
		{
			return default(bool);
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x000090D8 File Offset: 0x000072D8
		[Token(Token = "0x60013D6")]
		[Address(RVA = "0x3CA9B0", Offset = "0x3C9DB0", VA = "0x103CA9B0")]
		private bool IsAnyFromAny(XmlSchemaAny derivedAny, XmlSchemaAny baseAny)
		{
			return default(bool);
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x000090F0 File Offset: 0x000072F0
		[Token(Token = "0x60013D7")]
		[Address(RVA = "0x3CBAA0", Offset = "0x3CAEA0", VA = "0x103CBAA0")]
		private bool IsGroupBaseFromAny(XmlSchemaGroupBase derivedGroupBase, XmlSchemaAny baseAny)
		{
			return default(bool);
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00009108 File Offset: 0x00007308
		[Token(Token = "0x60013D8")]
		[Address(RVA = "0x3CB020", Offset = "0x3CA420", VA = "0x103CB020")]
		private bool IsElementFromGroupBase(XmlSchemaElement derivedElement, XmlSchemaGroupBase baseGroupBase)
		{
			return default(bool);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00009120 File Offset: 0x00007320
		[Token(Token = "0x60013D9")]
		[Address(RVA = "0x3CAAA0", Offset = "0x3C9EA0", VA = "0x103CAAA0")]
		private bool IsChoiceFromChoiceSubstGroup(XmlSchemaChoice derivedChoice, XmlSchemaChoice baseChoice)
		{
			return default(bool);
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00009138 File Offset: 0x00007338
		[Token(Token = "0x60013DA")]
		[Address(RVA = "0x3CBE60", Offset = "0x3CB260", VA = "0x103CBE60")]
		private bool IsGroupBaseFromGroupBase(XmlSchemaGroupBase derivedGroupBase, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly)
		{
			return default(bool);
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00009150 File Offset: 0x00007350
		[Token(Token = "0x60013DB")]
		[Address(RVA = "0x3CC2B0", Offset = "0x3CB6B0", VA = "0x103CC2B0")]
		private bool IsSequenceFromAll(XmlSchemaSequence derivedSequence, XmlSchemaAll baseAll)
		{
			return default(bool);
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00009168 File Offset: 0x00007368
		[Token(Token = "0x60013DC")]
		[Address(RVA = "0x3CC5E0", Offset = "0x3CB9E0", VA = "0x103CC5E0")]
		private bool IsSequenceFromChoice(XmlSchemaSequence derivedSequence, XmlSchemaChoice baseChoice)
		{
			return default(bool);
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x00009180 File Offset: 0x00007380
		[Token(Token = "0x60013DD")]
		[Address(RVA = "0x3CC9E0", Offset = "0x3CBDE0", VA = "0x103CC9E0")]
		private bool IsValidOccurrenceRangeRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle)
		{
			return default(bool);
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x00009198 File Offset: 0x00007398
		[Token(Token = "0x60013DE")]
		[Address(RVA = "0x3CC930", Offset = "0x3CBD30", VA = "0x103CC930")]
		private bool IsValidOccurrenceRangeRestriction(decimal minOccurs, decimal maxOccurs, decimal baseMinOccurs, decimal baseMaxOccurs)
		{
			return default(bool);
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x000091B0 File Offset: 0x000073B0
		[Token(Token = "0x60013DF")]
		[Address(RVA = "0x3CA760", Offset = "0x3C9B60", VA = "0x103CA760")]
		private int GetMappingParticle(XmlSchemaParticle particle, XmlSchemaObjectCollection collection)
		{
			return 0;
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000091C8 File Offset: 0x000073C8
		[Token(Token = "0x60013E0")]
		[Address(RVA = "0x3CC140", Offset = "0x3CB540", VA = "0x103CC140")]
		private bool IsParticleEmptiable(XmlSchemaParticle particle)
		{
			return default(bool);
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013E1")]
		[Address(RVA = "0x3BF970", Offset = "0x3BED70", VA = "0x103BF970")]
		private void CalculateEffectiveTotalRange(XmlSchemaParticle particle, out decimal minOccurs, out decimal maxOccurs)
		{
		}

		// Token: 0x060013E2 RID: 5090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013E2")]
		[Address(RVA = "0x3D05C0", Offset = "0x3CF9C0", VA = "0x103D05C0")]
		private void PushComplexType(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x000091E0 File Offset: 0x000073E0
		[Token(Token = "0x60013E3")]
		[Address(RVA = "0x1E9930", Offset = "0x1E8D30", VA = "0x101E9930")]
		private XmlSchemaContentType GetSchemaContentType(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaParticle particle)
		{
			return XmlSchemaContentType.TextOnly;
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013E4")]
		[Address(RVA = "0x3C31C0", Offset = "0x3C25C0", VA = "0x103C31C0")]
		private void CompileAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013E5")]
		[Address(RVA = "0x3C6970", Offset = "0x3C5D70", VA = "0x103C6970")]
		private void CompileLocalAttributes(XmlSchemaComplexType baseType, XmlSchemaComplexType derivedType, XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaDerivationMethod derivedBy)
		{
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013E6")]
		[Address(RVA = "0x3C1BC0", Offset = "0x3C0FC0", VA = "0x103C1BC0")]
		private void CheckAtrributeGroupRestriction(XmlSchemaAttributeGroup baseAttributeGroup, XmlSchemaAttributeGroup derivedAttributeGroup)
		{
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x000091F8 File Offset: 0x000073F8
		[Token(Token = "0x60013E7")]
		[Address(RVA = "0x3CC1E0", Offset = "0x3CB5E0", VA = "0x103CC1E0")]
		private bool IsProcessContentsRestricted(XmlSchemaComplexType baseType, XmlSchemaAnyAttribute derivedAttributeWildcard, XmlSchemaAnyAttribute baseAttributeWildcard)
		{
			return default(bool);
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013E8")]
		[Address(RVA = "0x3C3160", Offset = "0x3C2560", VA = "0x103C3160")]
		private XmlSchemaAnyAttribute CompileAnyAttributeUnion(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b)
		{
			return null;
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013E9")]
		[Address(RVA = "0x3C3100", Offset = "0x3C2500", VA = "0x103C3100")]
		private XmlSchemaAnyAttribute CompileAnyAttributeIntersection(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b)
		{
			return null;
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013EA")]
		[Address(RVA = "0x3C37B0", Offset = "0x3C2BB0", VA = "0x103C37B0")]
		private void CompileAttribute(XmlSchemaAttribute xa)
		{
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013EB")]
		[Address(RVA = "0x3D0770", Offset = "0x3CFB70", VA = "0x103D0770")]
		private void SetDefaultFixed(XmlSchemaAttribute xa, SchemaAttDef decl)
		{
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013EC")]
		[Address(RVA = "0x3C64E0", Offset = "0x3C58E0", VA = "0x103C64E0")]
		private void CompileIdentityConstraint(XmlSchemaIdentityConstraint xi)
		{
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013ED")]
		[Address(RVA = "0x3C5A30", Offset = "0x3C4E30", VA = "0x103C5A30")]
		private void CompileElement(XmlSchemaElement xe)
		{
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013EE")]
		[Address(RVA = "0x3C46F0", Offset = "0x3C3AF0", VA = "0x103C46F0")]
		private ContentValidator CompileComplexContent(XmlSchemaComplexType complexType)
		{
			return null;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x00009210 File Offset: 0x00007410
		[Token(Token = "0x60013EF")]
		[Address(RVA = "0x3BF380", Offset = "0x3BE780", VA = "0x103BF380")]
		private bool BuildParticleContentModel(ParticleContentValidator contentValidator, XmlSchemaParticle particle)
		{
			return default(bool);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013F0")]
		[Address(RVA = "0x3C7710", Offset = "0x3C6B10", VA = "0x103C7710")]
		private void CompileParticleElements(XmlSchemaComplexType complexType, XmlSchemaParticle particle)
		{
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013F1")]
		[Address(RVA = "0x3C7950", Offset = "0x3C6D50", VA = "0x103C7950")]
		private void CompileParticleElements(XmlSchemaParticle particle)
		{
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013F2")]
		[Address(RVA = "0x3C5080", Offset = "0x3C4480", VA = "0x103C5080")]
		private void CompileComplexTypeElements(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013F3")]
		[Address(RVA = "0x3CA820", Offset = "0x3C9C20", VA = "0x103CA820")]
		private XmlSchemaSimpleType GetSimpleType(XmlQualifiedName name)
		{
			return null;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013F4")]
		[Address(RVA = "0x3CA6D0", Offset = "0x3C9AD0", VA = "0x103CA6D0")]
		private XmlSchemaComplexType GetComplexType(XmlQualifiedName name)
		{
			return null;
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013F5")]
		[Address(RVA = "0x3CA590", Offset = "0x3C9990", VA = "0x103CA590")]
		private XmlSchemaType GetAnySchemaType(XmlQualifiedName name)
		{
			return null;
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013F6")]
		[Address(RVA = "0x3CA4D0", Offset = "0x3C98D0", VA = "0x103CA4D0")]
		private void CopyPosition(XmlSchemaAnnotated to, XmlSchemaAnnotated from, bool copyParent)
		{
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x00009228 File Offset: 0x00007428
		[Token(Token = "0x60013F7")]
		[Address(RVA = "0x3CB940", Offset = "0x3CAD40", VA = "0x103CB940")]
		private bool IsFixedEqual(SchemaDeclBase baseDecl, SchemaDeclBase derivedDecl)
		{
			return default(bool);
		}

		// Token: 0x04000ADB RID: 2779
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000ADB")]
		private string restrictionErrorMsg;

		// Token: 0x04000ADC RID: 2780
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000ADC")]
		private XmlSchemaObjectTable attributes;

		// Token: 0x04000ADD RID: 2781
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000ADD")]
		private XmlSchemaObjectTable attributeGroups;

		// Token: 0x04000ADE RID: 2782
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000ADE")]
		private XmlSchemaObjectTable elements;

		// Token: 0x04000ADF RID: 2783
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000ADF")]
		private XmlSchemaObjectTable schemaTypes;

		// Token: 0x04000AE0 RID: 2784
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000AE0")]
		private XmlSchemaObjectTable groups;

		// Token: 0x04000AE1 RID: 2785
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000AE1")]
		private XmlSchemaObjectTable notations;

		// Token: 0x04000AE2 RID: 2786
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000AE2")]
		private XmlSchemaObjectTable examplars;

		// Token: 0x04000AE3 RID: 2787
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000AE3")]
		private XmlSchemaObjectTable identityConstraints;

		// Token: 0x04000AE4 RID: 2788
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000AE4")]
		private Stack complexTypeStack;

		// Token: 0x04000AE5 RID: 2789
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000AE5")]
		private Hashtable schemasToCompile;

		// Token: 0x04000AE6 RID: 2790
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000AE6")]
		private Hashtable importedSchemas;

		// Token: 0x04000AE7 RID: 2791
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000AE7")]
		private XmlSchema schemaForSchema;
	}
}
