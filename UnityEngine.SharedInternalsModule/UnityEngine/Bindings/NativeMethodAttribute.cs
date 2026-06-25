using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.Bindings
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	[VisibleToOtherModules]
	internal class NativeMethodAttribute : Attribute
	{
		// Token: 0x17000009 RID: 9
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000009")]
		public string Name
		{
			[Token(Token = "0x6000017")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0", Slot = "7")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000A")]
		public bool IsThreadSafe
		{
			[Token(Token = "0x6000018")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0", Slot = "8")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000B")]
		public bool IsFreeFunction
		{
			[Token(Token = "0x6000019")]
			[Address(RVA = "0x6406F0", Offset = "0x63FAF0", VA = "0x106406F0", Slot = "9")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000C")]
		public bool ThrowsException
		{
			[Token(Token = "0x600001A")]
			[Address(RVA = "0x6406D0", Offset = "0x63FAD0", VA = "0x106406D0", Slot = "10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700000D")]
		public bool HasExplicitThis
		{
			[Token(Token = "0x600001B")]
			[Address(RVA = "0x6406E0", Offset = "0x63FAE0", VA = "0x106406E0", Slot = "11")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001C")]
		[Address(RVA = "0x1A9400", Offset = "0x1A8800", VA = "0x101A9400")]
		public NativeMethodAttribute()
		{
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001D")]
		[Address(RVA = "0x106E7B0", Offset = "0x106DBB0", VA = "0x1106E7B0")]
		public NativeMethodAttribute(string name)
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001E")]
		[Address(RVA = "0x106E860", Offset = "0x106DC60", VA = "0x1106E860")]
		public NativeMethodAttribute(string name, bool isFreeFunction)
		{
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600001F")]
		[Address(RVA = "0x106E880", Offset = "0x106DC80", VA = "0x1106E880")]
		public NativeMethodAttribute(string name, bool isFreeFunction, bool isThreadSafe)
		{
		}

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400000B")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private string <Name>k__BackingField;

		// Token: 0x0400000C RID: 12
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400000C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <IsThreadSafe>k__BackingField;

		// Token: 0x0400000D RID: 13
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x400000D")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <IsFreeFunction>k__BackingField;

		// Token: 0x0400000E RID: 14
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x400000E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <ThrowsException>k__BackingField;

		// Token: 0x0400000F RID: 15
		[FieldOffset(Offset = "0xF")]
		[Token(Token = "0x400000F")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <HasExplicitThis>k__BackingField;
	}
}
