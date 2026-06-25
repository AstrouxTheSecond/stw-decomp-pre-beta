using System;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	// Token: 0x02000011 RID: 17
	[Token(Token = "0x2000011")]
	internal struct ElementWriter
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x1047CA0", Offset = "0x10470A0", VA = "0x11047CA0")]
		public ElementWriter(XmlWriter writer)
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x10478D0", Offset = "0x1046CD0", VA = "0x110478D0")]
		public void WriteElement(XElement e)
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x1047520", Offset = "0x1046920", VA = "0x11047520")]
		private string GetPrefixOfNamespace(XNamespace ns, bool allowDefaultNamespace)
		{
			return null;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x10475B0", Offset = "0x10469B0", VA = "0x110475B0")]
		private void PushAncestors(XElement e)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x1047760", Offset = "0x1046B60", VA = "0x11047760")]
		private void PushElement(XElement e)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x1047A70", Offset = "0x1046E70", VA = "0x11047A70")]
		private void WriteEndElement()
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x1047AB0", Offset = "0x1046EB0", VA = "0x11047AB0")]
		private void WriteFullEndElement()
		{
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x1047AF0", Offset = "0x1046EF0", VA = "0x11047AF0")]
		private void WriteStartElement(XElement e)
		{
		}

		// Token: 0x04000029 RID: 41
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000029")]
		private XmlWriter writer;

		// Token: 0x0400002A RID: 42
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002A")]
		private NamespaceResolver resolver;
	}
}
