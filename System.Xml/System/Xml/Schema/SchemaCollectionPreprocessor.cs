using System;
using System.Collections;
using System.IO;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001EB RID: 491
	[Token(Token = "0x20001EB")]
	internal sealed class SchemaCollectionPreprocessor : BaseProcessor
	{
		// Token: 0x060012F8 RID: 4856 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012F8")]
		[Address(RVA = "0x39E0C0", Offset = "0x39D4C0", VA = "0x1039E0C0")]
		public SchemaCollectionPreprocessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler)
		{
		}

		// Token: 0x060012F9 RID: 4857 RVA: 0x00008CD0 File Offset: 0x00006ED0
		[Token(Token = "0x60012F9")]
		[Address(RVA = "0x394EA0", Offset = "0x3942A0", VA = "0x10394EA0")]
		public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals, XmlSchemaCollection xsc)
		{
			return default(bool);
		}

		// Token: 0x060012FA RID: 4858 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012FA")]
		[Address(RVA = "0x394A10", Offset = "0x393E10", VA = "0x10394A10")]
		private void Cleanup(XmlSchema schema)
		{
		}

		// Token: 0x17000531 RID: 1329
		// (set) Token: 0x060012FB RID: 4859 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000531")]
		internal XmlResolver XmlResolver
		{
			[Token(Token = "0x60012FB")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			set
			{
			}
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012FC")]
		[Address(RVA = "0x3951A0", Offset = "0x3945A0", VA = "0x103951A0")]
		private void LoadExternals(XmlSchema schema, XmlSchemaCollection xsc)
		{
		}

		// Token: 0x060012FD RID: 4861 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012FD")]
		[Address(RVA = "0x394370", Offset = "0x393770", VA = "0x10394370")]
		private void BuildRefNamespaces(XmlSchema schema)
		{
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012FE")]
		[Address(RVA = "0x39B920", Offset = "0x39AD20", VA = "0x1039B920")]
		private void Preprocess(XmlSchema schema, string targetNamespace, SchemaCollectionPreprocessor.Compositor compositor)
		{
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60012FF")]
		[Address(RVA = "0x399840", Offset = "0x398C40", VA = "0x10399840")]
		private void PreprocessRedefine(XmlSchemaRedefine redefine)
		{
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00008CE8 File Offset: 0x00006EE8
		[Token(Token = "0x6001300")]
		[Address(RVA = "0x394C40", Offset = "0x394040", VA = "0x10394C40")]
		private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name)
		{
			return 0;
		}

		// Token: 0x06001301 RID: 4865 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001301")]
		[Address(RVA = "0x3948B0", Offset = "0x393CB0", VA = "0x103948B0")]
		private void CheckRefinedGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x06001302 RID: 4866 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001302")]
		[Address(RVA = "0x394510", Offset = "0x393910", VA = "0x10394510")]
		private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x06001303 RID: 4867 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001303")]
		[Address(RVA = "0x394930", Offset = "0x393D30", VA = "0x10394930")]
		private void CheckRefinedSimpleType(XmlSchemaSimpleType stype)
		{
		}

		// Token: 0x06001304 RID: 4868 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001304")]
		[Address(RVA = "0x394630", Offset = "0x393A30", VA = "0x10394630")]
		private void CheckRefinedComplexType(XmlSchemaComplexType ctype)
		{
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001305")]
		[Address(RVA = "0x395E10", Offset = "0x395210", VA = "0x10395E10")]
		private void PreprocessAttribute(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001306")]
		[Address(RVA = "0x397840", Offset = "0x396C40", VA = "0x10397840")]
		private void PreprocessLocalAttribute(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001307")]
		[Address(RVA = "0x395BD0", Offset = "0x394FD0", VA = "0x10395BD0")]
		private void PreprocessAttributeContent(XmlSchemaAttribute attribute)
		{
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001308")]
		[Address(RVA = "0x395D60", Offset = "0x395160", VA = "0x10395D60")]
		private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001309")]
		[Address(RVA = "0x3972E0", Offset = "0x3966E0", VA = "0x103972E0")]
		private void PreprocessElement(XmlSchemaElement element)
		{
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600130A")]
		[Address(RVA = "0x397980", Offset = "0x396D80", VA = "0x10397980")]
		private void PreprocessLocalElement(XmlSchemaElement element)
		{
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600130B")]
		[Address(RVA = "0x397000", Offset = "0x396400", VA = "0x10397000")]
		private void PreprocessElementContent(XmlSchemaElement element)
		{
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600130C")]
		[Address(RVA = "0x3975A0", Offset = "0x3969A0", VA = "0x103975A0")]
		private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint)
		{
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600130D")]
		[Address(RVA = "0x39B190", Offset = "0x39A590", VA = "0x1039B190")]
		private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local)
		{
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600130E")]
		[Address(RVA = "0x396750", Offset = "0x395B50", VA = "0x10396750")]
		private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local)
		{
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600130F")]
		[Address(RVA = "0x397470", Offset = "0x396870", VA = "0x10397470")]
		private void PreprocessGroup(XmlSchemaGroup group)
		{
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001310")]
		[Address(RVA = "0x397C20", Offset = "0x397020", VA = "0x10397C20")]
		private void PreprocessNotation(XmlSchemaNotation notation)
		{
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001311")]
		[Address(RVA = "0x397E40", Offset = "0x397240", VA = "0x10397E40")]
		private void PreprocessParticle(XmlSchemaParticle particle)
		{
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001312")]
		[Address(RVA = "0x395EF0", Offset = "0x3952F0", VA = "0x10395EF0")]
		private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent)
		{
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001313")]
		[Address(RVA = "0x39DAA0", Offset = "0x39CEA0", VA = "0x1039DAA0")]
		private void ValidateIdAttribute(XmlSchemaObject xso)
		{
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001314")]
		[Address(RVA = "0x39DCF0", Offset = "0x39D0F0", VA = "0x1039DCF0")]
		private void ValidateNameAttribute(XmlSchemaObject xso)
		{
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001315")]
		[Address(RVA = "0x39DF70", Offset = "0x39D370", VA = "0x1039DF70")]
		private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value)
		{
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001316")]
		[Address(RVA = "0x1DB540", Offset = "0x1DA940", VA = "0x101DB540")]
		private void SetParent(XmlSchemaObject child, XmlSchemaObject parent)
		{
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001317")]
		[Address(RVA = "0x395B10", Offset = "0x394F10", VA = "0x10395B10")]
		private void PreprocessAnnotation(XmlSchemaObject schemaObject)
		{
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001318")]
		[Address(RVA = "0x39D9B0", Offset = "0x39CDB0", VA = "0x1039D9B0")]
		private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location)
		{
			return null;
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001319")]
		[Address(RVA = "0x395080", Offset = "0x394480", VA = "0x10395080")]
		private Stream GetSchemaEntity(Uri ruri)
		{
			return null;
		}

		// Token: 0x04000979 RID: 2425
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000979")]
		private XmlSchema schema;

		// Token: 0x0400097A RID: 2426
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400097A")]
		private string targetNamespace;

		// Token: 0x0400097B RID: 2427
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400097B")]
		private bool buildinIncluded;

		// Token: 0x0400097C RID: 2428
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400097C")]
		private XmlSchemaForm elementFormDefault;

		// Token: 0x0400097D RID: 2429
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400097D")]
		private XmlSchemaForm attributeFormDefault;

		// Token: 0x0400097E RID: 2430
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400097E")]
		private XmlSchemaDerivationMethod blockDefault;

		// Token: 0x0400097F RID: 2431
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400097F")]
		private XmlSchemaDerivationMethod finalDefault;

		// Token: 0x04000980 RID: 2432
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000980")]
		private Hashtable schemaLocations;

		// Token: 0x04000981 RID: 2433
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000981")]
		private Hashtable referenceNamespaces;

		// Token: 0x04000982 RID: 2434
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000982")]
		private string Xmlns;

		// Token: 0x04000983 RID: 2435
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000983")]
		private XmlResolver xmlResolver;

		// Token: 0x020001EC RID: 492
		[Token(Token = "0x20001EC")]
		private enum Compositor
		{
			// Token: 0x04000985 RID: 2437
			[Token(Token = "0x4000985")]
			Root,
			// Token: 0x04000986 RID: 2438
			[Token(Token = "0x4000986")]
			Include,
			// Token: 0x04000987 RID: 2439
			[Token(Token = "0x4000987")]
			Import
		}
	}
}
