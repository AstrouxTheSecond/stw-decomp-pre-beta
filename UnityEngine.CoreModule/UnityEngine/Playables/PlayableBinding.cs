using System;
using Cpp2IlInjected;
using UnityEngine.Bindings;

namespace UnityEngine.Playables
{
	// Token: 0x02000201 RID: 513
	[Token(Token = "0x2000201")]
	public struct PlayableBinding
	{
		// Token: 0x060008FA RID: 2298 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60008FA")]
		[Address(RVA = "0xA26840", Offset = "0xA25C40", VA = "0x10A26840")]
		static PlayableBinding()
		{
		}

		// Token: 0x040005E9 RID: 1513
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005E9")]
		private string m_StreamName;

		// Token: 0x040005EA RID: 1514
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40005EA")]
		private Object m_SourceObject;

		// Token: 0x040005EB RID: 1515
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005EB")]
		private Type m_SourceBindingType;

		// Token: 0x040005EC RID: 1516
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005EC")]
		private PlayableBinding.CreateOutputMethod m_CreateOutputMethod;

		// Token: 0x040005ED RID: 1517
		[Token(Token = "0x40005ED")]
		public static readonly PlayableBinding[] None;

		// Token: 0x040005EE RID: 1518
		[Token(Token = "0x40005EE")]
		public static readonly double DefaultDuration;

		// Token: 0x02000202 RID: 514
		// (Invoke) Token: 0x060008FC RID: 2300
		[Token(Token = "0x2000202")]
		[VisibleToOtherModules]
		internal delegate PlayableOutput CreateOutputMethod(PlayableGraph graph, string name);
	}
}
