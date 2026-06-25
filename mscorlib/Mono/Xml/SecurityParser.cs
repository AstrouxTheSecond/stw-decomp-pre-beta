using System;
using System.Collections;
using System.Security;
using Cpp2IlInjected;

namespace Mono.Xml
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	internal class SecurityParser : SmallXmlParser, SmallXmlParser.IContentHandler
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x92FAD0", Offset = "0x92EED0", VA = "0x1092FAD0")]
		public SecurityParser()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x92F800", Offset = "0x92EC00", VA = "0x1092F800")]
		public void LoadXml(string xml)
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
		public SecurityElement ToXml()
		{
			return null;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public void OnStartParsing(SmallXmlParser parser)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public void OnProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "10")]
		public void OnIgnorableWhitespace(string s)
		{
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000040")]
		[Address(RVA = "0x92F960", Offset = "0x92ED60", VA = "0x1092F960", Slot = "6")]
		public void OnStartElement(string name, SmallXmlParser.IAttrList attrs)
		{
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000041")]
		[Address(RVA = "0x92F8F0", Offset = "0x92ECF0", VA = "0x1092F8F0", Slot = "7")]
		public void OnEndElement(string name)
		{
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000042")]
		[Address(RVA = "0x92F880", Offset = "0x92EC80", VA = "0x1092F880", Slot = "9")]
		public void OnChars(string ch)
		{
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public void OnEndParsing(SmallXmlParser parser)
		{
		}

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400003A")]
		private SecurityElement root;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400003B")]
		private SecurityElement current;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400003C")]
		private Stack stack;
	}
}
