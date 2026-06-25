using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	[VisibleToOtherModules]
	internal class NativeThrowsAttribute : Attribute
	{
		// Token: 0x17000014 RID: 20
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000014")]
		public bool ThrowsException
		{
			[Token(Token = "0x6000036")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x106E9A0", Offset = "0x106DDA0", VA = "0x1106E9A0")]
		public NativeThrowsAttribute()
		{
		}

		// Token: 0x04000022 RID: 34
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000022")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <ThrowsException>k__BackingField;
	}
}
