using System;
using System.Collections.Generic;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B3 RID: 179
	[Token(Token = "0x2000068")]
	[RequireComponent(typeof(EventSystem))]
	public abstract class BaseInputModule : UIBehaviour
	{
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000192")]
		public BaseInput input
		{
			[Token(Token = "0x600059A")]
			[Address(RVA = "0x48C180", Offset = "0x48B580", VA = "0x1048C180")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000193")]
		public BaseInput inputOverride
		{
			[Token(Token = "0x600059B")]
			[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00")]
			get
			{
				return null;
			}
			[Token(Token = "0x600059C")]
			[Address(RVA = "0x2B0E20", Offset = "0x2B0220", VA = "0x102B0E20")]
			set
			{
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000194")]
		protected EventSystem eventSystem
		{
			[Token(Token = "0x600059D")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600059E")]
		[Address(RVA = "0x48C080", Offset = "0x48B480", VA = "0x1048C080", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600059F")]
		[Address(RVA = "0x48C050", Offset = "0x48B450", VA = "0x1048C050", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x06000630 RID: 1584
		[Token(Token = "0x60005A0")]
		[Address(Slot = "17")]
		public abstract void Process();

		// Token: 0x06000631 RID: 1585 RVA: 0x00004518 File Offset: 0x00002718
		[Token(Token = "0x60005A1")]
		[Address(RVA = "0x48B870", Offset = "0x48AC70", VA = "0x1048B870")]
		protected static RaycastResult FindFirstRaycast(List<RaycastResult> candidates)
		{
			return default(RaycastResult);
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x00004530 File Offset: 0x00002730
		[Token(Token = "0x60005A2")]
		[Address(RVA = "0x48B6A0", Offset = "0x48AAA0", VA = "0x1048B6A0")]
		protected static MoveDirection DetermineMoveDirection(float x, float y)
		{
			return MoveDirection.Left;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x00004548 File Offset: 0x00002748
		[Token(Token = "0x60005A3")]
		[Address(RVA = "0x48B5B0", Offset = "0x48A9B0", VA = "0x1048B5B0")]
		protected static MoveDirection DetermineMoveDirection(float x, float y, float deadZone)
		{
			return MoveDirection.Left;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A4")]
		[Address(RVA = "0x48B6D0", Offset = "0x48AAD0", VA = "0x1048B6D0")]
		protected static GameObject FindCommonRoot(GameObject g1, GameObject g2)
		{
			return null;
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005A5")]
		[Address(RVA = "0x48BBA0", Offset = "0x48AFA0", VA = "0x1048BBA0")]
		protected void HandlePointerExitAndEnter(PointerEventData currentPointerData, GameObject newEnterTarget)
		{
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A6")]
		[Address(RVA = "0x48B9B0", Offset = "0x48ADB0", VA = "0x1048B9B0", Slot = "18")]
		protected virtual AxisEventData GetAxisEventData(float x, float y, float moveDeadZone)
		{
			return null;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005A7")]
		[Address(RVA = "0x48BB20", Offset = "0x48AF20", VA = "0x1048BB20", Slot = "19")]
		protected virtual BaseEventData GetBaseEventData()
		{
			return null;
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00004560 File Offset: 0x00002760
		[Token(Token = "0x60005A8")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "20")]
		public virtual bool IsPointerOverGameObject(int pointerId)
		{
			return default(bool);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x00004578 File Offset: 0x00002778
		[Token(Token = "0x60005A9")]
		[Address(RVA = "0x48C0E0", Offset = "0x48B4E0", VA = "0x1048C0E0", Slot = "21")]
		public virtual bool ShouldActivateModule()
		{
			return default(bool);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		public virtual void DeactivateModule()
		{
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "23")]
		public virtual void ActivateModule()
		{
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "24")]
		public virtual void UpdateModule()
		{
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x00004590 File Offset: 0x00002790
		[Token(Token = "0x60005AD")]
		[Address(RVA = "0x1CA160", Offset = "0x1C9560", VA = "0x101CA160", Slot = "25")]
		public virtual bool IsModuleSupported()
		{
			return default(bool);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005AE")]
		[Address(RVA = "0x48C120", Offset = "0x48B520", VA = "0x1048C120")]
		protected BaseInputModule()
		{
		}

		// Token: 0x040002D9 RID: 729
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001EC")]
		[NonSerialized]
		protected List<RaycastResult> m_RaycastResultCache;

		// Token: 0x040002DA RID: 730
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001ED")]
		private AxisEventData m_AxisEventData;

		// Token: 0x040002DB RID: 731
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40001EE")]
		private EventSystem m_EventSystem;

		// Token: 0x040002DC RID: 732
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001EF")]
		private BaseEventData m_BaseEventData;

		// Token: 0x040002DD RID: 733
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40001F0")]
		protected BaseInput m_InputOverride;

		// Token: 0x040002DE RID: 734
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001F1")]
		private BaseInput m_DefaultInput;
	}
}
