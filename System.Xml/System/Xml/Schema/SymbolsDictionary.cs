using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml.Schema
{
	// Token: 0x02000173 RID: 371
	[Token(Token = "0x2000173")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	internal class SymbolsDictionary
	{
		// Token: 0x06000F81 RID: 3969 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F81")]
		[Address(RVA = "0x3A6C30", Offset = "0x3A6030", VA = "0x103A6C30")]
		public SymbolsDictionary()
		{
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x00007698 File Offset: 0x00005898
		[Token(Token = "0x17000427")]
		public int Count
		{
			[Token(Token = "0x6000F82")]
			[Address(RVA = "0x3A6CA0", Offset = "0x3A60A0", VA = "0x103A6CA0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x000076B0 File Offset: 0x000058B0
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000428")]
		public bool IsUpaEnforced
		{
			[Token(Token = "0x6000F83")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000F84")]
			[Address(RVA = "0x392370", Offset = "0x391770", VA = "0x10392370")]
			set
			{
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x000076C8 File Offset: 0x000058C8
		[Token(Token = "0x6000F85")]
		[Address(RVA = "0x3A5FC0", Offset = "0x3A53C0", VA = "0x103A5FC0")]
		public int AddName(XmlQualifiedName name, object particle)
		{
			return 0;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F86")]
		[Address(RVA = "0x3A60D0", Offset = "0x3A54D0", VA = "0x103A60D0")]
		public void AddNamespaceList(NamespaceList list, object particle, bool allowLocal)
		{
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000F87")]
		[Address(RVA = "0x3A62E0", Offset = "0x3A56E0", VA = "0x103A62E0")]
		private void AddWildcard(string wildcard, object particle)
		{
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F88")]
		[Address(RVA = "0x3A6440", Offset = "0x3A5840", VA = "0x103A6440")]
		public ICollection GetNamespaceListSymbols(NamespaceList list)
		{
			return null;
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x000076E0 File Offset: 0x000058E0
		[Token(Token = "0x17000429")]
		public int Item
		{
			[Token(Token = "0x6000F89")]
			[Address(RVA = "0x3A6CB0", Offset = "0x3A60B0", VA = "0x103A6CB0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x000076F8 File Offset: 0x000058F8
		[Token(Token = "0x6000F8A")]
		[Address(RVA = "0x3A6410", Offset = "0x3A5810", VA = "0x103A6410")]
		public bool Exists(XmlQualifiedName name)
		{
			return default(bool);
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F8B")]
		[Address(RVA = "0x3A6830", Offset = "0x3A5C30", VA = "0x103A6830")]
		public object GetParticle(int symbol)
		{
			return null;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000F8C")]
		[Address(RVA = "0x3A6870", Offset = "0x3A5C70", VA = "0x103A6870")]
		public string NameOf(int symbol)
		{
			return null;
		}

		// Token: 0x040007FD RID: 2045
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40007FD")]
		private int last;

		// Token: 0x040007FE RID: 2046
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40007FE")]
		private Hashtable names;

		// Token: 0x040007FF RID: 2047
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40007FF")]
		private Hashtable wildcards;

		// Token: 0x04000800 RID: 2048
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000800")]
		private ArrayList particles;

		// Token: 0x04000801 RID: 2049
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000801")]
		private object particleLast;

		// Token: 0x04000802 RID: 2050
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000802")]
		private bool isUpaEnforced;
	}
}
