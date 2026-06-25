using System;
using System.Collections.Generic;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200008B RID: 139
	[Token(Token = "0x200008B")]
	internal class XmlWellFormedWriter : XmlWriter
	{
		// Token: 0x060006C1 RID: 1729 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C1")]
		[Address(RVA = "0x688250", Offset = "0x687650", VA = "0x10688250")]
		internal XmlWellFormedWriter(XmlWriter writer, XmlWriterSettings settings)
		{
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00004800 File Offset: 0x00002A00
		[Token(Token = "0x170001AF")]
		public override WriteState WriteState
		{
			[Token(Token = "0x60006C2")]
			[Address(RVA = "0x688600", Offset = "0x687A00", VA = "0x10688600", Slot = "27")]
			get
			{
				return WriteState.Start;
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C3")]
		[Address(RVA = "0x686D00", Offset = "0x686100", VA = "0x10686D00", Slot = "5")]
		public override void WriteStartDocument()
		{
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C4")]
		[Address(RVA = "0x686D20", Offset = "0x686120", VA = "0x10686D20", Slot = "6")]
		public override void WriteStartDocument(bool standalone)
		{
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C5")]
		[Address(RVA = "0x685990", Offset = "0x684D90", VA = "0x10685990", Slot = "7")]
		public override void WriteEndDocument()
		{
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C6")]
		[Address(RVA = "0x6850E0", Offset = "0x6844E0", VA = "0x106850E0", Slot = "8")]
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C7")]
		[Address(RVA = "0x686D60", Offset = "0x686160", VA = "0x10686D60", Slot = "9")]
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C8")]
		[Address(RVA = "0x685AF0", Offset = "0x684EF0", VA = "0x10685AF0", Slot = "10")]
		public override void WriteEndElement()
		{
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006C9")]
		[Address(RVA = "0x685E70", Offset = "0x685270", VA = "0x10685E70", Slot = "11")]
		public override void WriteFullEndElement()
		{
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CA")]
		[Address(RVA = "0x686660", Offset = "0x685A60", VA = "0x10686660", Slot = "12")]
		public override void WriteStartAttribute(string prefix, string localName, string namespaceName)
		{
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CB")]
		[Address(RVA = "0x685400", Offset = "0x684800", VA = "0x10685400", Slot = "13")]
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CC")]
		[Address(RVA = "0x684A40", Offset = "0x683E40", VA = "0x10684A40", Slot = "14")]
		public override void WriteCData(string text)
		{
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CD")]
		[Address(RVA = "0x684FD0", Offset = "0x6843D0", VA = "0x10684FD0", Slot = "15")]
		public override void WriteComment(string text)
		{
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CE")]
		[Address(RVA = "0x686070", Offset = "0x685470", VA = "0x10686070", Slot = "16")]
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006CF")]
		[Address(RVA = "0x685CF0", Offset = "0x6850F0", VA = "0x10685CF0", Slot = "17")]
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D0")]
		[Address(RVA = "0x684B50", Offset = "0x683F50", VA = "0x10684B50", Slot = "18")]
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D1")]
		[Address(RVA = "0x6871E0", Offset = "0x6865E0", VA = "0x106871E0", Slot = "21")]
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D2")]
		[Address(RVA = "0x6875D0", Offset = "0x6869D0", VA = "0x106875D0", Slot = "19")]
		public override void WriteWhitespace(string ws)
		{
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D3")]
		[Address(RVA = "0x687040", Offset = "0x686440", VA = "0x10687040", Slot = "20")]
		public override void WriteString(string text)
		{
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D4")]
		[Address(RVA = "0x684D70", Offset = "0x684170", VA = "0x10684D70", Slot = "22")]
		public override void WriteChars(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D5")]
		[Address(RVA = "0x686280", Offset = "0x685680", VA = "0x10686280", Slot = "23")]
		public override void WriteRaw(char[] buffer, int index, int count)
		{
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D6")]
		[Address(RVA = "0x6864E0", Offset = "0x6858E0", VA = "0x106864E0", Slot = "24")]
		public override void WriteRaw(string data)
		{
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D7")]
		[Address(RVA = "0x684790", Offset = "0x683B90", VA = "0x10684790", Slot = "25")]
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D8")]
		[Address(RVA = "0x682FF0", Offset = "0x6823F0", VA = "0x10682FF0", Slot = "28")]
		public override void Close()
		{
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006D9")]
		[Address(RVA = "0x683300", Offset = "0x682700", VA = "0x10683300", Slot = "29")]
		public override void Flush()
		{
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006DA")]
		[Address(RVA = "0x683900", Offset = "0x682D00", VA = "0x10683900", Slot = "30")]
		public override string LookupPrefix(string ns)
		{
			return null;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006DB")]
		[Address(RVA = "0x687440", Offset = "0x686840", VA = "0x10687440", Slot = "31")]
		public override void WriteValue(string value)
		{
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006DC")]
		[Address(RVA = "0x684920", Offset = "0x683D20", VA = "0x10684920", Slot = "26")]
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001B0")]
		internal XmlRawWriter RawWriter
		{
			[Token(Token = "0x60006DD")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00004818 File Offset: 0x00002A18
		[Token(Token = "0x170001B1")]
		private bool SaveAttrValue
		{
			[Token(Token = "0x60006DE")]
			[Address(RVA = "0x6885F0", Offset = "0x6879F0", VA = "0x106885F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00004830 File Offset: 0x00002A30
		[Token(Token = "0x170001B2")]
		private bool InBase64
		{
			[Token(Token = "0x60006DF")]
			[Address(RVA = "0x6885C0", Offset = "0x6879C0", VA = "0x106885C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E0")]
		[Address(RVA = "0x6843A0", Offset = "0x6837A0", VA = "0x106843A0")]
		private void SetSpecialAttribute(XmlWellFormedWriter.SpecialAttribute special)
		{
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E1")]
		[Address(RVA = "0x686B50", Offset = "0x685F50", VA = "0x10686B50")]
		private void WriteStartDocumentImpl(XmlStandalone standalone)
		{
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E2")]
		[Address(RVA = "0x6845E0", Offset = "0x6839E0", VA = "0x106845E0")]
		private void StartFragment()
		{
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E3")]
		[Address(RVA = "0x684000", Offset = "0x683400", VA = "0x10684000")]
		private void PushNamespaceImplicit(string prefix, string ns)
		{
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00004848 File Offset: 0x00002A48
		[Token(Token = "0x60006E4")]
		[Address(RVA = "0x683B70", Offset = "0x682F70", VA = "0x10683B70")]
		private bool PushNamespaceExplicit(string prefix, string ns)
		{
			return default(bool);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E5")]
		[Address(RVA = "0x682850", Offset = "0x681C50", VA = "0x10682850")]
		private void AddNamespace(string prefix, string ns, XmlWellFormedWriter.NamespaceKind kind)
		{
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E6")]
		[Address(RVA = "0x682A80", Offset = "0x681E80", VA = "0x10682A80")]
		private void AddToNamespaceHashtable(int namespaceIndex)
		{
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x60006E7")]
		[Address(RVA = "0x683780", Offset = "0x682B80", VA = "0x10683780")]
		private int LookupNamespaceIndex(string prefix)
		{
			return 0;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006E8")]
		[Address(RVA = "0x683AB0", Offset = "0x682EB0", VA = "0x10683AB0")]
		private void PopNamespaces(int indexFrom, int indexTo)
		{
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006E9")]
		[Address(RVA = "0x683250", Offset = "0x682650", VA = "0x10683250")]
		private static XmlException DupAttrException(string prefix, string localName)
		{
			return null;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006EA")]
		[Address(RVA = "0x682B40", Offset = "0x681F40", VA = "0x10682B40")]
		private void AdvanceState(XmlWellFormedWriter.Token token)
		{
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006EB")]
		[Address(RVA = "0x684450", Offset = "0x683850", VA = "0x10684450")]
		private void StartElementContent()
		{
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EC")]
		[Address(RVA = "0x6834E0", Offset = "0x6828E0", VA = "0x106834E0")]
		private static string GetStateName(XmlWellFormedWriter.State state)
		{
			return null;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x683850", Offset = "0x682C50", VA = "0x10683850")]
		internal string LookupNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EE")]
		[Address(RVA = "0x6836F0", Offset = "0x682AF0", VA = "0x106836F0")]
		private string LookupLocalNamespace(string prefix)
		{
			return null;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006EF")]
		[Address(RVA = "0x6833F0", Offset = "0x6827F0", VA = "0x106833F0")]
		private string GeneratePrefix()
		{
			return null;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F0")]
		[Address(RVA = "0x682EF0", Offset = "0x6822F0", VA = "0x10682EF0")]
		private void CheckNCName(string ncname)
		{
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60006F1")]
		[Address(RVA = "0x683560", Offset = "0x682960", VA = "0x10683560")]
		private static Exception InvalidCharsException(string name, int badCharIndex)
		{
			return null;
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F2")]
		[Address(RVA = "0x6845F0", Offset = "0x6839F0", VA = "0x106845F0")]
		private void ThrowInvalidStateTransition(XmlWellFormedWriter.Token token, XmlWellFormedWriter.State currentState)
		{
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x170001B3")]
		private bool IsClosedOrErrorState
		{
			[Token(Token = "0x60006F3")]
			[Address(RVA = "0x6885E0", Offset = "0x6879E0", VA = "0x106885E0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F4")]
		[Address(RVA = "0x6825C0", Offset = "0x6819C0", VA = "0x106825C0")]
		private void AddAttribute(string prefix, string localName, string namespaceName)
		{
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60006F5")]
		[Address(RVA = "0x682960", Offset = "0x681D60", VA = "0x10682960")]
		private void AddToAttrHashTable(int attributeIndex)
		{
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60006F6")]
		[Address(RVA = "0x6877C0", Offset = "0x686BC0", VA = "0x106877C0")]
		static XmlWellFormedWriter()
		{
		}

		// Token: 0x040003D5 RID: 981
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003D5")]
		private XmlWriter writer;

		// Token: 0x040003D6 RID: 982
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003D6")]
		private XmlRawWriter rawWriter;

		// Token: 0x040003D7 RID: 983
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40003D7")]
		private IXmlNamespaceResolver predefinedNamespaces;

		// Token: 0x040003D8 RID: 984
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003D8")]
		private XmlWellFormedWriter.Namespace[] nsStack;

		// Token: 0x040003D9 RID: 985
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40003D9")]
		private int nsTop;

		// Token: 0x040003DA RID: 986
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003DA")]
		private Dictionary<string, int> nsHashtable;

		// Token: 0x040003DB RID: 987
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40003DB")]
		private bool useNsHashtable;

		// Token: 0x040003DC RID: 988
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40003DC")]
		private XmlWellFormedWriter.ElementScope[] elemScopeStack;

		// Token: 0x040003DD RID: 989
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40003DD")]
		private int elemTop;

		// Token: 0x040003DE RID: 990
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40003DE")]
		private XmlWellFormedWriter.AttrName[] attrStack;

		// Token: 0x040003DF RID: 991
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40003DF")]
		private int attrCount;

		// Token: 0x040003E0 RID: 992
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40003E0")]
		private Dictionary<string, int> attrHashTable;

		// Token: 0x040003E1 RID: 993
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40003E1")]
		private XmlWellFormedWriter.SpecialAttribute specAttr;

		// Token: 0x040003E2 RID: 994
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40003E2")]
		private XmlWellFormedWriter.AttributeValueCache attrValueCache;

		// Token: 0x040003E3 RID: 995
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40003E3")]
		private string curDeclPrefix;

		// Token: 0x040003E4 RID: 996
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40003E4")]
		private XmlWellFormedWriter.State[] stateTable;

		// Token: 0x040003E5 RID: 997
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40003E5")]
		private XmlWellFormedWriter.State currentState;

		// Token: 0x040003E6 RID: 998
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40003E6")]
		private bool checkCharacters;

		// Token: 0x040003E7 RID: 999
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x40003E7")]
		private bool omitDuplNamespaces;

		// Token: 0x040003E8 RID: 1000
		[FieldOffset(Offset = "0x52")]
		[Token(Token = "0x40003E8")]
		private bool writeEndDocumentOnClose;

		// Token: 0x040003E9 RID: 1001
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40003E9")]
		private ConformanceLevel conformanceLevel;

		// Token: 0x040003EA RID: 1002
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40003EA")]
		private bool dtdWritten;

		// Token: 0x040003EB RID: 1003
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x40003EB")]
		private bool xmlDeclFollows;

		// Token: 0x040003EC RID: 1004
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40003EC")]
		private XmlCharType xmlCharType;

		// Token: 0x040003ED RID: 1005
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40003ED")]
		private SecureStringHasher hasher;

		// Token: 0x040003EE RID: 1006
		[Token(Token = "0x40003EE")]
		internal static readonly string[] stateName;

		// Token: 0x040003EF RID: 1007
		[Token(Token = "0x40003EF")]
		internal static readonly string[] tokenName;

		// Token: 0x040003F0 RID: 1008
		[Token(Token = "0x40003F0")]
		private static WriteState[] state2WriteState;

		// Token: 0x040003F1 RID: 1009
		[Token(Token = "0x40003F1")]
		private static readonly XmlWellFormedWriter.State[] StateTableDocument;

		// Token: 0x040003F2 RID: 1010
		[Token(Token = "0x40003F2")]
		private static readonly XmlWellFormedWriter.State[] StateTableAuto;

		// Token: 0x0200008C RID: 140
		[Token(Token = "0x200008C")]
		private enum State
		{
			// Token: 0x040003F4 RID: 1012
			[Token(Token = "0x40003F4")]
			Start,
			// Token: 0x040003F5 RID: 1013
			[Token(Token = "0x40003F5")]
			TopLevel,
			// Token: 0x040003F6 RID: 1014
			[Token(Token = "0x40003F6")]
			Document,
			// Token: 0x040003F7 RID: 1015
			[Token(Token = "0x40003F7")]
			Element,
			// Token: 0x040003F8 RID: 1016
			[Token(Token = "0x40003F8")]
			Content,
			// Token: 0x040003F9 RID: 1017
			[Token(Token = "0x40003F9")]
			B64Content,
			// Token: 0x040003FA RID: 1018
			[Token(Token = "0x40003FA")]
			B64Attribute,
			// Token: 0x040003FB RID: 1019
			[Token(Token = "0x40003FB")]
			AfterRootEle,
			// Token: 0x040003FC RID: 1020
			[Token(Token = "0x40003FC")]
			Attribute,
			// Token: 0x040003FD RID: 1021
			[Token(Token = "0x40003FD")]
			SpecialAttr,
			// Token: 0x040003FE RID: 1022
			[Token(Token = "0x40003FE")]
			EndDocument,
			// Token: 0x040003FF RID: 1023
			[Token(Token = "0x40003FF")]
			RootLevelAttr,
			// Token: 0x04000400 RID: 1024
			[Token(Token = "0x4000400")]
			RootLevelSpecAttr,
			// Token: 0x04000401 RID: 1025
			[Token(Token = "0x4000401")]
			RootLevelB64Attr,
			// Token: 0x04000402 RID: 1026
			[Token(Token = "0x4000402")]
			AfterRootLevelAttr,
			// Token: 0x04000403 RID: 1027
			[Token(Token = "0x4000403")]
			Closed,
			// Token: 0x04000404 RID: 1028
			[Token(Token = "0x4000404")]
			Error,
			// Token: 0x04000405 RID: 1029
			[Token(Token = "0x4000405")]
			StartContent = 101,
			// Token: 0x04000406 RID: 1030
			[Token(Token = "0x4000406")]
			StartContentEle,
			// Token: 0x04000407 RID: 1031
			[Token(Token = "0x4000407")]
			StartContentB64,
			// Token: 0x04000408 RID: 1032
			[Token(Token = "0x4000408")]
			StartDoc,
			// Token: 0x04000409 RID: 1033
			[Token(Token = "0x4000409")]
			StartDocEle = 106,
			// Token: 0x0400040A RID: 1034
			[Token(Token = "0x400040A")]
			EndAttrSEle,
			// Token: 0x0400040B RID: 1035
			[Token(Token = "0x400040B")]
			EndAttrEEle,
			// Token: 0x0400040C RID: 1036
			[Token(Token = "0x400040C")]
			EndAttrSCont,
			// Token: 0x0400040D RID: 1037
			[Token(Token = "0x400040D")]
			EndAttrSAttr = 111,
			// Token: 0x0400040E RID: 1038
			[Token(Token = "0x400040E")]
			PostB64Cont,
			// Token: 0x0400040F RID: 1039
			[Token(Token = "0x400040F")]
			PostB64Attr,
			// Token: 0x04000410 RID: 1040
			[Token(Token = "0x4000410")]
			PostB64RootAttr,
			// Token: 0x04000411 RID: 1041
			[Token(Token = "0x4000411")]
			StartFragEle,
			// Token: 0x04000412 RID: 1042
			[Token(Token = "0x4000412")]
			StartFragCont,
			// Token: 0x04000413 RID: 1043
			[Token(Token = "0x4000413")]
			StartFragB64,
			// Token: 0x04000414 RID: 1044
			[Token(Token = "0x4000414")]
			StartRootLevelAttr
		}

		// Token: 0x0200008D RID: 141
		[Token(Token = "0x200008D")]
		private enum Token
		{
			// Token: 0x04000416 RID: 1046
			[Token(Token = "0x4000416")]
			StartDocument,
			// Token: 0x04000417 RID: 1047
			[Token(Token = "0x4000417")]
			EndDocument,
			// Token: 0x04000418 RID: 1048
			[Token(Token = "0x4000418")]
			PI,
			// Token: 0x04000419 RID: 1049
			[Token(Token = "0x4000419")]
			Comment,
			// Token: 0x0400041A RID: 1050
			[Token(Token = "0x400041A")]
			Dtd,
			// Token: 0x0400041B RID: 1051
			[Token(Token = "0x400041B")]
			StartElement,
			// Token: 0x0400041C RID: 1052
			[Token(Token = "0x400041C")]
			EndElement,
			// Token: 0x0400041D RID: 1053
			[Token(Token = "0x400041D")]
			StartAttribute,
			// Token: 0x0400041E RID: 1054
			[Token(Token = "0x400041E")]
			EndAttribute,
			// Token: 0x0400041F RID: 1055
			[Token(Token = "0x400041F")]
			Text,
			// Token: 0x04000420 RID: 1056
			[Token(Token = "0x4000420")]
			CData,
			// Token: 0x04000421 RID: 1057
			[Token(Token = "0x4000421")]
			AtomicValue,
			// Token: 0x04000422 RID: 1058
			[Token(Token = "0x4000422")]
			Base64,
			// Token: 0x04000423 RID: 1059
			[Token(Token = "0x4000423")]
			RawData,
			// Token: 0x04000424 RID: 1060
			[Token(Token = "0x4000424")]
			Whitespace
		}

		// Token: 0x0200008E RID: 142
		[Token(Token = "0x200008E")]
		private class NamespaceResolverProxy : IXmlNamespaceResolver
		{
			// Token: 0x060006F7 RID: 1783 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006F7")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			internal NamespaceResolverProxy(XmlWellFormedWriter wfWriter)
			{
			}

			// Token: 0x060006F8 RID: 1784 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60006F8")]
			[Address(RVA = "0x676C90", Offset = "0x676090", VA = "0x10676C90", Slot = "4")]
			IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
			{
				return null;
			}

			// Token: 0x060006F9 RID: 1785 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60006F9")]
			[Address(RVA = "0x676CE0", Offset = "0x6760E0", VA = "0x10676CE0", Slot = "5")]
			string IXmlNamespaceResolver.LookupNamespace(string prefix)
			{
				return null;
			}

			// Token: 0x060006FA RID: 1786 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60006FA")]
			[Address(RVA = "0x676D10", Offset = "0x676110", VA = "0x10676D10", Slot = "6")]
			string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
			{
				return null;
			}

			// Token: 0x04000425 RID: 1061
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000425")]
			private XmlWellFormedWriter wfWriter;
		}

		// Token: 0x0200008F RID: 143
		[Token(Token = "0x200008F")]
		private struct ElementScope
		{
			// Token: 0x060006FB RID: 1787 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FB")]
			[Address(RVA = "0x676BC0", Offset = "0x675FC0", VA = "0x10676BC0")]
			internal void Set(string prefix, string localName, string namespaceUri, int prevNSTop)
			{
			}

			// Token: 0x060006FC RID: 1788 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FC")]
			[Address(RVA = "0x676BF0", Offset = "0x675FF0", VA = "0x10676BF0")]
			internal void WriteEndElement(XmlRawWriter rawWriter)
			{
			}

			// Token: 0x060006FD RID: 1789 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FD")]
			[Address(RVA = "0x676C30", Offset = "0x676030", VA = "0x10676C30")]
			internal void WriteFullEndElement(XmlRawWriter rawWriter)
			{
			}

			// Token: 0x04000426 RID: 1062
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000426")]
			internal int prevNSTop;

			// Token: 0x04000427 RID: 1063
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000427")]
			internal string prefix;

			// Token: 0x04000428 RID: 1064
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000428")]
			internal string localName;

			// Token: 0x04000429 RID: 1065
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000429")]
			internal string namespaceUri;

			// Token: 0x0400042A RID: 1066
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400042A")]
			internal XmlSpace xmlSpace;

			// Token: 0x0400042B RID: 1067
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400042B")]
			internal string xmlLang;
		}

		// Token: 0x02000090 RID: 144
		[Token(Token = "0x2000090")]
		private enum NamespaceKind
		{
			// Token: 0x0400042D RID: 1069
			[Token(Token = "0x400042D")]
			Written,
			// Token: 0x0400042E RID: 1070
			[Token(Token = "0x400042E")]
			NeedToWrite,
			// Token: 0x0400042F RID: 1071
			[Token(Token = "0x400042F")]
			Implied,
			// Token: 0x04000430 RID: 1072
			[Token(Token = "0x4000430")]
			Special
		}

		// Token: 0x02000091 RID: 145
		[Token(Token = "0x2000091")]
		private struct Namespace
		{
			// Token: 0x060006FE RID: 1790 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FE")]
			[Address(RVA = "0x676D40", Offset = "0x676140", VA = "0x10676D40")]
			internal void Set(string prefix, string namespaceUri, XmlWellFormedWriter.NamespaceKind kind)
			{
			}

			// Token: 0x060006FF RID: 1791 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006FF")]
			[Address(RVA = "0x676D80", Offset = "0x676180", VA = "0x10676D80")]
			internal void WriteDecl(XmlWriter writer, XmlRawWriter rawWriter)
			{
			}

			// Token: 0x04000431 RID: 1073
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000431")]
			internal string prefix;

			// Token: 0x04000432 RID: 1074
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000432")]
			internal string namespaceUri;

			// Token: 0x04000433 RID: 1075
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000433")]
			internal XmlWellFormedWriter.NamespaceKind kind;

			// Token: 0x04000434 RID: 1076
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000434")]
			internal int prevNsIndex;
		}

		// Token: 0x02000092 RID: 146
		[Token(Token = "0x2000092")]
		private struct AttrName
		{
			// Token: 0x06000700 RID: 1792 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000700")]
			[Address(RVA = "0x675530", Offset = "0x674930", VA = "0x10675530")]
			internal void Set(string prefix, string localName, string namespaceUri)
			{
			}

			// Token: 0x06000701 RID: 1793 RVA: 0x00004890 File Offset: 0x00002A90
			[Token(Token = "0x6000701")]
			[Address(RVA = "0x6754E0", Offset = "0x6748E0", VA = "0x106754E0")]
			internal bool IsDuplicate(string prefix, string localName, string namespaceUri)
			{
				return default(bool);
			}

			// Token: 0x04000435 RID: 1077
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000435")]
			internal string prefix;

			// Token: 0x04000436 RID: 1078
			[FieldOffset(Offset = "0x4")]
			[Token(Token = "0x4000436")]
			internal string namespaceUri;

			// Token: 0x04000437 RID: 1079
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000437")]
			internal string localName;

			// Token: 0x04000438 RID: 1080
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000438")]
			internal int prev;
		}

		// Token: 0x02000093 RID: 147
		[Token(Token = "0x2000093")]
		private enum SpecialAttribute
		{
			// Token: 0x0400043A RID: 1082
			[Token(Token = "0x400043A")]
			No,
			// Token: 0x0400043B RID: 1083
			[Token(Token = "0x400043B")]
			DefaultXmlns,
			// Token: 0x0400043C RID: 1084
			[Token(Token = "0x400043C")]
			PrefixedXmlns,
			// Token: 0x0400043D RID: 1085
			[Token(Token = "0x400043D")]
			XmlSpace,
			// Token: 0x0400043E RID: 1086
			[Token(Token = "0x400043E")]
			XmlLang
		}

		// Token: 0x02000094 RID: 148
		[Token(Token = "0x2000094")]
		private class AttributeValueCache
		{
			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x06000702 RID: 1794 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B4")]
			internal string StringValue
			{
				[Token(Token = "0x6000702")]
				[Address(RVA = "0x676450", Offset = "0x675850", VA = "0x10676450")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000703 RID: 1795 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000703")]
			[Address(RVA = "0x675F60", Offset = "0x675360", VA = "0x10675F60")]
			internal void WriteEntityRef(string name)
			{
			}

			// Token: 0x06000704 RID: 1796 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000704")]
			[Address(RVA = "0x675E10", Offset = "0x675210", VA = "0x10675E10")]
			internal void WriteCharEntity(char ch)
			{
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000705")]
			[Address(RVA = "0x676250", Offset = "0x675650", VA = "0x10676250")]
			internal void WriteSurrogateCharEntity(char lowChar, char highChar)
			{
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000706")]
			[Address(RVA = "0x676390", Offset = "0x675790", VA = "0x10676390")]
			internal void WriteWhitespace(string ws)
			{
			}

			// Token: 0x06000707 RID: 1799 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000707")]
			[Address(RVA = "0x6761E0", Offset = "0x6755E0", VA = "0x106761E0")]
			internal void WriteString(string text)
			{
			}

			// Token: 0x06000708 RID: 1800 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000708")]
			[Address(RVA = "0x675EB0", Offset = "0x6752B0", VA = "0x10675EB0")]
			internal void WriteChars(char[] buffer, int index, int count)
			{
			}

			// Token: 0x06000709 RID: 1801 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000709")]
			[Address(RVA = "0x6760D0", Offset = "0x6754D0", VA = "0x106760D0")]
			internal void WriteRaw(char[] buffer, int index, int count)
			{
			}

			// Token: 0x0600070A RID: 1802 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070A")]
			[Address(RVA = "0x676180", Offset = "0x675580", VA = "0x10676180")]
			internal void WriteRaw(string data)
			{
			}

			// Token: 0x0600070B RID: 1803 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070B")]
			[Address(RVA = "0x676330", Offset = "0x675730", VA = "0x10676330")]
			internal void WriteValue(string value)
			{
			}

			// Token: 0x0600070C RID: 1804 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070C")]
			[Address(RVA = "0x6756C0", Offset = "0x674AC0", VA = "0x106756C0")]
			internal void Replay(XmlWriter writer)
			{
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070D")]
			[Address(RVA = "0x6759F0", Offset = "0x674DF0", VA = "0x106759F0")]
			internal void Trim()
			{
			}

			// Token: 0x0600070E RID: 1806 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070E")]
			[Address(RVA = "0x675680", Offset = "0x674A80", VA = "0x10675680")]
			internal void Clear()
			{
			}

			// Token: 0x0600070F RID: 1807 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600070F")]
			[Address(RVA = "0x6759B0", Offset = "0x674DB0", VA = "0x106759B0")]
			private void StartComplexValue()
			{
			}

			// Token: 0x06000710 RID: 1808 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000710")]
			[Address(RVA = "0x675550", Offset = "0x674950", VA = "0x10675550")]
			private void AddItem(XmlWellFormedWriter.AttributeValueCache.ItemType type, object data)
			{
			}

			// Token: 0x06000711 RID: 1809 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000711")]
			[Address(RVA = "0x6763F0", Offset = "0x6757F0", VA = "0x106763F0")]
			public AttributeValueCache()
			{
			}

			// Token: 0x0400043F RID: 1087
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400043F")]
			private StringBuilder stringValue;

			// Token: 0x04000440 RID: 1088
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000440")]
			private string singleStringValue;

			// Token: 0x04000441 RID: 1089
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000441")]
			private XmlWellFormedWriter.AttributeValueCache.Item[] items;

			// Token: 0x04000442 RID: 1090
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000442")]
			private int firstItem;

			// Token: 0x04000443 RID: 1091
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000443")]
			private int lastItem;

			// Token: 0x02000095 RID: 149
			[Token(Token = "0x2000095")]
			private enum ItemType
			{
				// Token: 0x04000445 RID: 1093
				[Token(Token = "0x4000445")]
				EntityRef,
				// Token: 0x04000446 RID: 1094
				[Token(Token = "0x4000446")]
				CharEntity,
				// Token: 0x04000447 RID: 1095
				[Token(Token = "0x4000447")]
				SurrogateCharEntity,
				// Token: 0x04000448 RID: 1096
				[Token(Token = "0x4000448")]
				Whitespace,
				// Token: 0x04000449 RID: 1097
				[Token(Token = "0x4000449")]
				String,
				// Token: 0x0400044A RID: 1098
				[Token(Token = "0x400044A")]
				StringChars,
				// Token: 0x0400044B RID: 1099
				[Token(Token = "0x400044B")]
				Raw,
				// Token: 0x0400044C RID: 1100
				[Token(Token = "0x400044C")]
				RawChars,
				// Token: 0x0400044D RID: 1101
				[Token(Token = "0x400044D")]
				ValueString
			}

			// Token: 0x02000096 RID: 150
			[Token(Token = "0x2000096")]
			private class Item
			{
				// Token: 0x06000712 RID: 1810 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000712")]
				[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
				internal Item()
				{
				}

				// Token: 0x06000713 RID: 1811 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000713")]
				[Address(RVA = "0x65E1F0", Offset = "0x65D5F0", VA = "0x1065E1F0")]
				internal void Set(XmlWellFormedWriter.AttributeValueCache.ItemType type, object data)
				{
				}

				// Token: 0x0400044E RID: 1102
				[FieldOffset(Offset = "0x8")]
				[Token(Token = "0x400044E")]
				internal XmlWellFormedWriter.AttributeValueCache.ItemType type;

				// Token: 0x0400044F RID: 1103
				[FieldOffset(Offset = "0xC")]
				[Token(Token = "0x400044F")]
				internal object data;
			}

			// Token: 0x02000097 RID: 151
			[Token(Token = "0x2000097")]
			private class BufferChunk
			{
				// Token: 0x06000714 RID: 1812 RVA: 0x00002053 File Offset: 0x00000253
				[Token(Token = "0x6000714")]
				[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
				internal BufferChunk(char[] buffer, int index, int count)
				{
				}

				// Token: 0x04000450 RID: 1104
				[FieldOffset(Offset = "0x8")]
				[Token(Token = "0x4000450")]
				internal char[] buffer;

				// Token: 0x04000451 RID: 1105
				[FieldOffset(Offset = "0xC")]
				[Token(Token = "0x4000451")]
				internal int index;

				// Token: 0x04000452 RID: 1106
				[FieldOffset(Offset = "0x10")]
				[Token(Token = "0x4000452")]
				internal int count;
			}
		}
	}
}
