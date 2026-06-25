using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x02000094 RID: 148
	[Token(Token = "0x200004F")]
	public class PointerEventData : BaseEventData
	{
		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000157")]
		public GameObject pointerEnter
		{
			[Token(Token = "0x60004EA")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60004EB")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000158")]
		public GameObject lastPress
		{
			[Token(Token = "0x60004EC")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60004ED")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000159")]
		public GameObject rawPointerPress
		{
			[Token(Token = "0x60004EE")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60004EF")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015A")]
		public GameObject pointerDrag
		{
			[Token(Token = "0x60004F0")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x60004F1")]
			[Address(RVA = "0x1AC420", Offset = "0x1AB820", VA = "0x101AC420")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000579 RID: 1401 RVA: 0x00004158 File Offset: 0x00002358
		// (set) Token: 0x0600057A RID: 1402 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015B")]
		public RaycastResult pointerCurrentRaycast
		{
			[Token(Token = "0x60004F2")]
			[Address(RVA = "0x49BC20", Offset = "0x49B020", VA = "0x1049BC20")]
			[CompilerGenerated]
			get
			{
				return default(RaycastResult);
			}
			[Token(Token = "0x60004F3")]
			[Address(RVA = "0x49BF00", Offset = "0x49B300", VA = "0x1049BF00")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x00004170 File Offset: 0x00002370
		// (set) Token: 0x0600057C RID: 1404 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015C")]
		public RaycastResult pointerPressRaycast
		{
			[Token(Token = "0x60004F4")]
			[Address(RVA = "0x49BC50", Offset = "0x49B050", VA = "0x1049BC50")]
			[CompilerGenerated]
			get
			{
				return default(RaycastResult);
			}
			[Token(Token = "0x60004F5")]
			[Address(RVA = "0x49BF30", Offset = "0x49B330", VA = "0x1049BF30")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x00004188 File Offset: 0x00002388
		// (set) Token: 0x0600057E RID: 1406 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015D")]
		public bool eligibleForClick
		{
			[Token(Token = "0x60004F6")]
			[Address(RVA = "0x1A24D0", Offset = "0x1A18D0", VA = "0x101A24D0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60004F7")]
			[Address(RVA = "0x49BEE0", Offset = "0x49B2E0", VA = "0x1049BEE0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000041A0 File Offset: 0x000023A0
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015E")]
		public int pointerId
		{
			[Token(Token = "0x60004F8")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x60004F9")]
			[Address(RVA = "0x2C1E40", Offset = "0x2C1240", VA = "0x102C1E40")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x000041B8 File Offset: 0x000023B8
		// (set) Token: 0x06000582 RID: 1410 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015F")]
		public Vector2 position
		{
			[Token(Token = "0x60004FA")]
			[Address(RVA = "0x49BC80", Offset = "0x49B080", VA = "0x1049BC80")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60004FB")]
			[Address(RVA = "0x49BFD0", Offset = "0x49B3D0", VA = "0x1049BFD0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x000041D0 File Offset: 0x000023D0
		// (set) Token: 0x06000584 RID: 1412 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000160")]
		public Vector2 delta
		{
			[Token(Token = "0x60004FC")]
			[Address(RVA = "0x49BB10", Offset = "0x49AF10", VA = "0x1049BB10")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60004FD")]
			[Address(RVA = "0x49BEA0", Offset = "0x49B2A0", VA = "0x1049BEA0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x000041E8 File Offset: 0x000023E8
		// (set) Token: 0x06000586 RID: 1414 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000161")]
		public Vector2 pressPosition
		{
			[Token(Token = "0x60004FE")]
			[Address(RVA = "0x49BD90", Offset = "0x49B190", VA = "0x1049BD90")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x60004FF")]
			[Address(RVA = "0x49BFF0", Offset = "0x49B3F0", VA = "0x1049BFF0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x00004200 File Offset: 0x00002400
		// (set) Token: 0x06000588 RID: 1416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000162")]
		[Obsolete]
		public Vector3 worldPosition
		{
			[Token(Token = "0x6000500")]
			[Address(RVA = "0x49BE20", Offset = "0x49B220", VA = "0x1049BE20")]
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000501")]
			[Address(RVA = "0x49C070", Offset = "0x49B470", VA = "0x1049C070")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x00004218 File Offset: 0x00002418
		// (set) Token: 0x0600058A RID: 1418 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000163")]
		[Obsolete]
		public Vector3 worldNormal
		{
			[Token(Token = "0x6000502")]
			[Address(RVA = "0x49BE00", Offset = "0x49B200", VA = "0x1049BE00")]
			[CompilerGenerated]
			get
			{
				return default(Vector3);
			}
			[Token(Token = "0x6000503")]
			[Address(RVA = "0x49C050", Offset = "0x49B450", VA = "0x1049C050")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x00004230 File Offset: 0x00002430
		// (set) Token: 0x0600058C RID: 1420 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000164")]
		public float clickTime
		{
			[Token(Token = "0x6000504")]
			[Address(RVA = "0x1A2490", Offset = "0x1A1890", VA = "0x101A2490")]
			[CompilerGenerated]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000505")]
			[Address(RVA = "0x49BE80", Offset = "0x49B280", VA = "0x1049BE80")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x00004248 File Offset: 0x00002448
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000165")]
		public int clickCount
		{
			[Token(Token = "0x6000506")]
			[Address(RVA = "0x49BB00", Offset = "0x49AF00", VA = "0x1049BB00")]
			[CompilerGenerated]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000507")]
			[Address(RVA = "0x49BE60", Offset = "0x49B260", VA = "0x1049BE60")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x00004260 File Offset: 0x00002460
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000166")]
		public Vector2 scrollDelta
		{
			[Token(Token = "0x6000508")]
			[Address(RVA = "0x49BDC0", Offset = "0x49B1C0", VA = "0x1049BDC0")]
			[CompilerGenerated]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000509")]
			[Address(RVA = "0x49C010", Offset = "0x49B410", VA = "0x1049C010")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00004278 File Offset: 0x00002478
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000167")]
		public bool useDragThreshold
		{
			[Token(Token = "0x600050A")]
			[Address(RVA = "0x49BDF0", Offset = "0x49B1F0", VA = "0x1049BDF0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600050B")]
			[Address(RVA = "0x49C030", Offset = "0x49B430", VA = "0x1049C030")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00004290 File Offset: 0x00002490
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000168")]
		public bool dragging
		{
			[Token(Token = "0x600050C")]
			[Address(RVA = "0x49BB40", Offset = "0x49AF40", VA = "0x1049BB40")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600050D")]
			[Address(RVA = "0x49BEC0", Offset = "0x49B2C0", VA = "0x1049BEC0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x000042A8 File Offset: 0x000024A8
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000169")]
		public PointerEventData.InputButton button
		{
			[Token(Token = "0x600050E")]
			[Address(RVA = "0x210AF0", Offset = "0x20FEF0", VA = "0x10210AF0")]
			[CompilerGenerated]
			get
			{
				return PointerEventData.InputButton.Left;
			}
			[Token(Token = "0x600050F")]
			[Address(RVA = "0x49BE40", Offset = "0x49B240", VA = "0x1049BE40")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000510")]
		[Address(RVA = "0x49B9A0", Offset = "0x49ADA0", VA = "0x1049B9A0")]
		public PointerEventData(EventSystem eventSystem)
		{
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000042C0 File Offset: 0x000024C0
		[Token(Token = "0x6000511")]
		[Address(RVA = "0x49B6F0", Offset = "0x49AAF0", VA = "0x1049B6F0")]
		public bool IsPointerMoving()
		{
			return default(bool);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000042D8 File Offset: 0x000024D8
		[Token(Token = "0x6000512")]
		[Address(RVA = "0x49B730", Offset = "0x49AB30", VA = "0x1049B730")]
		public bool IsScrolling()
		{
			return default(bool);
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016A")]
		public Camera enterEventCamera
		{
			[Token(Token = "0x6000513")]
			[Address(RVA = "0x49BB50", Offset = "0x49AF50", VA = "0x1049BB50")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700016B")]
		public Camera pressEventCamera
		{
			[Token(Token = "0x6000514")]
			[Address(RVA = "0x49BCB0", Offset = "0x49B0B0", VA = "0x1049BCB0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700016C")]
		public GameObject pointerPress
		{
			[Token(Token = "0x6000515")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000516")]
			[Address(RVA = "0x49BF60", Offset = "0x49B360", VA = "0x1049BF60")]
			set
			{
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000517")]
		[Address(RVA = "0x49B770", Offset = "0x49AB70", VA = "0x1049B770", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x04000284 RID: 644
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001A3")]
		[CompilerGenerated]
		private GameObject <pointerEnter>k__BackingField;

		// Token: 0x04000285 RID: 645
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001A4")]
		private GameObject m_PointerPress;

		// Token: 0x04000286 RID: 646
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001A5")]
		[CompilerGenerated]
		private GameObject <lastPress>k__BackingField;

		// Token: 0x04000287 RID: 647
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001A6")]
		[CompilerGenerated]
		private GameObject <rawPointerPress>k__BackingField;

		// Token: 0x04000288 RID: 648
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001A7")]
		[CompilerGenerated]
		private GameObject <pointerDrag>k__BackingField;

		// Token: 0x04000289 RID: 649
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001A8")]
		[CompilerGenerated]
		private RaycastResult <pointerCurrentRaycast>k__BackingField;

		// Token: 0x0400028A RID: 650
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40001A9")]
		[CompilerGenerated]
		private RaycastResult <pointerPressRaycast>k__BackingField;

		// Token: 0x0400028B RID: 651
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x40001AA")]
		public List<GameObject> hovered;

		// Token: 0x0400028C RID: 652
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40001AB")]
		[CompilerGenerated]
		private bool <eligibleForClick>k__BackingField;

		// Token: 0x0400028D RID: 653
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x40001AC")]
		[CompilerGenerated]
		private int <pointerId>k__BackingField;

		// Token: 0x0400028E RID: 654
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x40001AD")]
		[CompilerGenerated]
		private Vector2 <position>k__BackingField;

		// Token: 0x0400028F RID: 655
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x40001AE")]
		[CompilerGenerated]
		private Vector2 <delta>k__BackingField;

		// Token: 0x04000290 RID: 656
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x40001AF")]
		[CompilerGenerated]
		private Vector2 <pressPosition>k__BackingField;

		// Token: 0x04000291 RID: 657
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x40001B0")]
		[CompilerGenerated]
		private Vector3 <worldPosition>k__BackingField;

		// Token: 0x04000292 RID: 658
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x40001B1")]
		[CompilerGenerated]
		private Vector3 <worldNormal>k__BackingField;

		// Token: 0x04000293 RID: 659
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x40001B2")]
		[CompilerGenerated]
		private float <clickTime>k__BackingField;

		// Token: 0x04000294 RID: 660
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x40001B3")]
		[CompilerGenerated]
		private int <clickCount>k__BackingField;

		// Token: 0x04000295 RID: 661
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x40001B4")]
		[CompilerGenerated]
		private Vector2 <scrollDelta>k__BackingField;

		// Token: 0x04000296 RID: 662
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x40001B5")]
		[CompilerGenerated]
		private bool <useDragThreshold>k__BackingField;

		// Token: 0x04000297 RID: 663
		[FieldOffset(Offset = "0xF1")]
		[Token(Token = "0x40001B6")]
		[CompilerGenerated]
		private bool <dragging>k__BackingField;

		// Token: 0x04000298 RID: 664
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40001B7")]
		[CompilerGenerated]
		private PointerEventData.InputButton <button>k__BackingField;

		// Token: 0x02000095 RID: 149
		[Token(Token = "0x20000B9")]
		public enum InputButton
		{
			// Token: 0x0400029A RID: 666
			[Token(Token = "0x4000307")]
			Left,
			// Token: 0x0400029B RID: 667
			[Token(Token = "0x4000308")]
			Right,
			// Token: 0x0400029C RID: 668
			[Token(Token = "0x4000309")]
			Middle
		}

		// Token: 0x02000096 RID: 150
		[Token(Token = "0x20000BA")]
		public enum FramePressState
		{
			// Token: 0x0400029E RID: 670
			[Token(Token = "0x400030B")]
			Pressed,
			// Token: 0x0400029F RID: 671
			[Token(Token = "0x400030C")]
			Released,
			// Token: 0x040002A0 RID: 672
			[Token(Token = "0x400030D")]
			PressedAndReleased,
			// Token: 0x040002A1 RID: 673
			[Token(Token = "0x400030E")]
			NotChanged
		}
	}
}
