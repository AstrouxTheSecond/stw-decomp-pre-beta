using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Provides an abstract base class to create new debugging and tracing switches.</summary>
	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x20000B3")]
	public abstract class Switch
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Switch" /> class.</summary>
		/// <param name="displayName">The name of the switch.</param>
		/// <param name="description">The description for the switch.</param>
		// Token: 0x06000432 RID: 1074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000432")]
		[Address(RVA = "0x84F050", Offset = "0x84E450", VA = "0x1084F050")]
		protected Switch(string displayName, string description)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Switch" /> class, specifying the display name, description, and default value for the switch.</summary>
		/// <param name="displayName">The name of the switch.</param>
		/// <param name="description">The description of the switch.</param>
		/// <param name="defaultSwitchValue">The default value for the switch.</param>
		// Token: 0x06000433 RID: 1075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000433")]
		[Address(RVA = "0x84EEB0", Offset = "0x84E2B0", VA = "0x1084EEB0")]
		protected Switch(string displayName, string description, string defaultSwitchValue)
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000434")]
		[Address(RVA = "0x84F090", Offset = "0x84E490", VA = "0x1084F090")]
		private static void _pruneCachedSwitches()
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000435")]
		[Address(RVA = "0x84EE60", Offset = "0x84E260", VA = "0x1084EE60")]
		static Switch()
		{
		}

		// Token: 0x0400031A RID: 794
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400031A")]
		private readonly string description;

		// Token: 0x0400031B RID: 795
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400031B")]
		private readonly string displayName;

		// Token: 0x0400031C RID: 796
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400031C")]
		private string switchValueString;

		// Token: 0x0400031D RID: 797
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400031D")]
		private string defaultValue;

		// Token: 0x0400031E RID: 798
		[Token(Token = "0x400031E")]
		private static List<WeakReference> switches;

		// Token: 0x0400031F RID: 799
		[Token(Token = "0x400031F")]
		private static int s_LastCollectionCount;
	}
}
