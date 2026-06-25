using System;
using System.Collections;
using Cpp2IlInjected;
using Mono.Xml;

namespace System.Runtime.Remoting
{
	// Token: 0x0200045E RID: 1118
	[Token(Token = "0x200045E")]
	internal class ConfigHandler : SmallXmlParser.IContentHandler
	{
		// Token: 0x0600238A RID: 9098 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600238A")]
		[Address(RVA = "0x5EB160", Offset = "0x5EA560", VA = "0x105EB160")]
		public ConfigHandler(bool onlyDelayedChannels)
		{
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600238B")]
		[Address(RVA = "0x5EB0B0", Offset = "0x5EA4B0", VA = "0x105EB0B0")]
		private void ValidatePath(string element, params string[] paths)
		{
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x00014AD8 File Offset: 0x00012CD8
		[Token(Token = "0x600238C")]
		[Address(RVA = "0x5E8210", Offset = "0x5E7610", VA = "0x105E8210")]
		private bool CheckPath(string path)
		{
			return default(bool);
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600238D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public void OnStartParsing(SmallXmlParser parser)
		{
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600238E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public void OnProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600238F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		public void OnIgnorableWhitespace(string s)
		{
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002390")]
		[Address(RVA = "0x5E85B0", Offset = "0x5E79B0", VA = "0x105E85B0", Slot = "6")]
		public void OnStartElement(string name, SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002391")]
		[Address(RVA = "0x5E8700", Offset = "0x5E7B00", VA = "0x105E8700")]
		public void ParseElement(string name, SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002392")]
		[Address(RVA = "0x5E8430", Offset = "0x5E7830", VA = "0x105E8430", Slot = "7")]
		public void OnEndElement(string name)
		{
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002393")]
		[Address(RVA = "0x5EA210", Offset = "0x5E9610", VA = "0x105EA210")]
		private void ReadCustomProviderData(string name, SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002394")]
		[Address(RVA = "0x5EA6F0", Offset = "0x5E9AF0", VA = "0x105EA6F0")]
		private void ReadLifetine(SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x00014AF0 File Offset: 0x00012CF0
		[Token(Token = "0x6002395")]
		[Address(RVA = "0x5E9950", Offset = "0x5E8D50", VA = "0x105E9950")]
		private TimeSpan ParseTime(string s)
		{
			return default(TimeSpan);
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002396")]
		[Address(RVA = "0x5E9CC0", Offset = "0x5E90C0", VA = "0x105E9CC0")]
		private void ReadChannel(SmallXmlParser.IAttrList attrs, bool isTemplate)
		{
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002397")]
		[Address(RVA = "0x5EAB20", Offset = "0x5E9F20", VA = "0x105EAB20")]
		private ProviderData ReadProvider(string name, SmallXmlParser.IAttrList attrs, bool isTemplate)
		{
			return null;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002398")]
		[Address(RVA = "0x5EA080", Offset = "0x5E9480", VA = "0x105EA080")]
		private void ReadClientActivated(SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002399")]
		[Address(RVA = "0x5EAEF0", Offset = "0x5EA2F0", VA = "0x105EAEF0")]
		private void ReadServiceActivated(SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600239A")]
		[Address(RVA = "0x5EA160", Offset = "0x5E9560", VA = "0x105EA160")]
		private void ReadClientWellKnown(SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600239B")]
		[Address(RVA = "0x5EAF80", Offset = "0x5EA380", VA = "0x105EAF80")]
		private void ReadServiceWellKnown(SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600239C")]
		[Address(RVA = "0x5EA530", Offset = "0x5E9930", VA = "0x105EA530")]
		private void ReadInteropXml(SmallXmlParser.IAttrList attrs, bool isElement)
		{
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600239D")]
		[Address(RVA = "0x5EA9C0", Offset = "0x5E9DC0", VA = "0x105EA9C0")]
		private void ReadPreload(SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600239E")]
		[Address(RVA = "0x5E8390", Offset = "0x5E7790", VA = "0x105E8390")]
		private string GetNotNull(SmallXmlParser.IAttrList attrs, string name)
		{
			return null;
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600239F")]
		[Address(RVA = "0x5E82E0", Offset = "0x5E76E0", VA = "0x105E82E0")]
		private string ExtractAssembly(ref string type)
		{
			return null;
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023A0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		public void OnChars(string ch)
		{
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60023A1")]
		[Address(RVA = "0x5E84B0", Offset = "0x5E78B0", VA = "0x105E84B0", Slot = "5")]
		public void OnEndParsing(SmallXmlParser parser)
		{
		}

		// Token: 0x0400151A RID: 5402
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400151A")]
		private ArrayList typeEntries;

		// Token: 0x0400151B RID: 5403
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400151B")]
		private ArrayList channelInstances;

		// Token: 0x0400151C RID: 5404
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400151C")]
		private ChannelData currentChannel;

		// Token: 0x0400151D RID: 5405
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400151D")]
		private Stack currentProviderData;

		// Token: 0x0400151E RID: 5406
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400151E")]
		private string currentClientUrl;

		// Token: 0x0400151F RID: 5407
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400151F")]
		private string appName;

		// Token: 0x04001520 RID: 5408
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001520")]
		private string currentXmlPath;

		// Token: 0x04001521 RID: 5409
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001521")]
		private bool onlyDelayedChannels;
	}
}
