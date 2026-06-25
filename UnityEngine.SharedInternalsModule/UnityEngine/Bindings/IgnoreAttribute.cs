using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	[VisibleToOtherModules]
	internal class IgnoreAttribute : Attribute
	{
		// Token: 0x17000015 RID: 21
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000015")]
		public bool DoesNotContributeToSize
		{
			[Token(Token = "0x6000038")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public IgnoreAttribute()
		{
		}

		// Token: 0x04000023 RID: 35
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000023")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <DoesNotContributeToSize>k__BackingField;
	}
}
