using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000116 RID: 278
	[Token(Token = "0x2000116")]
	internal class XmlTypeSerializationSource : SerializationSource
	{
		// Token: 0x06000C9B RID: 3227 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000C9B")]
		[Address(RVA = "0x3941F0", Offset = "0x3935F0", VA = "0x103941F0")]
		public XmlTypeSerializationSource(Type type, XmlRootAttribute root, XmlAttributeOverrides attributeOverrides, string namspace, Type[] includedTypes)
		{
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x00006A20 File Offset: 0x00004C20
		[Token(Token = "0x6000C9C")]
		[Address(RVA = "0x394100", Offset = "0x393500", VA = "0x10394100", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x00006A38 File Offset: 0x00004C38
		[Token(Token = "0x6000C9D")]
		[Address(RVA = "0x3941C0", Offset = "0x3935C0", VA = "0x103941C0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x040006A1 RID: 1697
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40006A1")]
		private string attributeOverridesHash;

		// Token: 0x040006A2 RID: 1698
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40006A2")]
		private Type type;

		// Token: 0x040006A3 RID: 1699
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40006A3")]
		private string rootHash;
	}
}
