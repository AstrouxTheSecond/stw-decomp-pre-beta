using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Serialization
{
	// Token: 0x0200015A RID: 346
	[Token(Token = "0x200015A")]
	internal class ClassMap : ObjectMap
	{
		// Token: 0x06000EB6 RID: 3766 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB6")]
		[Address(RVA = "0x5069A0", Offset = "0x505DA0", VA = "0x105069A0")]
		public void AddMember(XmlTypeMapMember member)
		{
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EB7")]
		[Address(RVA = "0x507870", Offset = "0x506C70", VA = "0x10507870")]
		private void RegisterFlatList(XmlTypeMapMemberExpandable member)
		{
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB8")]
		[Address(RVA = "0x507360", Offset = "0x506760", VA = "0x10507360")]
		public XmlTypeMapMemberAttribute GetAttribute(string name, string ns)
		{
			return null;
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EB9")]
		[Address(RVA = "0x507640", Offset = "0x506A40", VA = "0x10507640")]
		public XmlTypeMapElementInfo GetElement(string name, string ns, int minimalOrder)
		{
			return null;
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBA")]
		[Address(RVA = "0x507430", Offset = "0x506830", VA = "0x10507430")]
		public XmlTypeMapElementInfo GetElement(string name, string ns)
		{
			return null;
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000EBB")]
		[Address(RVA = "0x5072E0", Offset = "0x5066E0", VA = "0x105072E0")]
		private string BuildKey(string name, string ns, int explicitOrder)
		{
			return null;
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00007140 File Offset: 0x00005340
		[Token(Token = "0x170003DF")]
		public bool IsOrderDependentMap
		{
			[Token(Token = "0x6000EBC")]
			[Address(RVA = "0x507C50", Offset = "0x507050", VA = "0x10507C50")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E0")]
		public XmlTypeMapMemberAnyElement DefaultAnyElementMember
		{
			[Token(Token = "0x6000EBD")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E1")]
		public XmlTypeMapMemberAnyAttribute DefaultAnyAttributeMember
		{
			[Token(Token = "0x6000EBE")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E2")]
		public XmlTypeMapMemberNamespaces NamespaceDeclarations
		{
			[Token(Token = "0x6000EBF")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E3")]
		public ICollection AttributeMembers
		{
			[Token(Token = "0x6000EC0")]
			[Address(RVA = "0x507980", Offset = "0x506D80", VA = "0x10507980")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E4")]
		public ICollection ElementMembers
		{
			[Token(Token = "0x6000EC1")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E5")]
		public ArrayList AllMembers
		{
			[Token(Token = "0x6000EC2")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E6")]
		public ArrayList FlatLists
		{
			[Token(Token = "0x6000EC3")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E7")]
		public ArrayList ListMembers
		{
			[Token(Token = "0x6000EC4")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E8")]
		public XmlTypeMapMember XmlTextCollector
		{
			[Token(Token = "0x6000EC5")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003E9")]
		public XmlTypeMapMember ReturnMember
		{
			[Token(Token = "0x6000EC6")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return null;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170003EA")]
		public XmlQualifiedName SimpleContentBaseType
		{
			[Token(Token = "0x6000EC7")]
			[Address(RVA = "0x507E40", Offset = "0x507240", VA = "0x10507E40")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000EC8")]
		[Address(RVA = "0x507900", Offset = "0x506D00", VA = "0x10507900")]
		public void SetCanBeSimpleType(bool can)
		{
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x00007158 File Offset: 0x00005358
		[Token(Token = "0x170003EB")]
		public bool HasSimpleContent
		{
			[Token(Token = "0x6000EC9")]
			[Address(RVA = "0x507BF0", Offset = "0x506FF0", VA = "0x10507BF0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0x507910", Offset = "0x506D10", VA = "0x10507910")]
		public ClassMap()
		{
		}

		// Token: 0x0400078B RID: 1931
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400078B")]
		private Hashtable _elements;

		// Token: 0x0400078C RID: 1932
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400078C")]
		private ArrayList _elementMembers;

		// Token: 0x0400078D RID: 1933
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400078D")]
		private Hashtable _attributeMembers;

		// Token: 0x0400078E RID: 1934
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400078E")]
		private XmlTypeMapMemberAttribute[] _attributeMembersArray;

		// Token: 0x0400078F RID: 1935
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400078F")]
		private ArrayList _flatLists;

		// Token: 0x04000790 RID: 1936
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000790")]
		private ArrayList _allMembers;

		// Token: 0x04000791 RID: 1937
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000791")]
		private ArrayList _membersWithDefault;

		// Token: 0x04000792 RID: 1938
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000792")]
		private ArrayList _listMembers;

		// Token: 0x04000793 RID: 1939
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000793")]
		private XmlTypeMapMemberAnyElement _defaultAnyElement;

		// Token: 0x04000794 RID: 1940
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000794")]
		private XmlTypeMapMemberAnyAttribute _defaultAnyAttribute;

		// Token: 0x04000795 RID: 1941
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000795")]
		private XmlTypeMapMemberNamespaces _namespaceDeclarations;

		// Token: 0x04000796 RID: 1942
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000796")]
		private XmlTypeMapMember _xmlTextCollector;

		// Token: 0x04000797 RID: 1943
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000797")]
		private XmlTypeMapMember _returnMember;

		// Token: 0x04000798 RID: 1944
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000798")]
		private bool _ignoreMemberNamespace;

		// Token: 0x04000799 RID: 1945
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x4000799")]
		private bool _canBeSimpleType;

		// Token: 0x0400079A RID: 1946
		[FieldOffset(Offset = "0x3E")]
		[Token(Token = "0x400079A")]
		private bool? _isOrderDependentMap;
	}
}
