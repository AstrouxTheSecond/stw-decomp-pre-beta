using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000F RID: 15
	[Token(Token = "0x200000F")]
	[VisibleToOtherModules]
	internal class NativePropertyAttribute : NativeMethodAttribute
	{
		// Token: 0x1700000E RID: 14
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000E")]
		public TargetType TargetType
		{
			[Token(Token = "0x6000020")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000021")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public NativePropertyAttribute()
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000022")]
		[Address(RVA = "0x106E990", Offset = "0x106DD90", VA = "0x1106E990")]
		public NativePropertyAttribute(string name)
		{
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000023")]
		[Address(RVA = "0x106E960", Offset = "0x106DD60", VA = "0x1106E960")]
		public NativePropertyAttribute(string name, bool isFree, TargetType targetType)
		{
		}

		// Token: 0x04000013 RID: 19
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000013")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private TargetType <TargetType>k__BackingField;
	}
}
