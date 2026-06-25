using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x0200000E RID: 14
	[Token(Token = "0x200000E")]
	public class FocusChangeDirection
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700000A")]
		public static FocusChangeDirection unspecified
		{
			[Token(Token = "0x6000027")]
			[Address(RVA = "0x36BB40", Offset = "0x36AF40", VA = "0x1036BB40")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700000B")]
		public static FocusChangeDirection none
		{
			[Token(Token = "0x6000028")]
			[Address(RVA = "0x36BAA0", Offset = "0x36AEA0", VA = "0x1036BAA0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x1700000C")]
		protected static FocusChangeDirection lastValue
		{
			[Token(Token = "0x6000029")]
			[Address(RVA = "0x36BA50", Offset = "0x36AE50", VA = "0x1036BA50")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600002A")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		protected FocusChangeDirection(int value)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000021D8 File Offset: 0x000003D8
		[Token(Token = "0x600002B")]
		[Address(RVA = "0x36BBE0", Offset = "0x36AFE0", VA = "0x1036BBE0")]
		public static implicit operator int(FocusChangeDirection fcd)
		{
			return 0;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600002C")]
		[Address(RVA = "0x36B990", Offset = "0x36AD90", VA = "0x1036B990")]
		static FocusChangeDirection()
		{
		}

		// Token: 0x0400001C RID: 28
		[Token(Token = "0x400001C")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static readonly FocusChangeDirection <unspecified>k__BackingField;

		// Token: 0x0400001D RID: 29
		[Token(Token = "0x400001D")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static readonly FocusChangeDirection <none>k__BackingField;

		// Token: 0x0400001E RID: 30
		[Token(Token = "0x400001E")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private static readonly FocusChangeDirection <lastValue>k__BackingField;

		// Token: 0x0400001F RID: 31
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400001F")]
		private readonly int m_Value;
	}
}
