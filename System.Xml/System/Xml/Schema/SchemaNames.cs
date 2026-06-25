using System;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001F3 RID: 499
	[Token(Token = "0x20001F3")]
	internal sealed class SchemaNames
	{
		// Token: 0x0600139F RID: 5023 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600139F")]
		[Address(RVA = "0x3A2B70", Offset = "0x3A1F70", VA = "0x103A2B70")]
		public SchemaNames(XmlNameTable nameTable)
		{
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60013A0")]
		[Address(RVA = "0x3A0040", Offset = "0x39F440", VA = "0x103A0040")]
		public void CreateTokenToQNameTable()
		{
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x00009018 File Offset: 0x00007218
		[Token(Token = "0x60013A1")]
		[Address(RVA = "0x3A2AF0", Offset = "0x3A1EF0", VA = "0x103A2AF0")]
		public SchemaType SchemaTypeFromRoot(string localName, string ns)
		{
			return SchemaType.None;
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x00009030 File Offset: 0x00007230
		[Token(Token = "0x60013A2")]
		[Address(RVA = "0x3A2AB0", Offset = "0x3A1EB0", VA = "0x103A2AB0")]
		public bool IsXSDRoot(string localName, string ns)
		{
			return default(bool);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x00009048 File Offset: 0x00007248
		[Token(Token = "0x60013A3")]
		[Address(RVA = "0x3A2A70", Offset = "0x3A1E70", VA = "0x103A2A70")]
		public bool IsXDRRoot(string localName, string ns)
		{
			return default(bool);
		}

		// Token: 0x040009CE RID: 2510
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009CE")]
		private XmlNameTable nameTable;

		// Token: 0x040009CF RID: 2511
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009CF")]
		public string NsDataType;

		// Token: 0x040009D0 RID: 2512
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009D0")]
		public string NsDataTypeAlias;

		// Token: 0x040009D1 RID: 2513
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40009D1")]
		public string NsDataTypeOld;

		// Token: 0x040009D2 RID: 2514
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009D2")]
		public string NsXml;

		// Token: 0x040009D3 RID: 2515
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40009D3")]
		public string NsXmlNs;

		// Token: 0x040009D4 RID: 2516
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009D4")]
		public string NsXdr;

		// Token: 0x040009D5 RID: 2517
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40009D5")]
		public string NsXdrAlias;

		// Token: 0x040009D6 RID: 2518
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009D6")]
		public string NsXs;

		// Token: 0x040009D7 RID: 2519
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40009D7")]
		public string NsXsi;

		// Token: 0x040009D8 RID: 2520
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009D8")]
		public string XsiType;

		// Token: 0x040009D9 RID: 2521
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40009D9")]
		public string XsiNil;

		// Token: 0x040009DA RID: 2522
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009DA")]
		public string XsiSchemaLocation;

		// Token: 0x040009DB RID: 2523
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40009DB")]
		public string XsiNoNamespaceSchemaLocation;

		// Token: 0x040009DC RID: 2524
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009DC")]
		public string XsdSchema;

		// Token: 0x040009DD RID: 2525
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40009DD")]
		public string XdrSchema;

		// Token: 0x040009DE RID: 2526
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40009DE")]
		public XmlQualifiedName QnPCData;

		// Token: 0x040009DF RID: 2527
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40009DF")]
		public XmlQualifiedName QnXml;

		// Token: 0x040009E0 RID: 2528
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40009E0")]
		public XmlQualifiedName QnXmlNs;

		// Token: 0x040009E1 RID: 2529
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40009E1")]
		public XmlQualifiedName QnDtDt;

		// Token: 0x040009E2 RID: 2530
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40009E2")]
		public XmlQualifiedName QnXmlLang;

		// Token: 0x040009E3 RID: 2531
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40009E3")]
		public XmlQualifiedName QnName;

		// Token: 0x040009E4 RID: 2532
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40009E4")]
		public XmlQualifiedName QnType;

		// Token: 0x040009E5 RID: 2533
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40009E5")]
		public XmlQualifiedName QnMaxOccurs;

		// Token: 0x040009E6 RID: 2534
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40009E6")]
		public XmlQualifiedName QnMinOccurs;

		// Token: 0x040009E7 RID: 2535
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40009E7")]
		public XmlQualifiedName QnInfinite;

		// Token: 0x040009E8 RID: 2536
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40009E8")]
		public XmlQualifiedName QnModel;

		// Token: 0x040009E9 RID: 2537
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40009E9")]
		public XmlQualifiedName QnOpen;

		// Token: 0x040009EA RID: 2538
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40009EA")]
		public XmlQualifiedName QnClosed;

		// Token: 0x040009EB RID: 2539
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40009EB")]
		public XmlQualifiedName QnContent;

		// Token: 0x040009EC RID: 2540
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40009EC")]
		public XmlQualifiedName QnMixed;

		// Token: 0x040009ED RID: 2541
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40009ED")]
		public XmlQualifiedName QnEmpty;

		// Token: 0x040009EE RID: 2542
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40009EE")]
		public XmlQualifiedName QnEltOnly;

		// Token: 0x040009EF RID: 2543
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40009EF")]
		public XmlQualifiedName QnTextOnly;

		// Token: 0x040009F0 RID: 2544
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40009F0")]
		public XmlQualifiedName QnOrder;

		// Token: 0x040009F1 RID: 2545
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x40009F1")]
		public XmlQualifiedName QnSeq;

		// Token: 0x040009F2 RID: 2546
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40009F2")]
		public XmlQualifiedName QnOne;

		// Token: 0x040009F3 RID: 2547
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x40009F3")]
		public XmlQualifiedName QnMany;

		// Token: 0x040009F4 RID: 2548
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40009F4")]
		public XmlQualifiedName QnRequired;

		// Token: 0x040009F5 RID: 2549
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40009F5")]
		public XmlQualifiedName QnYes;

		// Token: 0x040009F6 RID: 2550
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40009F6")]
		public XmlQualifiedName QnNo;

		// Token: 0x040009F7 RID: 2551
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40009F7")]
		public XmlQualifiedName QnString;

		// Token: 0x040009F8 RID: 2552
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40009F8")]
		public XmlQualifiedName QnID;

		// Token: 0x040009F9 RID: 2553
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x40009F9")]
		public XmlQualifiedName QnIDRef;

		// Token: 0x040009FA RID: 2554
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40009FA")]
		public XmlQualifiedName QnIDRefs;

		// Token: 0x040009FB RID: 2555
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x40009FB")]
		public XmlQualifiedName QnEntity;

		// Token: 0x040009FC RID: 2556
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x40009FC")]
		public XmlQualifiedName QnEntities;

		// Token: 0x040009FD RID: 2557
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x40009FD")]
		public XmlQualifiedName QnNmToken;

		// Token: 0x040009FE RID: 2558
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40009FE")]
		public XmlQualifiedName QnNmTokens;

		// Token: 0x040009FF RID: 2559
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x40009FF")]
		public XmlQualifiedName QnEnumeration;

		// Token: 0x04000A00 RID: 2560
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000A00")]
		public XmlQualifiedName QnDefault;

		// Token: 0x04000A01 RID: 2561
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x4000A01")]
		public XmlQualifiedName QnXdrSchema;

		// Token: 0x04000A02 RID: 2562
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x4000A02")]
		public XmlQualifiedName QnXdrElementType;

		// Token: 0x04000A03 RID: 2563
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x4000A03")]
		public XmlQualifiedName QnXdrElement;

		// Token: 0x04000A04 RID: 2564
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000A04")]
		public XmlQualifiedName QnXdrGroup;

		// Token: 0x04000A05 RID: 2565
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x4000A05")]
		public XmlQualifiedName QnXdrAttributeType;

		// Token: 0x04000A06 RID: 2566
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x4000A06")]
		public XmlQualifiedName QnXdrAttribute;

		// Token: 0x04000A07 RID: 2567
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x4000A07")]
		public XmlQualifiedName QnXdrDataType;

		// Token: 0x04000A08 RID: 2568
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x4000A08")]
		public XmlQualifiedName QnXdrDescription;

		// Token: 0x04000A09 RID: 2569
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x4000A09")]
		public XmlQualifiedName QnXdrExtends;

		// Token: 0x04000A0A RID: 2570
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x4000A0A")]
		public XmlQualifiedName QnXdrAliasSchema;

		// Token: 0x04000A0B RID: 2571
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x4000A0B")]
		public XmlQualifiedName QnDtType;

		// Token: 0x04000A0C RID: 2572
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x4000A0C")]
		public XmlQualifiedName QnDtValues;

		// Token: 0x04000A0D RID: 2573
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x4000A0D")]
		public XmlQualifiedName QnDtMaxLength;

		// Token: 0x04000A0E RID: 2574
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x4000A0E")]
		public XmlQualifiedName QnDtMinLength;

		// Token: 0x04000A0F RID: 2575
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x4000A0F")]
		public XmlQualifiedName QnDtMax;

		// Token: 0x04000A10 RID: 2576
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x4000A10")]
		public XmlQualifiedName QnDtMin;

		// Token: 0x04000A11 RID: 2577
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x4000A11")]
		public XmlQualifiedName QnDtMinExclusive;

		// Token: 0x04000A12 RID: 2578
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4000A12")]
		public XmlQualifiedName QnDtMaxExclusive;

		// Token: 0x04000A13 RID: 2579
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x4000A13")]
		public XmlQualifiedName QnTargetNamespace;

		// Token: 0x04000A14 RID: 2580
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x4000A14")]
		public XmlQualifiedName QnVersion;

		// Token: 0x04000A15 RID: 2581
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x4000A15")]
		public XmlQualifiedName QnFinalDefault;

		// Token: 0x04000A16 RID: 2582
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4000A16")]
		public XmlQualifiedName QnBlockDefault;

		// Token: 0x04000A17 RID: 2583
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x4000A17")]
		public XmlQualifiedName QnFixed;

		// Token: 0x04000A18 RID: 2584
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000A18")]
		public XmlQualifiedName QnAbstract;

		// Token: 0x04000A19 RID: 2585
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x4000A19")]
		public XmlQualifiedName QnBlock;

		// Token: 0x04000A1A RID: 2586
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4000A1A")]
		public XmlQualifiedName QnSubstitutionGroup;

		// Token: 0x04000A1B RID: 2587
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x4000A1B")]
		public XmlQualifiedName QnFinal;

		// Token: 0x04000A1C RID: 2588
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x4000A1C")]
		public XmlQualifiedName QnNillable;

		// Token: 0x04000A1D RID: 2589
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x4000A1D")]
		public XmlQualifiedName QnRef;

		// Token: 0x04000A1E RID: 2590
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x4000A1E")]
		public XmlQualifiedName QnBase;

		// Token: 0x04000A1F RID: 2591
		[FieldOffset(Offset = "0x14C")]
		[Token(Token = "0x4000A1F")]
		public XmlQualifiedName QnDerivedBy;

		// Token: 0x04000A20 RID: 2592
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x4000A20")]
		public XmlQualifiedName QnNamespace;

		// Token: 0x04000A21 RID: 2593
		[FieldOffset(Offset = "0x154")]
		[Token(Token = "0x4000A21")]
		public XmlQualifiedName QnProcessContents;

		// Token: 0x04000A22 RID: 2594
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x4000A22")]
		public XmlQualifiedName QnRefer;

		// Token: 0x04000A23 RID: 2595
		[FieldOffset(Offset = "0x15C")]
		[Token(Token = "0x4000A23")]
		public XmlQualifiedName QnPublic;

		// Token: 0x04000A24 RID: 2596
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x4000A24")]
		public XmlQualifiedName QnSystem;

		// Token: 0x04000A25 RID: 2597
		[FieldOffset(Offset = "0x164")]
		[Token(Token = "0x4000A25")]
		public XmlQualifiedName QnSchemaLocation;

		// Token: 0x04000A26 RID: 2598
		[FieldOffset(Offset = "0x168")]
		[Token(Token = "0x4000A26")]
		public XmlQualifiedName QnValue;

		// Token: 0x04000A27 RID: 2599
		[FieldOffset(Offset = "0x16C")]
		[Token(Token = "0x4000A27")]
		public XmlQualifiedName QnUse;

		// Token: 0x04000A28 RID: 2600
		[FieldOffset(Offset = "0x170")]
		[Token(Token = "0x4000A28")]
		public XmlQualifiedName QnForm;

		// Token: 0x04000A29 RID: 2601
		[FieldOffset(Offset = "0x174")]
		[Token(Token = "0x4000A29")]
		public XmlQualifiedName QnElementFormDefault;

		// Token: 0x04000A2A RID: 2602
		[FieldOffset(Offset = "0x178")]
		[Token(Token = "0x4000A2A")]
		public XmlQualifiedName QnAttributeFormDefault;

		// Token: 0x04000A2B RID: 2603
		[FieldOffset(Offset = "0x17C")]
		[Token(Token = "0x4000A2B")]
		public XmlQualifiedName QnItemType;

		// Token: 0x04000A2C RID: 2604
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x4000A2C")]
		public XmlQualifiedName QnMemberTypes;

		// Token: 0x04000A2D RID: 2605
		[FieldOffset(Offset = "0x184")]
		[Token(Token = "0x4000A2D")]
		public XmlQualifiedName QnXPath;

		// Token: 0x04000A2E RID: 2606
		[FieldOffset(Offset = "0x188")]
		[Token(Token = "0x4000A2E")]
		public XmlQualifiedName QnXsdSchema;

		// Token: 0x04000A2F RID: 2607
		[FieldOffset(Offset = "0x18C")]
		[Token(Token = "0x4000A2F")]
		public XmlQualifiedName QnXsdAnnotation;

		// Token: 0x04000A30 RID: 2608
		[FieldOffset(Offset = "0x190")]
		[Token(Token = "0x4000A30")]
		public XmlQualifiedName QnXsdInclude;

		// Token: 0x04000A31 RID: 2609
		[FieldOffset(Offset = "0x194")]
		[Token(Token = "0x4000A31")]
		public XmlQualifiedName QnXsdImport;

		// Token: 0x04000A32 RID: 2610
		[FieldOffset(Offset = "0x198")]
		[Token(Token = "0x4000A32")]
		public XmlQualifiedName QnXsdElement;

		// Token: 0x04000A33 RID: 2611
		[FieldOffset(Offset = "0x19C")]
		[Token(Token = "0x4000A33")]
		public XmlQualifiedName QnXsdAttribute;

		// Token: 0x04000A34 RID: 2612
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x4000A34")]
		public XmlQualifiedName QnXsdAttributeGroup;

		// Token: 0x04000A35 RID: 2613
		[FieldOffset(Offset = "0x1A4")]
		[Token(Token = "0x4000A35")]
		public XmlQualifiedName QnXsdAnyAttribute;

		// Token: 0x04000A36 RID: 2614
		[FieldOffset(Offset = "0x1A8")]
		[Token(Token = "0x4000A36")]
		public XmlQualifiedName QnXsdGroup;

		// Token: 0x04000A37 RID: 2615
		[FieldOffset(Offset = "0x1AC")]
		[Token(Token = "0x4000A37")]
		public XmlQualifiedName QnXsdAll;

		// Token: 0x04000A38 RID: 2616
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x4000A38")]
		public XmlQualifiedName QnXsdChoice;

		// Token: 0x04000A39 RID: 2617
		[FieldOffset(Offset = "0x1B4")]
		[Token(Token = "0x4000A39")]
		public XmlQualifiedName QnXsdSequence;

		// Token: 0x04000A3A RID: 2618
		[FieldOffset(Offset = "0x1B8")]
		[Token(Token = "0x4000A3A")]
		public XmlQualifiedName QnXsdAny;

		// Token: 0x04000A3B RID: 2619
		[FieldOffset(Offset = "0x1BC")]
		[Token(Token = "0x4000A3B")]
		public XmlQualifiedName QnXsdNotation;

		// Token: 0x04000A3C RID: 2620
		[FieldOffset(Offset = "0x1C0")]
		[Token(Token = "0x4000A3C")]
		public XmlQualifiedName QnXsdSimpleType;

		// Token: 0x04000A3D RID: 2621
		[FieldOffset(Offset = "0x1C4")]
		[Token(Token = "0x4000A3D")]
		public XmlQualifiedName QnXsdComplexType;

		// Token: 0x04000A3E RID: 2622
		[FieldOffset(Offset = "0x1C8")]
		[Token(Token = "0x4000A3E")]
		public XmlQualifiedName QnXsdUnique;

		// Token: 0x04000A3F RID: 2623
		[FieldOffset(Offset = "0x1CC")]
		[Token(Token = "0x4000A3F")]
		public XmlQualifiedName QnXsdKey;

		// Token: 0x04000A40 RID: 2624
		[FieldOffset(Offset = "0x1D0")]
		[Token(Token = "0x4000A40")]
		public XmlQualifiedName QnXsdKeyRef;

		// Token: 0x04000A41 RID: 2625
		[FieldOffset(Offset = "0x1D4")]
		[Token(Token = "0x4000A41")]
		public XmlQualifiedName QnXsdSelector;

		// Token: 0x04000A42 RID: 2626
		[FieldOffset(Offset = "0x1D8")]
		[Token(Token = "0x4000A42")]
		public XmlQualifiedName QnXsdField;

		// Token: 0x04000A43 RID: 2627
		[FieldOffset(Offset = "0x1DC")]
		[Token(Token = "0x4000A43")]
		public XmlQualifiedName QnXsdMinExclusive;

		// Token: 0x04000A44 RID: 2628
		[FieldOffset(Offset = "0x1E0")]
		[Token(Token = "0x4000A44")]
		public XmlQualifiedName QnXsdMinInclusive;

		// Token: 0x04000A45 RID: 2629
		[FieldOffset(Offset = "0x1E4")]
		[Token(Token = "0x4000A45")]
		public XmlQualifiedName QnXsdMaxInclusive;

		// Token: 0x04000A46 RID: 2630
		[FieldOffset(Offset = "0x1E8")]
		[Token(Token = "0x4000A46")]
		public XmlQualifiedName QnXsdMaxExclusive;

		// Token: 0x04000A47 RID: 2631
		[FieldOffset(Offset = "0x1EC")]
		[Token(Token = "0x4000A47")]
		public XmlQualifiedName QnXsdTotalDigits;

		// Token: 0x04000A48 RID: 2632
		[FieldOffset(Offset = "0x1F0")]
		[Token(Token = "0x4000A48")]
		public XmlQualifiedName QnXsdFractionDigits;

		// Token: 0x04000A49 RID: 2633
		[FieldOffset(Offset = "0x1F4")]
		[Token(Token = "0x4000A49")]
		public XmlQualifiedName QnXsdLength;

		// Token: 0x04000A4A RID: 2634
		[FieldOffset(Offset = "0x1F8")]
		[Token(Token = "0x4000A4A")]
		public XmlQualifiedName QnXsdMinLength;

		// Token: 0x04000A4B RID: 2635
		[FieldOffset(Offset = "0x1FC")]
		[Token(Token = "0x4000A4B")]
		public XmlQualifiedName QnXsdMaxLength;

		// Token: 0x04000A4C RID: 2636
		[FieldOffset(Offset = "0x200")]
		[Token(Token = "0x4000A4C")]
		public XmlQualifiedName QnXsdEnumeration;

		// Token: 0x04000A4D RID: 2637
		[FieldOffset(Offset = "0x204")]
		[Token(Token = "0x4000A4D")]
		public XmlQualifiedName QnXsdPattern;

		// Token: 0x04000A4E RID: 2638
		[FieldOffset(Offset = "0x208")]
		[Token(Token = "0x4000A4E")]
		public XmlQualifiedName QnXsdDocumentation;

		// Token: 0x04000A4F RID: 2639
		[FieldOffset(Offset = "0x20C")]
		[Token(Token = "0x4000A4F")]
		public XmlQualifiedName QnXsdAppinfo;

		// Token: 0x04000A50 RID: 2640
		[FieldOffset(Offset = "0x210")]
		[Token(Token = "0x4000A50")]
		public XmlQualifiedName QnSource;

		// Token: 0x04000A51 RID: 2641
		[FieldOffset(Offset = "0x214")]
		[Token(Token = "0x4000A51")]
		public XmlQualifiedName QnXsdComplexContent;

		// Token: 0x04000A52 RID: 2642
		[FieldOffset(Offset = "0x218")]
		[Token(Token = "0x4000A52")]
		public XmlQualifiedName QnXsdSimpleContent;

		// Token: 0x04000A53 RID: 2643
		[FieldOffset(Offset = "0x21C")]
		[Token(Token = "0x4000A53")]
		public XmlQualifiedName QnXsdRestriction;

		// Token: 0x04000A54 RID: 2644
		[FieldOffset(Offset = "0x220")]
		[Token(Token = "0x4000A54")]
		public XmlQualifiedName QnXsdExtension;

		// Token: 0x04000A55 RID: 2645
		[FieldOffset(Offset = "0x224")]
		[Token(Token = "0x4000A55")]
		public XmlQualifiedName QnXsdUnion;

		// Token: 0x04000A56 RID: 2646
		[FieldOffset(Offset = "0x228")]
		[Token(Token = "0x4000A56")]
		public XmlQualifiedName QnXsdList;

		// Token: 0x04000A57 RID: 2647
		[FieldOffset(Offset = "0x22C")]
		[Token(Token = "0x4000A57")]
		public XmlQualifiedName QnXsdWhiteSpace;

		// Token: 0x04000A58 RID: 2648
		[FieldOffset(Offset = "0x230")]
		[Token(Token = "0x4000A58")]
		public XmlQualifiedName QnXsdRedefine;

		// Token: 0x04000A59 RID: 2649
		[FieldOffset(Offset = "0x234")]
		[Token(Token = "0x4000A59")]
		public XmlQualifiedName QnXsdAnyType;

		// Token: 0x04000A5A RID: 2650
		[FieldOffset(Offset = "0x238")]
		[Token(Token = "0x4000A5A")]
		internal XmlQualifiedName[] TokenToQName;

		// Token: 0x020001F4 RID: 500
		[Token(Token = "0x20001F4")]
		public enum Token
		{
			// Token: 0x04000A5C RID: 2652
			[Token(Token = "0x4000A5C")]
			Empty,
			// Token: 0x04000A5D RID: 2653
			[Token(Token = "0x4000A5D")]
			SchemaName,
			// Token: 0x04000A5E RID: 2654
			[Token(Token = "0x4000A5E")]
			SchemaType,
			// Token: 0x04000A5F RID: 2655
			[Token(Token = "0x4000A5F")]
			SchemaMaxOccurs,
			// Token: 0x04000A60 RID: 2656
			[Token(Token = "0x4000A60")]
			SchemaMinOccurs,
			// Token: 0x04000A61 RID: 2657
			[Token(Token = "0x4000A61")]
			SchemaInfinite,
			// Token: 0x04000A62 RID: 2658
			[Token(Token = "0x4000A62")]
			SchemaModel,
			// Token: 0x04000A63 RID: 2659
			[Token(Token = "0x4000A63")]
			SchemaOpen,
			// Token: 0x04000A64 RID: 2660
			[Token(Token = "0x4000A64")]
			SchemaClosed,
			// Token: 0x04000A65 RID: 2661
			[Token(Token = "0x4000A65")]
			SchemaContent,
			// Token: 0x04000A66 RID: 2662
			[Token(Token = "0x4000A66")]
			SchemaMixed,
			// Token: 0x04000A67 RID: 2663
			[Token(Token = "0x4000A67")]
			SchemaEmpty,
			// Token: 0x04000A68 RID: 2664
			[Token(Token = "0x4000A68")]
			SchemaElementOnly,
			// Token: 0x04000A69 RID: 2665
			[Token(Token = "0x4000A69")]
			SchemaTextOnly,
			// Token: 0x04000A6A RID: 2666
			[Token(Token = "0x4000A6A")]
			SchemaOrder,
			// Token: 0x04000A6B RID: 2667
			[Token(Token = "0x4000A6B")]
			SchemaSeq,
			// Token: 0x04000A6C RID: 2668
			[Token(Token = "0x4000A6C")]
			SchemaOne,
			// Token: 0x04000A6D RID: 2669
			[Token(Token = "0x4000A6D")]
			SchemaMany,
			// Token: 0x04000A6E RID: 2670
			[Token(Token = "0x4000A6E")]
			SchemaRequired,
			// Token: 0x04000A6F RID: 2671
			[Token(Token = "0x4000A6F")]
			SchemaYes,
			// Token: 0x04000A70 RID: 2672
			[Token(Token = "0x4000A70")]
			SchemaNo,
			// Token: 0x04000A71 RID: 2673
			[Token(Token = "0x4000A71")]
			SchemaString,
			// Token: 0x04000A72 RID: 2674
			[Token(Token = "0x4000A72")]
			SchemaId,
			// Token: 0x04000A73 RID: 2675
			[Token(Token = "0x4000A73")]
			SchemaIdref,
			// Token: 0x04000A74 RID: 2676
			[Token(Token = "0x4000A74")]
			SchemaIdrefs,
			// Token: 0x04000A75 RID: 2677
			[Token(Token = "0x4000A75")]
			SchemaEntity,
			// Token: 0x04000A76 RID: 2678
			[Token(Token = "0x4000A76")]
			SchemaEntities,
			// Token: 0x04000A77 RID: 2679
			[Token(Token = "0x4000A77")]
			SchemaNmtoken,
			// Token: 0x04000A78 RID: 2680
			[Token(Token = "0x4000A78")]
			SchemaNmtokens,
			// Token: 0x04000A79 RID: 2681
			[Token(Token = "0x4000A79")]
			SchemaEnumeration,
			// Token: 0x04000A7A RID: 2682
			[Token(Token = "0x4000A7A")]
			SchemaDefault,
			// Token: 0x04000A7B RID: 2683
			[Token(Token = "0x4000A7B")]
			XdrRoot,
			// Token: 0x04000A7C RID: 2684
			[Token(Token = "0x4000A7C")]
			XdrElementType,
			// Token: 0x04000A7D RID: 2685
			[Token(Token = "0x4000A7D")]
			XdrElement,
			// Token: 0x04000A7E RID: 2686
			[Token(Token = "0x4000A7E")]
			XdrGroup,
			// Token: 0x04000A7F RID: 2687
			[Token(Token = "0x4000A7F")]
			XdrAttributeType,
			// Token: 0x04000A80 RID: 2688
			[Token(Token = "0x4000A80")]
			XdrAttribute,
			// Token: 0x04000A81 RID: 2689
			[Token(Token = "0x4000A81")]
			XdrDatatype,
			// Token: 0x04000A82 RID: 2690
			[Token(Token = "0x4000A82")]
			XdrDescription,
			// Token: 0x04000A83 RID: 2691
			[Token(Token = "0x4000A83")]
			XdrExtends,
			// Token: 0x04000A84 RID: 2692
			[Token(Token = "0x4000A84")]
			SchemaXdrRootAlias,
			// Token: 0x04000A85 RID: 2693
			[Token(Token = "0x4000A85")]
			SchemaDtType,
			// Token: 0x04000A86 RID: 2694
			[Token(Token = "0x4000A86")]
			SchemaDtValues,
			// Token: 0x04000A87 RID: 2695
			[Token(Token = "0x4000A87")]
			SchemaDtMaxLength,
			// Token: 0x04000A88 RID: 2696
			[Token(Token = "0x4000A88")]
			SchemaDtMinLength,
			// Token: 0x04000A89 RID: 2697
			[Token(Token = "0x4000A89")]
			SchemaDtMax,
			// Token: 0x04000A8A RID: 2698
			[Token(Token = "0x4000A8A")]
			SchemaDtMin,
			// Token: 0x04000A8B RID: 2699
			[Token(Token = "0x4000A8B")]
			SchemaDtMinExclusive,
			// Token: 0x04000A8C RID: 2700
			[Token(Token = "0x4000A8C")]
			SchemaDtMaxExclusive,
			// Token: 0x04000A8D RID: 2701
			[Token(Token = "0x4000A8D")]
			SchemaTargetNamespace,
			// Token: 0x04000A8E RID: 2702
			[Token(Token = "0x4000A8E")]
			SchemaVersion,
			// Token: 0x04000A8F RID: 2703
			[Token(Token = "0x4000A8F")]
			SchemaFinalDefault,
			// Token: 0x04000A90 RID: 2704
			[Token(Token = "0x4000A90")]
			SchemaBlockDefault,
			// Token: 0x04000A91 RID: 2705
			[Token(Token = "0x4000A91")]
			SchemaFixed,
			// Token: 0x04000A92 RID: 2706
			[Token(Token = "0x4000A92")]
			SchemaAbstract,
			// Token: 0x04000A93 RID: 2707
			[Token(Token = "0x4000A93")]
			SchemaBlock,
			// Token: 0x04000A94 RID: 2708
			[Token(Token = "0x4000A94")]
			SchemaSubstitutionGroup,
			// Token: 0x04000A95 RID: 2709
			[Token(Token = "0x4000A95")]
			SchemaFinal,
			// Token: 0x04000A96 RID: 2710
			[Token(Token = "0x4000A96")]
			SchemaNillable,
			// Token: 0x04000A97 RID: 2711
			[Token(Token = "0x4000A97")]
			SchemaRef,
			// Token: 0x04000A98 RID: 2712
			[Token(Token = "0x4000A98")]
			SchemaBase,
			// Token: 0x04000A99 RID: 2713
			[Token(Token = "0x4000A99")]
			SchemaDerivedBy,
			// Token: 0x04000A9A RID: 2714
			[Token(Token = "0x4000A9A")]
			SchemaNamespace,
			// Token: 0x04000A9B RID: 2715
			[Token(Token = "0x4000A9B")]
			SchemaProcessContents,
			// Token: 0x04000A9C RID: 2716
			[Token(Token = "0x4000A9C")]
			SchemaRefer,
			// Token: 0x04000A9D RID: 2717
			[Token(Token = "0x4000A9D")]
			SchemaPublic,
			// Token: 0x04000A9E RID: 2718
			[Token(Token = "0x4000A9E")]
			SchemaSystem,
			// Token: 0x04000A9F RID: 2719
			[Token(Token = "0x4000A9F")]
			SchemaSchemaLocation,
			// Token: 0x04000AA0 RID: 2720
			[Token(Token = "0x4000AA0")]
			SchemaValue,
			// Token: 0x04000AA1 RID: 2721
			[Token(Token = "0x4000AA1")]
			SchemaSource,
			// Token: 0x04000AA2 RID: 2722
			[Token(Token = "0x4000AA2")]
			SchemaAttributeFormDefault,
			// Token: 0x04000AA3 RID: 2723
			[Token(Token = "0x4000AA3")]
			SchemaElementFormDefault,
			// Token: 0x04000AA4 RID: 2724
			[Token(Token = "0x4000AA4")]
			SchemaUse,
			// Token: 0x04000AA5 RID: 2725
			[Token(Token = "0x4000AA5")]
			SchemaForm,
			// Token: 0x04000AA6 RID: 2726
			[Token(Token = "0x4000AA6")]
			XsdSchema,
			// Token: 0x04000AA7 RID: 2727
			[Token(Token = "0x4000AA7")]
			XsdAnnotation,
			// Token: 0x04000AA8 RID: 2728
			[Token(Token = "0x4000AA8")]
			XsdInclude,
			// Token: 0x04000AA9 RID: 2729
			[Token(Token = "0x4000AA9")]
			XsdImport,
			// Token: 0x04000AAA RID: 2730
			[Token(Token = "0x4000AAA")]
			XsdElement,
			// Token: 0x04000AAB RID: 2731
			[Token(Token = "0x4000AAB")]
			XsdAttribute,
			// Token: 0x04000AAC RID: 2732
			[Token(Token = "0x4000AAC")]
			xsdAttributeGroup,
			// Token: 0x04000AAD RID: 2733
			[Token(Token = "0x4000AAD")]
			XsdAnyAttribute,
			// Token: 0x04000AAE RID: 2734
			[Token(Token = "0x4000AAE")]
			XsdGroup,
			// Token: 0x04000AAF RID: 2735
			[Token(Token = "0x4000AAF")]
			XsdAll,
			// Token: 0x04000AB0 RID: 2736
			[Token(Token = "0x4000AB0")]
			XsdChoice,
			// Token: 0x04000AB1 RID: 2737
			[Token(Token = "0x4000AB1")]
			XsdSequence,
			// Token: 0x04000AB2 RID: 2738
			[Token(Token = "0x4000AB2")]
			XsdAny,
			// Token: 0x04000AB3 RID: 2739
			[Token(Token = "0x4000AB3")]
			XsdNotation,
			// Token: 0x04000AB4 RID: 2740
			[Token(Token = "0x4000AB4")]
			XsdSimpleType,
			// Token: 0x04000AB5 RID: 2741
			[Token(Token = "0x4000AB5")]
			XsdComplexType,
			// Token: 0x04000AB6 RID: 2742
			[Token(Token = "0x4000AB6")]
			XsdUnique,
			// Token: 0x04000AB7 RID: 2743
			[Token(Token = "0x4000AB7")]
			XsdKey,
			// Token: 0x04000AB8 RID: 2744
			[Token(Token = "0x4000AB8")]
			XsdKeyref,
			// Token: 0x04000AB9 RID: 2745
			[Token(Token = "0x4000AB9")]
			XsdSelector,
			// Token: 0x04000ABA RID: 2746
			[Token(Token = "0x4000ABA")]
			XsdField,
			// Token: 0x04000ABB RID: 2747
			[Token(Token = "0x4000ABB")]
			XsdMinExclusive,
			// Token: 0x04000ABC RID: 2748
			[Token(Token = "0x4000ABC")]
			XsdMinInclusive,
			// Token: 0x04000ABD RID: 2749
			[Token(Token = "0x4000ABD")]
			XsdMaxExclusive,
			// Token: 0x04000ABE RID: 2750
			[Token(Token = "0x4000ABE")]
			XsdMaxInclusive,
			// Token: 0x04000ABF RID: 2751
			[Token(Token = "0x4000ABF")]
			XsdTotalDigits,
			// Token: 0x04000AC0 RID: 2752
			[Token(Token = "0x4000AC0")]
			XsdFractionDigits,
			// Token: 0x04000AC1 RID: 2753
			[Token(Token = "0x4000AC1")]
			XsdLength,
			// Token: 0x04000AC2 RID: 2754
			[Token(Token = "0x4000AC2")]
			XsdMinLength,
			// Token: 0x04000AC3 RID: 2755
			[Token(Token = "0x4000AC3")]
			XsdMaxLength,
			// Token: 0x04000AC4 RID: 2756
			[Token(Token = "0x4000AC4")]
			XsdEnumeration,
			// Token: 0x04000AC5 RID: 2757
			[Token(Token = "0x4000AC5")]
			XsdPattern,
			// Token: 0x04000AC6 RID: 2758
			[Token(Token = "0x4000AC6")]
			XsdDocumentation,
			// Token: 0x04000AC7 RID: 2759
			[Token(Token = "0x4000AC7")]
			XsdAppInfo,
			// Token: 0x04000AC8 RID: 2760
			[Token(Token = "0x4000AC8")]
			XsdComplexContent,
			// Token: 0x04000AC9 RID: 2761
			[Token(Token = "0x4000AC9")]
			XsdComplexContentExtension,
			// Token: 0x04000ACA RID: 2762
			[Token(Token = "0x4000ACA")]
			XsdComplexContentRestriction,
			// Token: 0x04000ACB RID: 2763
			[Token(Token = "0x4000ACB")]
			XsdSimpleContent,
			// Token: 0x04000ACC RID: 2764
			[Token(Token = "0x4000ACC")]
			XsdSimpleContentExtension,
			// Token: 0x04000ACD RID: 2765
			[Token(Token = "0x4000ACD")]
			XsdSimpleContentRestriction,
			// Token: 0x04000ACE RID: 2766
			[Token(Token = "0x4000ACE")]
			XsdSimpleTypeList,
			// Token: 0x04000ACF RID: 2767
			[Token(Token = "0x4000ACF")]
			XsdSimpleTypeRestriction,
			// Token: 0x04000AD0 RID: 2768
			[Token(Token = "0x4000AD0")]
			XsdSimpleTypeUnion,
			// Token: 0x04000AD1 RID: 2769
			[Token(Token = "0x4000AD1")]
			XsdWhitespace,
			// Token: 0x04000AD2 RID: 2770
			[Token(Token = "0x4000AD2")]
			XsdRedefine,
			// Token: 0x04000AD3 RID: 2771
			[Token(Token = "0x4000AD3")]
			SchemaItemType,
			// Token: 0x04000AD4 RID: 2772
			[Token(Token = "0x4000AD4")]
			SchemaMemberTypes,
			// Token: 0x04000AD5 RID: 2773
			[Token(Token = "0x4000AD5")]
			SchemaXPath,
			// Token: 0x04000AD6 RID: 2774
			[Token(Token = "0x4000AD6")]
			XmlLang
		}
	}
}
