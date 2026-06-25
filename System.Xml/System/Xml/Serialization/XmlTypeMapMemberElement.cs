using System;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x02000151 RID: 337
	[Token(Token = "0x2000151")]
	internal class XmlTypeMapMemberElement : XmlTypeMapMember
	{
		// Token: 0x06000E8A RID: 3722 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E8A")]
		[Address(RVA = "0x392470", Offset = "0x391870", VA = "0x10392470")]
		public XmlTypeMapMemberElement()
		{
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000E8B RID: 3723 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E8C RID: 3724 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003CD")]
		public XmlTypeMapElementInfoList ElementInfo
		{
			[Token(Token = "0x6000E8B")]
			[Address(RVA = "0x392D70", Offset = "0x392170", VA = "0x10392D70")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E8C")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			set
			{
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E8E RID: 3726 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003CE")]
		public string ChoiceMember
		{
			[Token(Token = "0x6000E8D")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E8E")]
			[Address(RVA = "0x1AC4C0", Offset = "0x1AB8C0", VA = "0x101AC4C0")]
			set
			{
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000E90 RID: 3728 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003CF")]
		public TypeData ChoiceTypeData
		{
			[Token(Token = "0x6000E8F")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000E90")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000E91")]
		[Address(RVA = "0x392910", Offset = "0x391D10", VA = "0x10392910")]
		public XmlTypeMapElementInfo FindElement(object ob, object memberValue)
		{
			return null;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000E92")]
		[Address(RVA = "0x392D50", Offset = "0x392150", VA = "0x10392D50")]
		public void SetChoice(object ob, object choice)
		{
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00007080 File Offset: 0x00005280
		// (set) Token: 0x06000E94 RID: 3732 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170003D0")]
		public bool IsXmlTextCollector
		{
			[Token(Token = "0x6000E93")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000E94")]
			[Address(RVA = "0x392E00", Offset = "0x392200", VA = "0x10392E00")]
			set
			{
			}
		}

		// Token: 0x04000779 RID: 1913
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000779")]
		private XmlTypeMapElementInfoList _elementInfo;

		// Token: 0x0400077A RID: 1914
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400077A")]
		private string _choiceMember;

		// Token: 0x0400077B RID: 1915
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400077B")]
		private bool _isTextCollector;

		// Token: 0x0400077C RID: 1916
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400077C")]
		private TypeData _choiceTypeData;
	}
}
