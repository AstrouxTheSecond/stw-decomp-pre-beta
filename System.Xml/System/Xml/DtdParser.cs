using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000D3 RID: 211
	[Token(Token = "0x20000D3")]
	internal class DtdParser : IDtdParser
	{
		// Token: 0x06000A88 RID: 2696 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A88")]
		[Address(RVA = "0x655610", Offset = "0x654A10", VA = "0x10655610")]
		private DtdParser()
		{
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A89")]
		[Address(RVA = "0x64B4F0", Offset = "0x64A8F0", VA = "0x1064B4F0")]
		internal static IDtdParser Create()
		{
			return null;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8A")]
		[Address(RVA = "0x64D280", Offset = "0x64C680", VA = "0x1064D280")]
		private void Initialize(IDtdParserAdapter readerAdapter)
		{
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A8B")]
		[Address(RVA = "0x64CF90", Offset = "0x64C390", VA = "0x1064CF90")]
		private void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A8C")]
		[Address(RVA = "0x654D60", Offset = "0x654160", VA = "0x10654D60", Slot = "4")]
		IDtdInfo IDtdParser.ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset)
		{
			return null;
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0x654D20", Offset = "0x654120", VA = "0x10654D20", Slot = "5")]
		IDtdInfo IDtdParser.ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter)
		{
			return null;
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00005B20 File Offset: 0x00003D20
		[Token(Token = "0x17000306")]
		private bool ParsingInternalSubset
		{
			[Token(Token = "0x6000A8E")]
			[Address(RVA = "0x2D5630", Offset = "0x2D4A30", VA = "0x102D5630")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x00005B38 File Offset: 0x00003D38
		[Token(Token = "0x17000307")]
		private bool IgnoreEntityReferences
		{
			[Token(Token = "0x6000A8F")]
			[Address(RVA = "0x655760", Offset = "0x654B60", VA = "0x10655760")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00005B50 File Offset: 0x00003D50
		[Token(Token = "0x17000308")]
		private bool SaveInternalSubsetValue
		{
			[Token(Token = "0x6000A90")]
			[Address(RVA = "0x655840", Offset = "0x654C40", VA = "0x10655840")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A91 RID: 2705 RVA: 0x00005B68 File Offset: 0x00003D68
		[Token(Token = "0x17000309")]
		private bool ParsingTopLevelMarkup
		{
			[Token(Token = "0x6000A91")]
			[Address(RVA = "0x655810", Offset = "0x654C10", VA = "0x10655810")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00005B80 File Offset: 0x00003D80
		[Token(Token = "0x1700030A")]
		private bool SupportNamespaces
		{
			[Token(Token = "0x6000A92")]
			[Address(RVA = "0x39ED20", Offset = "0x39E120", VA = "0x1039ED20")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A93 RID: 2707 RVA: 0x00005B98 File Offset: 0x00003D98
		[Token(Token = "0x1700030B")]
		private bool Normalize
		{
			[Token(Token = "0x6000A93")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A94")]
		[Address(RVA = "0x6500A0", Offset = "0x64F4A0", VA = "0x106500A0")]
		private void Parse(bool saveInternalSubset)
		{
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A95")]
		[Address(RVA = "0x64F7B0", Offset = "0x64EBB0", VA = "0x1064F7B0")]
		private void ParseInDocumentDtd(bool saveInternalSubset)
		{
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A96")]
		[Address(RVA = "0x64F6F0", Offset = "0x64EAF0", VA = "0x1064F6F0")]
		private void ParseFreeFloatingDtd()
		{
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A97")]
		[Address(RVA = "0x64F8E0", Offset = "0x64ECE0", VA = "0x1064F8E0")]
		private void ParseInternalSubset()
		{
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A98")]
		[Address(RVA = "0x64F5B0", Offset = "0x64E9B0", VA = "0x1064F5B0")]
		private void ParseExternalSubset()
		{
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A99")]
		[Address(RVA = "0x64FBA0", Offset = "0x64EFA0", VA = "0x1064FBA0")]
		private void ParseSubset()
		{
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9A")]
		[Address(RVA = "0x64D5D0", Offset = "0x64C9D0", VA = "0x1064D5D0")]
		private void ParseAttlistDecl()
		{
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9B")]
		[Address(RVA = "0x64DC50", Offset = "0x64D050", VA = "0x1064DC50")]
		private void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors)
		{
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x64DAA0", Offset = "0x64CEA0", VA = "0x1064DAA0")]
		private void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors)
		{
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x64E580", Offset = "0x64D980", VA = "0x1064E580")]
		private void ParseElementDecl()
		{
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x64EB20", Offset = "0x64DF20", VA = "0x1064EB20")]
		private void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId)
		{
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A9F")]
		[Address(RVA = "0x64F740", Offset = "0x64EB40", VA = "0x1064F740")]
		private void ParseHowMany(ParticleContentValidator pcv)
		{
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA0")]
		[Address(RVA = "0x64E8A0", Offset = "0x64DCA0", VA = "0x1064E8A0")]
		private void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId)
		{
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA1")]
		[Address(RVA = "0x64EED0", Offset = "0x64E2D0", VA = "0x1064EED0")]
		private void ParseEntityDecl()
		{
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA2")]
		[Address(RVA = "0x64F8F0", Offset = "0x64ECF0", VA = "0x1064F8F0")]
		private void ParseNotationDecl()
		{
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA3")]
		[Address(RVA = "0x64B370", Offset = "0x64A770", VA = "0x1064B370")]
		private void AddUndeclaredNotation(string notationName)
		{
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA4")]
		[Address(RVA = "0x64E1F0", Offset = "0x64D5F0", VA = "0x1064E1F0")]
		private void ParseComment()
		{
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA5")]
		[Address(RVA = "0x64FAB0", Offset = "0x64EEB0", VA = "0x1064FAB0")]
		private void ParsePI()
		{
		}

		// Token: 0x06000AA6 RID: 2726 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA6")]
		[Address(RVA = "0x64E3C0", Offset = "0x64D7C0", VA = "0x1064E3C0")]
		private void ParseCondSection()
		{
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AA7")]
		[Address(RVA = "0x64F1C0", Offset = "0x64E5C0", VA = "0x1064F1C0")]
		private void ParseExternalId(DtdParser.Token idTokenType, DtdParser.Token declType, out string publicId, out string systemId)
		{
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x00005BB0 File Offset: 0x00003DB0
		[Token(Token = "0x6000AA8")]
		[Address(RVA = "0x64B8E0", Offset = "0x64ACE0", VA = "0x1064B8E0")]
		private DtdParser.Token GetToken(bool needWhiteSpace)
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x00005BC8 File Offset: 0x00003DC8
		[Token(Token = "0x6000AA9")]
		[Address(RVA = "0x654020", Offset = "0x653420", VA = "0x10654020")]
		private DtdParser.Token ScanSubsetContent()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00005BE0 File Offset: 0x00003DE0
		[Token(Token = "0x6000AAA")]
		[Address(RVA = "0x653920", Offset = "0x652D20", VA = "0x10653920")]
		private DtdParser.Token ScanNameExpected()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00005BF8 File Offset: 0x00003DF8
		[Token(Token = "0x6000AAB")]
		[Address(RVA = "0x653D60", Offset = "0x653160", VA = "0x10653D60")]
		private DtdParser.Token ScanQNameExpected()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00005C10 File Offset: 0x00003E10
		[Token(Token = "0x6000AAC")]
		[Address(RVA = "0x653970", Offset = "0x652D70", VA = "0x10653970")]
		private DtdParser.Token ScanNmtokenExpected()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00005C28 File Offset: 0x00003E28
		[Token(Token = "0x6000AAD")]
		[Address(RVA = "0x651DD0", Offset = "0x6511D0", VA = "0x10651DD0")]
		private DtdParser.Token ScanDoctype1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00005C40 File Offset: 0x00003E40
		[Token(Token = "0x6000AAE")]
		[Address(RVA = "0x651F30", Offset = "0x651330", VA = "0x10651F30")]
		private DtdParser.Token ScanDoctype2()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x00005C58 File Offset: 0x00003E58
		[Token(Token = "0x6000AAF")]
		[Address(RVA = "0x6513F0", Offset = "0x6507F0", VA = "0x106513F0")]
		private DtdParser.Token ScanClosingTag()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x00005C70 File Offset: 0x00003E70
		[Token(Token = "0x6000AB0")]
		[Address(RVA = "0x652010", Offset = "0x651410", VA = "0x10652010")]
		private DtdParser.Token ScanElement1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00005C88 File Offset: 0x00003E88
		[Token(Token = "0x6000AB1")]
		[Address(RVA = "0x652260", Offset = "0x651660", VA = "0x10652260")]
		private DtdParser.Token ScanElement2()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00005CA0 File Offset: 0x00003EA0
		[Token(Token = "0x6000AB2")]
		[Address(RVA = "0x652480", Offset = "0x651880", VA = "0x10652480")]
		private DtdParser.Token ScanElement3()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00005CB8 File Offset: 0x00003EB8
		[Token(Token = "0x6000AB3")]
		[Address(RVA = "0x652500", Offset = "0x651900", VA = "0x10652500")]
		private DtdParser.Token ScanElement4()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[Token(Token = "0x6000AB4")]
		[Address(RVA = "0x6525D0", Offset = "0x6519D0", VA = "0x106525D0")]
		private DtdParser.Token ScanElement5()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00005CE8 File Offset: 0x00003EE8
		[Token(Token = "0x6000AB5")]
		[Address(RVA = "0x6526E0", Offset = "0x651AE0", VA = "0x106526E0")]
		private DtdParser.Token ScanElement6()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00005D00 File Offset: 0x00003F00
		[Token(Token = "0x6000AB6")]
		[Address(RVA = "0x652780", Offset = "0x651B80", VA = "0x10652780")]
		private DtdParser.Token ScanElement7()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00005D18 File Offset: 0x00003F18
		[Token(Token = "0x6000AB7")]
		[Address(RVA = "0x650540", Offset = "0x64F940", VA = "0x10650540")]
		private DtdParser.Token ScanAttlist1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x00005D30 File Offset: 0x00003F30
		[Token(Token = "0x6000AB8")]
		[Address(RVA = "0x6505F0", Offset = "0x64F9F0", VA = "0x106505F0")]
		private DtdParser.Token ScanAttlist2()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00005D48 File Offset: 0x00003F48
		[Token(Token = "0x6000AB9")]
		[Address(RVA = "0x650CE0", Offset = "0x6500E0", VA = "0x10650CE0")]
		private DtdParser.Token ScanAttlist3()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00005D60 File Offset: 0x00003F60
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x650D70", Offset = "0x650170", VA = "0x10650D70")]
		private DtdParser.Token ScanAttlist4()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00005D78 File Offset: 0x00003F78
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x650E10", Offset = "0x650210", VA = "0x10650E10")]
		private DtdParser.Token ScanAttlist5()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00005D90 File Offset: 0x00003F90
		[Token(Token = "0x6000ABC")]
		[Address(RVA = "0x650EB0", Offset = "0x6502B0", VA = "0x10650EB0")]
		private DtdParser.Token ScanAttlist6()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00005DA8 File Offset: 0x00003FA8
		[Token(Token = "0x6000ABD")]
		[Address(RVA = "0x651350", Offset = "0x650750", VA = "0x10651350")]
		private DtdParser.Token ScanAttlist7()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00005DC0 File Offset: 0x00003FC0
		[Token(Token = "0x6000ABE")]
		[Address(RVA = "0x652BF0", Offset = "0x651FF0", VA = "0x10652BF0")]
		private DtdParser.Token ScanLiteral(DtdParser.LiteralType literalType)
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ABF")]
		[Address(RVA = "0x652AA0", Offset = "0x651EA0", VA = "0x10652AA0")]
		private XmlQualifiedName ScanEntityName()
		{
			return null;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00005DD8 File Offset: 0x00003FD8
		[Token(Token = "0x6000AC0")]
		[Address(RVA = "0x653B10", Offset = "0x652F10", VA = "0x10653B10")]
		private DtdParser.Token ScanNotation1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00005DF0 File Offset: 0x00003FF0
		[Token(Token = "0x6000AC1")]
		[Address(RVA = "0x654800", Offset = "0x653C00", VA = "0x10654800")]
		private DtdParser.Token ScanSystemId()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00005E08 File Offset: 0x00004008
		[Token(Token = "0x6000AC2")]
		[Address(RVA = "0x6527E0", Offset = "0x651BE0", VA = "0x106527E0")]
		private DtdParser.Token ScanEntity1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00005E20 File Offset: 0x00004020
		[Token(Token = "0x6000AC3")]
		[Address(RVA = "0x652850", Offset = "0x651C50", VA = "0x10652850")]
		private DtdParser.Token ScanEntity2()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00005E38 File Offset: 0x00004038
		[Token(Token = "0x6000AC4")]
		[Address(RVA = "0x6529A0", Offset = "0x651DA0", VA = "0x106529A0")]
		private DtdParser.Token ScanEntity3()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00005E50 File Offset: 0x00004050
		[Token(Token = "0x6000AC5")]
		[Address(RVA = "0x653C60", Offset = "0x653060", VA = "0x10653C60")]
		private DtdParser.Token ScanPublicId1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00005E68 File Offset: 0x00004068
		[Token(Token = "0x6000AC6")]
		[Address(RVA = "0x653CF0", Offset = "0x6530F0", VA = "0x10653CF0")]
		private DtdParser.Token ScanPublicId2()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00005E80 File Offset: 0x00004080
		[Token(Token = "0x6000AC7")]
		[Address(RVA = "0x651470", Offset = "0x650870", VA = "0x10651470")]
		private DtdParser.Token ScanCondSection1()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00005E98 File Offset: 0x00004098
		[Token(Token = "0x6000AC8")]
		[Address(RVA = "0x6517E0", Offset = "0x650BE0", VA = "0x106517E0")]
		private DtdParser.Token ScanCondSection2()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00005EB0 File Offset: 0x000040B0
		[Token(Token = "0x6000AC9")]
		[Address(RVA = "0x651860", Offset = "0x650C60", VA = "0x10651860")]
		private DtdParser.Token ScanCondSection3()
		{
			return DtdParser.Token.CDATA;
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACA")]
		[Address(RVA = "0x653950", Offset = "0x652D50", VA = "0x10653950")]
		private void ScanName()
		{
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACB")]
		[Address(RVA = "0x654000", Offset = "0x653400", VA = "0x10654000")]
		private void ScanQName()
		{
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACC")]
		[Address(RVA = "0x653D90", Offset = "0x653190", VA = "0x10653D90")]
		private void ScanQName(bool isQName)
		{
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x00005EC8 File Offset: 0x000040C8
		[Token(Token = "0x6000ACD")]
		[Address(RVA = "0x6503B0", Offset = "0x64F7B0", VA = "0x106503B0")]
		private bool ReadDataInName()
		{
			return default(bool);
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACE")]
		[Address(RVA = "0x653990", Offset = "0x652D90", VA = "0x10653990")]
		private void ScanNmtoken()
		{
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00005EE0 File Offset: 0x000040E0
		[Token(Token = "0x6000ACF")]
		[Address(RVA = "0x64B5D0", Offset = "0x64A9D0", VA = "0x1064B5D0")]
		private bool EatPublicKeyword()
		{
			return default(bool);
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x00005EF8 File Offset: 0x000040F8
		[Token(Token = "0x6000AD0")]
		[Address(RVA = "0x64B6A0", Offset = "0x64AAA0", VA = "0x1064B6A0")]
		private bool EatSystemKeyword()
		{
			return default(bool);
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD1")]
		[Address(RVA = "0x64B770", Offset = "0x64AB70", VA = "0x1064B770")]
		private XmlQualifiedName GetNameQualified(bool canHavePrefix)
		{
			return null;
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD2")]
		[Address(RVA = "0x64B8A0", Offset = "0x64ACA0", VA = "0x1064B8A0")]
		private string GetNameString()
		{
			return null;
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD3")]
		[Address(RVA = "0x64B8A0", Offset = "0x64ACA0", VA = "0x1064B8A0")]
		private string GetNmtokenString()
		{
			return null;
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD4")]
		[Address(RVA = "0x64CC40", Offset = "0x64C040", VA = "0x1064CC40")]
		private string GetValue()
		{
			return null;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD5")]
		[Address(RVA = "0x64CBC0", Offset = "0x64BFC0", VA = "0x1064CBC0")]
		private string GetValueWithStrippedSpaces()
		{
			return null;
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00005F10 File Offset: 0x00004110
		[Token(Token = "0x6000AD6")]
		[Address(RVA = "0x6503F0", Offset = "0x64F7F0", VA = "0x106503F0")]
		private int ReadData()
		{
			return 0;
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AD7")]
		[Address(RVA = "0x64D480", Offset = "0x64C880", VA = "0x1064D480")]
		private void LoadParsingBuffer()
		{
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AD8")]
		[Address(RVA = "0x650460", Offset = "0x64F860", VA = "0x10650460")]
		private void SaveParsingBuffer()
		{
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AD9")]
		[Address(RVA = "0x650480", Offset = "0x64F880", VA = "0x10650480")]
		private void SaveParsingBuffer(int internalSubsetValueEndPos)
		{
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x00005F28 File Offset: 0x00004128
		[Token(Token = "0x6000ADA")]
		[Address(RVA = "0x64CDD0", Offset = "0x64C1D0", VA = "0x1064CDD0")]
		private bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute)
		{
			return default(bool);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x00005F40 File Offset: 0x00004140
		[Token(Token = "0x6000ADB")]
		[Address(RVA = "0x64CE00", Offset = "0x64C200", VA = "0x1064CE00")]
		private bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute)
		{
			return default(bool);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x00005F58 File Offset: 0x00004158
		[Token(Token = "0x6000ADC")]
		[Address(RVA = "0x64CCA0", Offset = "0x64C0A0", VA = "0x1064CCA0")]
		private bool HandleEntityEnd(bool inLiteral)
		{
			return default(bool);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ADD")]
		[Address(RVA = "0x655450", Offset = "0x654850", VA = "0x10655450")]
		private SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute)
		{
			return null;
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ADE")]
		[Address(RVA = "0x654890", Offset = "0x653C90", VA = "0x10654890")]
		private void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg)
		{
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ADF")]
		[Address(RVA = "0x654A40", Offset = "0x653E40", VA = "0x10654A40")]
		private void SendValidationEvent(XmlSeverityType severity, string code, string arg)
		{
		}

		// Token: 0x06000AE0 RID: 2784 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE0")]
		[Address(RVA = "0x654990", Offset = "0x653D90", VA = "0x10654990")]
		private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e)
		{
		}

		// Token: 0x06000AE1 RID: 2785 RVA: 0x00005F70 File Offset: 0x00004170
		[Token(Token = "0x6000AE1")]
		[Address(RVA = "0x64D460", Offset = "0x64C860", VA = "0x1064D460")]
		private bool IsAttributeValueType(DtdParser.Token token)
		{
			return default(bool);
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x00005F88 File Offset: 0x00004188
		[Token(Token = "0x1700030C")]
		private int LineNo
		{
			[Token(Token = "0x6000AE2")]
			[Address(RVA = "0x655770", Offset = "0x654B70", VA = "0x10655770")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00005FA0 File Offset: 0x000041A0
		[Token(Token = "0x1700030D")]
		private int LinePos
		{
			[Token(Token = "0x6000AE3")]
			[Address(RVA = "0x6557C0", Offset = "0x654BC0", VA = "0x106557C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700030E")]
		private string BaseUriStr
		{
			[Token(Token = "0x6000AE4")]
			[Address(RVA = "0x6556C0", Offset = "0x654AC0", VA = "0x106556C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE5")]
		[Address(RVA = "0x64D560", Offset = "0x64C960", VA = "0x1064D560")]
		private void OnUnexpectedError()
		{
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE6")]
		[Address(RVA = "0x6551C0", Offset = "0x6545C0", VA = "0x106551C0")]
		private void Throw(int curPos, string res)
		{
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE7")]
		[Address(RVA = "0x6552E0", Offset = "0x6546E0", VA = "0x106552E0")]
		private void Throw(int curPos, string res, string arg)
		{
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE8")]
		[Address(RVA = "0x655050", Offset = "0x654450", VA = "0x10655050")]
		private void Throw(int curPos, string res, string[] args)
		{
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE9")]
		[Address(RVA = "0x655200", Offset = "0x654600", VA = "0x10655200")]
		private void Throw(string res, string arg, int lineNo, int linePos)
		{
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AEA")]
		[Address(RVA = "0x654D90", Offset = "0x654190", VA = "0x10654D90")]
		private void ThrowInvalidChar(int pos, string data, int invCharPos)
		{
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AEB")]
		[Address(RVA = "0x654DE0", Offset = "0x6541E0", VA = "0x10654DE0")]
		private void ThrowInvalidChar(char[] data, int length, int invCharPos)
		{
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AEC")]
		[Address(RVA = "0x654E30", Offset = "0x654230", VA = "0x10654E30")]
		private void ThrowUnexpectedToken(int pos, string expectedToken)
		{
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AED")]
		[Address(RVA = "0x654E50", Offset = "0x654250", VA = "0x10654E50")]
		private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2)
		{
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEE")]
		[Address(RVA = "0x64FFE0", Offset = "0x64F3E0", VA = "0x1064FFE0")]
		private string ParseUnexpectedToken(int startPos)
		{
			return null;
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AEF")]
		[Address(RVA = "0x654B40", Offset = "0x653F40", VA = "0x10654B40")]
		internal static string StripSpaces(string value)
		{
			return null;
		}

		// Token: 0x04000571 RID: 1393
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000571")]
		private IDtdParserAdapter readerAdapter;

		// Token: 0x04000572 RID: 1394
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000572")]
		private IDtdParserAdapterWithValidation readerAdapterWithValidation;

		// Token: 0x04000573 RID: 1395
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000573")]
		private XmlNameTable nameTable;

		// Token: 0x04000574 RID: 1396
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000574")]
		private SchemaInfo schemaInfo;

		// Token: 0x04000575 RID: 1397
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000575")]
		private XmlCharType xmlCharType;

		// Token: 0x04000576 RID: 1398
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000576")]
		private string systemId;

		// Token: 0x04000577 RID: 1399
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000577")]
		private string publicId;

		// Token: 0x04000578 RID: 1400
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000578")]
		private bool normalize;

		// Token: 0x04000579 RID: 1401
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000579")]
		private bool validate;

		// Token: 0x0400057A RID: 1402
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400057A")]
		private bool supportNamespaces;

		// Token: 0x0400057B RID: 1403
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400057B")]
		private bool v1Compat;

		// Token: 0x0400057C RID: 1404
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400057C")]
		private char[] chars;

		// Token: 0x0400057D RID: 1405
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400057D")]
		private int charsUsed;

		// Token: 0x0400057E RID: 1406
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400057E")]
		private int curPos;

		// Token: 0x0400057F RID: 1407
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400057F")]
		private DtdParser.ScanningFunction scanningFunction;

		// Token: 0x04000580 RID: 1408
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000580")]
		private DtdParser.ScanningFunction nextScaningFunction;

		// Token: 0x04000581 RID: 1409
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000581")]
		private DtdParser.ScanningFunction savedScanningFunction;

		// Token: 0x04000582 RID: 1410
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000582")]
		private bool whitespaceSeen;

		// Token: 0x04000583 RID: 1411
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000583")]
		private int tokenStartPos;

		// Token: 0x04000584 RID: 1412
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000584")]
		private int colonPos;

		// Token: 0x04000585 RID: 1413
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000585")]
		private StringBuilder internalSubsetValueSb;

		// Token: 0x04000586 RID: 1414
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000586")]
		private int externalEntitiesDepth;

		// Token: 0x04000587 RID: 1415
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000587")]
		private int currentEntityId;

		// Token: 0x04000588 RID: 1416
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000588")]
		private bool freeFloatingDtd;

		// Token: 0x04000589 RID: 1417
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x4000589")]
		private bool hasFreeFloatingInternalSubset;

		// Token: 0x0400058A RID: 1418
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x400058A")]
		private StringBuilder stringBuilder;

		// Token: 0x0400058B RID: 1419
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400058B")]
		private int condSectionDepth;

		// Token: 0x0400058C RID: 1420
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400058C")]
		private LineInfo literalLineInfo;

		// Token: 0x0400058D RID: 1421
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x400058D")]
		private char literalQuoteChar;

		// Token: 0x0400058E RID: 1422
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x400058E")]
		private string documentBaseUri;

		// Token: 0x0400058F RID: 1423
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x400058F")]
		private string externalDtdBaseUri;

		// Token: 0x04000590 RID: 1424
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x4000590")]
		private Dictionary<string, DtdParser.UndeclaredNotation> undeclaredNotations;

		// Token: 0x04000591 RID: 1425
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x4000591")]
		private int[] condSectionEntityIds;

		// Token: 0x020000D4 RID: 212
		[Token(Token = "0x20000D4")]
		private enum Token
		{
			// Token: 0x04000593 RID: 1427
			[Token(Token = "0x4000593")]
			CDATA,
			// Token: 0x04000594 RID: 1428
			[Token(Token = "0x4000594")]
			ID,
			// Token: 0x04000595 RID: 1429
			[Token(Token = "0x4000595")]
			IDREF,
			// Token: 0x04000596 RID: 1430
			[Token(Token = "0x4000596")]
			IDREFS,
			// Token: 0x04000597 RID: 1431
			[Token(Token = "0x4000597")]
			ENTITY,
			// Token: 0x04000598 RID: 1432
			[Token(Token = "0x4000598")]
			ENTITIES,
			// Token: 0x04000599 RID: 1433
			[Token(Token = "0x4000599")]
			NMTOKEN,
			// Token: 0x0400059A RID: 1434
			[Token(Token = "0x400059A")]
			NMTOKENS,
			// Token: 0x0400059B RID: 1435
			[Token(Token = "0x400059B")]
			NOTATION,
			// Token: 0x0400059C RID: 1436
			[Token(Token = "0x400059C")]
			None,
			// Token: 0x0400059D RID: 1437
			[Token(Token = "0x400059D")]
			PERef,
			// Token: 0x0400059E RID: 1438
			[Token(Token = "0x400059E")]
			AttlistDecl,
			// Token: 0x0400059F RID: 1439
			[Token(Token = "0x400059F")]
			ElementDecl,
			// Token: 0x040005A0 RID: 1440
			[Token(Token = "0x40005A0")]
			EntityDecl,
			// Token: 0x040005A1 RID: 1441
			[Token(Token = "0x40005A1")]
			NotationDecl,
			// Token: 0x040005A2 RID: 1442
			[Token(Token = "0x40005A2")]
			Comment,
			// Token: 0x040005A3 RID: 1443
			[Token(Token = "0x40005A3")]
			PI,
			// Token: 0x040005A4 RID: 1444
			[Token(Token = "0x40005A4")]
			CondSectionStart,
			// Token: 0x040005A5 RID: 1445
			[Token(Token = "0x40005A5")]
			CondSectionEnd,
			// Token: 0x040005A6 RID: 1446
			[Token(Token = "0x40005A6")]
			Eof,
			// Token: 0x040005A7 RID: 1447
			[Token(Token = "0x40005A7")]
			REQUIRED,
			// Token: 0x040005A8 RID: 1448
			[Token(Token = "0x40005A8")]
			IMPLIED,
			// Token: 0x040005A9 RID: 1449
			[Token(Token = "0x40005A9")]
			FIXED,
			// Token: 0x040005AA RID: 1450
			[Token(Token = "0x40005AA")]
			QName,
			// Token: 0x040005AB RID: 1451
			[Token(Token = "0x40005AB")]
			Name,
			// Token: 0x040005AC RID: 1452
			[Token(Token = "0x40005AC")]
			Nmtoken,
			// Token: 0x040005AD RID: 1453
			[Token(Token = "0x40005AD")]
			Quote,
			// Token: 0x040005AE RID: 1454
			[Token(Token = "0x40005AE")]
			LeftParen,
			// Token: 0x040005AF RID: 1455
			[Token(Token = "0x40005AF")]
			RightParen,
			// Token: 0x040005B0 RID: 1456
			[Token(Token = "0x40005B0")]
			GreaterThan,
			// Token: 0x040005B1 RID: 1457
			[Token(Token = "0x40005B1")]
			Or,
			// Token: 0x040005B2 RID: 1458
			[Token(Token = "0x40005B2")]
			LeftBracket,
			// Token: 0x040005B3 RID: 1459
			[Token(Token = "0x40005B3")]
			RightBracket,
			// Token: 0x040005B4 RID: 1460
			[Token(Token = "0x40005B4")]
			PUBLIC,
			// Token: 0x040005B5 RID: 1461
			[Token(Token = "0x40005B5")]
			SYSTEM,
			// Token: 0x040005B6 RID: 1462
			[Token(Token = "0x40005B6")]
			Literal,
			// Token: 0x040005B7 RID: 1463
			[Token(Token = "0x40005B7")]
			DOCTYPE,
			// Token: 0x040005B8 RID: 1464
			[Token(Token = "0x40005B8")]
			NData,
			// Token: 0x040005B9 RID: 1465
			[Token(Token = "0x40005B9")]
			Percent,
			// Token: 0x040005BA RID: 1466
			[Token(Token = "0x40005BA")]
			Star,
			// Token: 0x040005BB RID: 1467
			[Token(Token = "0x40005BB")]
			QMark,
			// Token: 0x040005BC RID: 1468
			[Token(Token = "0x40005BC")]
			Plus,
			// Token: 0x040005BD RID: 1469
			[Token(Token = "0x40005BD")]
			PCDATA,
			// Token: 0x040005BE RID: 1470
			[Token(Token = "0x40005BE")]
			Comma,
			// Token: 0x040005BF RID: 1471
			[Token(Token = "0x40005BF")]
			ANY,
			// Token: 0x040005C0 RID: 1472
			[Token(Token = "0x40005C0")]
			EMPTY,
			// Token: 0x040005C1 RID: 1473
			[Token(Token = "0x40005C1")]
			IGNORE,
			// Token: 0x040005C2 RID: 1474
			[Token(Token = "0x40005C2")]
			INCLUDE
		}

		// Token: 0x020000D5 RID: 213
		[Token(Token = "0x20000D5")]
		private enum ScanningFunction
		{
			// Token: 0x040005C4 RID: 1476
			[Token(Token = "0x40005C4")]
			SubsetContent,
			// Token: 0x040005C5 RID: 1477
			[Token(Token = "0x40005C5")]
			Name,
			// Token: 0x040005C6 RID: 1478
			[Token(Token = "0x40005C6")]
			QName,
			// Token: 0x040005C7 RID: 1479
			[Token(Token = "0x40005C7")]
			Nmtoken,
			// Token: 0x040005C8 RID: 1480
			[Token(Token = "0x40005C8")]
			Doctype1,
			// Token: 0x040005C9 RID: 1481
			[Token(Token = "0x40005C9")]
			Doctype2,
			// Token: 0x040005CA RID: 1482
			[Token(Token = "0x40005CA")]
			Element1,
			// Token: 0x040005CB RID: 1483
			[Token(Token = "0x40005CB")]
			Element2,
			// Token: 0x040005CC RID: 1484
			[Token(Token = "0x40005CC")]
			Element3,
			// Token: 0x040005CD RID: 1485
			[Token(Token = "0x40005CD")]
			Element4,
			// Token: 0x040005CE RID: 1486
			[Token(Token = "0x40005CE")]
			Element5,
			// Token: 0x040005CF RID: 1487
			[Token(Token = "0x40005CF")]
			Element6,
			// Token: 0x040005D0 RID: 1488
			[Token(Token = "0x40005D0")]
			Element7,
			// Token: 0x040005D1 RID: 1489
			[Token(Token = "0x40005D1")]
			Attlist1,
			// Token: 0x040005D2 RID: 1490
			[Token(Token = "0x40005D2")]
			Attlist2,
			// Token: 0x040005D3 RID: 1491
			[Token(Token = "0x40005D3")]
			Attlist3,
			// Token: 0x040005D4 RID: 1492
			[Token(Token = "0x40005D4")]
			Attlist4,
			// Token: 0x040005D5 RID: 1493
			[Token(Token = "0x40005D5")]
			Attlist5,
			// Token: 0x040005D6 RID: 1494
			[Token(Token = "0x40005D6")]
			Attlist6,
			// Token: 0x040005D7 RID: 1495
			[Token(Token = "0x40005D7")]
			Attlist7,
			// Token: 0x040005D8 RID: 1496
			[Token(Token = "0x40005D8")]
			Entity1,
			// Token: 0x040005D9 RID: 1497
			[Token(Token = "0x40005D9")]
			Entity2,
			// Token: 0x040005DA RID: 1498
			[Token(Token = "0x40005DA")]
			Entity3,
			// Token: 0x040005DB RID: 1499
			[Token(Token = "0x40005DB")]
			Notation1,
			// Token: 0x040005DC RID: 1500
			[Token(Token = "0x40005DC")]
			CondSection1,
			// Token: 0x040005DD RID: 1501
			[Token(Token = "0x40005DD")]
			CondSection2,
			// Token: 0x040005DE RID: 1502
			[Token(Token = "0x40005DE")]
			CondSection3,
			// Token: 0x040005DF RID: 1503
			[Token(Token = "0x40005DF")]
			Literal,
			// Token: 0x040005E0 RID: 1504
			[Token(Token = "0x40005E0")]
			SystemId,
			// Token: 0x040005E1 RID: 1505
			[Token(Token = "0x40005E1")]
			PublicId1,
			// Token: 0x040005E2 RID: 1506
			[Token(Token = "0x40005E2")]
			PublicId2,
			// Token: 0x040005E3 RID: 1507
			[Token(Token = "0x40005E3")]
			ClosingTag,
			// Token: 0x040005E4 RID: 1508
			[Token(Token = "0x40005E4")]
			ParamEntitySpace,
			// Token: 0x040005E5 RID: 1509
			[Token(Token = "0x40005E5")]
			None
		}

		// Token: 0x020000D6 RID: 214
		[Token(Token = "0x20000D6")]
		private enum LiteralType
		{
			// Token: 0x040005E7 RID: 1511
			[Token(Token = "0x40005E7")]
			AttributeValue,
			// Token: 0x040005E8 RID: 1512
			[Token(Token = "0x40005E8")]
			EntityReplText,
			// Token: 0x040005E9 RID: 1513
			[Token(Token = "0x40005E9")]
			SystemOrPublicID
		}

		// Token: 0x020000D7 RID: 215
		[Token(Token = "0x20000D7")]
		private class UndeclaredNotation
		{
			// Token: 0x06000AF0 RID: 2800 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF0")]
			[Address(RVA = "0x658EF0", Offset = "0x6582F0", VA = "0x10658EF0")]
			internal UndeclaredNotation(string name, int lineNo, int linePos)
			{
			}

			// Token: 0x040005EA RID: 1514
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005EA")]
			internal string name;

			// Token: 0x040005EB RID: 1515
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005EB")]
			internal int lineNo;

			// Token: 0x040005EC RID: 1516
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005EC")]
			internal int linePos;

			// Token: 0x040005ED RID: 1517
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005ED")]
			internal DtdParser.UndeclaredNotation next;
		}

		// Token: 0x020000D8 RID: 216
		[Token(Token = "0x20000D8")]
		private class ParseElementOnlyContent_LocalFrame
		{
			// Token: 0x06000AF1 RID: 2801 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AF1")]
			[Address(RVA = "0x658E50", Offset = "0x658250", VA = "0x10658E50")]
			public ParseElementOnlyContent_LocalFrame(int startParentEntityIdParam)
			{
			}

			// Token: 0x040005EE RID: 1518
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005EE")]
			public int startParenEntityId;

			// Token: 0x040005EF RID: 1519
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005EF")]
			public DtdParser.Token parsingSchema;
		}
	}
}
