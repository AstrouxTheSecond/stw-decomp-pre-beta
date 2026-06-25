using System;
using System.Collections.Generic;
using System.Xml.Schema;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x20000C0")]
	internal class XmlNodeReaderNavigator
	{
		// Token: 0x060009BD RID: 2493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009BD")]
		[Address(RVA = "0x1EF160", Offset = "0x1EE560", VA = "0x101EF160")]
		public XmlNodeReaderNavigator(XmlNode node)
		{
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x00005598 File Offset: 0x00003798
		[Token(Token = "0x170002B9")]
		public XmlNodeType NodeType
		{
			[Token(Token = "0x60009BE")]
			[Address(RVA = "0x1EF950", Offset = "0x1EED50", VA = "0x101EF950")]
			get
			{
				return XmlNodeType.None;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002BA")]
		public string NamespaceURI
		{
			[Token(Token = "0x60009BF")]
			[Address(RVA = "0x1EF920", Offset = "0x1EED20", VA = "0x101EF920")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002BB")]
		public string Name
		{
			[Token(Token = "0x60009C0")]
			[Address(RVA = "0x1EF800", Offset = "0x1EEC00", VA = "0x101EF800")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002BC")]
		public string LocalName
		{
			[Token(Token = "0x60009C1")]
			[Address(RVA = "0x1EF650", Offset = "0x1EEA50", VA = "0x101EF650")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x000055B0 File Offset: 0x000037B0
		[Token(Token = "0x170002BD")]
		internal bool CreatedOnAttribute
		{
			[Token(Token = "0x60009C2")]
			[Address(RVA = "0x1EF4C0", Offset = "0x1EE8C0", VA = "0x101EF4C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000055C8 File Offset: 0x000037C8
		[Token(Token = "0x60009C3")]
		[Address(RVA = "0x1EDF30", Offset = "0x1ED330", VA = "0x101EDF30")]
		private bool IsLocalNameEmpty(XmlNodeType nt)
		{
			return default(bool);
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002BE")]
		public string Prefix
		{
			[Token(Token = "0x60009C4")]
			[Address(RVA = "0x1EF990", Offset = "0x1EED90", VA = "0x101EF990")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002BF")]
		public string Value
		{
			[Token(Token = "0x60009C5")]
			[Address(RVA = "0x1EF9F0", Offset = "0x1EEDF0", VA = "0x101EF9F0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C0")]
		public string BaseURI
		{
			[Token(Token = "0x60009C6")]
			[Address(RVA = "0x1EF490", Offset = "0x1EE890", VA = "0x101EF490")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x000055E0 File Offset: 0x000037E0
		[Token(Token = "0x170002C1")]
		public XmlSpace XmlSpace
		{
			[Token(Token = "0x60009C7")]
			[Address(RVA = "0x1EFC20", Offset = "0x1EF020", VA = "0x101EFC20")]
			get
			{
				return XmlSpace.None;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060009C8 RID: 2504 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C2")]
		public string XmlLang
		{
			[Token(Token = "0x60009C8")]
			[Address(RVA = "0x1EFBF0", Offset = "0x1EEFF0", VA = "0x101EFBF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x000055F8 File Offset: 0x000037F8
		[Token(Token = "0x170002C3")]
		public bool IsEmptyElement
		{
			[Token(Token = "0x60009C9")]
			[Address(RVA = "0x1EF570", Offset = "0x1EE970", VA = "0x101EF570")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00005610 File Offset: 0x00003810
		[Token(Token = "0x170002C4")]
		public bool IsDefault
		{
			[Token(Token = "0x60009CA")]
			[Address(RVA = "0x1EF4D0", Offset = "0x1EE8D0", VA = "0x101EF4D0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C5")]
		public IXmlSchemaInfo SchemaInfo
		{
			[Token(Token = "0x60009CB")]
			[Address(RVA = "0x1EF9C0", Offset = "0x1EEDC0", VA = "0x101EF9C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C6")]
		public XmlNameTable NameTable
		{
			[Token(Token = "0x60009CC")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00005628 File Offset: 0x00003828
		[Token(Token = "0x170002C7")]
		public int AttributeCount
		{
			[Token(Token = "0x60009CD")]
			[Address(RVA = "0x1EF360", Offset = "0x1EE760", VA = "0x101EF360")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009CE")]
		[Address(RVA = "0x1ECD50", Offset = "0x1EC150", VA = "0x101ECD50")]
		private void CheckIndexCondition(int attributeIndex)
		{
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009CF")]
		[Address(RVA = "0x1EDCD0", Offset = "0x1ED0D0", VA = "0x101EDCD0")]
		private void InitDecAttr()
		{
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D0")]
		[Address(RVA = "0x1ED710", Offset = "0x1ECB10", VA = "0x101ED710")]
		public string GetDeclarationAttr(XmlDeclaration decl, string name)
		{
			return null;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D1")]
		[Address(RVA = "0x1ED6C0", Offset = "0x1ECAC0", VA = "0x101ED6C0")]
		public string GetDeclarationAttr(int i)
		{
			return null;
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x00005640 File Offset: 0x00003840
		[Token(Token = "0x60009D2")]
		[Address(RVA = "0x1ED640", Offset = "0x1ECA40", VA = "0x101ED640")]
		public int GetDecAttrInd(string name)
		{
			return 0;
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009D3")]
		[Address(RVA = "0x1EDE40", Offset = "0x1ED240", VA = "0x101EDE40")]
		private void InitDocTypeAttr()
		{
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D4")]
		[Address(RVA = "0x1ED830", Offset = "0x1ECC30", VA = "0x101ED830")]
		public string GetDocumentTypeAttr(XmlDocumentType docType, string name)
		{
			return null;
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D5")]
		[Address(RVA = "0x1ED8A0", Offset = "0x1ECCA0", VA = "0x101ED8A0")]
		public string GetDocumentTypeAttr(int i)
		{
			return null;
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x00005658 File Offset: 0x00003858
		[Token(Token = "0x60009D6")]
		[Address(RVA = "0x1ED7B0", Offset = "0x1ECBB0", VA = "0x101ED7B0")]
		public int GetDocTypeAttrInd(string name)
		{
			return 0;
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D7")]
		[Address(RVA = "0x1ECF10", Offset = "0x1EC310", VA = "0x101ECF10")]
		private string GetAttributeFromElement(XmlElement elem, string name)
		{
			return null;
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D8")]
		[Address(RVA = "0x1ED3C0", Offset = "0x1EC7C0", VA = "0x101ED3C0")]
		public string GetAttribute(string name)
		{
			return null;
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009D9")]
		[Address(RVA = "0x1ECEC0", Offset = "0x1EC2C0", VA = "0x101ECEC0")]
		private string GetAttributeFromElement(XmlElement elem, string name, string ns)
		{
			return null;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DA")]
		[Address(RVA = "0x1ED150", Offset = "0x1EC550", VA = "0x101ED150")]
		public string GetAttribute(string name, string ns)
		{
			return null;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009DB")]
		[Address(RVA = "0x1ECF60", Offset = "0x1EC360", VA = "0x101ECF60")]
		public string GetAttribute(int attributeIndex)
		{
			return null;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009DC")]
		[Address(RVA = "0x1EDF70", Offset = "0x1ED370", VA = "0x101EDF70")]
		public void LogMove(int level)
		{
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009DD")]
		[Address(RVA = "0x1EF130", Offset = "0x1EE530", VA = "0x101EF130")]
		public void RollBackMove(ref int level)
		{
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x00005670 File Offset: 0x00003870
		[Token(Token = "0x170002C8")]
		private bool IsOnDeclOrDocType
		{
			[Token(Token = "0x60009DE")]
			[Address(RVA = "0x1EF610", Offset = "0x1EEA10", VA = "0x101EF610")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009DF")]
		[Address(RVA = "0x1EF080", Offset = "0x1EE480", VA = "0x101EF080")]
		public void ResetToAttribute(ref int level)
		{
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009E0")]
		[Address(RVA = "0x1EEE60", Offset = "0x1EE260", VA = "0x101EEE60")]
		public void ResetMove(ref int level, ref XmlNodeType nt)
		{
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00005688 File Offset: 0x00003888
		[Token(Token = "0x60009E1")]
		[Address(RVA = "0x1EE760", Offset = "0x1EDB60", VA = "0x101EE760")]
		public bool MoveToAttribute(string name)
		{
			return default(bool);
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x000056A0 File Offset: 0x000038A0
		[Token(Token = "0x60009E2")]
		[Address(RVA = "0x1EE4A0", Offset = "0x1ED8A0", VA = "0x101EE4A0")]
		private bool MoveToAttributeFromElement(XmlElement elem, string name, string ns)
		{
			return default(bool);
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x000056B8 File Offset: 0x000038B8
		[Token(Token = "0x60009E3")]
		[Address(RVA = "0x1EE550", Offset = "0x1ED950", VA = "0x101EE550")]
		public bool MoveToAttribute(string name, string namespaceURI)
		{
			return default(bool);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009E4")]
		[Address(RVA = "0x1EE7A0", Offset = "0x1EDBA0", VA = "0x101EE7A0")]
		public void MoveToAttribute(int attributeIndex)
		{
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x000056D0 File Offset: 0x000038D0
		[Token(Token = "0x60009E5")]
		[Address(RVA = "0x1EE9E0", Offset = "0x1EDDE0", VA = "0x101EE9E0")]
		public bool MoveToNextAttribute(ref int level)
		{
			return default(bool);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x000056E8 File Offset: 0x000038E8
		[Token(Token = "0x60009E6")]
		[Address(RVA = "0x1EEC50", Offset = "0x1EE050", VA = "0x101EEC50")]
		public bool MoveToParent()
		{
			return default(bool);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00005700 File Offset: 0x00003900
		[Token(Token = "0x60009E7")]
		[Address(RVA = "0x1EE990", Offset = "0x1EDD90", VA = "0x101EE990")]
		public bool MoveToFirstChild()
		{
			return default(bool);
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00005718 File Offset: 0x00003918
		[Token(Token = "0x60009E8")]
		[Address(RVA = "0x1EEB90", Offset = "0x1EDF90", VA = "0x101EEB90")]
		private bool MoveToNextSibling(XmlNode node)
		{
			return default(bool);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x00005730 File Offset: 0x00003930
		[Token(Token = "0x60009E9")]
		[Address(RVA = "0x1EEBE0", Offset = "0x1EDFE0", VA = "0x101EEBE0")]
		public bool MoveToNext()
		{
			return default(bool);
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x00005748 File Offset: 0x00003948
		[Token(Token = "0x60009EA")]
		[Address(RVA = "0x1EE920", Offset = "0x1EDD20", VA = "0x101EE920")]
		public bool MoveToElement()
		{
			return default(bool);
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009EB")]
		[Address(RVA = "0x1EDFA0", Offset = "0x1ED3A0", VA = "0x101EDFA0")]
		public string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009EC")]
		[Address(RVA = "0x1ECDC0", Offset = "0x1EC1C0", VA = "0x101ECDC0")]
		internal string DefaultLookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009ED")]
		[Address(RVA = "0x1EE1A0", Offset = "0x1ED5A0", VA = "0x101EE1A0")]
		internal string LookupPrefix(string namespaceName)
		{
			return null;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009EE")]
		[Address(RVA = "0x1ED8F0", Offset = "0x1ECCF0", VA = "0x101ED8F0")]
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return null;
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x00005760 File Offset: 0x00003960
		[Token(Token = "0x60009EF")]
		[Address(RVA = "0x1EECA0", Offset = "0x1EE0A0", VA = "0x101EECA0")]
		public bool ReadAttributeValue(ref int level, ref bool bResolveEntity, ref XmlNodeType nt)
		{
			return default(bool);
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002C9")]
		public XmlDocument Document
		{
			[Token(Token = "0x60009F0")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000540 RID: 1344
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000540")]
		private XmlNode curNode;

		// Token: 0x04000541 RID: 1345
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000541")]
		private XmlNode elemNode;

		// Token: 0x04000542 RID: 1346
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000542")]
		private XmlNode logNode;

		// Token: 0x04000543 RID: 1347
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000543")]
		private int attrIndex;

		// Token: 0x04000544 RID: 1348
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000544")]
		private int logAttrIndex;

		// Token: 0x04000545 RID: 1349
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000545")]
		private XmlNameTable nameTable;

		// Token: 0x04000546 RID: 1350
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000546")]
		private XmlDocument doc;

		// Token: 0x04000547 RID: 1351
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000547")]
		private int nAttrInd;

		// Token: 0x04000548 RID: 1352
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000548")]
		private int nDeclarationAttrCount;

		// Token: 0x04000549 RID: 1353
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000549")]
		private int nDocTypeAttrCount;

		// Token: 0x0400054A RID: 1354
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400054A")]
		private int nLogLevel;

		// Token: 0x0400054B RID: 1355
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400054B")]
		private int nLogAttrInd;

		// Token: 0x0400054C RID: 1356
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400054C")]
		private bool bLogOnAttrVal;

		// Token: 0x0400054D RID: 1357
		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x400054D")]
		private bool bCreatedOnAttribute;

		// Token: 0x0400054E RID: 1358
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400054E")]
		internal XmlNodeReaderNavigator.VirtualAttribute[] decNodeAttributes;

		// Token: 0x0400054F RID: 1359
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400054F")]
		internal XmlNodeReaderNavigator.VirtualAttribute[] docTypeNodeAttributes;

		// Token: 0x04000550 RID: 1360
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000550")]
		private bool bOnAttrVal;

		// Token: 0x020000C1 RID: 193
		[Token(Token = "0x20000C1")]
		internal struct VirtualAttribute
		{
			// Token: 0x060009F1 RID: 2545 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60009F1")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			internal VirtualAttribute(string name, string value)
			{
			}

			// Token: 0x04000551 RID: 1361
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000551")]
			internal string name;

			// Token: 0x04000552 RID: 1362
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000552")]
			internal string value;
		}
	}
}
