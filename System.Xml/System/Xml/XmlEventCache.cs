using System;
using System.Collections.Generic;
using System.Xml.Xsl.Runtime;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x02000064 RID: 100
	[Token(Token = "0x2000064")]
	internal sealed class XmlEventCache : XmlRawWriter
	{
		// Token: 0x0600036A RID: 874 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x5B5BC0", Offset = "0x5B4FC0", VA = "0x105B5BC0")]
		public XmlEventCache(string baseUri, bool hasRootNode)
		{
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x5B4980", Offset = "0x5B3D80", VA = "0x105B4980")]
		public void EndEvents()
		{
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x5B49D0", Offset = "0x5B3DD0", VA = "0x105B49D0")]
		public void EventsToWriter(XmlWriter writer)
		{
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x5B55F0", Offset = "0x5B49F0", VA = "0x105B55F0", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036E")]
		[Address(RVA = "0x5B5930", Offset = "0x5B4D30", VA = "0x105B5930", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036F")]
		[Address(RVA = "0x5B58D0", Offset = "0x5B4CD0", VA = "0x105B58D0", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000370")]
		[Address(RVA = "0x5B5650", Offset = "0x5B4A50", VA = "0x105B5650", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000371")]
		[Address(RVA = "0x5B54D0", Offset = "0x5B48D0", VA = "0x105B54D0", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x5B55A0", Offset = "0x5B49A0", VA = "0x105B55A0", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000373")]
		[Address(RVA = "0x5B5830", Offset = "0x5B4C30", VA = "0x105B5830", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000374")]
		[Address(RVA = "0x5B5AA0", Offset = "0x5B4EA0", VA = "0x105B5AA0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x5B5990", Offset = "0x5B4D90", VA = "0x105B5990", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000376")]
		[Address(RVA = "0x1F11D0", Offset = "0x1F05D0", VA = "0x101F11D0", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000377")]
		[Address(RVA = "0x3847E0", Offset = "0x383BE0", VA = "0x103847E0", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000378")]
		[Address(RVA = "0x5B5880", Offset = "0x5B4C80", VA = "0x105B5880", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000379")]
		[Address(RVA = "0x5B5730", Offset = "0x5B4B30", VA = "0x105B5730", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037A")]
		[Address(RVA = "0x5B5520", Offset = "0x5B4920", VA = "0x105B5520", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037B")]
		[Address(RVA = "0x5B59F0", Offset = "0x5B4DF0", VA = "0x105B59F0", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037C")]
		[Address(RVA = "0x5B5370", Offset = "0x5B4770", VA = "0x105B5370", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x5B5420", Offset = "0x5B4820", VA = "0x105B5420", Slot = "26")]
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x5B4850", Offset = "0x5B3C50", VA = "0x105B4850", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x5B5140", Offset = "0x5B4540", VA = "0x105B5140", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x1F1130", Offset = "0x1F0530", VA = "0x101F1130", Slot = "31")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x5B4890", Offset = "0x5B3C90", VA = "0x105B4890", Slot = "34")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x5B5B40", Offset = "0x5B4F40", VA = "0x105B5B40", Slot = "36")]
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x5B5AF0", Offset = "0x5B4EF0", VA = "0x105B5AF0", Slot = "37")]
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000384")]
		[Address(RVA = "0x5B52B0", Offset = "0x5B46B0", VA = "0x105B52B0", Slot = "38")]
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000385")]
		[Address(RVA = "0x5B56D0", Offset = "0x5B4AD0", VA = "0x105B56D0", Slot = "40")]
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000386")]
		[Address(RVA = "0x5B5780", Offset = "0x5B4B80", VA = "0x105B5780", Slot = "41")]
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000387")]
		[Address(RVA = "0x5B57E0", Offset = "0x5B4BE0", VA = "0x105B57E0", Slot = "42")]
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x5B5690", Offset = "0x5B4A90", VA = "0x105B5690", Slot = "46")]
		internal override void WriteEndBase64()
		{
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x5B4770", Offset = "0x5B3B70", VA = "0x105B4770")]
		private void AddEvent(XmlEventCache.XmlEventType eventType)
		{
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x5B4800", Offset = "0x5B3C00", VA = "0x105B4800")]
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1)
		{
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x5B47B0", Offset = "0x5B3BB0", VA = "0x105B47B0")]
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2)
		{
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x5B46B0", Offset = "0x5B3AB0", VA = "0x105B46B0")]
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3)
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x5B4710", Offset = "0x5B3B10", VA = "0x105B4710")]
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o)
		{
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x5B4660", Offset = "0x5B3A60", VA = "0x105B4660")]
		private void AddEvent(XmlEventCache.XmlEventType eventType, object o)
		{
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00003408 File Offset: 0x00001608
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x5B5180", Offset = "0x5B4580", VA = "0x105B5180")]
		private int NewEvent()
		{
			return 0;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x5B52F0", Offset = "0x5B46F0", VA = "0x105B52F0")]
		private static byte[] ToBytes(byte[] buffer, int index, int count)
		{
			return null;
		}

		// Token: 0x04000233 RID: 563
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000233")]
		private List<XmlEventCache.XmlEvent[]> pages;

		// Token: 0x04000234 RID: 564
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000234")]
		private XmlEventCache.XmlEvent[] pageCurr;

		// Token: 0x04000235 RID: 565
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000235")]
		private int pageSize;

		// Token: 0x04000236 RID: 566
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000236")]
		private bool hasRootNode;

		// Token: 0x04000237 RID: 567
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000237")]
		private StringConcat singleText;

		// Token: 0x04000238 RID: 568
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000238")]
		private string baseUri;

		// Token: 0x02000065 RID: 101
		[Token(Token = "0x2000065")]
		private enum XmlEventType
		{
			// Token: 0x0400023A RID: 570
			[Token(Token = "0x400023A")]
			Unknown,
			// Token: 0x0400023B RID: 571
			[Token(Token = "0x400023B")]
			DocType,
			// Token: 0x0400023C RID: 572
			[Token(Token = "0x400023C")]
			StartElem,
			// Token: 0x0400023D RID: 573
			[Token(Token = "0x400023D")]
			StartAttr,
			// Token: 0x0400023E RID: 574
			[Token(Token = "0x400023E")]
			EndAttr,
			// Token: 0x0400023F RID: 575
			[Token(Token = "0x400023F")]
			CData,
			// Token: 0x04000240 RID: 576
			[Token(Token = "0x4000240")]
			Comment,
			// Token: 0x04000241 RID: 577
			[Token(Token = "0x4000241")]
			PI,
			// Token: 0x04000242 RID: 578
			[Token(Token = "0x4000242")]
			Whitespace,
			// Token: 0x04000243 RID: 579
			[Token(Token = "0x4000243")]
			String,
			// Token: 0x04000244 RID: 580
			[Token(Token = "0x4000244")]
			Raw,
			// Token: 0x04000245 RID: 581
			[Token(Token = "0x4000245")]
			EntRef,
			// Token: 0x04000246 RID: 582
			[Token(Token = "0x4000246")]
			CharEnt,
			// Token: 0x04000247 RID: 583
			[Token(Token = "0x4000247")]
			SurrCharEnt,
			// Token: 0x04000248 RID: 584
			[Token(Token = "0x4000248")]
			Base64,
			// Token: 0x04000249 RID: 585
			[Token(Token = "0x4000249")]
			BinHex,
			// Token: 0x0400024A RID: 586
			[Token(Token = "0x400024A")]
			XmlDecl1,
			// Token: 0x0400024B RID: 587
			[Token(Token = "0x400024B")]
			XmlDecl2,
			// Token: 0x0400024C RID: 588
			[Token(Token = "0x400024C")]
			StartContent,
			// Token: 0x0400024D RID: 589
			[Token(Token = "0x400024D")]
			EndElem,
			// Token: 0x0400024E RID: 590
			[Token(Token = "0x400024E")]
			FullEndElem,
			// Token: 0x0400024F RID: 591
			[Token(Token = "0x400024F")]
			Nmsp,
			// Token: 0x04000250 RID: 592
			[Token(Token = "0x4000250")]
			EndBase64,
			// Token: 0x04000251 RID: 593
			[Token(Token = "0x4000251")]
			Close,
			// Token: 0x04000252 RID: 594
			[Token(Token = "0x4000252")]
			Flush,
			// Token: 0x04000253 RID: 595
			[Token(Token = "0x4000253")]
			Dispose
		}

		// Token: 0x02000066 RID: 102
		[Token(Token = "0x2000066")]
		private struct XmlEvent
		{
			// Token: 0x06000391 RID: 913 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000391")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			public void InitEvent(XmlEventCache.XmlEventType eventType)
			{
			}

			// Token: 0x06000392 RID: 914 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000392")]
			[Address(RVA = "0x1D0760", Offset = "0x1CFB60", VA = "0x101D0760")]
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1)
			{
			}

			// Token: 0x06000393 RID: 915 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000393")]
			[Address(RVA = "0x1ECBE0", Offset = "0x1EBFE0", VA = "0x101ECBE0")]
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2)
			{
			}

			// Token: 0x06000394 RID: 916 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000394")]
			[Address(RVA = "0x5AC2D0", Offset = "0x5AB6D0", VA = "0x105AC2D0")]
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3)
			{
			}

			// Token: 0x06000395 RID: 917 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000395")]
			[Address(RVA = "0x5B5BF0", Offset = "0x5B4FF0", VA = "0x105B5BF0")]
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o)
			{
			}

			// Token: 0x06000396 RID: 918 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000396")]
			[Address(RVA = "0x5B5C20", Offset = "0x5B5020", VA = "0x105B5C20")]
			public void InitEvent(XmlEventCache.XmlEventType eventType, object o)
			{
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x06000397 RID: 919 RVA: 0x00003420 File Offset: 0x00001620
			[Token(Token = "0x170000C6")]
			public XmlEventCache.XmlEventType EventType
			{
				[Token(Token = "0x6000397")]
				[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
				get
				{
					return XmlEventCache.XmlEventType.Unknown;
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000398 RID: 920 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000C7")]
			public string String1
			{
				[Token(Token = "0x6000398")]
				[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000399 RID: 921 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000C8")]
			public string String2
			{
				[Token(Token = "0x6000399")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x0600039A RID: 922 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000C9")]
			public string String3
			{
				[Token(Token = "0x600039A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x0600039B RID: 923 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170000CA")]
			public object Object
			{
				[Token(Token = "0x600039B")]
				[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
				get
				{
					return null;
				}
			}

			// Token: 0x04000254 RID: 596
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000254")]
			private XmlEventCache.XmlEventType eventType;

			// Token: 0x04000255 RID: 597
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000255")]
			private string s1;

			// Token: 0x04000256 RID: 598
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000256")]
			private string s2;

			// Token: 0x04000257 RID: 599
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000257")]
			private string s3;

			// Token: 0x04000258 RID: 600
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000258")]
			private object o;
		}
	}
}
