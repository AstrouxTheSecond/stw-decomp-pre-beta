using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001EA RID: 490
	[Token(Token = "0x20001EA")]
	internal sealed class SchemaCollectionCompiler : BaseProcessor
	{
		// Token: 0x060012B7 RID: 4791 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012B7")]
		[Address(RVA = "0x1EC050", Offset = "0x1EB450", VA = "0x101EC050")]
		public SchemaCollectionCompiler(XmlNameTable nameTable, ValidationEventHandler eventHandler)
		{
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00008B68 File Offset: 0x00006D68
		[Token(Token = "0x60012B8")]
		[Address(RVA = "0x1E9610", Offset = "0x1E8A10", VA = "0x101E9610")]
		public bool Execute(XmlSchema schema, SchemaInfo schemaInfo, bool compileContentModel)
		{
			return default(bool);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012B9")]
		[Address(RVA = "0x1EBD80", Offset = "0x1EB180", VA = "0x101EBD80")]
		private void Prepare()
		{
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012BA")]
		[Address(RVA = "0x1E0EC0", Offset = "0x1E02C0", VA = "0x101E0EC0")]
		private void Cleanup()
		{
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012BB")]
		[Address(RVA = "0x1E18F0", Offset = "0x1E0CF0", VA = "0x101E18F0")]
		internal static void Cleanup(XmlSchema schema)
		{
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012BC")]
		[Address(RVA = "0x1E7920", Offset = "0x1E6D20", VA = "0x101E7920")]
		private void Compile()
		{
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012BD")]
		[Address(RVA = "0x1EB3A0", Offset = "0x1EA7A0", VA = "0x101EB3A0")]
		private void Output(SchemaInfo schemaInfo)
		{
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012BE")]
		[Address(RVA = "0x1E07C0", Offset = "0x1DFBC0", VA = "0x101E07C0")]
		private static void CleanupAttribute(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012BF")]
		[Address(RVA = "0x1E0780", Offset = "0x1DFB80", VA = "0x101E0780")]
		private static void CleanupAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C0")]
		[Address(RVA = "0x1E08A0", Offset = "0x1DFCA0", VA = "0x101E08A0")]
		private static void CleanupComplexType(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C1")]
		[Address(RVA = "0x1E0EA0", Offset = "0x1E02A0", VA = "0x101E0EA0")]
		private static void CleanupSimpleType(XmlSchemaSimpleType simpleType)
		{
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C2")]
		[Address(RVA = "0x1E0BB0", Offset = "0x1DFFB0", VA = "0x101E0BB0")]
		private static void CleanupElement(XmlSchemaElement element)
		{
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C3")]
		[Address(RVA = "0x1E07F0", Offset = "0x1DFBF0", VA = "0x101E07F0")]
		private static void CleanupAttributes(XmlSchemaObjectCollection attributes)
		{
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C4")]
		[Address(RVA = "0x1E0D10", Offset = "0x1E0110", VA = "0x101E0D10")]
		private static void CleanupGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C5")]
		[Address(RVA = "0x1E0D40", Offset = "0x1E0140", VA = "0x101E0D40")]
		private static void CleanupParticle(XmlSchemaParticle particle)
		{
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C6")]
		[Address(RVA = "0x1E74D0", Offset = "0x1E68D0", VA = "0x101E74D0")]
		private void CompileSubstitutionGroup(XmlSchemaSubstitutionGroupV1Compat substitutionGroup)
		{
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C7")]
		[Address(RVA = "0x1E04F0", Offset = "0x1DF8F0", VA = "0x101E04F0")]
		private void CheckSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup)
		{
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C8")]
		[Address(RVA = "0x1E5420", Offset = "0x1E4820", VA = "0x101E5420")]
		private void CompileGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012C9")]
		[Address(RVA = "0x1E6EA0", Offset = "0x1E62A0", VA = "0x101E6EA0")]
		private void CompileSimpleType(XmlSchemaSimpleType simpleType)
		{
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012CA")]
		[Address(RVA = "0x1E2BF0", Offset = "0x1E1FF0", VA = "0x101E2BF0")]
		private XmlSchemaSimpleType[] CompileBaseMemberTypes(XmlSchemaSimpleType simpleType)
		{
			return null;
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012CB")]
		[Address(RVA = "0x1E06A0", Offset = "0x1DFAA0", VA = "0x101E06A0")]
		private void CheckUnionType(XmlSchemaSimpleType unionMember, ArrayList memberTypeDefinitions, XmlSchemaSimpleType parentType)
		{
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012CC")]
		[Address(RVA = "0x1E40E0", Offset = "0x1E34E0", VA = "0x101E40E0")]
		private void CompileComplexType(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012CD")]
		[Address(RVA = "0x1E68D0", Offset = "0x1E5CD0", VA = "0x101E68D0")]
		private void CompileSimpleContentExtension(XmlSchemaComplexType complexType, XmlSchemaSimpleContentExtension simpleExtension)
		{
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012CE")]
		[Address(RVA = "0x1E6AC0", Offset = "0x1E5EC0", VA = "0x101E6AC0")]
		private void CompileSimpleContentRestriction(XmlSchemaComplexType complexType, XmlSchemaSimpleContentRestriction simpleRestriction)
		{
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012CF")]
		[Address(RVA = "0x1E3080", Offset = "0x1E2480", VA = "0x101E3080")]
		private void CompileComplexContentExtension(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentExtension complexExtension)
		{
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012D0")]
		[Address(RVA = "0x1E3460", Offset = "0x1E2860", VA = "0x101E3460")]
		private void CompileComplexContentRestriction(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaComplexContentRestriction complexRestriction)
		{
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012D1")]
		[Address(RVA = "0x1E03E0", Offset = "0x1DF7E0", VA = "0x101E03E0")]
		private void CheckParticleDerivation(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D2")]
		[Address(RVA = "0x1E4950", Offset = "0x1E3D50", VA = "0x101E4950")]
		private XmlSchemaParticle CompileContentTypeParticle(XmlSchemaParticle particle, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D3")]
		[Address(RVA = "0x1DFB90", Offset = "0x1DEF90", VA = "0x101DFB90")]
		private XmlSchemaParticle CannonicalizeParticle(XmlSchemaParticle particle, bool root, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D4")]
		[Address(RVA = "0x1DF4E0", Offset = "0x1DE8E0", VA = "0x101DF4E0")]
		private XmlSchemaParticle CannonicalizeElement(XmlSchemaElement element, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D5")]
		[Address(RVA = "0x1DF630", Offset = "0x1DEA30", VA = "0x101DF630")]
		private XmlSchemaParticle CannonicalizeGroupRef(XmlSchemaGroupRef groupRef, bool root, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D6")]
		[Address(RVA = "0x1DEA80", Offset = "0x1DDE80", VA = "0x101DEA80")]
		private XmlSchemaParticle CannonicalizeAll(XmlSchemaAll all, bool root, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D7")]
		[Address(RVA = "0x1DEF60", Offset = "0x1DE360", VA = "0x101DEF60")]
		private XmlSchemaParticle CannonicalizeChoice(XmlSchemaChoice choice, bool root, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012D8")]
		[Address(RVA = "0x1DFEF0", Offset = "0x1DF2F0", VA = "0x101DFEF0")]
		private XmlSchemaParticle CannonicalizeSequence(XmlSchemaSequence sequence, bool root, bool substitution)
		{
			return null;
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x00008B80 File Offset: 0x00006D80
		[Token(Token = "0x60012D9")]
		[Address(RVA = "0x1EABA0", Offset = "0x1E9FA0", VA = "0x101EABA0")]
		private bool IsValidRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle)
		{
			return default(bool);
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x00008B98 File Offset: 0x00006D98
		[Token(Token = "0x60012DA")]
		[Address(RVA = "0x1E9BF0", Offset = "0x1E8FF0", VA = "0x101E9BF0")]
		private bool IsElementFromElement(XmlSchemaElement derivedElement, XmlSchemaElement baseElement)
		{
			return default(bool);
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x00008BB0 File Offset: 0x00006DB0
		[Token(Token = "0x60012DB")]
		[Address(RVA = "0x1E9B70", Offset = "0x1E8F70", VA = "0x101E9B70")]
		private bool IsElementFromAny(XmlSchemaElement derivedElement, XmlSchemaAny baseAny)
		{
			return default(bool);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x00008BC8 File Offset: 0x00006DC8
		[Token(Token = "0x60012DC")]
		[Address(RVA = "0x1E9AF0", Offset = "0x1E8EF0", VA = "0x101E9AF0")]
		private bool IsAnyFromAny(XmlSchemaAny derivedAny, XmlSchemaAny baseAny)
		{
			return default(bool);
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x00008BE0 File Offset: 0x00006DE0
		[Token(Token = "0x60012DD")]
		[Address(RVA = "0x1EA060", Offset = "0x1E9460", VA = "0x101EA060")]
		private bool IsGroupBaseFromAny(XmlSchemaGroupBase derivedGroupBase, XmlSchemaAny baseAny)
		{
			return default(bool);
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x00008BF8 File Offset: 0x00006DF8
		[Token(Token = "0x60012DE")]
		[Address(RVA = "0x1E9D30", Offset = "0x1E9130", VA = "0x101E9D30")]
		private bool IsElementFromGroupBase(XmlSchemaElement derivedElement, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly)
		{
			return default(bool);
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x00008C10 File Offset: 0x00006E10
		[Token(Token = "0x60012DF")]
		[Address(RVA = "0x1EA240", Offset = "0x1E9640", VA = "0x101EA240")]
		private bool IsGroupBaseFromGroupBase(XmlSchemaGroupBase derivedGroupBase, XmlSchemaGroupBase baseGroupBase, bool skipEmptableOnly)
		{
			return default(bool);
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x00008C28 File Offset: 0x00006E28
		[Token(Token = "0x60012E0")]
		[Address(RVA = "0x1EA590", Offset = "0x1E9990", VA = "0x101EA590")]
		private bool IsSequenceFromAll(XmlSchemaSequence derivedSequence, XmlSchemaAll baseAll)
		{
			return default(bool);
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00008C40 File Offset: 0x00006E40
		[Token(Token = "0x60012E1")]
		[Address(RVA = "0x1EA8A0", Offset = "0x1E9CA0", VA = "0x101EA8A0")]
		private bool IsSequenceFromChoice(XmlSchemaSequence derivedSequence, XmlSchemaChoice baseChoice)
		{
			return default(bool);
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012E2")]
		[Address(RVA = "0x1DE650", Offset = "0x1DDA50", VA = "0x101DE650")]
		private void CalculateSequenceRange(XmlSchemaSequence sequence, out decimal minOccurs, out decimal maxOccurs)
		{
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x00008C58 File Offset: 0x00006E58
		[Token(Token = "0x60012E3")]
		[Address(RVA = "0x1EAA90", Offset = "0x1E9E90", VA = "0x101EAA90")]
		private bool IsValidOccurrenceRangeRestriction(XmlSchemaParticle derivedParticle, XmlSchemaParticle baseParticle)
		{
			return default(bool);
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x00008C70 File Offset: 0x00006E70
		[Token(Token = "0x60012E4")]
		[Address(RVA = "0x1EAAF0", Offset = "0x1E9EF0", VA = "0x101EAAF0")]
		private bool IsValidOccurrenceRangeRestriction(decimal minOccurs, decimal maxOccurs, decimal baseMinOccurs, decimal baseMaxOccurs)
		{
			return default(bool);
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x00008C88 File Offset: 0x00006E88
		[Token(Token = "0x60012E5")]
		[Address(RVA = "0x1E9870", Offset = "0x1E8C70", VA = "0x101E9870")]
		private int GetMappingParticle(XmlSchemaParticle particle, XmlSchemaObjectCollection collection)
		{
			return 0;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x00008CA0 File Offset: 0x00006EA0
		[Token(Token = "0x60012E6")]
		[Address(RVA = "0x1EA4F0", Offset = "0x1E98F0", VA = "0x101EA4F0")]
		private bool IsParticleEmptiable(XmlSchemaParticle particle)
		{
			return default(bool);
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012E7")]
		[Address(RVA = "0x1DDD10", Offset = "0x1DD110", VA = "0x101DDD10")]
		private void CalculateEffectiveTotalRange(XmlSchemaParticle particle, out decimal minOccurs, out decimal maxOccurs)
		{
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012E8")]
		[Address(RVA = "0x1EC020", Offset = "0x1EB420", VA = "0x101EC020")]
		private void PushComplexType(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x00008CB8 File Offset: 0x00006EB8
		[Token(Token = "0x60012E9")]
		[Address(RVA = "0x1E9930", Offset = "0x1E8D30", VA = "0x101E9930")]
		private XmlSchemaContentType GetSchemaContentType(XmlSchemaComplexType complexType, XmlSchemaComplexContent complexContent, XmlSchemaParticle particle)
		{
			return XmlSchemaContentType.TextOnly;
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012EA")]
		[Address(RVA = "0x1E1EF0", Offset = "0x1E12F0", VA = "0x101E1EF0")]
		private void CompileAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012EB")]
		[Address(RVA = "0x1E5960", Offset = "0x1E4D60", VA = "0x101E5960")]
		private void CompileLocalAttributes(XmlSchemaComplexType baseType, XmlSchemaComplexType derivedType, XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaDerivationMethod derivedBy)
		{
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012EC")]
		[Address(RVA = "0x1E1E90", Offset = "0x1E1290", VA = "0x101E1E90")]
		private XmlSchemaAnyAttribute CompileAnyAttributeUnion(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b)
		{
			return null;
		}

		// Token: 0x060012ED RID: 4845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012ED")]
		[Address(RVA = "0x1E1E30", Offset = "0x1E1230", VA = "0x101E1E30")]
		private XmlSchemaAnyAttribute CompileAnyAttributeIntersection(XmlSchemaAnyAttribute a, XmlSchemaAnyAttribute b)
		{
			return null;
		}

		// Token: 0x060012EE RID: 4846 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012EE")]
		[Address(RVA = "0x1E24C0", Offset = "0x1E18C0", VA = "0x101E24C0")]
		private void CompileAttribute(XmlSchemaAttribute xa)
		{
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012EF")]
		[Address(RVA = "0x1E54C0", Offset = "0x1E48C0", VA = "0x101E54C0")]
		private void CompileIdentityConstraint(XmlSchemaIdentityConstraint xi)
		{
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012F0")]
		[Address(RVA = "0x1E4AA0", Offset = "0x1E3EA0", VA = "0x101E4AA0")]
		private void CompileElement(XmlSchemaElement xe)
		{
		}

		// Token: 0x060012F1 RID: 4849 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012F1")]
		[Address(RVA = "0x1E3720", Offset = "0x1E2B20", VA = "0x101E3720")]
		private ContentValidator CompileComplexContent(XmlSchemaComplexType complexType)
		{
			return null;
		}

		// Token: 0x060012F2 RID: 4850 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012F2")]
		[Address(RVA = "0x1DD4E0", Offset = "0x1DC8E0", VA = "0x101DD4E0")]
		private void BuildParticleContentModel(ParticleContentValidator contentValidator, XmlSchemaParticle particle)
		{
		}

		// Token: 0x060012F3 RID: 4851 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012F3")]
		[Address(RVA = "0x1E6690", Offset = "0x1E5A90", VA = "0x101E6690")]
		private void CompileParticleElements(XmlSchemaComplexType complexType, XmlSchemaParticle particle)
		{
		}

		// Token: 0x060012F4 RID: 4852 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012F4")]
		[Address(RVA = "0x1E2FE0", Offset = "0x1E23E0", VA = "0x101E2FE0")]
		private void CompileCompexTypeElements(XmlSchemaComplexType complexType)
		{
		}

		// Token: 0x060012F5 RID: 4853 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012F5")]
		[Address(RVA = "0x1E99A0", Offset = "0x1E8DA0", VA = "0x101E99A0")]
		private XmlSchemaSimpleType GetSimpleType(XmlQualifiedName name)
		{
			return null;
		}

		// Token: 0x060012F6 RID: 4854 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012F6")]
		[Address(RVA = "0x1E97D0", Offset = "0x1E8BD0", VA = "0x101E97D0")]
		private XmlSchemaComplexType GetComplexType(XmlQualifiedName name)
		{
			return null;
		}

		// Token: 0x060012F7 RID: 4855 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60012F7")]
		[Address(RVA = "0x1E9670", Offset = "0x1E8A70", VA = "0x101E9670")]
		private XmlSchemaType GetAnySchemaType(XmlQualifiedName name)
		{
			return null;
		}

		// Token: 0x04000975 RID: 2421
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000975")]
		private bool compileContentModel;

		// Token: 0x04000976 RID: 2422
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000976")]
		private XmlSchemaObjectTable examplars;

		// Token: 0x04000977 RID: 2423
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000977")]
		private Stack complexTypeStack;

		// Token: 0x04000978 RID: 2424
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000978")]
		private XmlSchema schema;
	}
}
