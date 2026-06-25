using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x02000012 RID: 18
	[Token(Token = "0x2000012")]
	[VisibleToOtherModules]
	internal class NativeTypeAttribute : Attribute
	{
		// Token: 0x1700000F RID: 15
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000F")]
		public string Header
		{
			[Token(Token = "0x6000025")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000010 RID: 16
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000010")]
		public string IntermediateScriptingStructName
		{
			[Token(Token = "0x6000026")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000011")]
		public CodegenOptions CodegenOptions
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0", Slot = "8")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000028")]
		[Address(RVA = "0x106EA80", Offset = "0x106DE80", VA = "0x1106EA80")]
		public NativeTypeAttribute()
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000029")]
		[Address(RVA = "0x79EA30", Offset = "0x79DE30", VA = "0x1079EA30")]
		public NativeTypeAttribute(CodegenOptions codegenOptions)
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x106E9C0", Offset = "0x106DDC0", VA = "0x1106E9C0")]
		public NativeTypeAttribute(string header)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x106EAA0", Offset = "0x106DEA0", VA = "0x1106EAA0")]
		public NativeTypeAttribute(CodegenOptions codegenOptions, string intermediateStructName)
		{
		}

		// Token: 0x04000018 RID: 24
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000018")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <Header>k__BackingField;

		// Token: 0x04000019 RID: 25
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000019")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private string <IntermediateScriptingStructName>k__BackingField;

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400001A")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private CodegenOptions <CodegenOptions>k__BackingField;
	}
}
