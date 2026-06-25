using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Scripting
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x200001C")]
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface)]
	internal class RequiredByNativeCodeAttribute : Attribute
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public RequiredByNativeCodeAttribute()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1CA090", Offset = "0x1C9490", VA = "0x101CA090")]
		public RequiredByNativeCodeAttribute(string name)
		{
		}

		// Token: 0x17000017 RID: 23
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000017")]
		public string Name
		{
			[Token(Token = "0x600003F")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000018 RID: 24
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000018")]
		public bool Optional
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000019")]
		public bool GenerateProxy
		{
			[Token(Token = "0x6000041")]
			[Address(RVA = "0x6406F0", Offset = "0x63FAF0", VA = "0x106406F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x04000025 RID: 37
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000025")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <Name>k__BackingField;

		// Token: 0x04000026 RID: 38
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000026")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <Optional>k__BackingField;

		// Token: 0x04000027 RID: 39
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x4000027")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <GenerateProxy>k__BackingField;
	}
}
