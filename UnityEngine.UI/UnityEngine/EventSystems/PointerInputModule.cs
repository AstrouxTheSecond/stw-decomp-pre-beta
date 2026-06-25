using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B4 RID: 180
	[Token(Token = "0x2000069")]
	public abstract class PointerInputModule : BaseInputModule
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x000045A8 File Offset: 0x000027A8
		[Token(Token = "0x60005AF")]
		[Address(RVA = "0x49C980", Offset = "0x49BD80", VA = "0x1049C980")]
		protected bool GetPointerData(int id, out PointerEventData data, bool create)
		{
			return default(bool);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005B0")]
		[Address(RVA = "0x49D2B0", Offset = "0x49C6B0", VA = "0x1049D2B0")]
		protected void RemovePointerData(PointerEventData data)
		{
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B1")]
		[Address(RVA = "0x49CB70", Offset = "0x49BF70", VA = "0x1049CB70")]
		protected PointerEventData GetTouchPointerEventData(Touch input, out bool pressed, out bool released)
		{
			return null;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005B2")]
		[Address(RVA = "0x49C220", Offset = "0x49B620", VA = "0x1049C220")]
		protected void CopyFromTo(PointerEventData from, PointerEventData to)
		{
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x000045C0 File Offset: 0x000027C0
		[Token(Token = "0x60005B3")]
		[Address(RVA = "0x49D390", Offset = "0x49C790", VA = "0x1049D390")]
		protected PointerEventData.FramePressState StateForMouseButton(int buttonId)
		{
			return PointerEventData.FramePressState.Pressed;
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B4")]
		[Address(RVA = "0x49C960", Offset = "0x49BD60", VA = "0x1049C960", Slot = "26")]
		protected virtual PointerInputModule.MouseState GetMousePointerEventData()
		{
			return null;
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B5")]
		[Address(RVA = "0x49C3C0", Offset = "0x49B7C0", VA = "0x1049C3C0", Slot = "27")]
		protected virtual PointerInputModule.MouseState GetMousePointerEventData(int id)
		{
			return null;
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005B6")]
		[Address(RVA = "0x49C390", Offset = "0x49B790", VA = "0x1049C390")]
		protected PointerEventData GetLastPointerEventData(int id)
		{
			return null;
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x000045D8 File Offset: 0x000027D8
		[Token(Token = "0x60005B7")]
		[Address(RVA = "0x49D300", Offset = "0x49C700", VA = "0x1049D300")]
		private static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold)
		{
			return default(bool);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005B8")]
		[Address(RVA = "0x49D240", Offset = "0x49C640", VA = "0x1049D240", Slot = "28")]
		protected virtual void ProcessMove(PointerEventData pointerEvent)
		{
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005B9")]
		[Address(RVA = "0x49CF10", Offset = "0x49C310", VA = "0x1049CF10", Slot = "29")]
		protected virtual void ProcessDrag(PointerEventData pointerEvent)
		{
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x000045F0 File Offset: 0x000027F0
		[Token(Token = "0x60005BA")]
		[Address(RVA = "0x49CE90", Offset = "0x49C290", VA = "0x1049CE90", Slot = "20")]
		public override bool IsPointerOverGameObject(int pointerId)
		{
			return default(bool);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005BB")]
		[Address(RVA = "0x49C090", Offset = "0x49B490", VA = "0x1049C090")]
		protected void ClearSelection()
		{
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005BC")]
		[Address(RVA = "0x49D410", Offset = "0x49C810", VA = "0x1049D410", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005BD")]
		[Address(RVA = "0x49C2D0", Offset = "0x49B6D0", VA = "0x1049C2D0")]
		protected void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
		{
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005BE")]
		[Address(RVA = "0x49D5E0", Offset = "0x49C9E0", VA = "0x1049D5E0")]
		protected PointerInputModule()
		{
		}

		// Token: 0x040002DF RID: 735
		[Token(Token = "0x40001F2")]
		public const int kMouseLeftId = -1;

		// Token: 0x040002E0 RID: 736
		[Token(Token = "0x40001F3")]
		public const int kMouseRightId = -2;

		// Token: 0x040002E1 RID: 737
		[Token(Token = "0x40001F4")]
		public const int kMouseMiddleId = -3;

		// Token: 0x040002E2 RID: 738
		[Token(Token = "0x40001F5")]
		public const int kFakeTouchesId = -4;

		// Token: 0x040002E3 RID: 739
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40001F6")]
		protected Dictionary<int, PointerEventData> m_PointerData;

		// Token: 0x040002E4 RID: 740
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001F7")]
		private readonly PointerInputModule.MouseState m_MouseState;

		// Token: 0x020000B5 RID: 181
		[Token(Token = "0x20000BF")]
		protected class ButtonState
		{
			// Token: 0x170001AA RID: 426
			// (get) Token: 0x0600064F RID: 1615 RVA: 0x00002050 File Offset: 0x00000250
			// (set) Token: 0x06000650 RID: 1616 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001C1")]
			public PointerInputModule.MouseButtonEventData eventData
			{
				[Token(Token = "0x60006B2")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
				get
				{
					return null;
				}
				[Token(Token = "0x60006B3")]
				[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
				set
				{
				}
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x06000651 RID: 1617 RVA: 0x00004608 File Offset: 0x00002808
			// (set) Token: 0x06000652 RID: 1618 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x170001C2")]
			public PointerEventData.InputButton button
			{
				[Token(Token = "0x60006B4")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return PointerEventData.InputButton.Left;
				}
				[Token(Token = "0x60006B5")]
				[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
				set
				{
				}
			}

			// Token: 0x06000653 RID: 1619 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006B6")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public ButtonState()
			{
			}

			// Token: 0x040002E5 RID: 741
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000312")]
			private PointerEventData.InputButton m_Button;

			// Token: 0x040002E6 RID: 742
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000313")]
			private PointerInputModule.MouseButtonEventData m_EventData;
		}

		// Token: 0x020000B6 RID: 182
		[Token(Token = "0x20000C0")]
		protected class MouseState
		{
			// Token: 0x06000654 RID: 1620 RVA: 0x00004620 File Offset: 0x00002820
			[Token(Token = "0x60006B7")]
			[Address(RVA = "0x49A460", Offset = "0x499860", VA = "0x1049A460")]
			public bool AnyPressesThisFrame()
			{
				return default(bool);
			}

			// Token: 0x06000655 RID: 1621 RVA: 0x00004638 File Offset: 0x00002838
			[Token(Token = "0x60006B8")]
			[Address(RVA = "0x49A500", Offset = "0x499900", VA = "0x1049A500")]
			public bool AnyReleasesThisFrame()
			{
				return default(bool);
			}

			// Token: 0x06000656 RID: 1622 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60006B9")]
			[Address(RVA = "0x49A5A0", Offset = "0x4999A0", VA = "0x1049A5A0")]
			public PointerInputModule.ButtonState GetButtonState(PointerEventData.InputButton button)
			{
				return null;
			}

			// Token: 0x06000657 RID: 1623 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BA")]
			[Address(RVA = "0x49A6B0", Offset = "0x499AB0", VA = "0x1049A6B0")]
			public void SetButtonState(PointerEventData.InputButton button, PointerEventData.FramePressState stateForMouseButton, PointerEventData data)
			{
			}

			// Token: 0x06000658 RID: 1624 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BB")]
			[Address(RVA = "0x49A6F0", Offset = "0x499AF0", VA = "0x1049A6F0")]
			public MouseState()
			{
			}

			// Token: 0x040002E7 RID: 743
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000314")]
			private List<PointerInputModule.ButtonState> m_TrackedButtons;
		}

		// Token: 0x020000B7 RID: 183
		[Token(Token = "0x20000C1")]
		public class MouseButtonEventData
		{
			// Token: 0x06000659 RID: 1625 RVA: 0x00004650 File Offset: 0x00002850
			[Token(Token = "0x60006BC")]
			[Address(RVA = "0x49A420", Offset = "0x499820", VA = "0x1049A420")]
			public bool PressedThisFrame()
			{
				return default(bool);
			}

			// Token: 0x0600065A RID: 1626 RVA: 0x00004668 File Offset: 0x00002868
			[Token(Token = "0x60006BD")]
			[Address(RVA = "0x49A440", Offset = "0x499840", VA = "0x1049A440")]
			public bool ReleasedThisFrame()
			{
				return default(bool);
			}

			// Token: 0x0600065B RID: 1627 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x60006BE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public MouseButtonEventData()
			{
			}

			// Token: 0x040002E8 RID: 744
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000315")]
			public PointerEventData.FramePressState buttonState;

			// Token: 0x040002E9 RID: 745
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000316")]
			public PointerEventData buttonData;
		}
	}
}
