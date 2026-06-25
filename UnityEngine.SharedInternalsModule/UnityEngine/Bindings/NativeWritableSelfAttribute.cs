using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x200000C")]
	[VisibleToOtherModules]
	internal sealed class NativeWritableSelfAttribute : Attribute
	{
		// Token: 0x17000008 RID: 8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000008")]
		public bool WritableSelf
		{
			[Token(Token = "0x6000015")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0x106E9A0", Offset = "0x106DDA0", VA = "0x1106E9A0")]
		public NativeWritableSelfAttribute()
		{
		}

		// Token: 0x0400000A RID: 10
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <WritableSelf>k__BackingField;
	}
}
