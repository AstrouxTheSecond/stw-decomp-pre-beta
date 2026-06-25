using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000AA RID: 170
	[Token(Token = "0x2000063")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x342F0", Offset = "0x336F0")]
	public class EventSystem : UIBehaviour
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700016D")]
		public static EventSystem current
		{
			[Token(Token = "0x6000529")]
			[Address(RVA = "0x498990", Offset = "0x497D90", VA = "0x10498990")]
			get
			{
				return null;
			}
			[Token(Token = "0x600052A")]
			[Address(RVA = "0x498A30", Offset = "0x497E30", VA = "0x10498A30")]
			set
			{
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000042F0 File Offset: 0x000024F0
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700016E")]
		public bool sendNavigationEvents
		{
			[Token(Token = "0x600052B")]
			[Address(RVA = "0x1A2100", Offset = "0x1A1500", VA = "0x101A2100")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600052C")]
			[Address(RVA = "0x498B00", Offset = "0x497F00", VA = "0x10498B00")]
			set
			{
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00004308 File Offset: 0x00002508
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700016F")]
		public int pixelDragThreshold
		{
			[Token(Token = "0x600052D")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600052E")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000170")]
		public BaseInputModule currentInputModule
		{
			[Token(Token = "0x600052F")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000171")]
		public GameObject firstSelectedGameObject
		{
			[Token(Token = "0x6000530")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000531")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000172")]
		public GameObject currentSelectedGameObject
		{
			[Token(Token = "0x6000532")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000173")]
		[Obsolete]
		public GameObject lastSelectedGameObject
		{
			[Token(Token = "0x6000533")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00004320 File Offset: 0x00002520
		[Token(Token = "0x17000174")]
		public bool isFocused
		{
			[Token(Token = "0x6000534")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000535")]
		[Address(RVA = "0x4988C0", Offset = "0x497CC0", VA = "0x104988C0")]
		protected EventSystem()
		{
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000536")]
		[Address(RVA = "0x498350", Offset = "0x497750", VA = "0x10498350")]
		public void UpdateModules()
		{
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00004338 File Offset: 0x00002538
		[Token(Token = "0x17000175")]
		public bool alreadySelecting
		{
			[Token(Token = "0x6000537")]
			[Address(RVA = "0x2AA7F0", Offset = "0x2A9BF0", VA = "0x102AA7F0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000538")]
		[Address(RVA = "0x497F80", Offset = "0x497380", VA = "0x10497F80")]
		public void SetSelectedGameObject(GameObject selected, BaseEventData pointer)
		{
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000176")]
		private BaseEventData baseEventDataCache
		{
			[Token(Token = "0x6000539")]
			[Address(RVA = "0x498930", Offset = "0x497D30", VA = "0x10498930")]
			get
			{
				return null;
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600053A")]
		[Address(RVA = "0x498120", Offset = "0x497520", VA = "0x10498120")]
		public void SetSelectedGameObject(GameObject selected)
		{
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00004350 File Offset: 0x00002550
		[Token(Token = "0x600053B")]
		[Address(RVA = "0x497B90", Offset = "0x496F90", VA = "0x10497B90")]
		private static int RaycastComparer(RaycastResult lhs, RaycastResult rhs)
		{
			return 0;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600053C")]
		[Address(RVA = "0x497A10", Offset = "0x496E10", VA = "0x10497A10")]
		public void RaycastAll(PointerEventData eventData, List<RaycastResult> raycastResults)
		{
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00004368 File Offset: 0x00002568
		[Token(Token = "0x600053D")]
		[Address(RVA = "0x4977C0", Offset = "0x496BC0", VA = "0x104977C0")]
		public bool IsPointerOverGameObject()
		{
			return default(bool);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00004380 File Offset: 0x00002580
		[Token(Token = "0x600053E")]
		[Address(RVA = "0x497850", Offset = "0x496C50", VA = "0x10497850")]
		public bool IsPointerOverGameObject(int pointerId)
		{
			return default(bool);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600053F")]
		[Address(RVA = "0x4979A0", Offset = "0x496DA0", VA = "0x104979A0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000540")]
		[Address(RVA = "0x4978E0", Offset = "0x496CE0", VA = "0x104978E0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000541")]
		[Address(RVA = "0x498180", Offset = "0x497580", VA = "0x10498180")]
		private void TickModules()
		{
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000542")]
		[Address(RVA = "0x1AC440", Offset = "0x1AB840", VA = "0x101AC440", Slot = "17")]
		protected virtual void OnApplicationFocus(bool hasFocus)
		{
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000543")]
		[Address(RVA = "0x498460", Offset = "0x497860", VA = "0x10498460", Slot = "18")]
		protected virtual void Update()
		{
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000544")]
		[Address(RVA = "0x4976C0", Offset = "0x496AC0", VA = "0x104976C0")]
		private void ChangeEventModule(BaseInputModule module)
		{
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000545")]
		[Address(RVA = "0x498260", Offset = "0x497660", VA = "0x10498260", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000546")]
		[Address(RVA = "0x498840", Offset = "0x497C40", VA = "0x10498840")]
		static EventSystem()
		{
		}

		// Token: 0x040002A5 RID: 677
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001BB")]
		private List<BaseInputModule> m_SystemInputModules;

		// Token: 0x040002A6 RID: 678
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001BC")]
		private BaseInputModule m_CurrentInputModule;

		// Token: 0x040002A7 RID: 679
		[Token(Token = "0x40001BD")]
		private static List<EventSystem> m_EventSystems;

		// Token: 0x040002A8 RID: 680
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001BE")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x343C0", Offset = "0x337C0")]
		private GameObject m_FirstSelected;

		// Token: 0x040002A9 RID: 681
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001BF")]
		[SerializeField]
		private bool m_sendNavigationEvents;

		// Token: 0x040002AA RID: 682
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001C0")]
		[SerializeField]
		private int m_DragThreshold;

		// Token: 0x040002AB RID: 683
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001C1")]
		private GameObject m_CurrentSelected;

		// Token: 0x040002AC RID: 684
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001C2")]
		private bool m_HasFocus;

		// Token: 0x040002AD RID: 685
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x40001C3")]
		private bool m_SelectionGuard;

		// Token: 0x040002AE RID: 686
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001C4")]
		private BaseEventData m_DummyData;

		// Token: 0x040002AF RID: 687
		[Token(Token = "0x40001C5")]
		private static readonly Comparison<RaycastResult> s_RaycastComparer;
	}
}
