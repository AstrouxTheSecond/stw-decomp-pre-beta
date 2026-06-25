using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000EA RID: 234
	[Token(Token = "0x20000EA")]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x1E810", Offset = "0x1DC10")]
	[Attribute(Name = "NativeClassAttribute", RVA = "0x1E810", Offset = "0x1DC10")]
	public sealed class RectTransform : Transform
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000637 RID: 1591 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000638 RID: 1592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x14000002")]
		public static event RectTransform.ReapplyDrivenProperties reapplyDrivenProperties
		{
			[Token(Token = "0x6000637")]
			[Address(RVA = "0xA2C6A0", Offset = "0xA2BAA0", VA = "0x10A2C6A0")]
			[CompilerGenerated]
			add
			{
			}
			[Token(Token = "0x6000638")]
			[Address(RVA = "0xA2CBD0", Offset = "0xA2BFD0", VA = "0x10A2CBD0")]
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x00005A48 File Offset: 0x00003C48
		[Token(Token = "0x1700015C")]
		public Rect rect
		{
			[Token(Token = "0x6000639")]
			[Address(RVA = "0xA2CB20", Offset = "0xA2BF20", VA = "0x10A2CB20")]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x00005A60 File Offset: 0x00003C60
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015D")]
		public Vector2 anchorMin
		{
			[Token(Token = "0x600063A")]
			[Address(RVA = "0xA2C7C0", Offset = "0xA2BBC0", VA = "0x10A2C7C0")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600063B")]
			[Address(RVA = "0xA2CCE0", Offset = "0xA2C0E0", VA = "0x10A2CCE0")]
			set
			{
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00005A78 File Offset: 0x00003C78
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015E")]
		public Vector2 anchorMax
		{
			[Token(Token = "0x600063C")]
			[Address(RVA = "0xA2C750", Offset = "0xA2BB50", VA = "0x10A2C750")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600063D")]
			[Address(RVA = "0xA2CC80", Offset = "0xA2C080", VA = "0x10A2CC80")]
			set
			{
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x00005A90 File Offset: 0x00003C90
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015F")]
		public Vector2 anchoredPosition
		{
			[Token(Token = "0x600063E")]
			[Address(RVA = "0xA2C830", Offset = "0xA2BC30", VA = "0x10A2C830")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600063F")]
			[Address(RVA = "0xA2CDF0", Offset = "0xA2C1F0", VA = "0x10A2CDF0")]
			set
			{
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00005AA8 File Offset: 0x00003CA8
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000160")]
		public Vector2 sizeDelta
		{
			[Token(Token = "0x6000640")]
			[Address(RVA = "0xA2CB90", Offset = "0xA2BF90", VA = "0x10A2CB90")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000641")]
			[Address(RVA = "0xA2D320", Offset = "0xA2C720", VA = "0x10A2D320")]
			set
			{
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00005AC0 File Offset: 0x00003CC0
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000161")]
		public Vector2 pivot
		{
			[Token(Token = "0x6000642")]
			[Address(RVA = "0xA2CAB0", Offset = "0xA2BEB0", VA = "0x10A2CAB0")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000643")]
			[Address(RVA = "0xA2D2C0", Offset = "0xA2C6C0", VA = "0x10A2D2C0")]
			set
			{
			}
		}

		// Token: 0x17000162 RID: 354
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000162")]
		public Vector3 anchoredPosition3D
		{
			[Token(Token = "0x6000644")]
			[Address(RVA = "0xA2CD10", Offset = "0xA2C110", VA = "0x10A2CD10")]
			set
			{
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x00005AD8 File Offset: 0x00003CD8
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000163")]
		public Vector2 offsetMin
		{
			[Token(Token = "0x6000645")]
			[Address(RVA = "0xA2C980", Offset = "0xA2BD80", VA = "0x10A2C980")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000646")]
			[Address(RVA = "0xA2D050", Offset = "0xA2C450", VA = "0x10A2D050")]
			set
			{
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x00005AF0 File Offset: 0x00003CF0
		// (set) Token: 0x06000648 RID: 1608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000164")]
		public Vector2 offsetMax
		{
			[Token(Token = "0x6000647")]
			[Address(RVA = "0xA2C870", Offset = "0xA2BC70", VA = "0x10A2C870")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000648")]
			[Address(RVA = "0xA2CE20", Offset = "0xA2C220", VA = "0x10A2CE20")]
			set
			{
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000649")]
		[Address(RVA = "0xA2BE20", Offset = "0xA2B220", VA = "0x10A2BE20")]
		public void GetLocalCorners(Vector3[] fourCornersArray)
		{
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064A")]
		[Address(RVA = "0xA2C230", Offset = "0xA2B630", VA = "0x10A2C230")]
		public void GetWorldCorners(Vector3[] fourCornersArray)
		{
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064B")]
		[Address(RVA = "0xA2C3A0", Offset = "0xA2B7A0", VA = "0x10A2C3A0")]
		public void SetSizeWithCurrentAnchors(RectTransform.Axis axis, float size)
		{
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064C")]
		[Address(RVA = "0xA2C360", Offset = "0xA2B760", VA = "0x10A2C360")]
		[RequiredByNativeCode]
		internal static void SendReapplyDrivenProperties(RectTransform driven)
		{
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00005B08 File Offset: 0x00003D08
		[Token(Token = "0x600064D")]
		[Address(RVA = "0xA2C070", Offset = "0xA2B470", VA = "0x10A2C070")]
		private Vector2 GetParentSize()
		{
			return default(Vector2);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064E")]
		[Address(RVA = "0xA2CAF0", Offset = "0xA2BEF0", VA = "0x10A2CAF0")]
		private void get_rect_Injected(out Rect ret)
		{
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600064F")]
		[Address(RVA = "0xA2C790", Offset = "0xA2BB90", VA = "0x10A2C790")]
		private void get_anchorMin_Injected(out Vector2 ret)
		{
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000650")]
		[Address(RVA = "0xA2CCB0", Offset = "0xA2C0B0", VA = "0x10A2CCB0")]
		private void set_anchorMin_Injected(ref Vector2 value)
		{
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000651")]
		[Address(RVA = "0xA2C720", Offset = "0xA2BB20", VA = "0x10A2C720")]
		private void get_anchorMax_Injected(out Vector2 ret)
		{
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000652")]
		[Address(RVA = "0xA2CC50", Offset = "0xA2C050", VA = "0x10A2CC50")]
		private void set_anchorMax_Injected(ref Vector2 value)
		{
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000653")]
		[Address(RVA = "0xA2C800", Offset = "0xA2BC00", VA = "0x10A2C800")]
		private void get_anchoredPosition_Injected(out Vector2 ret)
		{
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000654")]
		[Address(RVA = "0xA2CDC0", Offset = "0xA2C1C0", VA = "0x10A2CDC0")]
		private void set_anchoredPosition_Injected(ref Vector2 value)
		{
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000655")]
		[Address(RVA = "0xA2CB60", Offset = "0xA2BF60", VA = "0x10A2CB60")]
		private void get_sizeDelta_Injected(out Vector2 ret)
		{
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000656")]
		[Address(RVA = "0xA2D2F0", Offset = "0xA2C6F0", VA = "0x10A2D2F0")]
		private void set_sizeDelta_Injected(ref Vector2 value)
		{
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000657")]
		[Address(RVA = "0xA2CA80", Offset = "0xA2BE80", VA = "0x10A2CA80")]
		private void get_pivot_Injected(out Vector2 ret)
		{
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000658")]
		[Address(RVA = "0xA2D290", Offset = "0xA2C690", VA = "0x10A2D290")]
		private void set_pivot_Injected(ref Vector2 value)
		{
		}

		// Token: 0x040003D9 RID: 985
		[Token(Token = "0x40003D9")]
		[CompilerGenerated]
		[Attribute(Name = "DebuggerBrowsableAttribute", RVA = "0x4F60", Offset = "0x4360")]
		private static RectTransform.ReapplyDrivenProperties reapplyDrivenProperties;

		// Token: 0x020000EB RID: 235
		[Token(Token = "0x20000EB")]
		public enum Axis
		{
			// Token: 0x040003DB RID: 987
			[Token(Token = "0x40003DB")]
			Horizontal,
			// Token: 0x040003DC RID: 988
			[Token(Token = "0x40003DC")]
			Vertical
		}

		// Token: 0x020000EC RID: 236
		// (Invoke) Token: 0x0600065A RID: 1626
		[Token(Token = "0x20000EC")]
		public delegate void ReapplyDrivenProperties(RectTransform driven);
	}
}
