using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;

namespace UnityEngine.UI
{
	// Token: 0x0200004D RID: 77
	[Token(Token = "0x2000026")]
	public class LayoutRebuilder : ICanvasElement
	{
		// Token: 0x060002DF RID: 735 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x8DCA40", Offset = "0x8DBE40", VA = "0x108DCA40")]
		private void Initialize(RectTransform controller)
		{
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600029B")]
		[Address(RVA = "0x8DC910", Offset = "0x8DBD10", VA = "0x108DC910")]
		private void Clear()
		{
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600029C")]
		[Address(RVA = "0x8DDB80", Offset = "0x8DCF80", VA = "0x108DDB80")]
		static LayoutRebuilder()
		{
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600029D")]
		[Address(RVA = "0x8DD5D0", Offset = "0x8DC9D0", VA = "0x108DD5D0")]
		private static void ReapplyDrivenProperties(RectTransform driven)
		{
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C0")]
		public Transform transform
		{
			[Token(Token = "0x600029E")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00003150 File Offset: 0x00001350
		[Token(Token = "0x600029F")]
		[Address(RVA = "0x8DCA80", Offset = "0x8DBE80", VA = "0x108DCA80", Slot = "8")]
		public bool IsDestroyed()
		{
			return default(bool);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A0")]
		[Address(RVA = "0x8DD8B0", Offset = "0x8DCCB0", VA = "0x108DD8B0")]
		private static void StripDisabledBehavioursFromList(List<Component> components)
		{
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A1")]
		[Address(RVA = "0x8DC980", Offset = "0x8DBD80", VA = "0x108DC980")]
		public static void ForceRebuildLayoutImmediate(RectTransform layoutRoot)
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A2")]
		[Address(RVA = "0x8DD620", Offset = "0x8DCA20", VA = "0x108DD620", Slot = "4")]
		public void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A3")]
		[Address(RVA = "0x8DD350", Offset = "0x8DC750", VA = "0x108DD350")]
		private void PerformLayoutControl(RectTransform rect, UnityAction<Component> action)
		{
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A4")]
		[Address(RVA = "0x8DD120", Offset = "0x8DC520", VA = "0x108DD120")]
		private void PerformLayoutCalculation(RectTransform rect, UnityAction<Component> action)
		{
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A5")]
		[Address(RVA = "0x8DCB50", Offset = "0x8DBF50", VA = "0x108DCB50")]
		public static void MarkLayoutForRebuild(RectTransform rect)
		{
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00003168 File Offset: 0x00001368
		[Token(Token = "0x60002A6")]
		[Address(RVA = "0x8DD9C0", Offset = "0x8DCDC0", VA = "0x108DD9C0")]
		private static bool ValidController(RectTransform layoutRoot, List<Component> comps)
		{
			return default(bool);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A7")]
		[Address(RVA = "0x8DCFE0", Offset = "0x8DC3E0", VA = "0x108DCFE0")]
		private static void MarkLayoutRootForRebuild(RectTransform controller)
		{
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A8")]
		[Address(RVA = "0x8DCAE0", Offset = "0x8DBEE0", VA = "0x108DCAE0", Slot = "6")]
		public void LayoutComplete()
		{
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002A9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		public void GraphicUpdateComplete()
		{
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00003180 File Offset: 0x00001380
		[Token(Token = "0x60002AA")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00003198 File Offset: 0x00001398
		[Token(Token = "0x60002AB")]
		[Address(RVA = "0x8DC930", Offset = "0x8DBD30", VA = "0x108DC930", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60002AC")]
		[Address(RVA = "0x8DD980", Offset = "0x8DCD80", VA = "0x108DD980", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60002AD")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public LayoutRebuilder()
		{
		}

		// Token: 0x04000176 RID: 374
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000EA")]
		private RectTransform m_ToRebuild;

		// Token: 0x04000177 RID: 375
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000EB")]
		private int m_CachedHashFromTransform;

		// Token: 0x04000178 RID: 376
		[Token(Token = "0x40000EC")]
		private static ObjectPool<LayoutRebuilder> s_Rebuilders;

		// Token: 0x0200004E RID: 78
		[Token(Token = "0x200009B")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060002F3 RID: 755 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000667")]
			[Address(RVA = "0x8F0E40", Offset = "0x8F0240", VA = "0x108F0E40")]
			static <>c()
			{
			}

			// Token: 0x060002F4 RID: 756 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000668")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000669")]
			[Address(RVA = "0x8F0DD0", Offset = "0x8F01D0", VA = "0x108F0DD0")]
			internal void <.cctor>b__5_0(LayoutRebuilder x)
			{
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x000031B0 File Offset: 0x000013B0
			[Token(Token = "0x600066A")]
			[Address(RVA = "0x8F0D40", Offset = "0x8F0140", VA = "0x108F0D40")]
			internal bool <StripDisabledBehavioursFromList>b__10_0(Component e)
			{
				return default(bool);
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066B")]
			[Address(RVA = "0x8F0BC0", Offset = "0x8EFFC0", VA = "0x108F0BC0")]
			internal void <Rebuild>b__12_0(Component e)
			{
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066C")]
			[Address(RVA = "0x8F0C20", Offset = "0x8F0020", VA = "0x108F0C20")]
			internal void <Rebuild>b__12_1(Component e)
			{
			}

			// Token: 0x060002F9 RID: 761 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066D")]
			[Address(RVA = "0x8F0C80", Offset = "0x8F0080", VA = "0x108F0C80")]
			internal void <Rebuild>b__12_2(Component e)
			{
			}

			// Token: 0x060002FA RID: 762 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600066E")]
			[Address(RVA = "0x8F0CE0", Offset = "0x8F00E0", VA = "0x108F0CE0")]
			internal void <Rebuild>b__12_3(Component e)
			{
			}

			// Token: 0x04000179 RID: 377
			[Token(Token = "0x40002B1")]
			public static readonly LayoutRebuilder.<>c <>9;

			// Token: 0x0400017A RID: 378
			[Token(Token = "0x40002B2")]
			public static Predicate<Component> <>9__10_0;

			// Token: 0x0400017B RID: 379
			[Token(Token = "0x40002B3")]
			public static UnityAction<Component> <>9__12_0;

			// Token: 0x0400017C RID: 380
			[Token(Token = "0x40002B4")]
			public static UnityAction<Component> <>9__12_1;

			// Token: 0x0400017D RID: 381
			[Token(Token = "0x40002B5")]
			public static UnityAction<Component> <>9__12_2;

			// Token: 0x0400017E RID: 382
			[Token(Token = "0x40002B6")]
			public static UnityAction<Component> <>9__12_3;
		}
	}
}
