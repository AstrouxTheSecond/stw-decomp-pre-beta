using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000BF RID: 191
	[Token(Token = "0x2000070")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x35920", Offset = "0x34D20")]
	[RequireComponent(typeof(Camera))]
	public class Physics2DRaycaster : PhysicsRaycaster
	{
		// Token: 0x060006A5 RID: 1701 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x49ACF0", Offset = "0x49A0F0", VA = "0x1049ACF0")]
		protected Physics2DRaycaster()
		{
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x49A750", Offset = "0x499B50", VA = "0x1049A750", Slot = "17")]
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}

		// Token: 0x04000312 RID: 786
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400021D")]
		private RaycastHit2D[] m_Hits;
	}
}
