using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[VisibleToOtherModules]
	internal struct EventInterests
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002294 File Offset: 0x00000494
		[Token(Token = "0x17000016")]
		public bool wantsMouseMove
		{
			[Token(Token = "0x6000032")]
			[Address(RVA = "0x916F40", Offset = "0x916340", VA = "0x10916F40")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000022AC File Offset: 0x000004AC
		[Token(Token = "0x17000017")]
		public bool wantsMouseEnterLeaveWindow
		{
			[Token(Token = "0x6000033")]
			[Address(RVA = "0xAA8650", Offset = "0xAA7A50", VA = "0x10AA8650")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000022C4 File Offset: 0x000004C4
		[Token(Token = "0x6000034")]
		[Address(RVA = "0xB9A580", Offset = "0xB99980", VA = "0x10B9A580")]
		public bool WantsEvent(EventType type)
		{
			return default(bool);
		}

		// Token: 0x04000032 RID: 50
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000032")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private bool <wantsMouseMove>k__BackingField;

		// Token: 0x04000033 RID: 51
		[FieldOffset(Offset = "0x1")]
		[Token(Token = "0x4000033")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private bool <wantsMouseEnterLeaveWindow>k__BackingField;
	}
}
