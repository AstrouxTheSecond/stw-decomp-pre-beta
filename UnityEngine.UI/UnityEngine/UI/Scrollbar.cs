using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000061 RID: 97
	[Token(Token = "0x2000033")]
	[ExecuteAlways]
	[Attribute(Name = "AddComponentMenu", RVA = "0x29480", Offset = "0x28880")]
	[RequireComponent(typeof(RectTransform))]
	public class Scrollbar : Selectable, IBeginDragHandler, IEventSystemHandler, IDragHandler, IInitializePotentialDragHandler, ICanvasElement
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F6")]
		public RectTransform handleRect
		{
			[Token(Token = "0x600036E")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600036F")]
			[Address(RVA = "0x8EB690", Offset = "0x8EAA90", VA = "0x108EB690")]
			set
			{
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x00003828 File Offset: 0x00001A28
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F7")]
		public Scrollbar.Direction direction
		{
			[Token(Token = "0x6000370")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return Scrollbar.Direction.LeftToRight;
			}
			[Token(Token = "0x6000371")]
			[Address(RVA = "0x8EB640", Offset = "0x8EAA40", VA = "0x108EB640")]
			set
			{
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000372")]
		[Address(RVA = "0x8EB420", Offset = "0x8EA820", VA = "0x108EB420")]
		protected Scrollbar()
		{
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00003840 File Offset: 0x00001A40
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F8")]
		public float value
		{
			[Token(Token = "0x6000373")]
			[Address(RVA = "0x8EB590", Offset = "0x8EA990", VA = "0x108EB590")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000374")]
			[Address(RVA = "0x8EB810", Offset = "0x8EAC10", VA = "0x108EB810")]
			set
			{
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000375")]
		[Address(RVA = "0x8EABA0", Offset = "0x8E9FA0", VA = "0x108EABA0", Slot = "47")]
		public virtual void SetValueWithoutNotify(float input)
		{
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00003858 File Offset: 0x00001A58
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000F9")]
		public float size
		{
			[Token(Token = "0x6000376")]
			[Address(RVA = "0x1C6360", Offset = "0x1C5760", VA = "0x101C6360")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000377")]
			[Address(RVA = "0x8EB780", Offset = "0x8EAB80", VA = "0x108EB780")]
			set
			{
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00003870 File Offset: 0x00001A70
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FA")]
		public int numberOfSteps
		{
			[Token(Token = "0x6000378")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000379")]
			[Address(RVA = "0x8EB6F0", Offset = "0x8EAAF0", VA = "0x108EB6F0")]
			set
			{
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000FB")]
		public Scrollbar.ScrollEvent onValueChanged
		{
			[Token(Token = "0x600037A")]
			[Address(RVA = "0x2A3160", Offset = "0x2A2560", VA = "0x102A3160")]
			get
			{
				return null;
			}
			[Token(Token = "0x600037B")]
			[Address(RVA = "0x8EB760", Offset = "0x8EAB60", VA = "0x108EB760")]
			set
			{
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x00003888 File Offset: 0x00001A88
		[Token(Token = "0x170000FC")]
		private float stepSize
		{
			[Token(Token = "0x600037C")]
			[Address(RVA = "0x8EB550", Offset = "0x8EA950", VA = "0x108EB550")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037D")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "48")]
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "49")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600037F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "50")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000380")]
		[Address(RVA = "0x8EA5F0", Offset = "0x8E99F0", VA = "0x108EA5F0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000381")]
		[Address(RVA = "0x8EA500", Offset = "0x8E9900", VA = "0x108EA500", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000382")]
		[Address(RVA = "0x8EB3F0", Offset = "0x8EA7F0", VA = "0x108EB3F0", Slot = "51")]
		protected virtual void Update()
		{
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000383")]
		[Address(RVA = "0x8EACD0", Offset = "0x8EA0D0", VA = "0x108EACD0")]
		private void UpdateCachedReferences()
		{
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000384")]
		[Address(RVA = "0x8EAC10", Offset = "0x8EA010", VA = "0x108EAC10")]
		private void Set(float input, bool sendCallback = true)
		{
		}

		// Token: 0x060003DE RID: 990 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000385")]
		[Address(RVA = "0x8EA9E0", Offset = "0x8E9DE0", VA = "0x108EA9E0", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060003DF RID: 991 RVA: 0x000038A0 File Offset: 0x00001AA0
		[Token(Token = "0x170000FD")]
		private Scrollbar.Axis axis
		{
			[Token(Token = "0x6000386")]
			[Address(RVA = "0x8EB510", Offset = "0x8EA910", VA = "0x108EB510")]
			get
			{
				return Scrollbar.Axis.Horizontal;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000038B8 File Offset: 0x00001AB8
		[Token(Token = "0x170000FE")]
		private bool reverseValue
		{
			[Token(Token = "0x6000387")]
			[Address(RVA = "0x8EB530", Offset = "0x8EA930", VA = "0x108EB530")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000388")]
		[Address(RVA = "0x8EB1C0", Offset = "0x8EA5C0", VA = "0x108EB1C0")]
		private void UpdateVisuals()
		{
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000389")]
		[Address(RVA = "0x8EADC0", Offset = "0x8EA1C0", VA = "0x108EADC0")]
		private void UpdateDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038A")]
		[Address(RVA = "0x8E9FB0", Offset = "0x8E93B0", VA = "0x108E9FB0")]
		private void DoUpdateDrag(Vector2 handleCorner, float remainingSize)
		{
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x000038D0 File Offset: 0x00001AD0
		[Token(Token = "0x600038B")]
		[Address(RVA = "0x8EA1F0", Offset = "0x8E95F0", VA = "0x108EA1F0")]
		private bool MayDrag(PointerEventData eventData)
		{
			return default(bool);
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038C")]
		[Address(RVA = "0x8EA250", Offset = "0x8E9650", VA = "0x108EA250", Slot = "52")]
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038D")]
		[Address(RVA = "0x8EA530", Offset = "0x8E9930", VA = "0x108EA530", Slot = "53")]
		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600038E")]
		[Address(RVA = "0x8EA8D0", Offset = "0x8E9CD0", VA = "0x108EA8D0", Slot = "32")]
		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038F")]
		[Address(RVA = "0x8E9F00", Offset = "0x8E9300", VA = "0x108E9F00")]
		protected IEnumerator ClickRepeat(PointerEventData eventData)
		{
			return null;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000390")]
		[Address(RVA = "0x8E9E90", Offset = "0x8E9290", VA = "0x108E9E90")]
		protected IEnumerator ClickRepeat(Vector2 screenPosition, Camera camera)
		{
			return null;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000391")]
		[Address(RVA = "0x8EA9A0", Offset = "0x8E9DA0", VA = "0x108EA9A0", Slot = "33")]
		public override void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x8EA6B0", Offset = "0x8E9AB0", VA = "0x108EA6B0", Slot = "31")]
		public override void OnMove(AxisEventData eventData)
		{
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000393")]
		[Address(RVA = "0x8EA130", Offset = "0x8E9530", VA = "0x108EA130", Slot = "27")]
		public override Selectable FindSelectableOnLeft()
		{
			return null;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000394")]
		[Address(RVA = "0x8EA170", Offset = "0x8E9570", VA = "0x108EA170", Slot = "28")]
		public override Selectable FindSelectableOnRight()
		{
			return null;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000395")]
		[Address(RVA = "0x8EA1B0", Offset = "0x8E95B0", VA = "0x108EA1B0", Slot = "29")]
		public override Selectable FindSelectableOnUp()
		{
			return null;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000396")]
		[Address(RVA = "0x8EA0F0", Offset = "0x8E94F0", VA = "0x108EA0F0", Slot = "30")]
		public override Selectable FindSelectableOnDown()
		{
			return null;
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000397")]
		[Address(RVA = "0x8EA690", Offset = "0x8E9A90", VA = "0x108EA690", Slot = "54")]
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000398")]
		[Address(RVA = "0x8EAA20", Offset = "0x8E9E20", VA = "0x108EAA20")]
		public void SetDirection(Scrollbar.Direction direction, bool includeRectLayouts)
		{
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000399")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "43")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x040001DD RID: 477
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000134")]
		[SerializeField]
		private RectTransform m_HandleRect;

		// Token: 0x040001DE RID: 478
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000135")]
		[SerializeField]
		private Scrollbar.Direction m_Direction;

		// Token: 0x040001DF RID: 479
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000136")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float m_Value;

		// Token: 0x040001E0 RID: 480
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000137")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x24BA0", Offset = "0x23FA0")]
		private float m_Size;

		// Token: 0x040001E1 RID: 481
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000138")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0x295E0", Offset = "0x289E0")]
		private int m_NumberOfSteps;

		// Token: 0x040001E2 RID: 482
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000139")]
		[Space]
		[SerializeField]
		private Scrollbar.ScrollEvent m_OnValueChanged;

		// Token: 0x040001E3 RID: 483
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x400013A")]
		private RectTransform m_ContainerRect;

		// Token: 0x040001E4 RID: 484
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400013B")]
		private Vector2 m_Offset;

		// Token: 0x040001E5 RID: 485
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400013C")]
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x040001E6 RID: 486
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400013D")]
		private Coroutine m_PointerDownRepeat;

		// Token: 0x040001E7 RID: 487
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400013E")]
		private bool isPointerDownAndNotDragging;

		// Token: 0x040001E8 RID: 488
		[FieldOffset(Offset = "0xD9")]
		[Token(Token = "0x400013F")]
		private bool m_DelayedUpdateVisuals;

		// Token: 0x02000062 RID: 98
		[Token(Token = "0x20000A2")]
		public enum Direction
		{
			// Token: 0x040001EA RID: 490
			[Token(Token = "0x40002CF")]
			LeftToRight,
			// Token: 0x040001EB RID: 491
			[Token(Token = "0x40002D0")]
			RightToLeft,
			// Token: 0x040001EC RID: 492
			[Token(Token = "0x40002D1")]
			BottomToTop,
			// Token: 0x040001ED RID: 493
			[Token(Token = "0x40002D2")]
			TopToBottom
		}

		// Token: 0x02000063 RID: 99
		[Token(Token = "0x20000A3")]
		[Serializable]
		public class ScrollEvent : UnityEvent<float>
		{
			// Token: 0x060003F3 RID: 1011 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600067B")]
			[Address(RVA = "0x8E4F10", Offset = "0x8E4310", VA = "0x108E4F10")]
			public ScrollEvent()
			{
			}
		}

		// Token: 0x02000064 RID: 100
		[Token(Token = "0x20000A4")]
		private enum Axis
		{
			// Token: 0x040001EF RID: 495
			[Token(Token = "0x40002D4")]
			Horizontal,
			// Token: 0x040001F0 RID: 496
			[Token(Token = "0x40002D5")]
			Vertical
		}

		// Token: 0x02000065 RID: 101
		[Token(Token = "0x20000A5")]
		[CompilerGenerated]
		private sealed class <ClickRepeat>d__58 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060003F4 RID: 1012 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600067C")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <ClickRepeat>d__58(int <>1__state)
			{
			}

			// Token: 0x060003F5 RID: 1013 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600067D")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060003F6 RID: 1014 RVA: 0x000038E8 File Offset: 0x00001AE8
			[Token(Token = "0x600067E")]
			[Address(RVA = "0x8F0380", Offset = "0x8EF780", VA = "0x108F0380", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001BD")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600067F")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060003F8 RID: 1016 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000680")]
			[Address(RVA = "0x8F0570", Offset = "0x8EF970", VA = "0x108F0570", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001BE")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000681")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040001F1 RID: 497
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002D6")]
			private int <>1__state;

			// Token: 0x040001F2 RID: 498
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002D7")]
			private object <>2__current;

			// Token: 0x040001F3 RID: 499
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40002D8")]
			public Scrollbar <>4__this;

			// Token: 0x040001F4 RID: 500
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40002D9")]
			public Vector2 screenPosition;

			// Token: 0x040001F5 RID: 501
			[FieldOffset(Offset = "0x1C")]
			[Token(Token = "0x40002DA")]
			public Camera camera;
		}
	}
}
