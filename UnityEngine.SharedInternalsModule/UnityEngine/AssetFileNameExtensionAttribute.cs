using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[Token(Token = "0x2000002")]
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Class)]
	internal sealed class AssetFileNameExtensionAttribute : Attribute
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000001")]
		[Address(RVA = "0x1CA790", Offset = "0x1C9B90", VA = "0x101CA790")]
		public AssetFileNameExtensionAttribute(string preferredExtension, params string[] otherExtensions)
		{
		}

		// Token: 0x04000001 RID: 1
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000001")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private readonly string <preferredExtension>k__BackingField;

		// Token: 0x04000002 RID: 2
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000002")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private readonly IEnumerable<string> <otherExtensions>k__BackingField;
	}
}
