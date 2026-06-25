using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[VisibleToOtherModules]
	internal class NativeConditionalAttribute : Attribute
	{
		// Token: 0x17000003 RID: 3
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000003")]
		public string Condition
		{
			[Token(Token = "0x600000C")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000004")]
		public string StubReturnStatement
		{
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000005 RID: 5
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000005")]
		public bool Enabled
		{
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x106E6E0", Offset = "0x106DAE0", VA = "0x1106E6E0")]
		public NativeConditionalAttribute(string condition)
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x106E6B0", Offset = "0x106DAB0", VA = "0x1106E6B0")]
		public NativeConditionalAttribute(string condition, string stubReturnStatement)
		{
		}

		// Token: 0x04000005 RID: 5
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000005")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <Condition>k__BackingField;

		// Token: 0x04000006 RID: 6
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000006")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <StubReturnStatement>k__BackingField;

		// Token: 0x04000007 RID: 7
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000007")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <Enabled>k__BackingField;
	}
}
