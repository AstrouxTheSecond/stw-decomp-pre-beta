using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000019 RID: 25
	[Token(Token = "0x2000019")]
	internal class RepaintData
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002328 File Offset: 0x00000528
		[Token(Token = "0x17000019")]
		public Matrix4x4 currentOffset
		{
			[Token(Token = "0x600005A")]
			[Address(RVA = "0x374E10", Offset = "0x374210", VA = "0x10374E10")]
			[CompilerGenerated]
			get
			{
				return default(Matrix4x4);
			}
		}

		// Token: 0x1700001A RID: 26
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700001A")]
		public Event repaintEvent
		{
			[Token(Token = "0x600005B")]
			[Address(RVA = "0x1DBE50", Offset = "0x1DB250", VA = "0x101DBE50")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x04000051 RID: 81
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000051")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x6360", Offset = "0x5760")]
		private Matrix4x4 <currentOffset>k__BackingField;

		// Token: 0x04000052 RID: 82
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000052")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private Event <repaintEvent>k__BackingField;
	}
}
