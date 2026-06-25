using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
	internal sealed class NativeClassAttribute : Attribute
	{
		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000001")]
		private string QualifiedNativeName
		{
			[Token(Token = "0x6000005")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000002 RID: 2
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000002")]
		private string Declaration
		{
			[Token(Token = "0x6000006")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000007")]
		[Address(RVA = "0x106E660", Offset = "0x106DA60", VA = "0x1106E660")]
		public NativeClassAttribute(string qualifiedCppName)
		{
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000008")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public NativeClassAttribute(string qualifiedCppName, string declaration)
		{
		}

		// Token: 0x04000003 RID: 3
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000003")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <QualifiedNativeName>k__BackingField;

		// Token: 0x04000004 RID: 4
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000004")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <Declaration>k__BackingField;
	}
}
