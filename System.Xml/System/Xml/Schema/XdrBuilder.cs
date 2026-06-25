using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001FD RID: 509
	[Token(Token = "0x20001FD")]
	internal sealed class XdrBuilder : SchemaBuilder
	{
		// Token: 0x06001401 RID: 5121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001401")]
		[Address(RVA = "0x3AE320", Offset = "0x3AD720", VA = "0x103AE320")]
		internal XdrBuilder(XmlReader reader, XmlNamespaceManager curmgr, SchemaInfo sinfo, string targetNamspace, XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventhandler)
		{
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00009258 File Offset: 0x00007458
		[Token(Token = "0x6001402")]
		[Address(RVA = "0x3A9350", Offset = "0x3A8750", VA = "0x103A9350", Slot = "4")]
		internal override bool ProcessElement(string prefix, string name, string ns)
		{
			return default(bool);
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001403")]
		[Address(RVA = "0x3A8F30", Offset = "0x3A8330", VA = "0x103A8F30", Slot = "5")]
		internal override void ProcessAttribute(string prefix, string name, string ns, string value)
		{
		}

		// Token: 0x1700057A RID: 1402
		// (set) Token: 0x06001404 RID: 5124 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700057A")]
		internal XmlResolver XmlResolver
		{
			[Token(Token = "0x6001404")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00009270 File Offset: 0x00007470
		[Token(Token = "0x6001405")]
		[Address(RVA = "0x3A84D0", Offset = "0x3A78D0", VA = "0x103A84D0")]
		private bool LoadSchema(string uri)
		{
			return default(bool);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x00009288 File Offset: 0x00007488
		[Token(Token = "0x6001406")]
		[Address(RVA = "0x3A8360", Offset = "0x3A7760", VA = "0x103A8360")]
		internal static bool IsXdrSchema(string uri)
		{
			return default(bool);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x000092A0 File Offset: 0x000074A0
		[Token(Token = "0x6001407")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "6")]
		internal override bool IsContentParsed()
		{
			return default(bool);
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001408")]
		[Address(RVA = "0x3A9540", Offset = "0x3A8940", VA = "0x103A9540", Slot = "7")]
		internal override void ProcessMarkup(XmlNode[] markup)
		{
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001409")]
		[Address(RVA = "0x3A92F0", Offset = "0x3A86F0", VA = "0x103A92F0", Slot = "8")]
		internal override void ProcessCData(string value)
		{
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600140A")]
		[Address(RVA = "0x3A9930", Offset = "0x3A8D30", VA = "0x103A9930", Slot = "9")]
		internal override void StartChildren()
		{
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600140B")]
		[Address(RVA = "0x3A7AA0", Offset = "0x3A6EA0", VA = "0x103A7AA0", Slot = "10")]
		internal override void EndChildren()
		{
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600140C")]
		[Address(RVA = "0x3A95F0", Offset = "0x3A89F0", VA = "0x103A95F0")]
		private void Push()
		{
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600140D")]
		[Address(RVA = "0x3A8EC0", Offset = "0x3A82C0", VA = "0x103A8EC0")]
		private void Pop()
		{
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600140E")]
		[Address(RVA = "0x3A95A0", Offset = "0x3A89A0", VA = "0x103A95A0")]
		private void PushGroupInfo()
		{
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600140F")]
		[Address(RVA = "0x3A8E50", Offset = "0x3A8250", VA = "0x103A8E50")]
		private void PopGroupInfo()
		{
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001410")]
		[Address(RVA = "0x3AC8E0", Offset = "0x3ABCE0", VA = "0x103AC8E0")]
		private static void XDR_InitRoot(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001411")]
		[Address(RVA = "0x3AB360", Offset = "0x3AA760", VA = "0x103AB360")]
		private static void XDR_BuildRoot_Name(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001412")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private static void XDR_BuildRoot_ID(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001413")]
		[Address(RVA = "0x3AA060", Offset = "0x3A9460", VA = "0x103AA060")]
		private static void XDR_BeginRoot(XdrBuilder builder)
		{
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001414")]
		[Address(RVA = "0x3ABF80", Offset = "0x3AB380", VA = "0x103ABF80")]
		private static void XDR_EndRoot(XdrBuilder builder)
		{
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001415")]
		[Address(RVA = "0x3AC5A0", Offset = "0x3AB9A0", VA = "0x103AC5A0")]
		private static void XDR_InitElementType(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001416")]
		[Address(RVA = "0x3AAC60", Offset = "0x3AA060", VA = "0x103AAC60")]
		private static void XDR_BuildElementType_Name(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001417")]
		[Address(RVA = "0x3AA800", Offset = "0x3A9C00", VA = "0x103AA800")]
		private static void XDR_BuildElementType_Content(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001418")]
		[Address(RVA = "0x3AAB00", Offset = "0x3A9F00", VA = "0x103AAB00")]
		private static void XDR_BuildElementType_Model(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001419")]
		[Address(RVA = "0x3AADE0", Offset = "0x3AA1E0", VA = "0x103AADE0")]
		private static void XDR_BuildElementType_Order(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600141A")]
		[Address(RVA = "0x3AA960", Offset = "0x3A9D60", VA = "0x103AA960")]
		private static void XDR_BuildElementType_DtType(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600141B")]
		[Address(RVA = "0x3AAA60", Offset = "0x3A9E60", VA = "0x103AAA60")]
		private static void XDR_BuildElementType_DtValues(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600141C")]
		[Address(RVA = "0x3AA880", Offset = "0x3A9C80", VA = "0x103AA880")]
		private static void XDR_BuildElementType_DtMaxLength(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600141D")]
		[Address(RVA = "0x3AA8F0", Offset = "0x3A9CF0", VA = "0x103AA8F0")]
		private static void XDR_BuildElementType_DtMinLength(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600141E")]
		[Address(RVA = "0x3A9DC0", Offset = "0x3A91C0", VA = "0x103A9DC0")]
		private static void XDR_BeginElementType(XdrBuilder builder)
		{
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600141F")]
		[Address(RVA = "0x3AB8F0", Offset = "0x3AACF0", VA = "0x103AB8F0")]
		private static void XDR_EndElementType(XdrBuilder builder)
		{
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001420")]
		[Address(RVA = "0x3AC390", Offset = "0x3AB790", VA = "0x103AC390")]
		private static void XDR_InitAttributeType(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001421")]
		[Address(RVA = "0x3AA450", Offset = "0x3A9850", VA = "0x103AA450")]
		private static void XDR_BuildAttributeType_Name(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001422")]
		[Address(RVA = "0x3AA680", Offset = "0x3A9A80", VA = "0x103AA680")]
		private static void XDR_BuildAttributeType_Required(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001423")]
		[Address(RVA = "0x3AA100", Offset = "0x3A9500", VA = "0x103AA100")]
		private static void XDR_BuildAttributeType_Default(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001424")]
		[Address(RVA = "0x3AA200", Offset = "0x3A9600", VA = "0x103AA200")]
		private static void XDR_BuildAttributeType_DtType(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001425")]
		[Address(RVA = "0x3AA3B0", Offset = "0x3A97B0", VA = "0x103AA3B0")]
		private static void XDR_BuildAttributeType_DtValues(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001426 RID: 5158 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001426")]
		[Address(RVA = "0x3AA120", Offset = "0x3A9520", VA = "0x103AA120")]
		private static void XDR_BuildAttributeType_DtMaxLength(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001427")]
		[Address(RVA = "0x3AA190", Offset = "0x3A9590", VA = "0x103AA190")]
		private static void XDR_BuildAttributeType_DtMinLength(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001428")]
		[Address(RVA = "0x3A9960", Offset = "0x3A8D60", VA = "0x103A9960")]
		private static void XDR_BeginAttributeType(XdrBuilder builder)
		{
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001429")]
		[Address(RVA = "0x3AB560", Offset = "0x3AA960", VA = "0x103AB560")]
		private static void XDR_EndAttributeType(XdrBuilder builder)
		{
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600142A")]
		[Address(RVA = "0x3AC6D0", Offset = "0x3ABAD0", VA = "0x103AC6D0")]
		private static void XDR_InitElement(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600142B")]
		[Address(RVA = "0x3AAF50", Offset = "0x3AA350", VA = "0x103AAF50")]
		private static void XDR_BuildElement_Type(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600142C")]
		[Address(RVA = "0x3AAEE0", Offset = "0x3AA2E0", VA = "0x103AAEE0")]
		private static void XDR_BuildElement_MinOccurs(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600142D")]
		[Address(RVA = "0x3AAE70", Offset = "0x3AA270", VA = "0x103AAE70")]
		private static void XDR_BuildElement_MaxOccurs(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600142E")]
		[Address(RVA = "0x3ABCD0", Offset = "0x3AB0D0", VA = "0x103ABCD0")]
		private static void XDR_EndElement(XdrBuilder builder)
		{
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600142F")]
		[Address(RVA = "0x3AC460", Offset = "0x3AB860", VA = "0x103AC460")]
		private static void XDR_InitAttribute(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001430")]
		[Address(RVA = "0x3AA780", Offset = "0x3A9B80", VA = "0x103AA780")]
		private static void XDR_BuildAttribute_Type(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001431")]
		[Address(RVA = "0x3AA710", Offset = "0x3A9B10", VA = "0x103AA710")]
		private static void XDR_BuildAttribute_Required(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001432")]
		[Address(RVA = "0x3AA6F0", Offset = "0x3A9AF0", VA = "0x103AA6F0")]
		private static void XDR_BuildAttribute_Default(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001433")]
		[Address(RVA = "0x3A99F0", Offset = "0x3A8DF0", VA = "0x103A99F0")]
		private static void XDR_BeginAttribute(XdrBuilder builder)
		{
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001434")]
		[Address(RVA = "0x3AB7E0", Offset = "0x3AABE0", VA = "0x103AB7E0")]
		private static void XDR_EndAttribute(XdrBuilder builder)
		{
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001435")]
		[Address(RVA = "0x3AC7A0", Offset = "0x3ABBA0", VA = "0x103AC7A0")]
		private static void XDR_InitGroup(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x06001436 RID: 5174 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001436")]
		[Address(RVA = "0x3AB280", Offset = "0x3AA680", VA = "0x103AB280")]
		private static void XDR_BuildGroup_Order(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001437")]
		[Address(RVA = "0x3AB200", Offset = "0x3AA600", VA = "0x103AB200")]
		private static void XDR_BuildGroup_MinOccurs(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001438")]
		[Address(RVA = "0x3AB180", Offset = "0x3AA580", VA = "0x103AB180")]
		private static void XDR_BuildGroup_MaxOccurs(XdrBuilder builder, object obj, string prefix)
		{
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001439")]
		[Address(RVA = "0x3ABDC0", Offset = "0x3AB1C0", VA = "0x103ABDC0")]
		private static void XDR_EndGroup(XdrBuilder builder)
		{
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600143A")]
		[Address(RVA = "0x3AC4D0", Offset = "0x3AB8D0", VA = "0x103AC4D0")]
		private static void XDR_InitElementDtType(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x0600143B RID: 5179 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600143B")]
		[Address(RVA = "0x3AB810", Offset = "0x3AAC10", VA = "0x103AB810")]
		private static void XDR_EndElementDtType(XdrBuilder builder)
		{
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600143C")]
		[Address(RVA = "0x3AC310", Offset = "0x3AB710", VA = "0x103AC310")]
		private static void XDR_InitAttributeDtType(XdrBuilder builder, object obj)
		{
		}

		// Token: 0x0600143D RID: 5181 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600143D")]
		[Address(RVA = "0x3AB480", Offset = "0x3AA880", VA = "0x103AB480")]
		private static void XDR_EndAttributeDtType(XdrBuilder builder)
		{
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000092B8 File Offset: 0x000074B8
		[Token(Token = "0x600143E")]
		[Address(RVA = "0x3A7E00", Offset = "0x3A7200", VA = "0x103A7E00")]
		private bool GetNextState(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000092D0 File Offset: 0x000074D0
		[Token(Token = "0x600143F")]
		[Address(RVA = "0x3A8280", Offset = "0x3A7680", VA = "0x103A8280")]
		private bool IsSkipableElement(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x000092E8 File Offset: 0x000074E8
		[Token(Token = "0x6001440")]
		[Address(RVA = "0x3A8120", Offset = "0x3A7520", VA = "0x103A8120")]
		private bool IsSkipableAttribute(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00009300 File Offset: 0x00007500
		[Token(Token = "0x6001441")]
		[Address(RVA = "0x3A7F60", Offset = "0x3A7360", VA = "0x103A7F60")]
		private int GetOrder(XmlQualifiedName qname)
		{
			return 0;
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001442")]
		[Address(RVA = "0x3A7760", Offset = "0x3A6B60", VA = "0x103A7760")]
		private void AddOrder()
		{
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x00009318 File Offset: 0x00007518
		[Token(Token = "0x6001443")]
		[Address(RVA = "0x3A83E0", Offset = "0x3A77E0", VA = "0x103A83E0")]
		private static bool IsYes(object obj, XdrBuilder builder)
		{
			return default(bool);
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x00009330 File Offset: 0x00007530
		[Token(Token = "0x6001444")]
		[Address(RVA = "0x3A8D70", Offset = "0x3A8170", VA = "0x103A8D70")]
		private static uint ParseMinOccurs(object obj, XdrBuilder builder)
		{
			return 0U;
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x00009348 File Offset: 0x00007548
		[Token(Token = "0x6001445")]
		[Address(RVA = "0x3A8C60", Offset = "0x3A8060", VA = "0x103A8C60")]
		private static uint ParseMaxOccurs(object obj, XdrBuilder builder)
		{
			return 0U;
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001446")]
		[Address(RVA = "0x3A80D0", Offset = "0x3A74D0", VA = "0x103A80D0")]
		private static void HandleMinMax(ParticleContentValidator pContent, uint cMin, uint cMax)
		{
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001447")]
		[Address(RVA = "0x3A8A20", Offset = "0x3A7E20", VA = "0x103A8A20")]
		private static void ParseDtMaxLength(ref uint cVal, object obj, XdrBuilder builder)
		{
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001448")]
		[Address(RVA = "0x3A8B30", Offset = "0x3A7F30", VA = "0x103A8B30")]
		private static void ParseDtMinLength(ref uint cVal, object obj, XdrBuilder builder)
		{
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001449")]
		[Address(RVA = "0x3A7A40", Offset = "0x3A6E40", VA = "0x103A7A40")]
		private static void CompareMinMaxLength(uint cMin, uint cMax, XdrBuilder builder)
		{
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x00009360 File Offset: 0x00007560
		[Token(Token = "0x600144A")]
		[Address(RVA = "0x3A8C40", Offset = "0x3A8040", VA = "0x103A8C40")]
		private static bool ParseInteger(string str, ref uint n)
		{
			return default(bool);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600144B")]
		[Address(RVA = "0x3AB3C0", Offset = "0x3AA7C0", VA = "0x103AB3C0")]
		private void XDR_CheckAttributeDefault(XdrBuilder.DeclBaseInfo decl, SchemaAttDef pAttdef)
		{
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600144C")]
		[Address(RVA = "0x3A98E0", Offset = "0x3A8CE0", VA = "0x103A98E0")]
		private void SetAttributePresence(SchemaAttDef pAttdef, bool fRequired)
		{
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x00009378 File Offset: 0x00007578
		[Token(Token = "0x600144D")]
		[Address(RVA = "0x3A7B20", Offset = "0x3A6F20", VA = "0x103A7B20")]
		private int GetContent(XmlQualifiedName qname)
		{
			return 0;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00009390 File Offset: 0x00007590
		[Token(Token = "0x600144E")]
		[Address(RVA = "0x3A7D00", Offset = "0x3A7100", VA = "0x103A7D00")]
		private bool GetModel(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600144F")]
		[Address(RVA = "0x3A7820", Offset = "0x3A6C20", VA = "0x103A7820")]
		private XmlSchemaDatatype CheckDatatype(string str)
		{
			return null;
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001450")]
		[Address(RVA = "0x3A7940", Offset = "0x3A6D40", VA = "0x103A7940")]
		private void CheckDefaultAttValue(SchemaAttDef attDef)
		{
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x000093A8 File Offset: 0x000075A8
		[Token(Token = "0x6001451")]
		[Address(RVA = "0x3A8110", Offset = "0x3A7510", VA = "0x103A8110")]
		private bool IsGlobal(int flags)
		{
			return default(bool);
		}

		// Token: 0x06001452 RID: 5202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001452")]
		[Address(RVA = "0x3A9820", Offset = "0x3A8C20", VA = "0x103A9820")]
		private void SendValidationEvent(string code, string[] args, XmlSeverityType severity)
		{
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001453")]
		[Address(RVA = "0x3A9700", Offset = "0x3A8B00", VA = "0x103A9700")]
		private void SendValidationEvent(string code)
		{
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001454")]
		[Address(RVA = "0x3A9640", Offset = "0x3A8A40", VA = "0x103A9640")]
		private void SendValidationEvent(string code, string msg)
		{
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6001455")]
		[Address(RVA = "0x3A9740", Offset = "0x3A8B40", VA = "0x103A9740")]
		private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6001456")]
		[Address(RVA = "0x3AC930", Offset = "0x3ABD30", VA = "0x103AC930")]
		static XdrBuilder()
		{
		}

		// Token: 0x04000B05 RID: 2821
		[Token(Token = "0x4000B05")]
		private static readonly int[] S_XDR_Root_Element;

		// Token: 0x04000B06 RID: 2822
		[Token(Token = "0x4000B06")]
		private static readonly int[] S_XDR_Root_SubElements;

		// Token: 0x04000B07 RID: 2823
		[Token(Token = "0x4000B07")]
		private static readonly int[] S_XDR_ElementType_SubElements;

		// Token: 0x04000B08 RID: 2824
		[Token(Token = "0x4000B08")]
		private static readonly int[] S_XDR_AttributeType_SubElements;

		// Token: 0x04000B09 RID: 2825
		[Token(Token = "0x4000B09")]
		private static readonly int[] S_XDR_Group_SubElements;

		// Token: 0x04000B0A RID: 2826
		[Token(Token = "0x4000B0A")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Root_Attributes;

		// Token: 0x04000B0B RID: 2827
		[Token(Token = "0x4000B0B")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_ElementType_Attributes;

		// Token: 0x04000B0C RID: 2828
		[Token(Token = "0x4000B0C")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_AttributeType_Attributes;

		// Token: 0x04000B0D RID: 2829
		[Token(Token = "0x4000B0D")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Element_Attributes;

		// Token: 0x04000B0E RID: 2830
		[Token(Token = "0x4000B0E")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Attribute_Attributes;

		// Token: 0x04000B0F RID: 2831
		[Token(Token = "0x4000B0F")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_Group_Attributes;

		// Token: 0x04000B10 RID: 2832
		[Token(Token = "0x4000B10")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_ElementDataType_Attributes;

		// Token: 0x04000B11 RID: 2833
		[Token(Token = "0x4000B11")]
		private static readonly XdrBuilder.XdrAttributeEntry[] S_XDR_AttributeDataType_Attributes;

		// Token: 0x04000B12 RID: 2834
		[Token(Token = "0x4000B12")]
		private static readonly XdrBuilder.XdrEntry[] S_SchemaEntries;

		// Token: 0x04000B13 RID: 2835
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000B13")]
		private SchemaInfo _SchemaInfo;

		// Token: 0x04000B14 RID: 2836
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000B14")]
		private string _TargetNamespace;

		// Token: 0x04000B15 RID: 2837
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B15")]
		private XmlReader _reader;

		// Token: 0x04000B16 RID: 2838
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000B16")]
		private PositionInfo positionInfo;

		// Token: 0x04000B17 RID: 2839
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B17")]
		private ParticleContentValidator _contentValidator;

		// Token: 0x04000B18 RID: 2840
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000B18")]
		private XdrBuilder.XdrEntry _CurState;

		// Token: 0x04000B19 RID: 2841
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B19")]
		private XdrBuilder.XdrEntry _NextState;

		// Token: 0x04000B1A RID: 2842
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B1A")]
		private HWStack _StateHistory;

		// Token: 0x04000B1B RID: 2843
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B1B")]
		private HWStack _GroupStack;

		// Token: 0x04000B1C RID: 2844
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000B1C")]
		private string _XdrName;

		// Token: 0x04000B1D RID: 2845
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B1D")]
		private string _XdrPrefix;

		// Token: 0x04000B1E RID: 2846
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B1E")]
		private XdrBuilder.ElementContent _ElementDef;

		// Token: 0x04000B1F RID: 2847
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B1F")]
		private XdrBuilder.GroupContent _GroupDef;

		// Token: 0x04000B20 RID: 2848
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B20")]
		private XdrBuilder.AttributeContent _AttributeDef;

		// Token: 0x04000B21 RID: 2849
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B21")]
		private XdrBuilder.DeclBaseInfo _UndefinedAttributeTypes;

		// Token: 0x04000B22 RID: 2850
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000B22")]
		private XdrBuilder.DeclBaseInfo _BaseDecl;

		// Token: 0x04000B23 RID: 2851
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B23")]
		private XmlNameTable _NameTable;

		// Token: 0x04000B24 RID: 2852
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000B24")]
		private SchemaNames _SchemaNames;

		// Token: 0x04000B25 RID: 2853
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B25")]
		private XmlNamespaceManager _CurNsMgr;

		// Token: 0x04000B26 RID: 2854
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000B26")]
		private string _Text;

		// Token: 0x04000B27 RID: 2855
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B27")]
		private ValidationEventHandler validationEventHandler;

		// Token: 0x04000B28 RID: 2856
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000B28")]
		private Hashtable _UndeclaredElements;

		// Token: 0x04000B29 RID: 2857
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000B29")]
		private XmlResolver xmlResolver;

		// Token: 0x020001FE RID: 510
		[Token(Token = "0x20001FE")]
		private sealed class DeclBaseInfo
		{
			// Token: 0x06001457 RID: 5207 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6001457")]
			[Address(RVA = "0x752610", Offset = "0x751A10", VA = "0x10752610")]
			internal DeclBaseInfo()
			{
			}

			// Token: 0x06001458 RID: 5208 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6001458")]
			[Address(RVA = "0x752560", Offset = "0x751960", VA = "0x10752560")]
			internal void Reset()
			{
			}

			// Token: 0x04000B2A RID: 2858
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B2A")]
			internal XmlQualifiedName _Name;

			// Token: 0x04000B2B RID: 2859
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B2B")]
			internal string _Prefix;

			// Token: 0x04000B2C RID: 2860
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B2C")]
			internal XmlQualifiedName _TypeName;

			// Token: 0x04000B2D RID: 2861
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B2D")]
			internal string _TypePrefix;

			// Token: 0x04000B2E RID: 2862
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B2E")]
			internal object _Default;

			// Token: 0x04000B2F RID: 2863
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B2F")]
			internal object _Revises;

			// Token: 0x04000B30 RID: 2864
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B30")]
			internal uint _MaxOccurs;

			// Token: 0x04000B31 RID: 2865
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000B31")]
			internal uint _MinOccurs;

			// Token: 0x04000B32 RID: 2866
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000B32")]
			internal bool _Checking;

			// Token: 0x04000B33 RID: 2867
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000B33")]
			internal SchemaElementDecl _ElementDecl;

			// Token: 0x04000B34 RID: 2868
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000B34")]
			internal SchemaAttDef _Attdef;

			// Token: 0x04000B35 RID: 2869
			[FieldOffset(Offset = "0x34")]
			[Token(Token = "0x4000B35")]
			internal XdrBuilder.DeclBaseInfo _Next;
		}

		// Token: 0x020001FF RID: 511
		[Token(Token = "0x20001FF")]
		private sealed class GroupContent
		{
			// Token: 0x06001459 RID: 5209 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6001459")]
			[Address(RVA = "0x7526C0", Offset = "0x751AC0", VA = "0x107526C0")]
			internal static void Copy(XdrBuilder.GroupContent from, XdrBuilder.GroupContent to)
			{
			}

			// Token: 0x0600145A RID: 5210 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600145A")]
			[Address(RVA = "0x7526F0", Offset = "0x751AF0", VA = "0x107526F0")]
			internal static XdrBuilder.GroupContent Copy(XdrBuilder.GroupContent other)
			{
				return null;
			}

			// Token: 0x0600145B RID: 5211 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600145B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public GroupContent()
			{
			}

			// Token: 0x04000B36 RID: 2870
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B36")]
			internal uint _MinVal;

			// Token: 0x04000B37 RID: 2871
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B37")]
			internal uint _MaxVal;

			// Token: 0x04000B38 RID: 2872
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B38")]
			internal bool _HasMaxAttr;

			// Token: 0x04000B39 RID: 2873
			[FieldOffset(Offset = "0x11")]
			[Token(Token = "0x4000B39")]
			internal bool _HasMinAttr;

			// Token: 0x04000B3A RID: 2874
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B3A")]
			internal int _Order;
		}

		// Token: 0x02000200 RID: 512
		[Token(Token = "0x2000200")]
		private sealed class ElementContent
		{
			// Token: 0x0600145C RID: 5212 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600145C")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public ElementContent()
			{
			}

			// Token: 0x04000B3B RID: 2875
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B3B")]
			internal SchemaElementDecl _ElementDecl;

			// Token: 0x04000B3C RID: 2876
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B3C")]
			internal int _ContentAttr;

			// Token: 0x04000B3D RID: 2877
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B3D")]
			internal int _OrderAttr;

			// Token: 0x04000B3E RID: 2878
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B3E")]
			internal bool _MasterGroupRequired;

			// Token: 0x04000B3F RID: 2879
			[FieldOffset(Offset = "0x15")]
			[Token(Token = "0x4000B3F")]
			internal bool _ExistTerminal;

			// Token: 0x04000B40 RID: 2880
			[FieldOffset(Offset = "0x16")]
			[Token(Token = "0x4000B40")]
			internal bool _AllowDataType;

			// Token: 0x04000B41 RID: 2881
			[FieldOffset(Offset = "0x17")]
			[Token(Token = "0x4000B41")]
			internal bool _HasDataType;

			// Token: 0x04000B42 RID: 2882
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B42")]
			internal bool _HasType;

			// Token: 0x04000B43 RID: 2883
			[FieldOffset(Offset = "0x19")]
			[Token(Token = "0x4000B43")]
			internal bool _EnumerationRequired;

			// Token: 0x04000B44 RID: 2884
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B44")]
			internal uint _MinVal;

			// Token: 0x04000B45 RID: 2885
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B45")]
			internal uint _MaxVal;

			// Token: 0x04000B46 RID: 2886
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000B46")]
			internal uint _MaxLength;

			// Token: 0x04000B47 RID: 2887
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000B47")]
			internal uint _MinLength;

			// Token: 0x04000B48 RID: 2888
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000B48")]
			internal Hashtable _AttDefList;
		}

		// Token: 0x02000201 RID: 513
		[Token(Token = "0x2000201")]
		private sealed class AttributeContent
		{
			// Token: 0x0600145D RID: 5213 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600145D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public AttributeContent()
			{
			}

			// Token: 0x04000B49 RID: 2889
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B49")]
			internal SchemaAttDef _AttDef;

			// Token: 0x04000B4A RID: 2890
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B4A")]
			internal XmlQualifiedName _Name;

			// Token: 0x04000B4B RID: 2891
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B4B")]
			internal string _Prefix;

			// Token: 0x04000B4C RID: 2892
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B4C")]
			internal bool _Required;

			// Token: 0x04000B4D RID: 2893
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B4D")]
			internal uint _MinVal;

			// Token: 0x04000B4E RID: 2894
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B4E")]
			internal uint _MaxVal;

			// Token: 0x04000B4F RID: 2895
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B4F")]
			internal uint _MaxLength;

			// Token: 0x04000B50 RID: 2896
			[FieldOffset(Offset = "0x24")]
			[Token(Token = "0x4000B50")]
			internal uint _MinLength;

			// Token: 0x04000B51 RID: 2897
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000B51")]
			internal bool _EnumerationRequired;

			// Token: 0x04000B52 RID: 2898
			[FieldOffset(Offset = "0x29")]
			[Token(Token = "0x4000B52")]
			internal bool _HasDataType;

			// Token: 0x04000B53 RID: 2899
			[FieldOffset(Offset = "0x2A")]
			[Token(Token = "0x4000B53")]
			internal bool _Global;

			// Token: 0x04000B54 RID: 2900
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x4000B54")]
			internal object _Default;
		}

		// Token: 0x02000202 RID: 514
		// (Invoke) Token: 0x0600145F RID: 5215
		[Token(Token = "0x2000202")]
		private delegate void XdrBuildFunction(XdrBuilder builder, object obj, string prefix);

		// Token: 0x02000203 RID: 515
		// (Invoke) Token: 0x06001463 RID: 5219
		[Token(Token = "0x2000203")]
		private delegate void XdrInitFunction(XdrBuilder builder, object obj);

		// Token: 0x02000204 RID: 516
		// (Invoke) Token: 0x06001467 RID: 5223
		[Token(Token = "0x2000204")]
		private delegate void XdrBeginChildFunction(XdrBuilder builder);

		// Token: 0x02000205 RID: 517
		// (Invoke) Token: 0x0600146B RID: 5227
		[Token(Token = "0x2000205")]
		private delegate void XdrEndChildFunction(XdrBuilder builder);

		// Token: 0x02000206 RID: 518
		[Token(Token = "0x2000206")]
		private sealed class XdrAttributeEntry
		{
			// Token: 0x0600146E RID: 5230 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600146E")]
			[Address(RVA = "0x752830", Offset = "0x751C30", VA = "0x10752830")]
			internal XdrAttributeEntry(SchemaNames.Token a, XmlTokenizedType ttype, XdrBuilder.XdrBuildFunction build)
			{
			}

			// Token: 0x0600146F RID: 5231 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600146F")]
			[Address(RVA = "0x752870", Offset = "0x751C70", VA = "0x10752870")]
			internal XdrAttributeEntry(SchemaNames.Token a, XmlTokenizedType ttype, int schemaFlags, XdrBuilder.XdrBuildFunction build)
			{
			}

			// Token: 0x04000B55 RID: 2901
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B55")]
			internal SchemaNames.Token _Attribute;

			// Token: 0x04000B56 RID: 2902
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B56")]
			internal int _SchemaFlags;

			// Token: 0x04000B57 RID: 2903
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B57")]
			internal XmlSchemaDatatype _Datatype;

			// Token: 0x04000B58 RID: 2904
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B58")]
			internal XdrBuilder.XdrBuildFunction _BuildFunc;
		}

		// Token: 0x02000207 RID: 519
		[Token(Token = "0x2000207")]
		private sealed class XdrEntry
		{
			// Token: 0x06001470 RID: 5232 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6001470")]
			[Address(RVA = "0x519A30", Offset = "0x518E30", VA = "0x10519A30")]
			internal XdrEntry(SchemaNames.Token n, int[] states, XdrBuilder.XdrAttributeEntry[] attributes, XdrBuilder.XdrInitFunction init, XdrBuilder.XdrBeginChildFunction begin, XdrBuilder.XdrEndChildFunction end, bool fText)
			{
			}

			// Token: 0x04000B59 RID: 2905
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000B59")]
			internal SchemaNames.Token _Name;

			// Token: 0x04000B5A RID: 2906
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000B5A")]
			internal int[] _NextStates;

			// Token: 0x04000B5B RID: 2907
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000B5B")]
			internal XdrBuilder.XdrAttributeEntry[] _Attributes;

			// Token: 0x04000B5C RID: 2908
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000B5C")]
			internal XdrBuilder.XdrInitFunction _InitFunc;

			// Token: 0x04000B5D RID: 2909
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000B5D")]
			internal XdrBuilder.XdrBeginChildFunction _BeginChildFunc;

			// Token: 0x04000B5E RID: 2910
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x4000B5E")]
			internal XdrBuilder.XdrEndChildFunction _EndChildFunc;

			// Token: 0x04000B5F RID: 2911
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000B5F")]
			internal bool _AllowText;
		}
	}
}
