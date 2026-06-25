using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000D3 RID: 211
	[Token(Token = "0x20000D3")]
	public class WaitForSecondsRealtime : CustomYieldInstruction
	{
		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00005490 File Offset: 0x00003690
		// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012E")]
		public float waitTime
		{
			[Token(Token = "0x60005C3")]
			[Address(RVA = "0x1A63F0", Offset = "0x1A57F0", VA = "0x101A63F0")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60005C4")]
			[Address(RVA = "0x1A6640", Offset = "0x1A5A40", VA = "0x101A6640")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000054A8 File Offset: 0x000036A8
		[Token(Token = "0x1700012F")]
		public override bool keepWaiting
		{
			[Token(Token = "0x60005C5")]
			[Address(RVA = "0xCAF750", Offset = "0xCAEB50", VA = "0x10CAF750", Slot = "7")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0xCAF720", Offset = "0xCAEB20", VA = "0x10CAF720")]
		public WaitForSecondsRealtime(float time)
		{
		}

		// Token: 0x04000396 RID: 918
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000396")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private float <waitTime>k__BackingField;

		// Token: 0x04000397 RID: 919
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000397")]
		private float m_WaitUntilTime;
	}
}
