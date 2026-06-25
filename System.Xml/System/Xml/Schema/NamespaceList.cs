using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x020001E0 RID: 480
	[Token(Token = "0x20001E0")]
	internal class NamespaceList
	{
		// Token: 0x0600123E RID: 4670 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600123E")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public NamespaceList()
		{
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600123F")]
		[Address(RVA = "0x1CB820", Offset = "0x1CAC20", VA = "0x101CB820")]
		public NamespaceList(string namespaces, string targetNamespace)
		{
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001240")]
		[Address(RVA = "0x1CA960", Offset = "0x1C9D60", VA = "0x101CA960")]
		public NamespaceList Clone()
		{
			return null;
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001241 RID: 4673 RVA: 0x00008910 File Offset: 0x00006B10
		[Token(Token = "0x17000512")]
		public NamespaceList.ListType Type
		{
			[Token(Token = "0x6001241")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return NamespaceList.ListType.Any;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000513")]
		public string Excluded
		{
			[Token(Token = "0x6001242")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06001243 RID: 4675 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000514")]
		public ICollection Enumerate
		{
			[Token(Token = "0x6001243")]
			[Address(RVA = "0x1CBA30", Offset = "0x1CAE30", VA = "0x101CBA30")]
			get
			{
				return null;
			}
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x00008928 File Offset: 0x00006B28
		[Token(Token = "0x6001244")]
		[Address(RVA = "0x1CA8B0", Offset = "0x1C9CB0", VA = "0x101CA8B0", Slot = "4")]
		public virtual bool Allows(string ns)
		{
			return default(bool);
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00008940 File Offset: 0x00006B40
		[Token(Token = "0x6001245")]
		[Address(RVA = "0x1CA930", Offset = "0x1C9D30", VA = "0x101CA930")]
		public bool Allows(XmlQualifiedName qname)
		{
			return default(bool);
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001246")]
		[Address(RVA = "0x1CB180", Offset = "0x1CA580", VA = "0x101CB180", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x00008958 File Offset: 0x00006B58
		[Token(Token = "0x6001247")]
		[Address(RVA = "0x1CAED0", Offset = "0x1CA2D0", VA = "0x101CAED0")]
		public static bool IsSubset(NamespaceList sub, NamespaceList super)
		{
			return default(bool);
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001248")]
		[Address(RVA = "0x1CB470", Offset = "0x1CA870", VA = "0x101CB470")]
		public static NamespaceList Union(NamespaceList o1, NamespaceList o2, bool v1Compat)
		{
			return null;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001249")]
		[Address(RVA = "0x1CAA40", Offset = "0x1C9E40", VA = "0x101CAA40")]
		private NamespaceList CompareSetToOther(NamespaceList other)
		{
			return null;
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600124A")]
		[Address(RVA = "0x1CAB50", Offset = "0x1C9F50", VA = "0x101CAB50")]
		public static NamespaceList Intersection(NamespaceList o1, NamespaceList o2, bool v1Compat)
		{
			return null;
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600124B")]
		[Address(RVA = "0x1CB130", Offset = "0x1CA530", VA = "0x101CB130")]
		private void RemoveNamespace(string tns)
		{
		}

		// Token: 0x04000933 RID: 2355
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000933")]
		private NamespaceList.ListType type;

		// Token: 0x04000934 RID: 2356
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000934")]
		private Hashtable set;

		// Token: 0x04000935 RID: 2357
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000935")]
		private string targetNamespace;

		// Token: 0x020001E1 RID: 481
		[Token(Token = "0x20001E1")]
		public enum ListType
		{
			// Token: 0x04000937 RID: 2359
			[Token(Token = "0x4000937")]
			Any,
			// Token: 0x04000938 RID: 2360
			[Token(Token = "0x4000938")]
			Other,
			// Token: 0x04000939 RID: 2361
			[Token(Token = "0x4000939")]
			Set
		}
	}
}
