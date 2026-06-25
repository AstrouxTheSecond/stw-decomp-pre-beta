using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x0200015B RID: 347
	[Token(Token = "0x200015B")]
	internal class ListMap : ObjectMap
	{
		// Token: 0x170003EC RID: 1004
		// (set) Token: 0x06000ECB RID: 3787 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003EC")]
		public string ChoiceMember
		{
			[Token(Token = "0x6000ECB")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000ECD RID: 3789 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003ED")]
		public XmlTypeMapElementInfoList ItemInfo
		{
			[Token(Token = "0x6000ECC")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000ECD")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECE")]
		[Address(RVA = "0x509160", Offset = "0x508560", VA = "0x10509160")]
		public XmlTypeMapElementInfo FindElement(object ob, int index, object memberValue)
		{
			return null;
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ECF")]
		[Address(RVA = "0x5096B0", Offset = "0x508AB0", VA = "0x105096B0")]
		public XmlTypeMapElementInfo FindElement(string elementName, string ns)
		{
			return null;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ED0")]
		[Address(RVA = "0x5098A0", Offset = "0x508CA0", VA = "0x105098A0")]
		public XmlTypeMapElementInfo FindTextElement()
		{
			return null;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED1")]
		[Address(RVA = "0x509A70", Offset = "0x508E70", VA = "0x10509A70")]
		public void GetArrayType(int itemCount, out string localName, out string ns)
		{
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00007170 File Offset: 0x00005370
		[Token(Token = "0x6000ED2")]
		[Address(RVA = "0x509000", Offset = "0x508400", VA = "0x10509000", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00007188 File Offset: 0x00005388
		[Token(Token = "0x6000ED3")]
		[Address(RVA = "0x252950", Offset = "0x251D50", VA = "0x10252950", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ED4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public ListMap()
		{
		}

		// Token: 0x0400079B RID: 1947
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400079B")]
		private XmlTypeMapElementInfoList _itemInfo;

		// Token: 0x0400079C RID: 1948
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400079C")]
		private string _choiceMember;
	}
}
