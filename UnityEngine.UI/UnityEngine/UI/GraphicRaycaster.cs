using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x2000012")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x24610", Offset = "0x23A10")]
	[RequireComponent(typeof(Canvas))]
	public class GraphicRaycaster : BaseRaycaster
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000024C0 File Offset: 0x000006C0
		[Token(Token = "0x17000038")]
		public override int sortOrderPriority
		{
			[Token(Token = "0x60000ED")]
			[Address(RVA = "0x7FDCF0", Offset = "0x7FD0F0", VA = "0x107FDCF0", Slot = "20")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000118 RID: 280 RVA: 0x000024D8 File Offset: 0x000006D8
		[Token(Token = "0x17000039")]
		public override int renderOrderPriority
		{
			[Token(Token = "0x60000EE")]
			[Address(RVA = "0x7FDC80", Offset = "0x7FD080", VA = "0x107FDC80", Slot = "21")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000024F0 File Offset: 0x000006F0
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700003A")]
		public bool ignoreReversedGraphics
		{
			[Token(Token = "0x60000EF")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000F0")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700003B")]
		public GraphicRaycaster.BlockingObjects blockingObjects
		{
			[Token(Token = "0x60000F1")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return GraphicRaycaster.BlockingObjects.None;
			}
			[Token(Token = "0x60000F2")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0x7FDA40", Offset = "0x7FCE40", VA = "0x107FDA40")]
		protected GraphicRaycaster()
		{
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003C")]
		private Canvas canvas
		{
			[Token(Token = "0x60000F4")]
			[Address(RVA = "0x7FDAB0", Offset = "0x7FCEB0", VA = "0x107FDAB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x7FC330", Offset = "0x7FB730", VA = "0x107FC330", Slot = "17")]
		public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003D")]
		public override Camera eventCamera
		{
			[Token(Token = "0x60000F6")]
			[Address(RVA = "0x7FDB30", Offset = "0x7FCF30", VA = "0x107FDB30", Slot = "18")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x7FD5E0", Offset = "0x7FC9E0", VA = "0x107FD5E0")]
		private static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x7FD9F0", Offset = "0x7FCDF0", VA = "0x107FD9F0")]
		static GraphicRaycaster()
		{
		}

		// Token: 0x0400007C RID: 124
		[Token(Token = "0x4000062")]
		protected const int kNoEventMaskSet = -1;

		// Token: 0x0400007D RID: 125
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000063")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24750", Offset = "0x23B50")]
		private bool m_IgnoreReversedGraphics;

		// Token: 0x0400007E RID: 126
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000064")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24790", Offset = "0x23B90")]
		private GraphicRaycaster.BlockingObjects m_BlockingObjects;

		// Token: 0x0400007F RID: 127
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000065")]
		[SerializeField]
		protected LayerMask m_BlockingMask;

		// Token: 0x04000080 RID: 128
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000066")]
		private Canvas m_Canvas;

		// Token: 0x04000081 RID: 129
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000067")]
		[NonSerialized]
		private List<Graphic> m_RaycastResults;

		// Token: 0x04000082 RID: 130
		[Token(Token = "0x4000068")]
		[NonSerialized]
		private static readonly List<Graphic> s_SortedGraphics;

		// Token: 0x0200001E RID: 30
		[Token(Token = "0x200007F")]
		public enum BlockingObjects
		{
			// Token: 0x04000084 RID: 132
			[Token(Token = "0x4000240")]
			None,
			// Token: 0x04000085 RID: 133
			[Token(Token = "0x4000241")]
			TwoD,
			// Token: 0x04000086 RID: 134
			[Token(Token = "0x4000242")]
			ThreeD,
			// Token: 0x04000087 RID: 135
			[Token(Token = "0x4000243")]
			All
		}

		// Token: 0x0200001F RID: 31
		[Token(Token = "0x2000080")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x06000123 RID: 291 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x600064C")]
			[Address(RVA = "0x8156C0", Offset = "0x814AC0", VA = "0x108156C0")]
			static <>c()
			{
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600064D")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x06000125 RID: 293 RVA: 0x00002520 File Offset: 0x00000720
			[Token(Token = "0x600064E")]
			[Address(RVA = "0x815650", Offset = "0x814A50", VA = "0x10815650")]
			internal int <Raycast>b__24_0(Graphic g1, Graphic g2)
			{
				return 0;
			}

			// Token: 0x04000088 RID: 136
			[Token(Token = "0x4000244")]
			public static readonly GraphicRaycaster.<>c <>9;

			// Token: 0x04000089 RID: 137
			[Token(Token = "0x4000245")]
			public static Comparison<Graphic> <>9__24_0;
		}
	}
}
