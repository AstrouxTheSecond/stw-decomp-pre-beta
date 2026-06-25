using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000AD RID: 173
	[Token(Token = "0x20000AD")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public abstract class NamingStrategy
	{
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00003468 File Offset: 0x00001668
		[Token(Token = "0x170000DA")]
		public bool ProcessDictionaryKeys
		{
			[Token(Token = "0x6000400")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00003480 File Offset: 0x00001680
		[Token(Token = "0x170000DB")]
		public bool ProcessExtensionDataNames
		{
			[Token(Token = "0x6000401")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00003498 File Offset: 0x00001698
		[Token(Token = "0x170000DC")]
		public bool OverrideSpecifiedNames
		{
			[Token(Token = "0x6000402")]
			[Address(RVA = "0x44B880", Offset = "0x44AC80", VA = "0x1044B880")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000403")]
		[Address(RVA = "0x44B850", Offset = "0x44AC50", VA = "0x1044B850", Slot = "4")]
		public virtual string GetPropertyName(string name, bool hasSpecifiedName)
		{
			return null;
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000404")]
		[Address(RVA = "0x44B780", Offset = "0x44AB80", VA = "0x1044B780", Slot = "5")]
		public virtual string GetExtensionDataName(string name)
		{
			return null;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000405")]
		[Address(RVA = "0x44B750", Offset = "0x44AB50", VA = "0x1044B750", Slot = "6")]
		public virtual string GetDictionaryKey(string key)
		{
			return null;
		}

		// Token: 0x06000406 RID: 1030
		[Token(Token = "0x6000406")]
		[Address(Slot = "7")]
		protected abstract string ResolvePropertyName(string name);

		// Token: 0x06000407 RID: 1031 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x6000407")]
		[Address(RVA = "0x44B7B0", Offset = "0x44ABB0", VA = "0x1044B7B0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x000034C8 File Offset: 0x000016C8
		[Token(Token = "0x6000408")]
		[Address(RVA = "0x44B5B0", Offset = "0x44A9B0", VA = "0x1044B5B0", Slot = "0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x000034E0 File Offset: 0x000016E0
		[Token(Token = "0x6000409")]
		[Address(RVA = "0x44B6B0", Offset = "0x44AAB0", VA = "0x1044B6B0")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		protected bool Equals(NamingStrategy other)
		{
			return default(bool);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600040A")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected NamingStrategy()
		{
		}

		// Token: 0x04000266 RID: 614
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000266")]
		[CompilerGenerated]
		private bool <ProcessDictionaryKeys>k__BackingField;

		// Token: 0x04000267 RID: 615
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000267")]
		[CompilerGenerated]
		private bool <ProcessExtensionDataNames>k__BackingField;

		// Token: 0x04000268 RID: 616
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x4000268")]
		[CompilerGenerated]
		private bool <OverrideSpecifiedNames>k__BackingField;
	}
}
