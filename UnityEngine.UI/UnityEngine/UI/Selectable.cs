using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000066 RID: 102
	[Token(Token = "0x2000034")]
	[ExecuteAlways]
	[SelectionBase]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2A880", Offset = "0x29C80")]
	public class Selectable : UIBehaviour, IMoveHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000FF")]
		public static Selectable[] allSelectablesArray
		{
			[Token(Token = "0x600039A")]
			[Address(RVA = "0x8ED790", Offset = "0x8ECB90", VA = "0x108ED790")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00003900 File Offset: 0x00001B00
		[Token(Token = "0x17000100")]
		public static int allSelectableCount
		{
			[Token(Token = "0x600039B")]
			[Address(RVA = "0x8ED740", Offset = "0x8ECB40", VA = "0x108ED740")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000101")]
		[Obsolete]
		public static List<Selectable> allSelectables
		{
			[Token(Token = "0x600039C")]
			[Address(RVA = "0x8ED810", Offset = "0x8ECC10", VA = "0x108ED810")]
			get
			{
				return null;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00003918 File Offset: 0x00001B18
		[Token(Token = "0x600039D")]
		[Address(RVA = "0x8EB830", Offset = "0x8EAC30", VA = "0x108EB830")]
		public static int AllSelectablesNoAlloc(Selectable[] selectables)
		{
			return 0;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00003930 File Offset: 0x00001B30
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000102")]
		public Navigation navigation
		{
			[Token(Token = "0x600039E")]
			[Address(RVA = "0x8EDA60", Offset = "0x8ECE60", VA = "0x108EDA60")]
			get
			{
				return default(Navigation);
			}
			[Token(Token = "0x600039F")]
			[Address(RVA = "0x8EDD60", Offset = "0x8ED160", VA = "0x108EDD60")]
			set
			{
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00003948 File Offset: 0x00001B48
		// (set) Token: 0x06000401 RID: 1025 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000103")]
		public Selectable.Transition transition
		{
			[Token(Token = "0x60003A0")]
			[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0")]
			get
			{
				return Selectable.Transition.None;
			}
			[Token(Token = "0x60003A1")]
			[Address(RVA = "0x8EDE70", Offset = "0x8ED270", VA = "0x108EDE70")]
			set
			{
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000402 RID: 1026 RVA: 0x00003960 File Offset: 0x00001B60
		// (set) Token: 0x06000403 RID: 1027 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000104")]
		public ColorBlock colors
		{
			[Token(Token = "0x60003A2")]
			[Address(RVA = "0x8ED920", Offset = "0x8ECD20", VA = "0x108ED920")]
			get
			{
				return default(ColorBlock);
			}
			[Token(Token = "0x60003A3")]
			[Address(RVA = "0x8EDAF0", Offset = "0x8ECEF0", VA = "0x108EDAF0")]
			set
			{
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x00003978 File Offset: 0x00001B78
		// (set) Token: 0x06000405 RID: 1029 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000105")]
		public SpriteState spriteState
		{
			[Token(Token = "0x60003A4")]
			[Address(RVA = "0x8EDA80", Offset = "0x8ECE80", VA = "0x108EDA80")]
			get
			{
				return default(SpriteState);
			}
			[Token(Token = "0x60003A5")]
			[Address(RVA = "0x8EDDC0", Offset = "0x8ED1C0", VA = "0x108EDDC0")]
			set
			{
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000407 RID: 1031 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000106")]
		public AnimationTriggers animationTriggers
		{
			[Token(Token = "0x60003A6")]
			[Address(RVA = "0x210A80", Offset = "0x20FE80", VA = "0x10210A80")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003A7")]
			[Address(RVA = "0x8EDAA0", Offset = "0x8ECEA0", VA = "0x108EDAA0")]
			set
			{
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000107")]
		public Graphic targetGraphic
		{
			[Token(Token = "0x60003A8")]
			[Address(RVA = "0x21A340", Offset = "0x219740", VA = "0x1021A340")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003A9")]
			[Address(RVA = "0x8EDE20", Offset = "0x8ED220", VA = "0x108EDE20")]
			set
			{
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00003990 File Offset: 0x00001B90
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000108")]
		public bool interactable
		{
			[Token(Token = "0x60003AA")]
			[Address(RVA = "0x390220", Offset = "0x38F620", VA = "0x10390220")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003AB")]
			[Address(RVA = "0x8EDBB0", Offset = "0x8ECFB0", VA = "0x108EDBB0")]
			set
			{
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x000039A8 File Offset: 0x00001BA8
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000109")]
		private bool isPointerInside
		{
			[Token(Token = "0x60003AC")]
			[Address(RVA = "0x8EDA50", Offset = "0x8ECE50", VA = "0x108EDA50")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003AD")]
			[Address(RVA = "0x8EDD40", Offset = "0x8ED140", VA = "0x108EDD40")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000039C0 File Offset: 0x00001BC0
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700010A")]
		private bool isPointerDown
		{
			[Token(Token = "0x60003AE")]
			[Address(RVA = "0x8EDA40", Offset = "0x8ECE40", VA = "0x108EDA40")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003AF")]
			[Address(RVA = "0x8EDD20", Offset = "0x8ED120", VA = "0x108EDD20")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x000039D8 File Offset: 0x00001BD8
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700010B")]
		private bool hasSelection
		{
			[Token(Token = "0x60003B0")]
			[Address(RVA = "0x8ED9C0", Offset = "0x8ECDC0", VA = "0x108ED9C0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60003B1")]
			[Address(RVA = "0x8EDB70", Offset = "0x8ECF70", VA = "0x108EDB70")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B2")]
		[Address(RVA = "0x8ED640", Offset = "0x8ECA40", VA = "0x108ED640")]
		protected Selectable()
		{
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700010C")]
		public Image image
		{
			[Token(Token = "0x60003B3")]
			[Address(RVA = "0x8ED9D0", Offset = "0x8ECDD0", VA = "0x108ED9D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60003B4")]
			[Address(RVA = "0x8EDB90", Offset = "0x8ECF90", VA = "0x108EDB90")]
			set
			{
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700010D")]
		public Animator animator
		{
			[Token(Token = "0x60003B5")]
			[Address(RVA = "0x8ED8E0", Offset = "0x8ECCE0", VA = "0x108ED8E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B6")]
		[Address(RVA = "0x8EB8F0", Offset = "0x8EACF0", VA = "0x108EB8F0", Slot = "4")]
		protected override void Awake()
		{
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B7")]
		[Address(RVA = "0x8EC980", Offset = "0x8EBD80", VA = "0x108EC980", Slot = "14")]
		protected override void OnCanvasGroupChanged()
		{
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000039F0 File Offset: 0x00001BF0
		[Token(Token = "0x60003B8")]
		[Address(RVA = "0x8EC870", Offset = "0x8EBC70", VA = "0x108EC870", Slot = "24")]
		public virtual bool IsInteractable()
		{
			return default(bool);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003B9")]
		[Address(RVA = "0x8ECB40", Offset = "0x8EBF40", VA = "0x108ECB40", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BA")]
		[Address(RVA = "0x8ECCB0", Offset = "0x8EC0B0", VA = "0x108ECCB0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BB")]
		[Address(RVA = "0x8ED210", Offset = "0x8EC610", VA = "0x108ED210", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BC")]
		[Address(RVA = "0x8ED1A0", Offset = "0x8EC5A0", VA = "0x108ED1A0")]
		private void OnSetProperty()
		{
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BD")]
		[Address(RVA = "0x8ECB50", Offset = "0x8EBF50", VA = "0x108ECB50", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00003A08 File Offset: 0x00001C08
		[Token(Token = "0x1700010E")]
		protected Selectable.SelectionState currentSelectionState
		{
			[Token(Token = "0x60003BE")]
			[Address(RVA = "0x8ED960", Offset = "0x8ECD60", VA = "0x108ED960")]
			get
			{
				return Selectable.SelectionState.Normal;
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003BF")]
		[Address(RVA = "0x8EC780", Offset = "0x8EBB80", VA = "0x108EC780", Slot = "25")]
		protected virtual void InstantClearState()
		{
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C0")]
		[Address(RVA = "0x8EBA00", Offset = "0x8EAE00", VA = "0x108EBA00", Slot = "26")]
		protected virtual void DoStateTransition(Selectable.SelectionState state, bool instant)
		{
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C1")]
		[Address(RVA = "0x8EC090", Offset = "0x8EB490", VA = "0x108EC090")]
		public Selectable FindSelectable(Vector3 dir)
		{
			return null;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00003A20 File Offset: 0x00001C20
		[Token(Token = "0x60003C2")]
		[Address(RVA = "0x8EC540", Offset = "0x8EB940", VA = "0x108EC540")]
		private static Vector3 GetPointOnRectEdge(RectTransform rect, Vector2 dir)
		{
			return default(Vector3);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C3")]
		[Address(RVA = "0x8EC8E0", Offset = "0x8EBCE0", VA = "0x108EC8E0")]
		private void Navigate(AxisEventData eventData, Selectable sel)
		{
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C4")]
		[Address(RVA = "0x8EBD20", Offset = "0x8EB120", VA = "0x108EBD20", Slot = "27")]
		public virtual Selectable FindSelectableOnLeft()
		{
			return null;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C5")]
		[Address(RVA = "0x8EBE40", Offset = "0x8EB240", VA = "0x108EBE40", Slot = "28")]
		public virtual Selectable FindSelectableOnRight()
		{
			return null;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C6")]
		[Address(RVA = "0x8EBF70", Offset = "0x8EB370", VA = "0x108EBF70", Slot = "29")]
		public virtual Selectable FindSelectableOnUp()
		{
			return null;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003C7")]
		[Address(RVA = "0x8EBC00", Offset = "0x8EB000", VA = "0x108EBC00", Slot = "30")]
		public virtual Selectable FindSelectableOnDown()
		{
			return null;
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C8")]
		[Address(RVA = "0x8ECE50", Offset = "0x8EC250", VA = "0x108ECE50", Slot = "31")]
		public virtual void OnMove(AxisEventData eventData)
		{
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003C9")]
		[Address(RVA = "0x8ED340", Offset = "0x8EC740", VA = "0x108ED340")]
		private void StartColorTween(Color targetColor, bool instant)
		{
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CA")]
		[Address(RVA = "0x8EB970", Offset = "0x8EAD70", VA = "0x108EB970")]
		private void DoSpriteSwap(Sprite newSprite)
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CB")]
		[Address(RVA = "0x8ED3F0", Offset = "0x8EC7F0", VA = "0x108ED3F0")]
		private void TriggerAnimation(string triggername)
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00003A38 File Offset: 0x00001C38
		[Token(Token = "0x60003CC")]
		[Address(RVA = "0x8EC810", Offset = "0x8EBC10", VA = "0x108EC810")]
		protected bool IsHighlighted()
		{
			return default(bool);
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00003A50 File Offset: 0x00001C50
		[Token(Token = "0x60003CD")]
		[Address(RVA = "0x8EC890", Offset = "0x8EBC90", VA = "0x108EC890")]
		protected bool IsPressed()
		{
			return default(bool);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CE")]
		[Address(RVA = "0x8EBBA0", Offset = "0x8EAFA0", VA = "0x108EBBA0")]
		private void EvaluateAndTransitionToSelectionState()
		{
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003CF")]
		[Address(RVA = "0x8ECF20", Offset = "0x8EC320", VA = "0x108ECF20", Slot = "32")]
		public virtual void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D0")]
		[Address(RVA = "0x8ED110", Offset = "0x8EC510", VA = "0x108ED110", Slot = "33")]
		public virtual void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D1")]
		[Address(RVA = "0x8ED050", Offset = "0x8EC450", VA = "0x108ED050", Slot = "34")]
		public virtual void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D2")]
		[Address(RVA = "0x8ED0B0", Offset = "0x8EC4B0", VA = "0x108ED0B0", Slot = "35")]
		public virtual void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D3")]
		[Address(RVA = "0x8ED140", Offset = "0x8EC540", VA = "0x108ED140", Slot = "36")]
		public virtual void OnSelect(BaseEventData eventData)
		{
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D4")]
		[Address(RVA = "0x8ECAE0", Offset = "0x8EBEE0", VA = "0x108ECAE0", Slot = "37")]
		public virtual void OnDeselect(BaseEventData eventData)
		{
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60003D5")]
		[Address(RVA = "0x8ED240", Offset = "0x8EC640", VA = "0x108ED240", Slot = "38")]
		public virtual void Select()
		{
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60003D6")]
		[Address(RVA = "0x8ED5F0", Offset = "0x8EC9F0", VA = "0x108ED5F0")]
		static Selectable()
		{
		}

		// Token: 0x040001F6 RID: 502
		[Token(Token = "0x4000140")]
		protected static Selectable[] s_Selectables;

		// Token: 0x040001F7 RID: 503
		[Token(Token = "0x4000141")]
		protected static int s_SelectableCount;

		// Token: 0x040001F8 RID: 504
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000142")]
		private bool m_EnableCalled;

		// Token: 0x040001F9 RID: 505
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000143")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2AA10", Offset = "0x29E10")]
		private Navigation m_Navigation;

		// Token: 0x040001FA RID: 506
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000144")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2BC30", Offset = "0x2B030")]
		private Selectable.Transition m_Transition;

		// Token: 0x040001FB RID: 507
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000145")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2BCE0", Offset = "0x2B0E0")]
		private ColorBlock m_Colors;

		// Token: 0x040001FC RID: 508
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x4000146")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2BE00", Offset = "0x2B200")]
		private SpriteState m_SpriteState;

		// Token: 0x040001FD RID: 509
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000147")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2BEF0", Offset = "0x2B2F0")]
		private AnimationTriggers m_AnimationTriggers;

		// Token: 0x040001FE RID: 510
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000148")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x2BFD0", Offset = "0x2B3D0")]
		private bool m_Interactable;

		// Token: 0x040001FF RID: 511
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000149")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2C0C0", Offset = "0x2B4C0")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x2C0C0", Offset = "0x2B4C0")]
		private Graphic m_TargetGraphic;

		// Token: 0x04000200 RID: 512
		[FieldOffset(Offset = "0x9C")]
		[Token(Token = "0x400014A")]
		private bool m_GroupsAllowInteraction;

		// Token: 0x04000201 RID: 513
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x400014B")]
		protected int m_CurrentIndex;

		// Token: 0x04000202 RID: 514
		[FieldOffset(Offset = "0xA4")]
		[Token(Token = "0x400014C")]
		[CompilerGenerated]
		private bool <isPointerInside>k__BackingField;

		// Token: 0x04000203 RID: 515
		[FieldOffset(Offset = "0xA5")]
		[Token(Token = "0x400014D")]
		[CompilerGenerated]
		private bool <isPointerDown>k__BackingField;

		// Token: 0x04000204 RID: 516
		[FieldOffset(Offset = "0xA6")]
		[Token(Token = "0x400014E")]
		[CompilerGenerated]
		private bool <hasSelection>k__BackingField;

		// Token: 0x04000205 RID: 517
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x400014F")]
		private readonly List<CanvasGroup> m_CanvasGroupCache;

		// Token: 0x02000067 RID: 103
		[Token(Token = "0x20000A6")]
		public enum Transition
		{
			// Token: 0x04000207 RID: 519
			[Token(Token = "0x40002DC")]
			None,
			// Token: 0x04000208 RID: 520
			[Token(Token = "0x40002DD")]
			ColorTint,
			// Token: 0x04000209 RID: 521
			[Token(Token = "0x40002DE")]
			SpriteSwap,
			// Token: 0x0400020A RID: 522
			[Token(Token = "0x40002DF")]
			Animation
		}

		// Token: 0x02000068 RID: 104
		[Token(Token = "0x20000A7")]
		protected enum SelectionState
		{
			// Token: 0x0400020C RID: 524
			[Token(Token = "0x40002E1")]
			Normal,
			// Token: 0x0400020D RID: 525
			[Token(Token = "0x40002E2")]
			Highlighted,
			// Token: 0x0400020E RID: 526
			[Token(Token = "0x40002E3")]
			Pressed,
			// Token: 0x0400020F RID: 527
			[Token(Token = "0x40002E4")]
			Selected,
			// Token: 0x04000210 RID: 528
			[Token(Token = "0x40002E5")]
			Disabled
		}
	}
}
