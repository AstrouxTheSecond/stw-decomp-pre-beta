using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x200000B")]
	[VisibleToOtherModules]
	internal class NativeNameAttribute : Attribute
	{
		// Token: 0x17000007 RID: 7
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000007")]
		public string Name
		{
			[Token(Token = "0x6000013")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0x106E8B0", Offset = "0x106DCB0", VA = "0x1106E8B0")]
		public NativeNameAttribute(string name)
		{
		}

		// Token: 0x04000009 RID: 9
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000009")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <Name>k__BackingField;
	}
}
