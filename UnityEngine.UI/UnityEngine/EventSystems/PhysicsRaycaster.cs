using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000C0 RID: 192
	[Token(Token = "0x2000071")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x35A30", Offset = "0x34E30")]
	[RequireComponent(typeof(Camera))]
	public class PhysicsRaycaster : BaseRaycaster
	{
		// Token: 0x060006A7 RID: 1703 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x49ACF0", Offset = "0x49A0F0", VA = "0x1049ACF0")]
		protected PhysicsRaycaster()
		{
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001A7")]
		public override Camera eventCamera
		{
			[Token(Token = "0x600060B")]
			[Address(RVA = "0x49B5C0", Offset = "0x49A9C0", VA = "0x1049B5C0", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x000048A8 File Offset: 0x00002AA8
		[Token(Token = "0x170001A8")]
		public virtual int depth
		{
			[Token(Token = "0x600060C")]
			[Address(RVA = "0x49B510", Offset = "0x49A910", VA = "0x1049B510", Slot = "22")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x000048C0 File Offset: 0x00002AC0
		[Token(Token = "0x170001A9")]
		public int finalEventMask
		{
			[Token(Token = "0x600060D")]
			[Address(RVA = "0x49B640", Offset = "0x49AA40", VA = "0x1049B640")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x000048D8 File Offset: 0x00002AD8
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001AA")]
		public LayerMask eventMask
		{
			[Token(Token = "0x600060E")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return default(LayerMask);
			}
			[Token(Token = "0x600060F")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x000048F0 File Offset: 0x00002AF0
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001AB")]
		public int maxRayIntersections
		{
			[Token(Token = "0x6000610")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000611")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00004908 File Offset: 0x00002B08
		[Token(Token = "0x6000612")]
		[Address(RVA = "0x49AD20", Offset = "0x49A120", VA = "0x1049AD20")]
		protected bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane)
		{
			return default(bool);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000613")]
		[Address(RVA = "0x49B110", Offset = "0x49A510", VA = "0x1049B110", Slot = "17")]
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}

		// Token: 0x04000313 RID: 787
		[Token(Token = "0x400021E")]
		protected const int kNoEventMaskSet = -1;

		// Token: 0x04000314 RID: 788
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400021F")]
		protected Camera m_EventCamera;

		// Token: 0x04000315 RID: 789
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000220")]
		[SerializeField]
		protected LayerMask m_EventMask;

		// Token: 0x04000316 RID: 790
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000221")]
		[SerializeField]
		protected int m_MaxRayIntersections;

		// Token: 0x04000317 RID: 791
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000222")]
		protected int m_LastMaxRayIntersections;

		// Token: 0x04000318 RID: 792
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000223")]
		private RaycastHit[] m_Hits;

		// Token: 0x020000C1 RID: 193
		[Token(Token = "0x20000C3")]
		private class RaycastHitComparer : IComparer<RaycastHit>
		{
			// Token: 0x060006B1 RID: 1713 RVA: 0x00004920 File Offset: 0x00002B20
			[Token(Token = "0x60006BF")]
			[Address(RVA = "0x49D6D0", Offset = "0x49CAD0", VA = "0x1049D6D0", Slot = "4")]
			public int Compare(RaycastHit x, RaycastHit y)
			{
				return 0;
			}

			// Token: 0x060006B2 RID: 1714 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006C0")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public RaycastHitComparer()
			{
			}

			// Token: 0x060006B3 RID: 1715 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60006C1")]
			[Address(RVA = "0x49D720", Offset = "0x49CB20", VA = "0x1049D720")]
			static RaycastHitComparer()
			{
			}

			// Token: 0x04000319 RID: 793
			[Token(Token = "0x400031A")]
			public static PhysicsRaycaster.RaycastHitComparer instance;
		}
	}
}
