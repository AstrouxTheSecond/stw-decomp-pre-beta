using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000276 RID: 630
	[Token(Token = "0x2000276")]
	internal sealed class XsdBuilder : SchemaBuilder
	{
		// Token: 0x06001920 RID: 6432 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001920")]
		[Address(RVA = "0x297AE0", Offset = "0x296EE0", VA = "0x10297AE0")]
		internal XsdBuilder(XmlReader reader, XmlNamespaceManager curmgr, XmlSchema schema, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler)
		{
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0000A980 File Offset: 0x00008B80
		[Token(Token = "0x6001921")]
		[Address(RVA = "0x290950", Offset = "0x28FD50", VA = "0x10290950", Slot = "4")]
		internal override bool ProcessElement(string prefix, string name, string ns)
		{
			return default(bool);
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001922")]
		[Address(RVA = "0x290490", Offset = "0x28F890", VA = "0x10290490", Slot = "5")]
		internal override void ProcessAttribute(string prefix, string name, string ns, string value)
		{
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x0000A998 File Offset: 0x00008B98
		[Token(Token = "0x6001923")]
		[Address(RVA = "0x28FE40", Offset = "0x28F240", VA = "0x1028FE40", Slot = "6")]
		internal override bool IsContentParsed()
		{
			return default(bool);
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001924")]
		[Address(RVA = "0x290AC0", Offset = "0x28FEC0", VA = "0x10290AC0", Slot = "7")]
		internal override void ProcessMarkup(XmlNode[] markup)
		{
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001925")]
		[Address(RVA = "0x290910", Offset = "0x28FD10", VA = "0x10290910", Slot = "8")]
		internal override void ProcessCData(string value)
		{
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001926")]
		[Address(RVA = "0x291D50", Offset = "0x291150", VA = "0x10291D50", Slot = "9")]
		internal override void StartChildren()
		{
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001927")]
		[Address(RVA = "0x28DE10", Offset = "0x28D210", VA = "0x1028DE10", Slot = "10")]
		internal override void EndChildren()
		{
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001928")]
		[Address(RVA = "0x290AE0", Offset = "0x28FEE0", VA = "0x10290AE0")]
		private void Push()
		{
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001929")]
		[Address(RVA = "0x2903F0", Offset = "0x28F7F0", VA = "0x102903F0")]
		private void Pop()
		{
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x0000A9B0 File Offset: 0x00008BB0
		[Token(Token = "0x170006BB")]
		private SchemaNames.Token CurrentElement
		{
			[Token(Token = "0x600192A")]
			[Address(RVA = "0x297C20", Offset = "0x297020", VA = "0x10297C20")]
			get
			{
				return SchemaNames.Token.Empty;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x0000A9C8 File Offset: 0x00008BC8
		[Token(Token = "0x170006BC")]
		private SchemaNames.Token ParentElement
		{
			[Token(Token = "0x600192B")]
			[Address(RVA = "0x297CC0", Offset = "0x2970C0", VA = "0x10297CC0")]
			get
			{
				return SchemaNames.Token.Empty;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170006BD")]
		private XmlSchemaObject ParentContainer
		{
			[Token(Token = "0x600192C")]
			[Address(RVA = "0x297C40", Offset = "0x297040", VA = "0x10297C40")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600192D")]
		[Address(RVA = "0x28DF20", Offset = "0x28D320", VA = "0x1028DF20")]
		private XmlSchemaObject GetContainer(XsdBuilder.State state)
		{
			return null;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600192E")]
		[Address(RVA = "0x291220", Offset = "0x290620", VA = "0x10291220")]
		private void SetContainer(XsdBuilder.State state, object container)
		{
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600192F")]
		[Address(RVA = "0x28C6A0", Offset = "0x28BAA0", VA = "0x1028C6A0")]
		private static void BuildAnnotated_Id(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001930")]
		[Address(RVA = "0x28D760", Offset = "0x28CB60", VA = "0x1028D760")]
		private static void BuildSchema_AttributeFormDefault(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001931")]
		[Address(RVA = "0x28D830", Offset = "0x28CC30", VA = "0x1028D830")]
		private static void BuildSchema_ElementFormDefault(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001932")]
		[Address(RVA = "0x28D900", Offset = "0x28CD00", VA = "0x1028D900")]
		private static void BuildSchema_TargetNamespace(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001933")]
		[Address(RVA = "0x28D920", Offset = "0x28CD20", VA = "0x1028D920")]
		private static void BuildSchema_Version(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001934")]
		[Address(RVA = "0x28D8B0", Offset = "0x28CCB0", VA = "0x1028D8B0")]
		private static void BuildSchema_FinalDefault(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001935")]
		[Address(RVA = "0x28D7E0", Offset = "0x28CBE0", VA = "0x1028D7E0")]
		private static void BuildSchema_BlockDefault(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001936")]
		[Address(RVA = "0x28F4B0", Offset = "0x28E8B0", VA = "0x1028F4B0")]
		private static void InitSchema(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001937")]
		[Address(RVA = "0x28F310", Offset = "0x28E710", VA = "0x1028F310")]
		private static void InitInclude(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001938")]
		[Address(RVA = "0x28D610", Offset = "0x28CA10", VA = "0x1028D610")]
		private static void BuildInclude_SchemaLocation(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001939")]
		[Address(RVA = "0x28F280", Offset = "0x28E680", VA = "0x1028F280")]
		private static void InitImport(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600193A")]
		[Address(RVA = "0x28D5B0", Offset = "0x28C9B0", VA = "0x1028D5B0")]
		private static void BuildImport_Namespace(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600193B")]
		[Address(RVA = "0x28D5E0", Offset = "0x28C9E0", VA = "0x1028D5E0")]
		private static void BuildImport_SchemaLocation(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600193C")]
		[Address(RVA = "0x28F420", Offset = "0x28E820", VA = "0x1028F420")]
		private static void InitRedefine(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600193D")]
		[Address(RVA = "0x28D730", Offset = "0x28CB30", VA = "0x1028D730")]
		private static void BuildRedefine_SchemaLocation(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600193E")]
		[Address(RVA = "0x28DF00", Offset = "0x28D300", VA = "0x1028DF00")]
		private static void EndRedefine(XsdBuilder builder)
		{
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600193F")]
		[Address(RVA = "0x28E7F0", Offset = "0x28DBF0", VA = "0x1028E7F0")]
		private static void InitAttribute(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001940")]
		[Address(RVA = "0x28C900", Offset = "0x28BD00", VA = "0x1028C900")]
		private static void BuildAttribute_Default(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001941")]
		[Address(RVA = "0x28C920", Offset = "0x28BD20", VA = "0x1028C920")]
		private static void BuildAttribute_Fixed(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001942")]
		[Address(RVA = "0x28C940", Offset = "0x28BD40", VA = "0x1028C940")]
		private static void BuildAttribute_Form(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001943")]
		[Address(RVA = "0x28CAA0", Offset = "0x28BEA0", VA = "0x1028CAA0")]
		private static void BuildAttribute_Use(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001944")]
		[Address(RVA = "0x28C9E0", Offset = "0x28BDE0", VA = "0x1028C9E0")]
		private static void BuildAttribute_Ref(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001945")]
		[Address(RVA = "0x28C9C0", Offset = "0x28BDC0", VA = "0x1028C9C0")]
		private static void BuildAttribute_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001946")]
		[Address(RVA = "0x28CA40", Offset = "0x28BE40", VA = "0x1028CA40")]
		private static void BuildAttribute_Type(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001947")]
		[Address(RVA = "0x28EC90", Offset = "0x28E090", VA = "0x1028EC90")]
		private static void InitElement(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001948")]
		[Address(RVA = "0x28CF90", Offset = "0x28C390", VA = "0x1028CF90")]
		private static void BuildElement_Abstract(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001949")]
		[Address(RVA = "0x28D000", Offset = "0x28C400", VA = "0x1028D000")]
		private static void BuildElement_Block(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600194A")]
		[Address(RVA = "0x28D050", Offset = "0x28C450", VA = "0x1028D050")]
		private static void BuildElement_Default(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600194B")]
		[Address(RVA = "0x28D0E0", Offset = "0x28C4E0", VA = "0x1028D0E0")]
		private static void BuildElement_Form(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600194C")]
		[Address(RVA = "0x28D2A0", Offset = "0x28C6A0", VA = "0x1028D2A0")]
		private static void BuildElement_SubstitutionGroup(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600194D")]
		[Address(RVA = "0x28D070", Offset = "0x28C470", VA = "0x1028D070")]
		private static void BuildElement_Final(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600194E")]
		[Address(RVA = "0x28D0C0", Offset = "0x28C4C0", VA = "0x1028D0C0")]
		private static void BuildElement_Fixed(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600194F")]
		[Address(RVA = "0x28D160", Offset = "0x28C560", VA = "0x1028D160")]
		private static void BuildElement_MaxOccurs(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001950")]
		[Address(RVA = "0x28D190", Offset = "0x28C590", VA = "0x1028D190")]
		private static void BuildElement_MinOccurs(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001951")]
		[Address(RVA = "0x28D1C0", Offset = "0x28C5C0", VA = "0x1028D1C0")]
		private static void BuildElement_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001952")]
		[Address(RVA = "0x28D1E0", Offset = "0x28C5E0", VA = "0x1028D1E0")]
		private static void BuildElement_Nillable(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001953")]
		[Address(RVA = "0x28D240", Offset = "0x28C640", VA = "0x1028D240")]
		private static void BuildElement_Ref(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001954")]
		[Address(RVA = "0x28D300", Offset = "0x28C700", VA = "0x1028D300")]
		private static void BuildElement_Type(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001955")]
		[Address(RVA = "0x28FB50", Offset = "0x28EF50", VA = "0x1028FB50")]
		private static void InitSimpleType(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001956")]
		[Address(RVA = "0x28DDC0", Offset = "0x28D1C0", VA = "0x1028DDC0")]
		private static void BuildSimpleType_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001957")]
		[Address(RVA = "0x28DD70", Offset = "0x28D170", VA = "0x1028DD70")]
		private static void BuildSimpleType_Final(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001958")]
		[Address(RVA = "0x28FA90", Offset = "0x28EE90", VA = "0x1028FA90")]
		private static void InitSimpleTypeUnion(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001959")]
		[Address(RVA = "0x28DBA0", Offset = "0x28CFA0", VA = "0x1028DBA0")]
		private static void BuildSimpleTypeUnion_MemberTypes(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600195A")]
		[Address(RVA = "0x28F8D0", Offset = "0x28ECD0", VA = "0x1028F8D0")]
		private static void InitSimpleTypeList(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600195B")]
		[Address(RVA = "0x28DAE0", Offset = "0x28CEE0", VA = "0x1028DAE0")]
		private static void BuildSimpleTypeList_ItemType(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600195C")]
		[Address(RVA = "0x28F9A0", Offset = "0x28EDA0", VA = "0x1028F9A0")]
		private static void InitSimpleTypeRestriction(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600195D")]
		[Address(RVA = "0x28DB40", Offset = "0x28CF40", VA = "0x1028DB40")]
		private static void BuildSimpleTypeRestriction_Base(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600195E")]
		[Address(RVA = "0x28EAE0", Offset = "0x28DEE0", VA = "0x1028EAE0")]
		private static void InitComplexType(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600195F")]
		[Address(RVA = "0x28CC40", Offset = "0x28C040", VA = "0x1028CC40")]
		private static void BuildComplexType_Abstract(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001960")]
		[Address(RVA = "0x28CCA0", Offset = "0x28C0A0", VA = "0x1028CCA0")]
		private static void BuildComplexType_Block(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001961")]
		[Address(RVA = "0x28CCF0", Offset = "0x28C0F0", VA = "0x1028CCF0")]
		private static void BuildComplexType_Final(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001962")]
		[Address(RVA = "0x28CD40", Offset = "0x28C140", VA = "0x1028CD40")]
		private static void BuildComplexType_Mixed(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001963")]
		[Address(RVA = "0x28CDB0", Offset = "0x28C1B0", VA = "0x1028CDB0")]
		private static void BuildComplexType_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001964")]
		[Address(RVA = "0x28EA20", Offset = "0x28DE20", VA = "0x1028EA20")]
		private static void InitComplexContent(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001965")]
		[Address(RVA = "0x28CBE0", Offset = "0x28BFE0", VA = "0x1028CBE0")]
		private static void BuildComplexContent_Mixed(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001966")]
		[Address(RVA = "0x28E900", Offset = "0x28DD00", VA = "0x1028E900")]
		private static void InitComplexContentExtension(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001967")]
		[Address(RVA = "0x28CB20", Offset = "0x28BF20", VA = "0x1028CB20")]
		private static void BuildComplexContentExtension_Base(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001968")]
		[Address(RVA = "0x28E9B0", Offset = "0x28DDB0", VA = "0x1028E9B0")]
		private static void InitComplexContentRestriction(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001969")]
		[Address(RVA = "0x28CB80", Offset = "0x28BF80", VA = "0x1028CB80")]
		private static void BuildComplexContentRestriction_Base(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600196A")]
		[Address(RVA = "0x28F810", Offset = "0x28EC10", VA = "0x1028F810")]
		private static void InitSimpleContent(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600196B")]
		[Address(RVA = "0x28F5C0", Offset = "0x28E9C0", VA = "0x1028F5C0")]
		private static void InitSimpleContentExtension(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600196C RID: 6508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600196C")]
		[Address(RVA = "0x28D940", Offset = "0x28CD40", VA = "0x1028D940")]
		private static void BuildSimpleContentExtension_Base(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600196D RID: 6509 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600196D")]
		[Address(RVA = "0x28F6E0", Offset = "0x28EAE0", VA = "0x1028F6E0")]
		private static void InitSimpleContentRestriction(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600196E")]
		[Address(RVA = "0x28DA10", Offset = "0x28CE10", VA = "0x1028DA10")]
		private static void BuildSimpleContentRestriction_Base(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600196F")]
		[Address(RVA = "0x28E750", Offset = "0x28DB50", VA = "0x1028E750")]
		private static void InitAttributeGroup(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001970")]
		[Address(RVA = "0x28C8D0", Offset = "0x28BCD0", VA = "0x1028C8D0")]
		private static void BuildAttributeGroup_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001971")]
		[Address(RVA = "0x28E6F0", Offset = "0x28DAF0", VA = "0x1028E6F0")]
		private static void InitAttributeGroupRef(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001972")]
		[Address(RVA = "0x28C870", Offset = "0x28BC70", VA = "0x1028C870")]
		private static void BuildAttributeGroupRef_Ref(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001973")]
		[Address(RVA = "0x28E3E0", Offset = "0x28D7E0", VA = "0x1028E3E0")]
		private static void InitAnyAttribute(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001974 RID: 6516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001974")]
		[Address(RVA = "0x28C6D0", Offset = "0x28BAD0", VA = "0x1028C6D0")]
		private static void BuildAnyAttribute_Namespace(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001975 RID: 6517 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001975")]
		[Address(RVA = "0x28C6F0", Offset = "0x28BAF0", VA = "0x1028C6F0")]
		private static void BuildAnyAttribute_ProcessContents(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001976")]
		[Address(RVA = "0x28F0D0", Offset = "0x28E4D0", VA = "0x1028F0D0")]
		private static void InitGroup(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001977")]
		[Address(RVA = "0x28D490", Offset = "0x28C890", VA = "0x1028D490")]
		private static void BuildGroup_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001978")]
		[Address(RVA = "0x28F060", Offset = "0x28E460", VA = "0x1028F060")]
		private static void InitGroupRef(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001979")]
		[Address(RVA = "0x28D6D0", Offset = "0x28CAD0", VA = "0x1028D6D0")]
		private static void BuildParticle_MaxOccurs(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600197A")]
		[Address(RVA = "0x28D700", Offset = "0x28CB00", VA = "0x1028D700")]
		private static void BuildParticle_MinOccurs(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600197B")]
		[Address(RVA = "0x28D430", Offset = "0x28C830", VA = "0x1028D430")]
		private static void BuildGroupRef_Ref(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600197C")]
		[Address(RVA = "0x28E2B0", Offset = "0x28D6B0", VA = "0x1028E2B0")]
		private static void InitAll(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600197D")]
		[Address(RVA = "0x28E890", Offset = "0x28DC90", VA = "0x1028E890")]
		private static void InitChoice(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600197E")]
		[Address(RVA = "0x28F550", Offset = "0x28E950", VA = "0x1028F550")]
		private static void InitSequence(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600197F")]
		[Address(RVA = "0x28E5F0", Offset = "0x28D9F0", VA = "0x1028E5F0")]
		private static void InitAny(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001980")]
		[Address(RVA = "0x28C770", Offset = "0x28BB70", VA = "0x1028C770")]
		private static void BuildAny_Namespace(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001981")]
		[Address(RVA = "0x28C790", Offset = "0x28BB90", VA = "0x1028C790")]
		private static void BuildAny_ProcessContents(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001982")]
		[Address(RVA = "0x28F3A0", Offset = "0x28E7A0", VA = "0x1028F3A0")]
		private static void InitNotation(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001983")]
		[Address(RVA = "0x28D640", Offset = "0x28CA40", VA = "0x1028D640")]
		private static void BuildNotation_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001984")]
		[Address(RVA = "0x28D670", Offset = "0x28CA70", VA = "0x1028D670")]
		private static void BuildNotation_Public(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001985")]
		[Address(RVA = "0x28D6A0", Offset = "0x28CAA0", VA = "0x1028D6A0")]
		private static void BuildNotation_System(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001986")]
		[Address(RVA = "0x28ED60", Offset = "0x28E160", VA = "0x1028ED60")]
		private static void InitFacet(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001987")]
		[Address(RVA = "0x28D360", Offset = "0x28C760", VA = "0x1028D360")]
		private static void BuildFacet_Fixed(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001988 RID: 6536 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001988")]
		[Address(RVA = "0x28D3D0", Offset = "0x28C7D0", VA = "0x1028D3D0")]
		private static void BuildFacet_Value(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001989 RID: 6537 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001989")]
		[Address(RVA = "0x28F170", Offset = "0x28E570", VA = "0x1028F170")]
		private static void InitIdentityConstraint(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600198A RID: 6538 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600198A")]
		[Address(RVA = "0x28D4B0", Offset = "0x28C8B0", VA = "0x1028D4B0")]
		private static void BuildIdentityConstraint_Name(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600198B")]
		[Address(RVA = "0x28D4E0", Offset = "0x28C8E0", VA = "0x1028D4E0")]
		private static void BuildIdentityConstraint_Refer(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600198C")]
		[Address(RVA = "0x28F4D0", Offset = "0x28E8D0", VA = "0x1028F4D0")]
		private static void InitSelector(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600198D")]
		[Address(RVA = "0x28D400", Offset = "0x28C800", VA = "0x1028D400")]
		private static void BuildSelector_XPath(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600198E")]
		[Address(RVA = "0x28EFC0", Offset = "0x28E3C0", VA = "0x1028EFC0")]
		private static void InitField(XsdBuilder builder, string value)
		{
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600198F")]
		[Address(RVA = "0x28D400", Offset = "0x28C800", VA = "0x1028D400")]
		private static void BuildField_XPath(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001990")]
		[Address(RVA = "0x28E320", Offset = "0x28D720", VA = "0x1028E320")]
		private static void InitAnnotation(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001991")]
		[Address(RVA = "0x28E660", Offset = "0x28DA60", VA = "0x1028E660")]
		private static void InitAppinfo(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001992")]
		[Address(RVA = "0x28C810", Offset = "0x28BC10", VA = "0x1028C810")]
		private static void BuildAppinfo_Source(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001993")]
		[Address(RVA = "0x28DDE0", Offset = "0x28D1E0", VA = "0x1028DDE0")]
		private static void EndAppinfo(XsdBuilder builder)
		{
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001994")]
		[Address(RVA = "0x28EC00", Offset = "0x28E000", VA = "0x1028EC00")]
		private static void InitDocumentation(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001995")]
		[Address(RVA = "0x28CDD0", Offset = "0x28C1D0", VA = "0x1028CDD0")]
		private static void BuildDocumentation_Source(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001996")]
		[Address(RVA = "0x28CE30", Offset = "0x28C230", VA = "0x1028CE30")]
		private static void BuildDocumentation_XmlLang(XsdBuilder builder, string value)
		{
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001997")]
		[Address(RVA = "0x28DED0", Offset = "0x28D2D0", VA = "0x1028DED0")]
		private static void EndDocumentation(XsdBuilder builder)
		{
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001998")]
		[Address(RVA = "0x28C1E0", Offset = "0x28B5E0", VA = "0x1028C1E0")]
		private void AddAttribute(XmlSchemaObject value)
		{
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001999")]
		[Address(RVA = "0x28C430", Offset = "0x28B830", VA = "0x1028C430")]
		private void AddParticle(XmlSchemaParticle particle)
		{
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0000A9E0 File Offset: 0x00008BE0
		[Token(Token = "0x600199A")]
		[Address(RVA = "0x28E130", Offset = "0x28D530", VA = "0x1028E130")]
		private bool GetNextState(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0000A9F8 File Offset: 0x00008BF8
		[Token(Token = "0x600199B")]
		[Address(RVA = "0x28FE60", Offset = "0x28F260", VA = "0x1028FE60")]
		private bool IsSkipableElement(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600199C")]
		[Address(RVA = "0x291C60", Offset = "0x291060", VA = "0x10291C60")]
		private void SetMinOccurs(XmlSchemaParticle particle, string value)
		{
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600199D")]
		[Address(RVA = "0x291B70", Offset = "0x290F70", VA = "0x10291B70")]
		private void SetMaxOccurs(XmlSchemaParticle particle, string value)
		{
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x0000AA10 File Offset: 0x00008C10
		[Token(Token = "0x600199E")]
		[Address(RVA = "0x2900D0", Offset = "0x28F4D0", VA = "0x102900D0")]
		private bool ParseBoolean(string value, string attributeName)
		{
			return default(bool);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x0000AA28 File Offset: 0x00008C28
		[Token(Token = "0x600199F")]
		[Address(RVA = "0x2901E0", Offset = "0x28F5E0", VA = "0x102901E0")]
		private int ParseEnum(string value, string attributeName, string[] values)
		{
			return 0;
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A0")]
		[Address(RVA = "0x290290", Offset = "0x28F690", VA = "0x10290290")]
		private XmlQualifiedName ParseQName(string value, string attributeName)
		{
			return null;
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x0000AA40 File Offset: 0x00008C40
		[Token(Token = "0x60019A1")]
		[Address(RVA = "0x28FE90", Offset = "0x28F290", VA = "0x1028FE90")]
		private int ParseBlockFinalEnum(string value, string attributeName)
		{
			return 0;
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60019A2")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0")]
		private static string ParseUriReference(string s)
		{
			return null;
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019A3")]
		[Address(RVA = "0x290FB0", Offset = "0x2903B0", VA = "0x10290FB0")]
		private void SendValidationEvent(string code, string arg0, string arg1, string arg2)
		{
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019A4")]
		[Address(RVA = "0x291160", Offset = "0x290560", VA = "0x10291160")]
		private void SendValidationEvent(string code, string msg)
		{
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019A5")]
		[Address(RVA = "0x290E60", Offset = "0x290260", VA = "0x10290E60")]
		private void SendValidationEvent(string code, string[] args, XmlSeverityType severity)
		{
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019A6")]
		[Address(RVA = "0x290F20", Offset = "0x290320", VA = "0x10290F20")]
		private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019A7")]
		[Address(RVA = "0x290DD0", Offset = "0x2901D0", VA = "0x10290DD0")]
		private void SendValidationEvent(XmlSchemaException e)
		{
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60019A8")]
		[Address(RVA = "0x290D30", Offset = "0x290130", VA = "0x10290D30")]
		private void RecordPosition()
		{
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60019A9")]
		[Address(RVA = "0x291EE0", Offset = "0x2912E0", VA = "0x10291EE0")]
		static XsdBuilder()
		{
		}

		// Token: 0x04000D57 RID: 3415
		[Token(Token = "0x4000D57")]
		private static readonly XsdBuilder.State[] SchemaElement;

		// Token: 0x04000D58 RID: 3416
		[Token(Token = "0x4000D58")]
		private static readonly XsdBuilder.State[] SchemaSubelements;

		// Token: 0x04000D59 RID: 3417
		[Token(Token = "0x4000D59")]
		private static readonly XsdBuilder.State[] AttributeSubelements;

		// Token: 0x04000D5A RID: 3418
		[Token(Token = "0x4000D5A")]
		private static readonly XsdBuilder.State[] ElementSubelements;

		// Token: 0x04000D5B RID: 3419
		[Token(Token = "0x4000D5B")]
		private static readonly XsdBuilder.State[] ComplexTypeSubelements;

		// Token: 0x04000D5C RID: 3420
		[Token(Token = "0x4000D5C")]
		private static readonly XsdBuilder.State[] SimpleContentSubelements;

		// Token: 0x04000D5D RID: 3421
		[Token(Token = "0x4000D5D")]
		private static readonly XsdBuilder.State[] SimpleContentExtensionSubelements;

		// Token: 0x04000D5E RID: 3422
		[Token(Token = "0x4000D5E")]
		private static readonly XsdBuilder.State[] SimpleContentRestrictionSubelements;

		// Token: 0x04000D5F RID: 3423
		[Token(Token = "0x4000D5F")]
		private static readonly XsdBuilder.State[] ComplexContentSubelements;

		// Token: 0x04000D60 RID: 3424
		[Token(Token = "0x4000D60")]
		private static readonly XsdBuilder.State[] ComplexContentExtensionSubelements;

		// Token: 0x04000D61 RID: 3425
		[Token(Token = "0x4000D61")]
		private static readonly XsdBuilder.State[] ComplexContentRestrictionSubelements;

		// Token: 0x04000D62 RID: 3426
		[Token(Token = "0x4000D62")]
		private static readonly XsdBuilder.State[] SimpleTypeSubelements;

		// Token: 0x04000D63 RID: 3427
		[Token(Token = "0x4000D63")]
		private static readonly XsdBuilder.State[] SimpleTypeRestrictionSubelements;

		// Token: 0x04000D64 RID: 3428
		[Token(Token = "0x4000D64")]
		private static readonly XsdBuilder.State[] SimpleTypeListSubelements;

		// Token: 0x04000D65 RID: 3429
		[Token(Token = "0x4000D65")]
		private static readonly XsdBuilder.State[] SimpleTypeUnionSubelements;

		// Token: 0x04000D66 RID: 3430
		[Token(Token = "0x4000D66")]
		private static readonly XsdBuilder.State[] RedefineSubelements;

		// Token: 0x04000D67 RID: 3431
		[Token(Token = "0x4000D67")]
		private static readonly XsdBuilder.State[] AttributeGroupSubelements;

		// Token: 0x04000D68 RID: 3432
		[Token(Token = "0x4000D68")]
		private static readonly XsdBuilder.State[] GroupSubelements;

		// Token: 0x04000D69 RID: 3433
		[Token(Token = "0x4000D69")]
		private static readonly XsdBuilder.State[] AllSubelements;

		// Token: 0x04000D6A RID: 3434
		[Token(Token = "0x4000D6A")]
		private static readonly XsdBuilder.State[] ChoiceSequenceSubelements;

		// Token: 0x04000D6B RID: 3435
		[Token(Token = "0x4000D6B")]
		private static readonly XsdBuilder.State[] IdentityConstraintSubelements;

		// Token: 0x04000D6C RID: 3436
		[Token(Token = "0x4000D6C")]
		private static readonly XsdBuilder.State[] AnnotationSubelements;

		// Token: 0x04000D6D RID: 3437
		[Token(Token = "0x4000D6D")]
		private static readonly XsdBuilder.State[] AnnotatedSubelements;

		// Token: 0x04000D6E RID: 3438
		[Token(Token = "0x4000D6E")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SchemaAttributes;

		// Token: 0x04000D6F RID: 3439
		[Token(Token = "0x4000D6F")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AttributeAttributes;

		// Token: 0x04000D70 RID: 3440
		[Token(Token = "0x4000D70")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ElementAttributes;

		// Token: 0x04000D71 RID: 3441
		[Token(Token = "0x4000D71")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ComplexTypeAttributes;

		// Token: 0x04000D72 RID: 3442
		[Token(Token = "0x4000D72")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleContentAttributes;

		// Token: 0x04000D73 RID: 3443
		[Token(Token = "0x4000D73")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleContentExtensionAttributes;

		// Token: 0x04000D74 RID: 3444
		[Token(Token = "0x4000D74")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleContentRestrictionAttributes;

		// Token: 0x04000D75 RID: 3445
		[Token(Token = "0x4000D75")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ComplexContentAttributes;

		// Token: 0x04000D76 RID: 3446
		[Token(Token = "0x4000D76")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ComplexContentExtensionAttributes;

		// Token: 0x04000D77 RID: 3447
		[Token(Token = "0x4000D77")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ComplexContentRestrictionAttributes;

		// Token: 0x04000D78 RID: 3448
		[Token(Token = "0x4000D78")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeAttributes;

		// Token: 0x04000D79 RID: 3449
		[Token(Token = "0x4000D79")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeRestrictionAttributes;

		// Token: 0x04000D7A RID: 3450
		[Token(Token = "0x4000D7A")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeUnionAttributes;

		// Token: 0x04000D7B RID: 3451
		[Token(Token = "0x4000D7B")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SimpleTypeListAttributes;

		// Token: 0x04000D7C RID: 3452
		[Token(Token = "0x4000D7C")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AttributeGroupAttributes;

		// Token: 0x04000D7D RID: 3453
		[Token(Token = "0x4000D7D")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AttributeGroupRefAttributes;

		// Token: 0x04000D7E RID: 3454
		[Token(Token = "0x4000D7E")]
		private static readonly XsdBuilder.XsdAttributeEntry[] GroupAttributes;

		// Token: 0x04000D7F RID: 3455
		[Token(Token = "0x4000D7F")]
		private static readonly XsdBuilder.XsdAttributeEntry[] GroupRefAttributes;

		// Token: 0x04000D80 RID: 3456
		[Token(Token = "0x4000D80")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ParticleAttributes;

		// Token: 0x04000D81 RID: 3457
		[Token(Token = "0x4000D81")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AnyAttributes;

		// Token: 0x04000D82 RID: 3458
		[Token(Token = "0x4000D82")]
		private static readonly XsdBuilder.XsdAttributeEntry[] IdentityConstraintAttributes;

		// Token: 0x04000D83 RID: 3459
		[Token(Token = "0x4000D83")]
		private static readonly XsdBuilder.XsdAttributeEntry[] SelectorAttributes;

		// Token: 0x04000D84 RID: 3460
		[Token(Token = "0x4000D84")]
		private static readonly XsdBuilder.XsdAttributeEntry[] FieldAttributes;

		// Token: 0x04000D85 RID: 3461
		[Token(Token = "0x4000D85")]
		private static readonly XsdBuilder.XsdAttributeEntry[] NotationAttributes;

		// Token: 0x04000D86 RID: 3462
		[Token(Token = "0x4000D86")]
		private static readonly XsdBuilder.XsdAttributeEntry[] IncludeAttributes;

		// Token: 0x04000D87 RID: 3463
		[Token(Token = "0x4000D87")]
		private static readonly XsdBuilder.XsdAttributeEntry[] ImportAttributes;

		// Token: 0x04000D88 RID: 3464
		[Token(Token = "0x4000D88")]
		private static readonly XsdBuilder.XsdAttributeEntry[] FacetAttributes;

		// Token: 0x04000D89 RID: 3465
		[Token(Token = "0x4000D89")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AnyAttributeAttributes;

		// Token: 0x04000D8A RID: 3466
		[Token(Token = "0x4000D8A")]
		private static readonly XsdBuilder.XsdAttributeEntry[] DocumentationAttributes;

		// Token: 0x04000D8B RID: 3467
		[Token(Token = "0x4000D8B")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AppinfoAttributes;

		// Token: 0x04000D8C RID: 3468
		[Token(Token = "0x4000D8C")]
		private static readonly XsdBuilder.XsdAttributeEntry[] RedefineAttributes;

		// Token: 0x04000D8D RID: 3469
		[Token(Token = "0x4000D8D")]
		private static readonly XsdBuilder.XsdAttributeEntry[] AnnotationAttributes;

		// Token: 0x04000D8E RID: 3470
		[Token(Token = "0x4000D8E")]
		private static readonly XsdBuilder.XsdEntry[] SchemaEntries;

		// Token: 0x04000D8F RID: 3471
		[Token(Token = "0x4000D8F")]
		private static readonly int[] DerivationMethodValues;

		// Token: 0x04000D90 RID: 3472
		[Token(Token = "0x4000D90")]
		private static readonly string[] DerivationMethodStrings;

		// Token: 0x04000D91 RID: 3473
		[Token(Token = "0x4000D91")]
		private static readonly string[] FormStringValues;

		// Token: 0x04000D92 RID: 3474
		[Token(Token = "0x4000D92")]
		private static readonly string[] UseStringValues;

		// Token: 0x04000D93 RID: 3475
		[Token(Token = "0x4000D93")]
		private static readonly string[] ProcessContentsStringValues;

		// Token: 0x04000D94 RID: 3476
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000D94")]
		private XmlReader reader;

		// Token: 0x04000D95 RID: 3477
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000D95")]
		private PositionInfo positionInfo;

		// Token: 0x04000D96 RID: 3478
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000D96")]
		private XsdBuilder.XsdEntry currentEntry;

		// Token: 0x04000D97 RID: 3479
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000D97")]
		private XsdBuilder.XsdEntry nextEntry;

		// Token: 0x04000D98 RID: 3480
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000D98")]
		private bool hasChild;

		// Token: 0x04000D99 RID: 3481
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000D99")]
		private HWStack stateHistory;

		// Token: 0x04000D9A RID: 3482
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000D9A")]
		private Stack containerStack;

		// Token: 0x04000D9B RID: 3483
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000D9B")]
		private XmlNameTable nameTable;

		// Token: 0x04000D9C RID: 3484
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000D9C")]
		private SchemaNames schemaNames;

		// Token: 0x04000D9D RID: 3485
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000D9D")]
		private XmlNamespaceManager namespaceManager;

		// Token: 0x04000D9E RID: 3486
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000D9E")]
		private bool canIncludeImport;

		// Token: 0x04000D9F RID: 3487
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000D9F")]
		private XmlSchema schema;

		// Token: 0x04000DA0 RID: 3488
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000DA0")]
		private XmlSchemaObject xso;

		// Token: 0x04000DA1 RID: 3489
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000DA1")]
		private XmlSchemaElement element;

		// Token: 0x04000DA2 RID: 3490
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000DA2")]
		private XmlSchemaAny anyElement;

		// Token: 0x04000DA3 RID: 3491
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000DA3")]
		private XmlSchemaAttribute attribute;

		// Token: 0x04000DA4 RID: 3492
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000DA4")]
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000DA5 RID: 3493
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000DA5")]
		private XmlSchemaComplexType complexType;

		// Token: 0x04000DA6 RID: 3494
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000DA6")]
		private XmlSchemaSimpleType simpleType;

		// Token: 0x04000DA7 RID: 3495
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000DA7")]
		private XmlSchemaComplexContent complexContent;

		// Token: 0x04000DA8 RID: 3496
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000DA8")]
		private XmlSchemaComplexContentExtension complexContentExtension;

		// Token: 0x04000DA9 RID: 3497
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000DA9")]
		private XmlSchemaComplexContentRestriction complexContentRestriction;

		// Token: 0x04000DAA RID: 3498
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000DAA")]
		private XmlSchemaSimpleContent simpleContent;

		// Token: 0x04000DAB RID: 3499
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000DAB")]
		private XmlSchemaSimpleContentExtension simpleContentExtension;

		// Token: 0x04000DAC RID: 3500
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000DAC")]
		private XmlSchemaSimpleContentRestriction simpleContentRestriction;

		// Token: 0x04000DAD RID: 3501
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000DAD")]
		private XmlSchemaSimpleTypeUnion simpleTypeUnion;

		// Token: 0x04000DAE RID: 3502
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x4000DAE")]
		private XmlSchemaSimpleTypeList simpleTypeList;

		// Token: 0x04000DAF RID: 3503
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000DAF")]
		private XmlSchemaSimpleTypeRestriction simpleTypeRestriction;

		// Token: 0x04000DB0 RID: 3504
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000DB0")]
		private XmlSchemaGroup group;

		// Token: 0x04000DB1 RID: 3505
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000DB1")]
		private XmlSchemaGroupRef groupRef;

		// Token: 0x04000DB2 RID: 3506
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000DB2")]
		private XmlSchemaAll all;

		// Token: 0x04000DB3 RID: 3507
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x4000DB3")]
		private XmlSchemaChoice choice;

		// Token: 0x04000DB4 RID: 3508
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x4000DB4")]
		private XmlSchemaSequence sequence;

		// Token: 0x04000DB5 RID: 3509
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000DB5")]
		private XmlSchemaParticle particle;

		// Token: 0x04000DB6 RID: 3510
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000DB6")]
		private XmlSchemaAttributeGroup attributeGroup;

		// Token: 0x04000DB7 RID: 3511
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000DB7")]
		private XmlSchemaAttributeGroupRef attributeGroupRef;

		// Token: 0x04000DB8 RID: 3512
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000DB8")]
		private XmlSchemaNotation notation;

		// Token: 0x04000DB9 RID: 3513
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x4000DB9")]
		private XmlSchemaIdentityConstraint identityConstraint;

		// Token: 0x04000DBA RID: 3514
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000DBA")]
		private XmlSchemaXPath xpath;

		// Token: 0x04000DBB RID: 3515
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x4000DBB")]
		private XmlSchemaInclude include;

		// Token: 0x04000DBC RID: 3516
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x4000DBC")]
		private XmlSchemaImport import;

		// Token: 0x04000DBD RID: 3517
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000DBD")]
		private XmlSchemaAnnotation annotation;

		// Token: 0x04000DBE RID: 3518
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000DBE")]
		private XmlSchemaAppInfo appInfo;

		// Token: 0x04000DBF RID: 3519
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000DBF")]
		private XmlSchemaDocumentation documentation;

		// Token: 0x04000DC0 RID: 3520
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000DC0")]
		private XmlSchemaFacet facet;

		// Token: 0x04000DC1 RID: 3521
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000DC1")]
		private XmlNode[] markup;

		// Token: 0x04000DC2 RID: 3522
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000DC2")]
		private XmlSchemaRedefine redefine;

		// Token: 0x04000DC3 RID: 3523
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000DC3")]
		private ValidationEventHandler validationEventHandler;

		// Token: 0x04000DC4 RID: 3524
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000DC4")]
		private ArrayList unhandledAttributes;

		// Token: 0x04000DC5 RID: 3525
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000DC5")]
		private Hashtable namespaces;

		// Token: 0x02000277 RID: 631
		[Token(Token = "0x2000277")]
		private enum State
		{
			// Token: 0x04000DC7 RID: 3527
			[Token(Token = "0x4000DC7")]
			Root,
			// Token: 0x04000DC8 RID: 3528
			[Token(Token = "0x4000DC8")]
			Schema,
			// Token: 0x04000DC9 RID: 3529
			[Token(Token = "0x4000DC9")]
			Annotation,
			// Token: 0x04000DCA RID: 3530
			[Token(Token = "0x4000DCA")]
			Include,
			// Token: 0x04000DCB RID: 3531
			[Token(Token = "0x4000DCB")]
			Import,
			// Token: 0x04000DCC RID: 3532
			[Token(Token = "0x4000DCC")]
			Element,
			// Token: 0x04000DCD RID: 3533
			[Token(Token = "0x4000DCD")]
			Attribute,
			// Token: 0x04000DCE RID: 3534
			[Token(Token = "0x4000DCE")]
			AttributeGroup,
			// Token: 0x04000DCF RID: 3535
			[Token(Token = "0x4000DCF")]
			AttributeGroupRef,
			// Token: 0x04000DD0 RID: 3536
			[Token(Token = "0x4000DD0")]
			AnyAttribute,
			// Token: 0x04000DD1 RID: 3537
			[Token(Token = "0x4000DD1")]
			Group,
			// Token: 0x04000DD2 RID: 3538
			[Token(Token = "0x4000DD2")]
			GroupRef,
			// Token: 0x04000DD3 RID: 3539
			[Token(Token = "0x4000DD3")]
			All,
			// Token: 0x04000DD4 RID: 3540
			[Token(Token = "0x4000DD4")]
			Choice,
			// Token: 0x04000DD5 RID: 3541
			[Token(Token = "0x4000DD5")]
			Sequence,
			// Token: 0x04000DD6 RID: 3542
			[Token(Token = "0x4000DD6")]
			Any,
			// Token: 0x04000DD7 RID: 3543
			[Token(Token = "0x4000DD7")]
			Notation,
			// Token: 0x04000DD8 RID: 3544
			[Token(Token = "0x4000DD8")]
			SimpleType,
			// Token: 0x04000DD9 RID: 3545
			[Token(Token = "0x4000DD9")]
			ComplexType,
			// Token: 0x04000DDA RID: 3546
			[Token(Token = "0x4000DDA")]
			ComplexContent,
			// Token: 0x04000DDB RID: 3547
			[Token(Token = "0x4000DDB")]
			ComplexContentRestriction,
			// Token: 0x04000DDC RID: 3548
			[Token(Token = "0x4000DDC")]
			ComplexContentExtension,
			// Token: 0x04000DDD RID: 3549
			[Token(Token = "0x4000DDD")]
			SimpleContent,
			// Token: 0x04000DDE RID: 3550
			[Token(Token = "0x4000DDE")]
			SimpleContentExtension,
			// Token: 0x04000DDF RID: 3551
			[Token(Token = "0x4000DDF")]
			SimpleContentRestriction,
			// Token: 0x04000DE0 RID: 3552
			[Token(Token = "0x4000DE0")]
			SimpleTypeUnion,
			// Token: 0x04000DE1 RID: 3553
			[Token(Token = "0x4000DE1")]
			SimpleTypeList,
			// Token: 0x04000DE2 RID: 3554
			[Token(Token = "0x4000DE2")]
			SimpleTypeRestriction,
			// Token: 0x04000DE3 RID: 3555
			[Token(Token = "0x4000DE3")]
			Unique,
			// Token: 0x04000DE4 RID: 3556
			[Token(Token = "0x4000DE4")]
			Key,
			// Token: 0x04000DE5 RID: 3557
			[Token(Token = "0x4000DE5")]
			KeyRef,
			// Token: 0x04000DE6 RID: 3558
			[Token(Token = "0x4000DE6")]
			Selector,
			// Token: 0x04000DE7 RID: 3559
			[Token(Token = "0x4000DE7")]
			Field,
			// Token: 0x04000DE8 RID: 3560
			[Token(Token = "0x4000DE8")]
			MinExclusive,
			// Token: 0x04000DE9 RID: 3561
			[Token(Token = "0x4000DE9")]
			MinInclusive,
			// Token: 0x04000DEA RID: 3562
			[Token(Token = "0x4000DEA")]
			MaxExclusive,
			// Token: 0x04000DEB RID: 3563
			[Token(Token = "0x4000DEB")]
			MaxInclusive,
			// Token: 0x04000DEC RID: 3564
			[Token(Token = "0x4000DEC")]
			TotalDigits,
			// Token: 0x04000DED RID: 3565
			[Token(Token = "0x4000DED")]
			FractionDigits,
			// Token: 0x04000DEE RID: 3566
			[Token(Token = "0x4000DEE")]
			Length,
			// Token: 0x04000DEF RID: 3567
			[Token(Token = "0x4000DEF")]
			MinLength,
			// Token: 0x04000DF0 RID: 3568
			[Token(Token = "0x4000DF0")]
			MaxLength,
			// Token: 0x04000DF1 RID: 3569
			[Token(Token = "0x4000DF1")]
			Enumeration,
			// Token: 0x04000DF2 RID: 3570
			[Token(Token = "0x4000DF2")]
			Pattern,
			// Token: 0x04000DF3 RID: 3571
			[Token(Token = "0x4000DF3")]
			WhiteSpace,
			// Token: 0x04000DF4 RID: 3572
			[Token(Token = "0x4000DF4")]
			AppInfo,
			// Token: 0x04000DF5 RID: 3573
			[Token(Token = "0x4000DF5")]
			Documentation,
			// Token: 0x04000DF6 RID: 3574
			[Token(Token = "0x4000DF6")]
			Redefine
		}

		// Token: 0x02000278 RID: 632
		// (Invoke) Token: 0x060019AB RID: 6571
		[Token(Token = "0x2000278")]
		private delegate void XsdBuildFunction(XsdBuilder builder, string value);

		// Token: 0x02000279 RID: 633
		// (Invoke) Token: 0x060019AF RID: 6575
		[Token(Token = "0x2000279")]
		private delegate void XsdInitFunction(XsdBuilder builder, string value);

		// Token: 0x0200027A RID: 634
		// (Invoke) Token: 0x060019B3 RID: 6579
		[Token(Token = "0x200027A")]
		private delegate void XsdEndChildFunction(XsdBuilder builder);

		// Token: 0x0200027B RID: 635
		[Token(Token = "0x200027B")]
		private sealed class XsdAttributeEntry
		{
			// Token: 0x060019B6 RID: 6582 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60019B6")]
			[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
			public XsdAttributeEntry(SchemaNames.Token a, XsdBuilder.XsdBuildFunction build)
			{
			}

			// Token: 0x04000DF7 RID: 3575
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000DF7")]
			public SchemaNames.Token Attribute;

			// Token: 0x04000DF8 RID: 3576
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000DF8")]
			public XsdBuilder.XsdBuildFunction BuildFunc;
		}

		// Token: 0x0200027C RID: 636
		[Token(Token = "0x200027C")]
		private sealed class XsdEntry
		{
			// Token: 0x060019B7 RID: 6583 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60019B7")]
			[Address(RVA = "0x519A30", Offset = "0x518E30", VA = "0x10519A30")]
			public XsdEntry(SchemaNames.Token n, XsdBuilder.State state, XsdBuilder.State[] nextStates, XsdBuilder.XsdAttributeEntry[] attributes, XsdBuilder.XsdInitFunction init, XsdBuilder.XsdEndChildFunction end, bool parseContent)
			{
			}

			// Token: 0x04000DF9 RID: 3577
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000DF9")]
			public SchemaNames.Token Name;

			// Token: 0x04000DFA RID: 3578
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000DFA")]
			public XsdBuilder.State CurrentState;

			// Token: 0x04000DFB RID: 3579
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000DFB")]
			public XsdBuilder.State[] NextStates;

			// Token: 0x04000DFC RID: 3580
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000DFC")]
			public XsdBuilder.XsdAttributeEntry[] Attributes;

			// Token: 0x04000DFD RID: 3581
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000DFD")]
			public XsdBuilder.XsdInitFunction InitFunc;

			// Token: 0x04000DFE RID: 3582
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000DFE")]
			public XsdBuilder.XsdEndChildFunction EndChildFunc;

			// Token: 0x04000DFF RID: 3583
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000DFF")]
			public bool ParseContent;
		}

		// Token: 0x0200027D RID: 637
		[Token(Token = "0x200027D")]
		private class BuilderNamespaceManager : XmlNamespaceManager
		{
			// Token: 0x060019B8 RID: 6584 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60019B8")]
			[Address(RVA = "0x506970", Offset = "0x505D70", VA = "0x10506970")]
			public BuilderNamespaceManager(XmlNamespaceManager nsMgr, XmlReader reader)
			{
			}

			// Token: 0x060019B9 RID: 6585 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60019B9")]
			[Address(RVA = "0x506920", Offset = "0x505D20", VA = "0x10506920", Slot = "15")]
			public override string LookupNamespace(string prefix)
			{
				return null;
			}

			// Token: 0x04000E00 RID: 3584
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000E00")]
			private XmlNamespaceManager nsMgr;

			// Token: 0x04000E01 RID: 3585
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000E01")]
			private XmlReader reader;
		}
	}
}
