using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200004B RID: 75
	[Token(Token = "0x2000025")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(RectTransform))]
	public abstract class LayoutGroup : UIBehaviour, ILayoutElement, ILayoutGroup, ILayoutController
	{
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000B4")]
		public RectOffset padding
		{
			[Token(Token = "0x6000275")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000276")]
			[Address(RVA = "0x8DC8D0", Offset = "0x8DBCD0", VA = "0x108DC8D0")]
			set
			{
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00002FE8 File Offset: 0x000011E8
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170000B5")]
		public TextAnchor childAlignment
		{
			[Token(Token = "0x6000277")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return TextAnchor.UpperLeft;
			}
			[Token(Token = "0x6000278")]
			[Address(RVA = "0x8DC890", Offset = "0x8DBC90", VA = "0x108DC890")]
			set
			{
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B6")]
		protected RectTransform rectTransform
		{
			[Token(Token = "0x6000279")]
			[Address(RVA = "0x8DC820", Offset = "0x8DBC20", VA = "0x108DC820")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B7")]
		protected List<RectTransform> rectChildren
		{
			[Token(Token = "0x600027A")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x8DB860", Offset = "0x8DAC60", VA = "0x108DB860", Slot = "28")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x060002BB RID: 699
		[Token(Token = "0x600027C")]
		[Address(Slot = "29")]
		public abstract void CalculateLayoutInputVertical();

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00003000 File Offset: 0x00001200
		[Token(Token = "0x170000B8")]
		public virtual float minWidth
		{
			[Token(Token = "0x600027D")]
			[Address(RVA = "0x8DC7C0", Offset = "0x8DBBC0", VA = "0x108DC7C0", Slot = "30")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002BD RID: 701 RVA: 0x00003018 File Offset: 0x00001218
		[Token(Token = "0x170000B9")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x600027E")]
			[Address(RVA = "0x8DC800", Offset = "0x8DBC00", VA = "0x108DC800", Slot = "31")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00003030 File Offset: 0x00001230
		[Token(Token = "0x170000BA")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x600027F")]
			[Address(RVA = "0x8DC660", Offset = "0x8DBA60", VA = "0x108DC660", Slot = "32")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002BF RID: 703 RVA: 0x00003048 File Offset: 0x00001248
		[Token(Token = "0x170000BB")]
		public virtual float minHeight
		{
			[Token(Token = "0x6000280")]
			[Address(RVA = "0x8DC7A0", Offset = "0x8DBBA0", VA = "0x108DC7A0", Slot = "33")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00003060 File Offset: 0x00001260
		[Token(Token = "0x170000BC")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x6000281")]
			[Address(RVA = "0x8DC7E0", Offset = "0x8DBBE0", VA = "0x108DC7E0", Slot = "34")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00003078 File Offset: 0x00001278
		[Token(Token = "0x170000BD")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x6000282")]
			[Address(RVA = "0x8DC640", Offset = "0x8DBA40", VA = "0x108DC640", Slot = "35")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00003090 File Offset: 0x00001290
		[Token(Token = "0x170000BE")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x6000283")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "36")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060002C3 RID: 707
		[Token(Token = "0x6000284")]
		[Address(Slot = "37")]
		public abstract void SetLayoutHorizontal();

		// Token: 0x060002C4 RID: 708
		[Token(Token = "0x6000285")]
		[Address(Slot = "38")]
		public abstract void SetLayoutVertical();

		// Token: 0x060002C5 RID: 709 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000286")]
		[Address(RVA = "0x8DC520", Offset = "0x8DB920", VA = "0x108DC520")]
		protected LayoutGroup()
		{
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000287")]
		[Address(RVA = "0x8DBDD0", Offset = "0x8DB1D0", VA = "0x108DBDD0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000288")]
		[Address(RVA = "0x8DBD50", Offset = "0x8DB150", VA = "0x108DBD50", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000289")]
		[Address(RVA = "0x8DBD40", Offset = "0x8DB140", VA = "0x108DBD40", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000030A8 File Offset: 0x000012A8
		[Token(Token = "0x600028A")]
		[Address(RVA = "0x8DBD00", Offset = "0x8DB100", VA = "0x108DBD00")]
		protected float GetTotalMinSize(int axis)
		{
			return 0f;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000030C0 File Offset: 0x000012C0
		[Token(Token = "0x600028B")]
		[Address(RVA = "0x8DBD20", Offset = "0x8DB120", VA = "0x108DBD20")]
		protected float GetTotalPreferredSize(int axis)
		{
			return 0f;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x000030D8 File Offset: 0x000012D8
		[Token(Token = "0x600028C")]
		[Address(RVA = "0x8DBCE0", Offset = "0x8DB0E0", VA = "0x108DBCE0")]
		protected float GetTotalFlexibleSize(int axis)
		{
			return 0f;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000030F0 File Offset: 0x000012F0
		[Token(Token = "0x600028D")]
		[Address(RVA = "0x8DBBB0", Offset = "0x8DAFB0", VA = "0x108DBBB0")]
		protected float GetStartOffset(int axis, float requiredSpaceWithoutPadding)
		{
			return 0f;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00003108 File Offset: 0x00001308
		[Token(Token = "0x600028E")]
		[Address(RVA = "0x8DBB50", Offset = "0x8DAF50", VA = "0x108DBB50")]
		protected float GetAlignmentOnAxis(int axis)
		{
			return 0f;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600028F")]
		[Address(RVA = "0x8DC4C0", Offset = "0x8DB8C0", VA = "0x108DC4C0")]
		protected void SetLayoutInputForAxis(float totalMin, float totalPreferred, float totalFlexible, int axis)
		{
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000290")]
		[Address(RVA = "0x8DC2A0", Offset = "0x8DB6A0", VA = "0x108DC2A0")]
		protected void SetChildAlongAxis(RectTransform rect, int axis, float pos)
		{
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000291")]
		[Address(RVA = "0x8DBF20", Offset = "0x8DB320", VA = "0x108DBF20")]
		protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float scaleFactor)
		{
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000292")]
		[Address(RVA = "0x8DC320", Offset = "0x8DB720", VA = "0x108DC320")]
		protected void SetChildAlongAxis(RectTransform rect, int axis, float pos, float size)
		{
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000293")]
		[Address(RVA = "0x8DC0E0", Offset = "0x8DB4E0", VA = "0x108DC0E0")]
		protected void SetChildAlongAxisWithScale(RectTransform rect, int axis, float pos, float size, float scaleFactor)
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x00003120 File Offset: 0x00001320
		[Token(Token = "0x170000BF")]
		private bool isRootLayoutGroup
		{
			[Token(Token = "0x6000294")]
			[Address(RVA = "0x8DC680", Offset = "0x8DBA80", VA = "0x108DC680")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000295")]
		[Address(RVA = "0x8DBDF0", Offset = "0x8DB1F0", VA = "0x108DBDF0", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000296")]
		[Address(RVA = "0x8DBD40", Offset = "0x8DB140", VA = "0x108DBD40", Slot = "39")]
		protected virtual void OnTransformChildrenChanged()
		{
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000297")]
		[Address(RVA = "0x270E80", Offset = "0x270280", VA = "0x10270E80")]
		protected void SetProperty<T>(ref T currentValue, T newValue)
		{
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000298")]
		[Address(RVA = "0x8DC3B0", Offset = "0x8DB7B0", VA = "0x108DC3B0")]
		protected void SetDirty()
		{
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000299")]
		[Address(RVA = "0x8DBB00", Offset = "0x8DAF00", VA = "0x108DBB00")]
		private IEnumerator DelayedSetDirty(RectTransform rectTransform)
		{
			return null;
		}

		// Token: 0x0400016B RID: 363
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000E2")]
		[SerializeField]
		protected RectOffset m_Padding;

		// Token: 0x0400016C RID: 364
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000E3")]
		[SerializeField]
		protected TextAnchor m_ChildAlignment;

		// Token: 0x0400016D RID: 365
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000E4")]
		[NonSerialized]
		private RectTransform m_Rect;

		// Token: 0x0400016E RID: 366
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E5")]
		protected DrivenRectTransformTracker m_Tracker;

		// Token: 0x0400016F RID: 367
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000E6")]
		private Vector2 m_TotalMinSize;

		// Token: 0x04000170 RID: 368
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000E7")]
		private Vector2 m_TotalPreferredSize;

		// Token: 0x04000171 RID: 369
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000E8")]
		private Vector2 m_TotalFlexibleSize;

		// Token: 0x04000172 RID: 370
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000E9")]
		[NonSerialized]
		private List<RectTransform> m_RectChildren;

		// Token: 0x0200004C RID: 76
		[Token(Token = "0x200009A")]
		[CompilerGenerated]
		private sealed class <DelayedSetDirty>d__56 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x060002D9 RID: 729 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000661")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <DelayedSetDirty>d__56(int <>1__state)
			{
			}

			// Token: 0x060002DA RID: 730 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000662")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x060002DB RID: 731 RVA: 0x00003138 File Offset: 0x00001338
			[Token(Token = "0x6000663")]
			[Address(RVA = "0x8F05C0", Offset = "0x8EF9C0", VA = "0x108F05C0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x060002DC RID: 732 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001BB")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000664")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x060002DD RID: 733 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000665")]
			[Address(RVA = "0x8F0640", Offset = "0x8EFA40", VA = "0x108F0640", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060002DE RID: 734 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001BC")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000666")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000173 RID: 371
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40002AE")]
			private int <>1__state;

			// Token: 0x04000174 RID: 372
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40002AF")]
			private object <>2__current;

			// Token: 0x04000175 RID: 373
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40002B0")]
			public RectTransform rectTransform;
		}
	}
}
