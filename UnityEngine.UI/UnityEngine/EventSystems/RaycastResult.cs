using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000BC RID: 188
	[Token(Token = "0x200006D")]
	public struct RaycastResult
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001A0")]
		public GameObject gameObject
		{
			[Token(Token = "0x60005F3")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
			[Token(Token = "0x60005F4")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x00004848 File Offset: 0x00002A48
		[Token(Token = "0x170001A1")]
		public bool isValid
		{
			[Token(Token = "0x60005F5")]
			[Address(RVA = "0x49E110", Offset = "0x49D510", VA = "0x1049E110")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F6")]
		[Address(RVA = "0x49D770", Offset = "0x49CB70", VA = "0x1049D770")]
		public void Clear()
		{
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F7")]
		[Address(RVA = "0x49D890", Offset = "0x49CC90", VA = "0x1049D890", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000305 RID: 773
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000210")]
		private GameObject m_GameObject;

		// Token: 0x04000306 RID: 774
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x4000211")]
		public BaseRaycaster module;

		// Token: 0x04000307 RID: 775
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000212")]
		public float distance;

		// Token: 0x04000308 RID: 776
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000213")]
		public float index;

		// Token: 0x04000309 RID: 777
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000214")]
		public int depth;

		// Token: 0x0400030A RID: 778
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000215")]
		public int sortingLayer;

		// Token: 0x0400030B RID: 779
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000216")]
		public int sortingOrder;

		// Token: 0x0400030C RID: 780
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000217")]
		public Vector3 worldPosition;

		// Token: 0x0400030D RID: 781
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000218")]
		public Vector3 worldNormal;

		// Token: 0x0400030E RID: 782
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000219")]
		public Vector2 screenPosition;

		// Token: 0x0400030F RID: 783
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400021A")]
		public int displayIndex;
	}
}
