using System;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200006A RID: 106
	[Token(Token = "0x2000036")]
	[ExecuteAlways]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2C810", Offset = "0x2BC10")]
	[RequireComponent(typeof(RectTransform))]
	public class Slider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement
	{
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700010F")]
		public RectTransform fillRect
		{
			[Token(Token = "0x60003DA")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003DB")]
			[Address(RVA = "0x8EFE80", Offset = "0x8EF280", VA = "0x108EFE80")]
			set
			{
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000110")]
		public RectTransform handleRect
		{
			[Token(Token = "0x60003DC")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003DD")]
			[Address(RVA = "0x8EFEE0", Offset = "0x8EF2E0", VA = "0x108EFEE0")]
			set
			{
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00003AB0 File Offset: 0x00001CB0
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000111")]
		public Slider.Direction direction
		{
			[Token(Token = "0x60003DE")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return Slider.Direction.LeftToRight;
			}
			[Token(Token = "0x60003DF")]
			[Address(RVA = "0x8EFE30", Offset = "0x8EF230", VA = "0x108EFE30")]
			set
			{
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00003AC8 File Offset: 0x00001CC8
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000112")]
		public float minValue
		{
			[Token(Token = "0x60003E0")]
			[Address(RVA = "0x1C6360", Offset = "0x1C5760", VA = "0x101C6360")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60003E1")]
			[Address(RVA = "0x8EFFC0", Offset = "0x8EF3C0", VA = "0x108EFFC0")]
			set
			{
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00003AE0 File Offset: 0x00001CE0
		// (set) Token: 0x06000443 RID: 1091 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000113")]
		public float maxValue
		{
			[Token(Token = "0x60003E2")]
			[Address(RVA = "0x8EFC40", Offset = "0x8EF040", VA = "0x108EFC40")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60003E3")]
			[Address(RVA = "0x8EFF40", Offset = "0x8EF340", VA = "0x108EFF40")]
			set
			{
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x00003AF8 File Offset: 0x00001CF8
		// (set) Token: 0x06000445 RID: 1093 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000114")]
		public bool wholeNumbers
		{
			[Token(Token = "0x60003E4")]
			[Address(RVA = "0x615880", Offset = "0x614C80", VA = "0x10615880")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003E5")]
			[Address(RVA = "0x8F0130", Offset = "0x8EF530", VA = "0x108F0130")]
			set
			{
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x00003B10 File Offset: 0x00001D10
		// (set) Token: 0x06000447 RID: 1095 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000115")]
		public virtual float value
		{
			[Token(Token = "0x60003E6")]
			[Address(RVA = "0x8EFDB0", Offset = "0x8EF1B0", VA = "0x108EFDB0", Slot = "46")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60003E7")]
			[Address(RVA = "0x8F0100", Offset = "0x8EF500", VA = "0x108F0100", Slot = "47")]
			set
			{
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003E8")]
		[Address(RVA = "0x8EF050", Offset = "0x8EE450", VA = "0x108EF050", Slot = "48")]
		public virtual void SetValueWithoutNotify(float input)
		{
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00003B28 File Offset: 0x00001D28
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000116")]
		public float normalizedValue
		{
			[Token(Token = "0x60003E9")]
			[Address(RVA = "0x8EFC50", Offset = "0x8EF050", VA = "0x108EFC50")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60003EA")]
			[Address(RVA = "0x8F0040", Offset = "0x8EF440", VA = "0x108F0040")]
			set
			{
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000117")]
		public Slider.SliderEvent onValueChanged
		{
			[Token(Token = "0x60003EB")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003EC")]
			[Address(RVA = "0x4975B0", Offset = "0x4969B0", VA = "0x104975B0")]
			set
			{
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00003B40 File Offset: 0x00001D40
		[Token(Token = "0x17000118")]
		private float stepSize
		{
			[Token(Token = "0x60003ED")]
			[Address(RVA = "0x8EFD80", Offset = "0x8EF180", VA = "0x108EFD80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EE")]
		[Address(RVA = "0x8EFB50", Offset = "0x8EEF50", VA = "0x108EFB50")]
		protected Slider()
		{
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "49")]
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "50")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "51")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x8EE9C0", Offset = "0x8EDDC0", VA = "0x108EE9C0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x8EE920", Offset = "0x8EDD20", VA = "0x108EE920", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x8EFB00", Offset = "0x8EEF00", VA = "0x108EFB00", Slot = "52")]
		protected virtual void Update()
		{
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x8EE6C0", Offset = "0x8EDAC0", VA = "0x108EE6C0", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x8EF130", Offset = "0x8EE530", VA = "0x108EF130")]
		private void UpdateCachedReferences()
		{
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00003B58 File Offset: 0x00001D58
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x8EE4E0", Offset = "0x8ED8E0", VA = "0x108EE4E0")]
		private float ClampValue(float input)
		{
			return 0f;
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x8EF080", Offset = "0x8EE480", VA = "0x108EF080", Slot = "53")]
		protected virtual void Set(float input, bool sendCallback = true)
		{
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x8EEE90", Offset = "0x8EE290", VA = "0x108EEE90", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00003B70 File Offset: 0x00001D70
		[Token(Token = "0x17000119")]
		private Slider.Axis axis
		{
			[Token(Token = "0x60003FA")]
			[Address(RVA = "0x8EFC20", Offset = "0x8EF020", VA = "0x108EFC20")]
			get
			{
				return Slider.Axis.Horizontal;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00003B88 File Offset: 0x00001D88
		[Token(Token = "0x1700011A")]
		private bool reverseValue
		{
			[Token(Token = "0x60003FB")]
			[Address(RVA = "0x8EFD60", Offset = "0x8EF160", VA = "0x108EFD60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x8EF7B0", Offset = "0x8EEBB0", VA = "0x108EF7B0")]
		private void UpdateVisuals()
		{
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x8EF420", Offset = "0x8EE820", VA = "0x108EF420")]
		private void UpdateDrag(PointerEventData eventData, Camera cam)
		{
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00003BA0 File Offset: 0x00001DA0
		[Token(Token = "0x60003FE")]
		[Address(RVA = "0x8EA1F0", Offset = "0x8E95F0", VA = "0x108EA1F0")]
		private bool MayDrag(PointerEventData eventData)
		{
			return default(bool);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003FF")]
		[Address(RVA = "0x8EEC40", Offset = "0x8EE040", VA = "0x108EEC40", Slot = "32")]
		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000400")]
		[Address(RVA = "0x8EE950", Offset = "0x8EDD50", VA = "0x108EE950", Slot = "54")]
		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000401")]
		[Address(RVA = "0x8EEA10", Offset = "0x8EDE10", VA = "0x108EEA10", Slot = "31")]
		public override void OnMove(AxisEventData eventData)
		{
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000402")]
		[Address(RVA = "0x8EE600", Offset = "0x8EDA00", VA = "0x108EE600", Slot = "27")]
		public override Selectable FindSelectableOnLeft()
		{
			return null;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000403")]
		[Address(RVA = "0x8EE640", Offset = "0x8EDA40", VA = "0x108EE640", Slot = "28")]
		public override Selectable FindSelectableOnRight()
		{
			return null;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000404")]
		[Address(RVA = "0x8EE680", Offset = "0x8EDA80", VA = "0x108EE680", Slot = "29")]
		public override Selectable FindSelectableOnUp()
		{
			return null;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000405")]
		[Address(RVA = "0x8EE5C0", Offset = "0x8ED9C0", VA = "0x108EE5C0", Slot = "30")]
		public override Selectable FindSelectableOnDown()
		{
			return null;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000406")]
		[Address(RVA = "0x8EA690", Offset = "0x8E9A90", VA = "0x108EA690", Slot = "55")]
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000407")]
		[Address(RVA = "0x8EEED0", Offset = "0x8EE2D0", VA = "0x108EEED0")]
		public void SetDirection(Slider.Direction direction, bool includeRectLayouts)
		{
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000408")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "42")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x04000211 RID: 529
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000150")]
		[SerializeField]
		private RectTransform m_FillRect;

		// Token: 0x04000212 RID: 530
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000151")]
		[SerializeField]
		private RectTransform m_HandleRect;

		// Token: 0x04000213 RID: 531
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000152")]
		[Space]
		[SerializeField]
		private Slider.Direction m_Direction;

		// Token: 0x04000214 RID: 532
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000153")]
		[SerializeField]
		private float m_MinValue;

		// Token: 0x04000215 RID: 533
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000154")]
		[SerializeField]
		private float m_MaxValue;

		// Token: 0x04000216 RID: 534
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000155")]
		[SerializeField]
		private bool m_WholeNumbers;

		// Token: 0x04000217 RID: 535
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000156")]
		[SerializeField]
		protected float m_Value;

		// Token: 0x04000218 RID: 536
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x4000157")]
		[Space]
		[SerializeField]
		private Slider.SliderEvent m_OnValueChanged;

		// Token: 0x04000219 RID: 537
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x4000158")]
		private Image m_FillImage;

		// Token: 0x0400021A RID: 538
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000159")]
		private Transform m_FillTransform;

		// Token: 0x0400021B RID: 539
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400015A")]
		private RectTransform m_FillContainerRect;

		// Token: 0x0400021C RID: 540
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400015B")]
		private Transform m_HandleTransform;

		// Token: 0x0400021D RID: 541
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400015C")]
		private RectTransform m_HandleContainerRect;

		// Token: 0x0400021E RID: 542
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x400015D")]
		private Vector2 m_Offset;

		// Token: 0x0400021F RID: 543
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x400015E")]
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x04000220 RID: 544
		[FieldOffset(Offset = "0xE9")]
		[Token(Token = "0x400015F")]
		private bool m_DelayedUpdateVisuals;

		// Token: 0x0200006B RID: 107
		[Token(Token = "0x20000A8")]
		public enum Direction
		{
			// Token: 0x04000222 RID: 546
			[Token(Token = "0x40002E7")]
			LeftToRight,
			// Token: 0x04000223 RID: 547
			[Token(Token = "0x40002E8")]
			RightToLeft,
			// Token: 0x04000224 RID: 548
			[Token(Token = "0x40002E9")]
			BottomToTop,
			// Token: 0x04000225 RID: 549
			[Token(Token = "0x40002EA")]
			TopToBottom
		}

		// Token: 0x0200006C RID: 108
		[Token(Token = "0x20000A9")]
		[Serializable]
		public class SliderEvent : UnityEvent<float>
		{
			// Token: 0x06000469 RID: 1129 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000682")]
			[Address(RVA = "0x10282E0", Offset = "0x10276E0", VA = "0x110282E0")]
			public SliderEvent()
			{
			}
		}

		// Token: 0x0200006D RID: 109
		[Token(Token = "0x20000AA")]
		private enum Axis
		{
			// Token: 0x04000227 RID: 551
			[Token(Token = "0x40002EC")]
			Horizontal,
			// Token: 0x04000228 RID: 552
			[Token(Token = "0x40002ED")]
			Vertical
		}
	}
}
