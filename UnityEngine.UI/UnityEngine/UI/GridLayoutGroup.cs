using System;
using Cpp2IlInjected;

namespace UnityEngine.UI
{
	// Token: 0x0200003F RID: 63
	[Token(Token = "0x200001C")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x268B0", Offset = "0x25CB0")]
	public class GridLayoutGroup : LayoutGroup
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00002DF0 File Offset: 0x00000FF0
		// (set) Token: 0x06000267 RID: 615 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000097")]
		public GridLayoutGroup.Corner startCorner
		{
			[Token(Token = "0x6000227")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return GridLayoutGroup.Corner.UpperLeft;
			}
			[Token(Token = "0x6000228")]
			[Address(RVA = "0x801DF0", Offset = "0x8011F0", VA = "0x10801DF0")]
			set
			{
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00002E08 File Offset: 0x00001008
		// (set) Token: 0x06000269 RID: 617 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000098")]
		public GridLayoutGroup.Axis startAxis
		{
			[Token(Token = "0x6000229")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00")]
			get
			{
				return GridLayoutGroup.Axis.Horizontal;
			}
			[Token(Token = "0x600022A")]
			[Address(RVA = "0x801DB0", Offset = "0x8011B0", VA = "0x10801DB0")]
			set
			{
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00002E20 File Offset: 0x00001020
		// (set) Token: 0x0600026B RID: 619 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000099")]
		public Vector2 cellSize
		{
			[Token(Token = "0x600022B")]
			[Address(RVA = "0x801C20", Offset = "0x801020", VA = "0x10801C20")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600022C")]
			[Address(RVA = "0x801C80", Offset = "0x801080", VA = "0x10801C80")]
			set
			{
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00002E38 File Offset: 0x00001038
		// (set) Token: 0x0600026D RID: 621 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009A")]
		public Vector2 spacing
		{
			[Token(Token = "0x600022D")]
			[Address(RVA = "0x801C50", Offset = "0x801050", VA = "0x10801C50")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600022E")]
			[Address(RVA = "0x801D70", Offset = "0x801170", VA = "0x10801D70")]
			set
			{
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00002E50 File Offset: 0x00001050
		// (set) Token: 0x0600026F RID: 623 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009B")]
		public GridLayoutGroup.Constraint constraint
		{
			[Token(Token = "0x600022F")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370")]
			get
			{
				return GridLayoutGroup.Constraint.Flexible;
			}
			[Token(Token = "0x6000230")]
			[Address(RVA = "0x801D30", Offset = "0x801130", VA = "0x10801D30")]
			set
			{
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00002E68 File Offset: 0x00001068
		// (set) Token: 0x06000271 RID: 625 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700009C")]
		public int constraintCount
		{
			[Token(Token = "0x6000231")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000232")]
			[Address(RVA = "0x801CC0", Offset = "0x8010C0", VA = "0x10801CC0")]
			set
			{
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x801B60", Offset = "0x800F60", VA = "0x10801B60")]
		protected GridLayoutGroup()
		{
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x801000", Offset = "0x800400", VA = "0x10801000", Slot = "28")]
		public override void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000235")]
		[Address(RVA = "0x8011E0", Offset = "0x8005E0", VA = "0x108011E0", Slot = "29")]
		public override void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x801B20", Offset = "0x800F20", VA = "0x10801B20", Slot = "37")]
		public override void SetLayoutHorizontal()
		{
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x801B40", Offset = "0x800F40", VA = "0x10801B40", Slot = "38")]
		public override void SetLayoutVertical()
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x8013F0", Offset = "0x8007F0", VA = "0x108013F0")]
		private void SetCellsAlongAxis(int axis)
		{
		}

		// Token: 0x0400014A RID: 330
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000CD")]
		[SerializeField]
		protected GridLayoutGroup.Corner m_StartCorner;

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000CE")]
		[SerializeField]
		protected GridLayoutGroup.Axis m_StartAxis;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000CF")]
		[SerializeField]
		protected Vector2 m_CellSize;

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40000D0")]
		[SerializeField]
		protected Vector2 m_Spacing;

		// Token: 0x0400014E RID: 334
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40000D1")]
		[SerializeField]
		protected GridLayoutGroup.Constraint m_Constraint;

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40000D2")]
		[SerializeField]
		protected int m_ConstraintCount;

		// Token: 0x02000040 RID: 64
		[Token(Token = "0x2000097")]
		public enum Corner
		{
			// Token: 0x04000151 RID: 337
			[Token(Token = "0x40002A3")]
			UpperLeft,
			// Token: 0x04000152 RID: 338
			[Token(Token = "0x40002A4")]
			UpperRight,
			// Token: 0x04000153 RID: 339
			[Token(Token = "0x40002A5")]
			LowerLeft,
			// Token: 0x04000154 RID: 340
			[Token(Token = "0x40002A6")]
			LowerRight
		}

		// Token: 0x02000041 RID: 65
		[Token(Token = "0x2000098")]
		public enum Axis
		{
			// Token: 0x04000156 RID: 342
			[Token(Token = "0x40002A8")]
			Horizontal,
			// Token: 0x04000157 RID: 343
			[Token(Token = "0x40002A9")]
			Vertical
		}

		// Token: 0x02000042 RID: 66
		[Token(Token = "0x2000099")]
		public enum Constraint
		{
			// Token: 0x04000159 RID: 345
			[Token(Token = "0x40002AB")]
			Flexible,
			// Token: 0x0400015A RID: 346
			[Token(Token = "0x40002AC")]
			FixedColumnCount,
			// Token: 0x0400015B RID: 347
			[Token(Token = "0x40002AD")]
			FixedRowCount
		}
	}
}
