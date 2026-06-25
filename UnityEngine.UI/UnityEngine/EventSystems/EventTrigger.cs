using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000AB RID: 171
	[Token(Token = "0x2000064")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x34660", Offset = "0x33A60")]
	public class EventTrigger : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IInitializePotentialDragHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IScrollHandler, IUpdateSelectedHandler, ISelectHandler, IDeselectHandler, IMoveHandler, ISubmitHandler, ICancelHandler
	{
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000177")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x34820", Offset = "0x33C20")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x34820", Offset = "0x33C20")]
		public List<EventTrigger.Entry> delegates
		{
			[Token(Token = "0x6000547")]
			[Address(RVA = "0x498E70", Offset = "0x498270", VA = "0x10498E70")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000548")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000549")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected EventTrigger()
		{
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000178")]
		public List<EventTrigger.Entry> triggers
		{
			[Token(Token = "0x600054A")]
			[Address(RVA = "0x498E70", Offset = "0x498270", VA = "0x10498E70")]
			get
			{
				return null;
			}
			[Token(Token = "0x600054B")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600054C")]
		[Address(RVA = "0x498B10", Offset = "0x497F10", VA = "0x10498B10")]
		private void Execute(EventTriggerType id, BaseEventData eventData)
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600054D")]
		[Address(RVA = "0x498D90", Offset = "0x498190", VA = "0x10498D90", Slot = "21")]
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600054E")]
		[Address(RVA = "0x498DB0", Offset = "0x4981B0", VA = "0x10498DB0", Slot = "22")]
		public virtual void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600054F")]
		[Address(RVA = "0x498CB0", Offset = "0x4980B0", VA = "0x10498CB0", Slot = "23")]
		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000550")]
		[Address(RVA = "0x498CD0", Offset = "0x4980D0", VA = "0x10498CD0", Slot = "24")]
		public virtual void OnDrop(PointerEventData eventData)
		{
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000551")]
		[Address(RVA = "0x498D70", Offset = "0x498170", VA = "0x10498D70", Slot = "25")]
		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000552")]
		[Address(RVA = "0x498DD0", Offset = "0x4981D0", VA = "0x10498DD0", Slot = "26")]
		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000553")]
		[Address(RVA = "0x498D50", Offset = "0x498150", VA = "0x10498D50", Slot = "27")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000554")]
		[Address(RVA = "0x498E10", Offset = "0x498210", VA = "0x10498E10", Slot = "28")]
		public virtual void OnSelect(BaseEventData eventData)
		{
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000555")]
		[Address(RVA = "0x498C90", Offset = "0x498090", VA = "0x10498C90", Slot = "29")]
		public virtual void OnDeselect(BaseEventData eventData)
		{
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000556")]
		[Address(RVA = "0x498DF0", Offset = "0x4981F0", VA = "0x10498DF0", Slot = "30")]
		public virtual void OnScroll(PointerEventData eventData)
		{
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000557")]
		[Address(RVA = "0x498D30", Offset = "0x498130", VA = "0x10498D30", Slot = "31")]
		public virtual void OnMove(AxisEventData eventData)
		{
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000558")]
		[Address(RVA = "0x498E50", Offset = "0x498250", VA = "0x10498E50", Slot = "32")]
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000559")]
		[Address(RVA = "0x498D10", Offset = "0x498110", VA = "0x10498D10", Slot = "33")]
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055A")]
		[Address(RVA = "0x498C50", Offset = "0x498050", VA = "0x10498C50", Slot = "34")]
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055B")]
		[Address(RVA = "0x498CF0", Offset = "0x4980F0", VA = "0x10498CF0", Slot = "35")]
		public virtual void OnEndDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055C")]
		[Address(RVA = "0x498E30", Offset = "0x498230", VA = "0x10498E30", Slot = "36")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600055D")]
		[Address(RVA = "0x498C70", Offset = "0x498070", VA = "0x10498C70", Slot = "37")]
		public virtual void OnCancel(BaseEventData eventData)
		{
		}

		// Token: 0x040002B0 RID: 688
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001C6")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x346C0", Offset = "0x33AC0")]
		private List<EventTrigger.Entry> m_Delegates;

		// Token: 0x020000AC RID: 172
		[Token(Token = "0x20000BB")]
		[Serializable]
		public class TriggerEvent : UnityEvent<BaseEventData>
		{
			// Token: 0x060005E5 RID: 1509 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006A9")]
			[Address(RVA = "0x4A2020", Offset = "0x4A1420", VA = "0x104A2020")]
			public TriggerEvent()
			{
			}
		}

		// Token: 0x020000AD RID: 173
		[Token(Token = "0x20000BC")]
		[Serializable]
		public class Entry
		{
			// Token: 0x060005E6 RID: 1510 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006AA")]
			[Address(RVA = "0x497640", Offset = "0x496A40", VA = "0x10497640")]
			public Entry()
			{
			}

			// Token: 0x040002B1 RID: 689
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400030F")]
			public EventTriggerType eventID;

			// Token: 0x040002B2 RID: 690
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000310")]
			public EventTrigger.TriggerEvent callback;
		}
	}
}
