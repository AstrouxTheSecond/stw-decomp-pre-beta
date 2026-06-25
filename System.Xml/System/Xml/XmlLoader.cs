using System;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000B6 RID: 182
	[Token(Token = "0x20000B6")]
	internal class XmlLoader
	{
		// Token: 0x06000926 RID: 2342 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000926")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public XmlLoader()
		{
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000927")]
		[Address(RVA = "0x5BA250", Offset = "0x5B9650", VA = "0x105BA250")]
		internal void Load(XmlDocument doc, XmlReader reader, bool preserveWhitespace)
		{
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000928")]
		[Address(RVA = "0x5B88D0", Offset = "0x5B7CD0", VA = "0x105B88D0")]
		private void LoadDocSequence(XmlDocument parentDoc)
		{
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000929")]
		[Address(RVA = "0x5BAA20", Offset = "0x5B9E20", VA = "0x105BAA20")]
		internal XmlNode ReadCurrentNode(XmlDocument doc, XmlReader reader)
		{
			return null;
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092A")]
		[Address(RVA = "0x5B9C20", Offset = "0x5B9020", VA = "0x105B9C20")]
		private XmlNode LoadNode(bool skipOverWhitespace)
		{
			return null;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092B")]
		[Address(RVA = "0x5B8100", Offset = "0x5B7500", VA = "0x105B8100")]
		private XmlAttribute LoadAttributeNode()
		{
			return null;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092C")]
		[Address(RVA = "0x5B8760", Offset = "0x5B7B60", VA = "0x105B8760")]
		private XmlAttribute LoadDefaultAttribute()
		{
			return null;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600092D")]
		[Address(RVA = "0x5B8390", Offset = "0x5B7790", VA = "0x105B8390")]
		private void LoadAttributeValue(XmlNode parent, bool direct)
		{
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092E")]
		[Address(RVA = "0x5B9400", Offset = "0x5B8800", VA = "0x105B9400")]
		private XmlEntityReference LoadEntityReferenceNode(bool direct)
		{
			return null;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600092F")]
		[Address(RVA = "0x5B85D0", Offset = "0x5B79D0", VA = "0x105B85D0")]
		private XmlDeclaration LoadDeclarationNode()
		{
			return null;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000930")]
		[Address(RVA = "0x5B8940", Offset = "0x5B7D40", VA = "0x105B8940")]
		private XmlDocumentType LoadDocumentTypeNode()
		{
			return null;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000931")]
		[Address(RVA = "0x5B9680", Offset = "0x5B8A80", VA = "0x105B9680")]
		private XmlNode LoadNodeDirect()
		{
			return null;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000932")]
		[Address(RVA = "0x5B7FC0", Offset = "0x5B73C0", VA = "0x105B7FC0")]
		private XmlAttribute LoadAttributeNodeDirect()
		{
			return null;
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000933")]
		[Address(RVA = "0x5BA620", Offset = "0x5B9A20", VA = "0x105BA620")]
		internal void ParseDocumentType(XmlDocumentType dtNode)
		{
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000934")]
		[Address(RVA = "0x5BA470", Offset = "0x5B9870", VA = "0x105BA470")]
		private void ParseDocumentType(XmlDocumentType dtNode, bool bUseResolver, XmlResolver resolver)
		{
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000935")]
		[Address(RVA = "0x5B8B20", Offset = "0x5B7F20", VA = "0x105B8B20")]
		private void LoadDocumentType(IDtdInfo dtdInfo, XmlDocumentType dtNode)
		{
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000936")]
		[Address(RVA = "0x5B79C0", Offset = "0x5B6DC0", VA = "0x105B79C0")]
		private XmlParserContext GetContext(XmlNode node)
		{
			return null;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000937")]
		[Address(RVA = "0x5BA680", Offset = "0x5B9A80", VA = "0x105BA680")]
		internal XmlNamespaceManager ParsePartialContent(XmlNode parentNode, string innerxmltext, XmlNodeType nt)
		{
			return null;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000938")]
		[Address(RVA = "0x5B9610", Offset = "0x5B8A10", VA = "0x105B9610")]
		internal void LoadInnerXmlElement(XmlElement node, string innerxmltext)
		{
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000939")]
		[Address(RVA = "0x5B95F0", Offset = "0x5B89F0", VA = "0x105B95F0")]
		internal void LoadInnerXmlAttribute(XmlAttribute node, string innerxmltext)
		{
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093A")]
		[Address(RVA = "0x5BAB70", Offset = "0x5B9F70", VA = "0x105BAB70")]
		private void RemoveDuplicateNamespace(XmlElement elem, XmlNamespaceManager mgr, bool fCheckElemAttrs)
		{
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093B")]
		[Address(RVA = "0x5B74B0", Offset = "0x5B68B0", VA = "0x105B74B0")]
		private string EntitizeName(string name)
		{
			return null;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093C")]
		[Address(RVA = "0x5B7950", Offset = "0x5B6D50", VA = "0x105B7950")]
		internal void ExpandEntity(XmlEntity ent)
		{
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093D")]
		[Address(RVA = "0x5B74F0", Offset = "0x5B68F0", VA = "0x105B74F0")]
		internal void ExpandEntityReference(XmlEntityReference eref)
		{
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600093E")]
		[Address(RVA = "0x5B72D0", Offset = "0x5B66D0", VA = "0x105B72D0")]
		private XmlReader CreateInnerXmlReader(string xmlFragment, XmlNodeType nt, XmlParserContext context, XmlDocument doc)
		{
			return null;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600093F")]
		[Address(RVA = "0x5BA850", Offset = "0x5B9C50", VA = "0x105BA850")]
		internal static void ParseXmlDeclarationValue(string strValue, out string version, out string encoding, out string standalone)
		{
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000940")]
		[Address(RVA = "0x5BADE0", Offset = "0x5BA1E0", VA = "0x105BADE0")]
		internal static Exception UnexpectedNodeType(XmlNodeType nodetype)
		{
			return null;
		}

		// Token: 0x04000526 RID: 1318
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000526")]
		private XmlDocument doc;

		// Token: 0x04000527 RID: 1319
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000527")]
		private XmlReader reader;

		// Token: 0x04000528 RID: 1320
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000528")]
		private bool preserveWhitespace;
	}
}
