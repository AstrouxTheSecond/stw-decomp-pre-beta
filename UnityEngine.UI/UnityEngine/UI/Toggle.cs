using System;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000072 RID: 114
	[Token(Token = "0x200003A")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2D710", Offset = "0x2CB10")]
	[RequireComponent(typeof(RectTransform))]
	public class Toggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
	{
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000137")]
		public ToggleGroup group
		{
			[Token(Token = "0x6000449")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600044A")]
			[Address(RVA = "0x102B810", Offset = "0x102AC10", VA = "0x1102B810")]
			set
			{
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044B")]
		[Address(RVA = "0x102B760", Offset = "0x102AB60", VA = "0x1102B760")]
		protected Toggle()
		{
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "46")]
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "47")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "48")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600044F")]
		[Address(RVA = "0x102B100", Offset = "0x102A500", VA = "0x1102B100", Slot = "8")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000450")]
		[Address(RVA = "0x102B2E0", Offset = "0x102A6E0", VA = "0x1102B2E0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000451")]
		[Address(RVA = "0x102B2B0", Offset = "0x102A6B0", VA = "0x1102B2B0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000452")]
		[Address(RVA = "0x102B190", Offset = "0x102A590", VA = "0x1102B190", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000453")]
		[Address(RVA = "0x102B420", Offset = "0x102A820", VA = "0x1102B420")]
		private void SetToggleGroup(ToggleGroup newGroup, bool setMemberValue)
		{
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00003DC8 File Offset: 0x00001FC8
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000138")]
		public bool isOn
		{
			[Token(Token = "0x6000454")]
			[Address(RVA = "0x102B800", Offset = "0x102AC00", VA = "0x1102B800")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000455")]
			[Address(RVA = "0x102B840", Offset = "0x102AC40", VA = "0x1102B840")]
			set
			{
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000456")]
		[Address(RVA = "0x102B400", Offset = "0x102A800", VA = "0x1102B400")]
		public void SetIsOnWithoutNotify(bool value)
		{
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000457")]
		[Address(RVA = "0x102B600", Offset = "0x102AA00", VA = "0x1102B600")]
		private void Set(bool value, bool sendCallback = true)
		{
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000458")]
		[Address(RVA = "0x102B340", Offset = "0x102A740", VA = "0x1102B340")]
		private void PlayEffect(bool instant)
		{
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000459")]
		[Address(RVA = "0x102B740", Offset = "0x102AB40", VA = "0x1102B740", Slot = "6")]
		protected override void Start()
		{
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600045A")]
		[Address(RVA = "0x102B0A0", Offset = "0x102A4A0", VA = "0x1102B0A0")]
		private void InternalToggle()
		{
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600045B")]
		[Address(RVA = "0x102B310", Offset = "0x102A710", VA = "0x1102B310", Slot = "49")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600045C")]
		[Address(RVA = "0x102B0A0", Offset = "0x102A4A0", VA = "0x1102B0A0", Slot = "50")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600045D")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "42")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x0400023F RID: 575
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x400016C")]
		public Toggle.ToggleTransition toggleTransition;

		// Token: 0x04000240 RID: 576
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x400016D")]
		public Graphic graphic;

		// Token: 0x04000241 RID: 577
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x400016E")]
		[SerializeField]
		private ToggleGroup m_Group;

		// Token: 0x04000242 RID: 578
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x400016F")]
		public Toggle.ToggleEvent onValueChanged;

		// Token: 0x04000243 RID: 579
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000170")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x2D9C0", Offset = "0x2CDC0")]
		private bool m_IsOn;

		// Token: 0x02000073 RID: 115
		[Token(Token = "0x20000AC")]
		public enum ToggleTransition
		{
			// Token: 0x04000245 RID: 581
			[Token(Token = "0x40002F9")]
			None,
			// Token: 0x04000246 RID: 582
			[Token(Token = "0x40002FA")]
			Fade
		}

		// Token: 0x02000074 RID: 116
		[Token(Token = "0x20000AD")]
		[Serializable]
		public class ToggleEvent : UnityEvent<bool>
		{
			// Token: 0x060004C0 RID: 1216 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000684")]
			[Address(RVA = "0x102A890", Offset = "0x1029C90", VA = "0x1102A890")]
			public ToggleEvent()
			{
			}
		}
	}
}
