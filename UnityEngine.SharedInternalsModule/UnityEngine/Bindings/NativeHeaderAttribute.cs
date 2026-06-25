using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x200000A")]
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	internal class NativeHeaderAttribute : Attribute
	{
		// Token: 0x17000006 RID: 6
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000006")]
		public string Header
		{
			[Token(Token = "0x6000011")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x106E700", Offset = "0x106DB00", VA = "0x1106E700")]
		public NativeHeaderAttribute(string header)
		{
		}

		// Token: 0x04000008 RID: 8
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000008")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <Header>k__BackingField;
	}
}
