using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro
{
	// Token: 0x020000A4 RID: 164
	[Token(Token = "0x2000072")]
	[RequireComponent(typeof(RectTransform))]
	public class TextContainer : UIBehaviour
	{
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00004758 File Offset: 0x00002958
		// (set) Token: 0x0600062E RID: 1582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014C")]
		public bool hasChanged
		{
			[Token(Token = "0x60005AE")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60005AF")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			set
			{
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00004770 File Offset: 0x00002970
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014D")]
		public Vector2 pivot
		{
			[Token(Token = "0x60005B0")]
			[Address(RVA = "0x31F690", Offset = "0x31EA90", VA = "0x1031F690")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60005B1")]
			[Address(RVA = "0x31FB40", Offset = "0x31EF40", VA = "0x1031FB40")]
			set
			{
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00004788 File Offset: 0x00002988
		// (set) Token: 0x06000632 RID: 1586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014E")]
		public TextContainerAnchors anchorPosition
		{
			[Token(Token = "0x60005B2")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return TextContainerAnchors.TopLeft;
			}
			[Token(Token = "0x60005B3")]
			[Address(RVA = "0x31F820", Offset = "0x31EC20", VA = "0x1031F820")]
			set
			{
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x000047A0 File Offset: 0x000029A0
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700014F")]
		public Rect rect
		{
			[Token(Token = "0x60005B4")]
			[Address(RVA = "0x1CA170", Offset = "0x1C9570", VA = "0x101CA170")]
			get
			{
				return default(Rect);
			}
			[Token(Token = "0x60005B5")]
			[Address(RVA = "0x31FC00", Offset = "0x31F000", VA = "0x1031FC00")]
			set
			{
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x000047B8 File Offset: 0x000029B8
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000150")]
		public Vector2 size
		{
			[Token(Token = "0x60005B6")]
			[Address(RVA = "0x31F730", Offset = "0x31EB30", VA = "0x1031F730")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60005B7")]
			[Address(RVA = "0x31FC50", Offset = "0x31F050", VA = "0x1031FC50")]
			set
			{
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x000047D0 File Offset: 0x000029D0
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000151")]
		public float width
		{
			[Token(Token = "0x60005B8")]
			[Address(RVA = "0x31F800", Offset = "0x31EC00", VA = "0x1031F800")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60005B9")]
			[Address(RVA = "0x31FD80", Offset = "0x31F180", VA = "0x1031FD80")]
			set
			{
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x000047E8 File Offset: 0x000029E8
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000152")]
		public float height
		{
			[Token(Token = "0x60005BA")]
			[Address(RVA = "0x31F640", Offset = "0x31EA40", VA = "0x1031F640")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60005BB")]
			[Address(RVA = "0x31F9C0", Offset = "0x31EDC0", VA = "0x1031F9C0")]
			set
			{
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00004800 File Offset: 0x00002A00
		[Token(Token = "0x17000153")]
		public bool isDefaultWidth
		{
			[Token(Token = "0x60005BC")]
			[Address(RVA = "0x2AFDC0", Offset = "0x2AF1C0", VA = "0x102AFDC0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00004818 File Offset: 0x00002A18
		[Token(Token = "0x17000154")]
		public bool isDefaultHeight
		{
			[Token(Token = "0x60005BD")]
			[Address(RVA = "0x2CC040", Offset = "0x2CB440", VA = "0x102CC040")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00004830 File Offset: 0x00002A30
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000155")]
		public bool isAutoFitting
		{
			[Token(Token = "0x60005BE")]
			[Address(RVA = "0x31F660", Offset = "0x31EA60", VA = "0x1031F660")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60005BF")]
			[Address(RVA = "0x31FAA0", Offset = "0x31EEA0", VA = "0x1031FAA0")]
			set
			{
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000156")]
		public Vector3[] corners
		{
			[Token(Token = "0x60005C0")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000157")]
		public Vector3[] worldCorners
		{
			[Token(Token = "0x60005C1")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x00004848 File Offset: 0x00002A48
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000158")]
		public Vector4 margins
		{
			[Token(Token = "0x60005C2")]
			[Address(RVA = "0x31F670", Offset = "0x31EA70", VA = "0x1031F670")]
			get
			{
				return default(Vector4);
			}
			[Token(Token = "0x60005C3")]
			[Address(RVA = "0x31FAB0", Offset = "0x31EEB0", VA = "0x1031FAB0")]
			set
			{
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000159")]
		public RectTransform rectTransform
		{
			[Token(Token = "0x60005C4")]
			[Address(RVA = "0x31F6C0", Offset = "0x31EAC0", VA = "0x1031F6C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700015A")]
		public TextMeshPro textMeshPro
		{
			[Token(Token = "0x60005C5")]
			[Address(RVA = "0x31F790", Offset = "0x31EB90", VA = "0x1031F790")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C6")]
		[Address(RVA = "0x31E650", Offset = "0x31DA50", VA = "0x1031E650", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C7")]
		[Address(RVA = "0x31EDF0", Offset = "0x31E1F0", VA = "0x1031EDF0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C8")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005C9")]
		[Address(RVA = "0x31EC20", Offset = "0x31E020", VA = "0x1031EC20")]
		private void OnContainerChanged()
		{
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CA")]
		[Address(RVA = "0x31EE00", Offset = "0x31E200", VA = "0x1031EE00", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CB")]
		[Address(RVA = "0x31F180", Offset = "0x31E580", VA = "0x1031F180")]
		private void SetRect(Vector2 size)
		{
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CC")]
		[Address(RVA = "0x31F200", Offset = "0x31E600", VA = "0x1031F200")]
		private void UpdateCorners()
		{
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00004860 File Offset: 0x00002A60
		[Token(Token = "0x60005CD")]
		[Address(RVA = "0x31EAC0", Offset = "0x31DEC0", VA = "0x1031EAC0")]
		private Vector2 GetPivot(TextContainerAnchors anchor)
		{
			return default(Vector2);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00004878 File Offset: 0x00002A78
		[Token(Token = "0x60005CE")]
		[Address(RVA = "0x31E6E0", Offset = "0x31DAE0", VA = "0x1031E6E0")]
		private TextContainerAnchors GetAnchorPosition(Vector2 pivot)
		{
			return TextContainerAnchors.TopLeft;
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005CF")]
		[Address(RVA = "0x31F5D0", Offset = "0x31E9D0", VA = "0x1031F5D0")]
		public TextContainer()
		{
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60005D0")]
		[Address(RVA = "0x31F560", Offset = "0x31E960", VA = "0x1031F560")]
		static TextContainer()
		{
		}

		// Token: 0x040005F9 RID: 1529
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400055E")]
		private bool m_hasChanged;

		// Token: 0x040005FA RID: 1530
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400055F")]
		[SerializeField]
		private Vector2 m_pivot;

		// Token: 0x040005FB RID: 1531
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000560")]
		[SerializeField]
		private TextContainerAnchors m_anchorPosition;

		// Token: 0x040005FC RID: 1532
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000561")]
		[SerializeField]
		private Rect m_rect;

		// Token: 0x040005FD RID: 1533
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000562")]
		private bool m_isDefaultWidth;

		// Token: 0x040005FE RID: 1534
		[FieldOffset(Offset = "0x2D")]
		[Token(Token = "0x4000563")]
		private bool m_isDefaultHeight;

		// Token: 0x040005FF RID: 1535
		[FieldOffset(Offset = "0x2E")]
		[Token(Token = "0x4000564")]
		private bool m_isAutoFitting;

		// Token: 0x04000600 RID: 1536
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000565")]
		private Vector3[] m_corners;

		// Token: 0x04000601 RID: 1537
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000566")]
		private Vector3[] m_worldCorners;

		// Token: 0x04000602 RID: 1538
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000567")]
		[SerializeField]
		private Vector4 m_margins;

		// Token: 0x04000603 RID: 1539
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000568")]
		private RectTransform m_rectTransform;

		// Token: 0x04000604 RID: 1540
		[Token(Token = "0x4000569")]
		private static Vector2 k_defaultSize;

		// Token: 0x04000605 RID: 1541
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400056A")]
		private TextMeshPro m_textMeshPro;
	}
}
