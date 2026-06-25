using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x02000018 RID: 24
	[Token(Token = "0x2000018")]
	[VisibleToOtherModules]
	internal class StaticAccessorAttribute : Attribute
	{
		// Token: 0x17000012 RID: 18
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000012")]
		public string Name
		{
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000013 RID: 19
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000013")]
		public StaticAccessorType Type
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		[VisibleToOtherModules]
		internal StaticAccessorAttribute(string name)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public StaticAccessorAttribute(string name, StaticAccessorType type)
		{
		}

		// Token: 0x04000020 RID: 32
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000020")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <Name>k__BackingField;

		// Token: 0x04000021 RID: 33
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000021")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private StaticAccessorType <Type>k__BackingField;
	}
}
