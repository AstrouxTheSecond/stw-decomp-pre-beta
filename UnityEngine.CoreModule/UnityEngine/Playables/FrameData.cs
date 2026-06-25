using System;
using Cpp2IlInjected;

namespace UnityEngine.Playables
{
	// Token: 0x020001F9 RID: 505
	[Token(Token = "0x20001F9")]
	public struct FrameData
	{
		// Token: 0x040005D7 RID: 1495
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005D7")]
		internal ulong m_FrameID;

		// Token: 0x040005D8 RID: 1496
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005D8")]
		internal double m_DeltaTime;

		// Token: 0x040005D9 RID: 1497
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005D9")]
		internal float m_Weight;

		// Token: 0x040005DA RID: 1498
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005DA")]
		internal float m_EffectiveWeight;

		// Token: 0x040005DB RID: 1499
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005DB")]
		internal double m_EffectiveParentDelay;

		// Token: 0x040005DC RID: 1500
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005DC")]
		internal float m_EffectiveParentSpeed;

		// Token: 0x040005DD RID: 1501
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40005DD")]
		internal float m_EffectiveSpeed;

		// Token: 0x040005DE RID: 1502
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005DE")]
		internal FrameData.Flags m_Flags;

		// Token: 0x040005DF RID: 1503
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40005DF")]
		internal PlayableOutput m_Output;

		// Token: 0x020001FA RID: 506
		[Token(Token = "0x20001FA")]
		[Flags]
		internal enum Flags
		{
			// Token: 0x040005E1 RID: 1505
			[Token(Token = "0x40005E1")]
			Evaluate = 1,
			// Token: 0x040005E2 RID: 1506
			[Token(Token = "0x40005E2")]
			SeekOccured = 2,
			// Token: 0x040005E3 RID: 1507
			[Token(Token = "0x40005E3")]
			Loop = 4,
			// Token: 0x040005E4 RID: 1508
			[Token(Token = "0x40005E4")]
			Hold = 8,
			// Token: 0x040005E5 RID: 1509
			[Token(Token = "0x40005E5")]
			EffectivePlayStateDelayed = 16,
			// Token: 0x040005E6 RID: 1510
			[Token(Token = "0x40005E6")]
			EffectivePlayStatePlaying = 32
		}
	}
}
