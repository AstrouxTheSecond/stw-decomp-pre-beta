using System;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200005D RID: 93
	[Token(Token = "0x2000032")]
	[SelectionBase]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x28EE0", Offset = "0x282E0")]
	[RequireComponent(typeof(RectTransform))]
	public class ScrollRect : UIBehaviour, IInitializePotentialDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IScrollHandler, ICanvasElement, ILayoutElement, ILayoutGroup, ILayoutController
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600036C RID: 876 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D7")]
		public RectTransform content
		{
			[Token(Token = "0x6000313")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000314")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00003558 File Offset: 0x00001758
		// (set) Token: 0x0600036E RID: 878 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D8")]
		public bool horizontal
		{
			[Token(Token = "0x6000315")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000316")]
			[Address(RVA = "0x2B08A0", Offset = "0x2AFCA0", VA = "0x102B08A0")]
			set
			{
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00003570 File Offset: 0x00001770
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000D9")]
		public bool vertical
		{
			[Token(Token = "0x6000317")]
			[Address(RVA = "0x1C96B0", Offset = "0x1C8AB0", VA = "0x101C96B0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000318")]
			[Address(RVA = "0x8E9E60", Offset = "0x8E9260", VA = "0x108E9E60")]
			set
			{
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00003588 File Offset: 0x00001788
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DA")]
		public ScrollRect.MovementType movementType
		{
			[Token(Token = "0x6000319")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return ScrollRect.MovementType.Unrestricted;
			}
			[Token(Token = "0x600031A")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000035A0 File Offset: 0x000017A0
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DB")]
		public float elasticity
		{
			[Token(Token = "0x600031B")]
			[Address(RVA = "0x8DB570", Offset = "0x8DA970", VA = "0x108DB570")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600031C")]
			[Address(RVA = "0x8E9B10", Offset = "0x8E8F10", VA = "0x108E9B10")]
			set
			{
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000035B8 File Offset: 0x000017B8
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DC")]
		public bool inertia
		{
			[Token(Token = "0x600031D")]
			[Address(RVA = "0x3922C0", Offset = "0x3916C0", VA = "0x103922C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600031E")]
			[Address(RVA = "0x392370", Offset = "0x391770", VA = "0x10392370")]
			set
			{
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000377 RID: 887 RVA: 0x000035D0 File Offset: 0x000017D0
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DD")]
		public float decelerationRate
		{
			[Token(Token = "0x600031F")]
			[Address(RVA = "0x1A20F0", Offset = "0x1A14F0", VA = "0x101A20F0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000320")]
			[Address(RVA = "0x8E9AF0", Offset = "0x8E8EF0", VA = "0x108E9AF0")]
			set
			{
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000035E8 File Offset: 0x000017E8
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DE")]
		public float scrollSensitivity
		{
			[Token(Token = "0x6000321")]
			[Address(RVA = "0x19BA80", Offset = "0x19AE80", VA = "0x1019BA80")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000322")]
			[Address(RVA = "0x48DA70", Offset = "0x48CE70", VA = "0x1048DA70")]
			set
			{
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000DF")]
		public RectTransform viewport
		{
			[Token(Token = "0x6000323")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000324")]
			[Address(RVA = "0x8E9E70", Offset = "0x8E9270", VA = "0x108E9E70")]
			set
			{
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E0")]
		public Scrollbar horizontalScrollbar
		{
			[Token(Token = "0x6000325")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000326")]
			[Address(RVA = "0x8E9B70", Offset = "0x8E8F70", VA = "0x108E9B70")]
			set
			{
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E1")]
		public Scrollbar verticalScrollbar
		{
			[Token(Token = "0x6000327")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000328")]
			[Address(RVA = "0x8E9D30", Offset = "0x8E9130", VA = "0x108E9D30")]
			set
			{
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00003600 File Offset: 0x00001800
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E2")]
		public ScrollRect.ScrollbarVisibility horizontalScrollbarVisibility
		{
			[Token(Token = "0x6000329")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return ScrollRect.ScrollbarVisibility.Permanent;
			}
			[Token(Token = "0x600032A")]
			[Address(RVA = "0x8E9B50", Offset = "0x8E8F50", VA = "0x108E9B50")]
			set
			{
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00003618 File Offset: 0x00001818
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E3")]
		public ScrollRect.ScrollbarVisibility verticalScrollbarVisibility
		{
			[Token(Token = "0x600032B")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return ScrollRect.ScrollbarVisibility.Permanent;
			}
			[Token(Token = "0x600032C")]
			[Address(RVA = "0x8E9D10", Offset = "0x8E9110", VA = "0x108E9D10")]
			set
			{
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00003630 File Offset: 0x00001830
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E4")]
		public float horizontalScrollbarSpacing
		{
			[Token(Token = "0x600032D")]
			[Address(RVA = "0x8E96D0", Offset = "0x8E8AD0", VA = "0x108E96D0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600032E")]
			[Address(RVA = "0x8E9B30", Offset = "0x8E8F30", VA = "0x108E9B30")]
			set
			{
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00003648 File Offset: 0x00001848
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E5")]
		public float verticalScrollbarSpacing
		{
			[Token(Token = "0x600032F")]
			[Address(RVA = "0x8E9A10", Offset = "0x8E8E10", VA = "0x108E9A10")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000330")]
			[Address(RVA = "0x8E9CF0", Offset = "0x8E90F0", VA = "0x108E9CF0")]
			set
			{
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E6")]
		public ScrollRect.ScrollRectEvent onValueChanged
		{
			[Token(Token = "0x6000331")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000332")]
			[Address(RVA = "0x1DBE70", Offset = "0x1DB270", VA = "0x101DBE70")]
			set
			{
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E7")]
		protected RectTransform viewRect
		{
			[Token(Token = "0x6000333")]
			[Address(RVA = "0x8E9A20", Offset = "0x8E8E20", VA = "0x108E9A20")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00003660 File Offset: 0x00001860
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000E8")]
		public Vector2 velocity
		{
			[Token(Token = "0x6000334")]
			[Address(RVA = "0x8E9830", Offset = "0x8E8C30", VA = "0x108E9830")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x6000335")]
			[Address(RVA = "0x442E00", Offset = "0x442200", VA = "0x10442E00")]
			set
			{
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000E9")]
		private RectTransform rectTransform
		{
			[Token(Token = "0x6000336")]
			[Address(RVA = "0x8E9740", Offset = "0x8E8B40", VA = "0x108E9740")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000337")]
		[Address(RVA = "0x8E9380", Offset = "0x8E8780", VA = "0x108E9380")]
		protected ScrollRect()
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000338")]
		[Address(RVA = "0x8E6F90", Offset = "0x8E6390", VA = "0x108E6F90", Slot = "38")]
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000339")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "39")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "40")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033B")]
		[Address(RVA = "0x8E8610", Offset = "0x8E7A10", VA = "0x108E8610")]
		private void UpdateCachedData()
		{
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033C")]
		[Address(RVA = "0x8E6AE0", Offset = "0x8E5EE0", VA = "0x108E6AE0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033D")]
		[Address(RVA = "0x8E6610", Offset = "0x8E5A10", VA = "0x108E6610", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00003678 File Offset: 0x00001878
		[Token(Token = "0x600033E")]
		[Address(RVA = "0x8E5B60", Offset = "0x8E4F60", VA = "0x108E5B60", Slot = "9")]
		public override bool IsActive()
		{
			return default(bool);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600033F")]
		[Address(RVA = "0x8E5330", Offset = "0x8E4730", VA = "0x108E5330")]
		private void EnsureLayoutHasRebuilt()
		{
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000340")]
		[Address(RVA = "0x8E7E70", Offset = "0x8E7270", VA = "0x108E7E70", Slot = "41")]
		public virtual void StopMovement()
		{
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000341")]
		[Address(RVA = "0x8E6D10", Offset = "0x8E6110", VA = "0x108E6D10", Slot = "42")]
		public virtual void OnScroll(PointerEventData data)
		{
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000342")]
		[Address(RVA = "0x8E6C70", Offset = "0x8E6070", VA = "0x108E6C70", Slot = "43")]
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000343")]
		[Address(RVA = "0x8E64C0", Offset = "0x8E58C0", VA = "0x108E64C0", Slot = "44")]
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000344")]
		[Address(RVA = "0x8E6C40", Offset = "0x8E6040", VA = "0x108E6C40", Slot = "45")]
		public virtual void OnEndDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000345")]
		[Address(RVA = "0x8E6810", Offset = "0x8E5C10", VA = "0x108E6810", Slot = "46")]
		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x8E70C0", Offset = "0x8E64C0", VA = "0x108E70C0", Slot = "47")]
		protected virtual void SetContentAnchoredPosition(Vector2 position)
		{
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000347")]
		[Address(RVA = "0x8E5BD0", Offset = "0x8E4FD0", VA = "0x108E5BD0", Slot = "48")]
		protected virtual void LateUpdate()
		{
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000348")]
		[Address(RVA = "0x8E8AA0", Offset = "0x8E7EA0", VA = "0x108E8AA0")]
		protected void UpdatePrevData()
		{
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000349")]
		[Address(RVA = "0x8E90E0", Offset = "0x8E84E0", VA = "0x108E90E0")]
		private void UpdateScrollbars(Vector2 offset)
		{
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00003690 File Offset: 0x00001890
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000EA")]
		public Vector2 normalizedPosition
		{
			[Token(Token = "0x600034A")]
			[Address(RVA = "0x8E96E0", Offset = "0x8E8AE0", VA = "0x108E96E0")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600034B")]
			[Address(RVA = "0x8E9CA0", Offset = "0x8E90A0", VA = "0x108E9CA0")]
			set
			{
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x000036A8 File Offset: 0x000018A8
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000EB")]
		public float horizontalNormalizedPosition
		{
			[Token(Token = "0x600034C")]
			[Address(RVA = "0x8E9530", Offset = "0x8E8930", VA = "0x108E9530")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600034D")]
			[Address(RVA = "0x8E72F0", Offset = "0x8E66F0", VA = "0x108E72F0")]
			set
			{
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x000036C0 File Offset: 0x000018C0
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000EC")]
		public float verticalNormalizedPosition
		{
			[Token(Token = "0x600034E")]
			[Address(RVA = "0x8E9860", Offset = "0x8E8C60", VA = "0x108E9860")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600034F")]
			[Address(RVA = "0x8E7E40", Offset = "0x8E7240", VA = "0x108E7E40")]
			set
			{
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000350")]
		[Address(RVA = "0x8E72F0", Offset = "0x8E66F0", VA = "0x108E72F0")]
		private void SetHorizontalNormalizedPosition(float value)
		{
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000351")]
		[Address(RVA = "0x8E7E40", Offset = "0x8E7240", VA = "0x108E7E40")]
		private void SetVerticalNormalizedPosition(float value)
		{
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000352")]
		[Address(RVA = "0x8E7C00", Offset = "0x8E7000", VA = "0x108E7C00", Slot = "49")]
		protected virtual void SetNormalizedPosition(float value, int axis)
		{
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000036D8 File Offset: 0x000018D8
		[Token(Token = "0x6000353")]
		[Address(RVA = "0x8E7020", Offset = "0x8E6420", VA = "0x108E7020")]
		private static float RubberDelta(float overStretching, float viewSize)
		{
			return 0f;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000354")]
		[Address(RVA = "0x8E6D00", Offset = "0x8E6100", VA = "0x108E6D00", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003AD RID: 941 RVA: 0x000036F0 File Offset: 0x000018F0
		[Token(Token = "0x170000ED")]
		private bool hScrollingNeeded
		{
			[Token(Token = "0x6000355")]
			[Address(RVA = "0x8E94C0", Offset = "0x8E88C0", VA = "0x108E94C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00003708 File Offset: 0x00001908
		[Token(Token = "0x170000EE")]
		private bool vScrollingNeeded
		{
			[Token(Token = "0x6000356")]
			[Address(RVA = "0x8E97C0", Offset = "0x8E8BC0", VA = "0x108E97C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000357")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "50")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000358")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "51")]
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00003720 File Offset: 0x00001920
		[Token(Token = "0x170000EF")]
		public virtual float minWidth
		{
			[Token(Token = "0x6000359")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "52")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00003738 File Offset: 0x00001938
		[Token(Token = "0x170000F0")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x600035A")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "53")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00003750 File Offset: 0x00001950
		[Token(Token = "0x170000F1")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x600035B")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "54")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00003768 File Offset: 0x00001968
		[Token(Token = "0x170000F2")]
		public virtual float minHeight
		{
			[Token(Token = "0x600035C")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "55")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00003780 File Offset: 0x00001980
		[Token(Token = "0x170000F3")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x600035D")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "56")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00003798 File Offset: 0x00001998
		[Token(Token = "0x170000F4")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x600035E")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "57")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000037B0 File Offset: 0x000019B0
		[Token(Token = "0x170000F5")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x600035F")]
			[Address(RVA = "0x3D55D0", Offset = "0x3D49D0", VA = "0x103D55D0", Slot = "58")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000360")]
		[Address(RVA = "0x8E7320", Offset = "0x8E6720", VA = "0x108E7320", Slot = "59")]
		public virtual void SetLayoutHorizontal()
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000361")]
		[Address(RVA = "0x8E7AA0", Offset = "0x8E6EA0", VA = "0x108E7AA0", Slot = "60")]
		public virtual void SetLayoutVertical()
		{
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000362")]
		[Address(RVA = "0x8E8FE0", Offset = "0x8E83E0", VA = "0x108E8FE0")]
		private void UpdateScrollbarVisibility()
		{
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000363")]
		[Address(RVA = "0x8E89E0", Offset = "0x8E7DE0", VA = "0x108E89E0")]
		private static void UpdateOneScrollbarVisibility(bool xScrollingNeeded, bool xAxisEnabled, ScrollRect.ScrollbarVisibility scrollbarVisibility, Scrollbar scrollbar)
		{
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000364")]
		[Address(RVA = "0x8E8B80", Offset = "0x8E7F80", VA = "0x108E8B80")]
		private void UpdateScrollbarLayout()
		{
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000365")]
		[Address(RVA = "0x8E7EF0", Offset = "0x8E72F0", VA = "0x108E7EF0")]
		protected void UpdateBounds()
		{
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000366")]
		[Address(RVA = "0x8E4F90", Offset = "0x8E4390", VA = "0x108E4F90")]
		internal static void AdjustBounds(ref Bounds viewBounds, ref Vector2 contentPivot, ref Vector3 contentSize, ref Vector3 contentPos)
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000037C8 File Offset: 0x000019C8
		[Token(Token = "0x6000367")]
		[Address(RVA = "0x8E53A0", Offset = "0x8E47A0", VA = "0x108E53A0")]
		private Bounds GetBounds()
		{
			return default(Bounds);
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000037E0 File Offset: 0x000019E0
		[Token(Token = "0x6000368")]
		[Address(RVA = "0x8E5910", Offset = "0x8E4D10", VA = "0x108E5910")]
		internal static Bounds InternalGetBounds(Vector3[] corners, ref Matrix4x4 viewWorldToLocalMatrix)
		{
			return default(Bounds);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x000037F8 File Offset: 0x000019F8
		[Token(Token = "0x6000369")]
		[Address(RVA = "0x8E50F0", Offset = "0x8E44F0", VA = "0x108E50F0")]
		private Vector2 CalculateOffset(Vector2 delta)
		{
			return default(Vector2);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00003810 File Offset: 0x00001A10
		[Token(Token = "0x600036A")]
		[Address(RVA = "0x8E56E0", Offset = "0x8E4AE0", VA = "0x108E56E0")]
		internal static Vector2 InternalCalculateOffset(ref Bounds viewBounds, ref Bounds contentBounds, bool horizontal, bool vertical, ScrollRect.MovementType movementType, ref Vector2 delta)
		{
			return default(Vector2);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036B")]
		[Address(RVA = "0x8E7270", Offset = "0x8E6670", VA = "0x108E7270")]
		protected void SetDirty()
		{
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600036C")]
		[Address(RVA = "0x8E71C0", Offset = "0x8E65C0", VA = "0x108E71C0")]
		protected void SetDirtyCaching()
		{
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600036D")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "23")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x040001B0 RID: 432
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400010F")]
		[SerializeField]
		private RectTransform m_Content;

		// Token: 0x040001B1 RID: 433
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000110")]
		[SerializeField]
		private bool m_Horizontal;

		// Token: 0x040001B2 RID: 434
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x4000111")]
		[SerializeField]
		private bool m_Vertical;

		// Token: 0x040001B3 RID: 435
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000112")]
		[SerializeField]
		private ScrollRect.MovementType m_MovementType;

		// Token: 0x040001B4 RID: 436
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000113")]
		[SerializeField]
		private float m_Elasticity;

		// Token: 0x040001B5 RID: 437
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000114")]
		[SerializeField]
		private bool m_Inertia;

		// Token: 0x040001B6 RID: 438
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000115")]
		[SerializeField]
		private float m_DecelerationRate;

		// Token: 0x040001B7 RID: 439
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000116")]
		[SerializeField]
		private float m_ScrollSensitivity;

		// Token: 0x040001B8 RID: 440
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000117")]
		[SerializeField]
		private RectTransform m_Viewport;

		// Token: 0x040001B9 RID: 441
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000118")]
		[SerializeField]
		private Scrollbar m_HorizontalScrollbar;

		// Token: 0x040001BA RID: 442
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000119")]
		[SerializeField]
		private Scrollbar m_VerticalScrollbar;

		// Token: 0x040001BB RID: 443
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x400011A")]
		[SerializeField]
		private ScrollRect.ScrollbarVisibility m_HorizontalScrollbarVisibility;

		// Token: 0x040001BC RID: 444
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400011B")]
		[SerializeField]
		private ScrollRect.ScrollbarVisibility m_VerticalScrollbarVisibility;

		// Token: 0x040001BD RID: 445
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400011C")]
		[SerializeField]
		private float m_HorizontalScrollbarSpacing;

		// Token: 0x040001BE RID: 446
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400011D")]
		[SerializeField]
		private float m_VerticalScrollbarSpacing;

		// Token: 0x040001BF RID: 447
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400011E")]
		[SerializeField]
		private ScrollRect.ScrollRectEvent m_OnValueChanged;

		// Token: 0x040001C0 RID: 448
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400011F")]
		private Vector2 m_PointerStartLocalCursor;

		// Token: 0x040001C1 RID: 449
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000120")]
		protected Vector2 m_ContentStartPosition;

		// Token: 0x040001C2 RID: 450
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000121")]
		private RectTransform m_ViewRect;

		// Token: 0x040001C3 RID: 451
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000122")]
		protected Bounds m_ContentBounds;

		// Token: 0x040001C4 RID: 452
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x4000123")]
		private Bounds m_ViewBounds;

		// Token: 0x040001C5 RID: 453
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x4000124")]
		private Vector2 m_Velocity;

		// Token: 0x040001C6 RID: 454
		[FieldOffset(Offset = "0x94")]
		[Token(Token = "0x4000125")]
		private bool m_Dragging;

		// Token: 0x040001C7 RID: 455
		[FieldOffset(Offset = "0x95")]
		[Token(Token = "0x4000126")]
		private bool m_Scrolling;

		// Token: 0x040001C8 RID: 456
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x4000127")]
		private Vector2 m_PrevPosition;

		// Token: 0x040001C9 RID: 457
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x4000128")]
		private Bounds m_PrevContentBounds;

		// Token: 0x040001CA RID: 458
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000129")]
		private Bounds m_PrevViewBounds;

		// Token: 0x040001CB RID: 459
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400012A")]
		[NonSerialized]
		private bool m_HasRebuiltLayout;

		// Token: 0x040001CC RID: 460
		[FieldOffset(Offset = "0xD1")]
		[Token(Token = "0x400012B")]
		private bool m_HSliderExpand;

		// Token: 0x040001CD RID: 461
		[FieldOffset(Offset = "0xD2")]
		[Token(Token = "0x400012C")]
		private bool m_VSliderExpand;

		// Token: 0x040001CE RID: 462
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400012D")]
		private float m_HSliderHeight;

		// Token: 0x040001CF RID: 463
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400012E")]
		private float m_VSliderWidth;

		// Token: 0x040001D0 RID: 464
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400012F")]
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x040001D1 RID: 465
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000130")]
		private RectTransform m_HorizontalScrollbarRect;

		// Token: 0x040001D2 RID: 466
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x4000131")]
		private RectTransform m_VerticalScrollbarRect;

		// Token: 0x040001D3 RID: 467
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x4000132")]
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x040001D4 RID: 468
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x4000133")]
		private readonly Vector3[] m_Corners;

		// Token: 0x0200005E RID: 94
		[Token(Token = "0x200009F")]
		public enum MovementType
		{
			// Token: 0x040001D6 RID: 470
			[Token(Token = "0x40002C7")]
			Unrestricted,
			// Token: 0x040001D7 RID: 471
			[Token(Token = "0x40002C8")]
			Elastic,
			// Token: 0x040001D8 RID: 472
			[Token(Token = "0x40002C9")]
			Clamped
		}

		// Token: 0x0200005F RID: 95
		[Token(Token = "0x20000A0")]
		public enum ScrollbarVisibility
		{
			// Token: 0x040001DA RID: 474
			[Token(Token = "0x40002CB")]
			Permanent,
			// Token: 0x040001DB RID: 475
			[Token(Token = "0x40002CC")]
			AutoHide,
			// Token: 0x040001DC RID: 476
			[Token(Token = "0x40002CD")]
			AutoHideAndExpandViewport
		}

		// Token: 0x02000060 RID: 96
		[Token(Token = "0x20000A1")]
		[Serializable]
		public class ScrollRectEvent : UnityEvent<Vector2>
		{
			// Token: 0x060003C6 RID: 966 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600067A")]
			[Address(RVA = "0x8E4F50", Offset = "0x8E4350", VA = "0x108E4F50")]
			public ScrollRectEvent()
			{
			}
		}
	}
}
