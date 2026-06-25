using System;
using System.IO;
using System.Text;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x0200006C RID: 108
	[Token(Token = "0x200006C")]
	internal class XmlTextEncoder
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043C")]
		[Address(RVA = "0x1FF960", Offset = "0x1FED60", VA = "0x101FF960")]
		internal XmlTextEncoder(TextWriter textWriter)
		{
		}

		// Token: 0x17000106 RID: 262
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000106")]
		internal char QuoteChar
		{
			[Token(Token = "0x600043D")]
			[Address(RVA = "0x1FF9F0", Offset = "0x1FEDF0", VA = "0x101FF9F0")]
			set
			{
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043E")]
		[Address(RVA = "0x1FE6C0", Offset = "0x1FDAC0", VA = "0x101FE6C0")]
		internal void StartAttribute(bool cacheAttrValue)
		{
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600043F")]
		[Address(RVA = "0x1FE680", Offset = "0x1FDA80", VA = "0x101FE680")]
		internal void EndAttribute()
		{
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000107")]
		internal string AttributeValue
		{
			[Token(Token = "0x6000440")]
			[Address(RVA = "0x1FF990", Offset = "0x1FED90", VA = "0x101FF990")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000441")]
		[Address(RVA = "0x1FEED0", Offset = "0x1FE2D0", VA = "0x101FEED0")]
		internal void WriteSurrogateChar(char lowChar, char highChar)
		{
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000442")]
		[Address(RVA = "0x1FEFA0", Offset = "0x1FE3A0", VA = "0x101FEFA0")]
		internal void Write(char[] array, int offset, int count)
		{
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000443")]
		[Address(RVA = "0x1FED70", Offset = "0x1FE170", VA = "0x101FED70")]
		internal void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000444")]
		[Address(RVA = "0x1FF460", Offset = "0x1FE860", VA = "0x101FF460")]
		internal void Write(string text)
		{
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000445")]
		[Address(RVA = "0x1FEA00", Offset = "0x1FDE00", VA = "0x101FEA00")]
		internal void WriteRawWithSurrogateChecking(string text)
		{
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000446")]
		[Address(RVA = "0x1FEC00", Offset = "0x1FE000", VA = "0x101FEC00")]
		internal void WriteRaw(char[] array, int offset, int count)
		{
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000447")]
		[Address(RVA = "0x1FE830", Offset = "0x1FDC30", VA = "0x101FE830")]
		internal void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000448")]
		[Address(RVA = "0x1FE990", Offset = "0x1FDD90", VA = "0x101FE990")]
		internal void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000449")]
		[Address(RVA = "0x1FECF0", Offset = "0x1FE0F0", VA = "0x101FECF0")]
		private void WriteStringFragment(string str, int offset, int count, char[] helperBuffer)
		{
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044A")]
		[Address(RVA = "0x1FE7D0", Offset = "0x1FDBD0", VA = "0x101FE7D0")]
		private void WriteCharEntityImpl(char ch)
		{
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x1FE740", Offset = "0x1FDB40", VA = "0x101FE740")]
		private void WriteCharEntityImpl(string strVal)
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x1FE920", Offset = "0x1FDD20", VA = "0x101FE920")]
		private void WriteEntityRefImpl(string name)
		{
		}

		// Token: 0x04000281 RID: 641
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000281")]
		private TextWriter textWriter;

		// Token: 0x04000282 RID: 642
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000282")]
		private bool inAttribute;

		// Token: 0x04000283 RID: 643
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x4000283")]
		private char quoteChar;

		// Token: 0x04000284 RID: 644
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000284")]
		private StringBuilder attrValue;

		// Token: 0x04000285 RID: 645
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000285")]
		private bool cacheAttrValue;

		// Token: 0x04000286 RID: 646
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000286")]
		private XmlCharType xmlCharType;
	}
}
