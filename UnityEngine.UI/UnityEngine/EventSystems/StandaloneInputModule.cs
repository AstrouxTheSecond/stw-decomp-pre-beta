using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B8 RID: 184
	[Token(Token = "0x200006A")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x34A90", Offset = "0x33E90")]
	public class StandaloneInputModule : PointerInputModule
	{
		// Token: 0x0600065C RID: 1628 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005BF")]
		[Address(RVA = "0x4A0A70", Offset = "0x49FE70", VA = "0x104A0A70")]
		protected StandaloneInputModule()
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00004680 File Offset: 0x00002880
		[Token(Token = "0x17000195")]
		[Obsolete]
		public StandaloneInputModule.InputMode inputMode
		{
			[Token(Token = "0x60005C0")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20")]
			get
			{
				return StandaloneInputModule.InputMode.Mouse;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00004698 File Offset: 0x00002898
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000196")]
		[Obsolete]
		public bool allowActivationOnMobileDevice
		{
			[Token(Token = "0x60005C1")]
			[Address(RVA = "0x2FA760", Offset = "0x2F9B60", VA = "0x102FA760")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60005C2")]
			[Address(RVA = "0x4A0AE0", Offset = "0x49FEE0", VA = "0x104A0AE0")]
			set
			{
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x000046B0 File Offset: 0x000028B0
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000197")]
		public bool forceModuleActive
		{
			[Token(Token = "0x60005C3")]
			[Address(RVA = "0x2FA760", Offset = "0x2F9B60", VA = "0x102FA760")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60005C4")]
			[Address(RVA = "0x4A0AE0", Offset = "0x49FEE0", VA = "0x104A0AE0")]
			set
			{
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x000046C8 File Offset: 0x000028C8
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000198")]
		public float inputActionsPerSecond
		{
			[Token(Token = "0x60005C5")]
			[Address(RVA = "0x1A2110", Offset = "0x1A1510", VA = "0x101A2110")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60005C6")]
			[Address(RVA = "0x4A0AF0", Offset = "0x49FEF0", VA = "0x104A0AF0")]
			set
			{
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x000046E0 File Offset: 0x000028E0
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000199")]
		public float repeatDelay
		{
			[Token(Token = "0x60005C7")]
			[Address(RVA = "0x2FA730", Offset = "0x2F9B30", VA = "0x102FA730")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x60005C8")]
			[Address(RVA = "0x4A0B10", Offset = "0x49FF10", VA = "0x104A0B10")]
			set
			{
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019A")]
		public string horizontalAxis
		{
			[Token(Token = "0x60005C9")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return null;
			}
			[Token(Token = "0x60005CA")]
			[Address(RVA = "0x1DD480", Offset = "0x1DC880", VA = "0x101DD480")]
			set
			{
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019B")]
		public string verticalAxis
		{
			[Token(Token = "0x60005CB")]
			[Address(RVA = "0x2A2E40", Offset = "0x2A2240", VA = "0x102A2E40")]
			get
			{
				return null;
			}
			[Token(Token = "0x60005CC")]
			[Address(RVA = "0x1DBE60", Offset = "0x1DB260", VA = "0x101DBE60")]
			set
			{
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019C")]
		public string submitButton
		{
			[Token(Token = "0x60005CD")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return null;
			}
			[Token(Token = "0x60005CE")]
			[Address(RVA = "0x1DD490", Offset = "0x1DC890", VA = "0x101DD490")]
			set
			{
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019D")]
		public string cancelButton
		{
			[Token(Token = "0x60005CF")]
			[Address(RVA = "0x2A2E60", Offset = "0x2A2260", VA = "0x102A2E60")]
			get
			{
				return null;
			}
			[Token(Token = "0x60005D0")]
			[Address(RVA = "0x285090", Offset = "0x284490", VA = "0x10285090")]
			set
			{
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000046F8 File Offset: 0x000028F8
		[Token(Token = "0x60005D1")]
		[Address(RVA = "0x4A0910", Offset = "0x49FD10", VA = "0x104A0910")]
		private bool ShouldIgnoreEventsOnNoFocus()
		{
			return default(bool);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D2")]
		[Address(RVA = "0x4A0930", Offset = "0x49FD30", VA = "0x104A0930", Slot = "24")]
		public override void UpdateModule()
		{
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D3")]
		[Address(RVA = "0x49FCA0", Offset = "0x49F0A0", VA = "0x1049FCA0")]
		private void ReleaseMouse(PointerEventData pointerEvent, GameObject currentOverGo)
		{
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00004710 File Offset: 0x00002910
		[Token(Token = "0x60005D4")]
		[Address(RVA = "0x49E680", Offset = "0x49DA80", VA = "0x1049E680", Slot = "25")]
		public override bool IsModuleSupported()
		{
			return default(bool);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00004728 File Offset: 0x00002928
		[Token(Token = "0x60005D5")]
		[Address(RVA = "0x4A0690", Offset = "0x49FA90", VA = "0x104A0690", Slot = "21")]
		public override bool ShouldActivateModule()
		{
			return default(bool);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D6")]
		[Address(RVA = "0x49E3A0", Offset = "0x49D7A0", VA = "0x1049E3A0", Slot = "23")]
		public override void ActivateModule()
		{
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D7")]
		[Address(RVA = "0x49E4F0", Offset = "0x49D8F0", VA = "0x1049E4F0", Slot = "22")]
		public override void DeactivateModule()
		{
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005D8")]
		[Address(RVA = "0x49FAD0", Offset = "0x49EED0", VA = "0x1049FAD0", Slot = "17")]
		public override void Process()
		{
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00004740 File Offset: 0x00002940
		[Token(Token = "0x60005D9")]
		[Address(RVA = "0x49ED20", Offset = "0x49E120", VA = "0x1049ED20")]
		private bool ProcessTouchEvents()
		{
			return default(bool);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005DA")]
		[Address(RVA = "0x49F4C0", Offset = "0x49E8C0", VA = "0x1049F4C0")]
		protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
		{
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00004758 File Offset: 0x00002958
		[Token(Token = "0x60005DB")]
		[Address(RVA = "0x4A0340", Offset = "0x49F740", VA = "0x104A0340")]
		protected bool SendSubmitEventToSelectedObject()
		{
			return default(bool);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00004770 File Offset: 0x00002970
		[Token(Token = "0x60005DC")]
		[Address(RVA = "0x49E500", Offset = "0x49D900", VA = "0x1049E500")]
		private Vector2 GetRawMoveVector()
		{
			return default(Vector2);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00004788 File Offset: 0x00002988
		[Token(Token = "0x60005DD")]
		[Address(RVA = "0x49FF40", Offset = "0x49F340", VA = "0x1049FF40")]
		protected bool SendMoveEventToSelectedObject()
		{
			return default(bool);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005DE")]
		[Address(RVA = "0x49E9A0", Offset = "0x49DDA0", VA = "0x1049E9A0")]
		protected void ProcessMouseEvent()
		{
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x000047A0 File Offset: 0x000029A0
		[Token(Token = "0x60005DF")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "30")]
		[Obsolete]
		protected virtual bool ForceAutoSelect()
		{
			return default(bool);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E0")]
		[Address(RVA = "0x49E6F0", Offset = "0x49DAF0", VA = "0x1049E6F0")]
		protected void ProcessMouseEvent(int id)
		{
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x000047B8 File Offset: 0x000029B8
		[Token(Token = "0x60005E1")]
		[Address(RVA = "0x4A0560", Offset = "0x49F960", VA = "0x104A0560")]
		protected bool SendUpdateEventToSelectedObject()
		{
			return default(bool);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E2")]
		[Address(RVA = "0x49E9C0", Offset = "0x49DDC0", VA = "0x1049E9C0")]
		protected void ProcessMousePress(PointerInputModule.MouseButtonEventData data)
		{
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005E3")]
		[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
		protected GameObject GetCurrentFocusedGameObject()
		{
			return null;
		}

		// Token: 0x040002EA RID: 746
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40001F8")]
		private float m_PrevActionTime;

		// Token: 0x040002EB RID: 747
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001F9")]
		private Vector2 m_LastMoveVector;

		// Token: 0x040002EC RID: 748
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001FA")]
		private int m_ConsecutiveMoveCount;

		// Token: 0x040002ED RID: 749
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40001FB")]
		private Vector2 m_LastMousePosition;

		// Token: 0x040002EE RID: 750
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40001FC")]
		private Vector2 m_MousePosition;

		// Token: 0x040002EF RID: 751
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40001FD")]
		private GameObject m_CurrentFocusedGameObject;

		// Token: 0x040002F0 RID: 752
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40001FE")]
		private PointerEventData m_InputPointerEvent;

		// Token: 0x040002F1 RID: 753
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40001FF")]
		[SerializeField]
		private string m_HorizontalAxis;

		// Token: 0x040002F2 RID: 754
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000200")]
		[SerializeField]
		private string m_VerticalAxis;

		// Token: 0x040002F3 RID: 755
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000201")]
		[SerializeField]
		private string m_SubmitButton;

		// Token: 0x040002F4 RID: 756
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x4000202")]
		[SerializeField]
		private string m_CancelButton;

		// Token: 0x040002F5 RID: 757
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x4000203")]
		[SerializeField]
		private float m_InputActionsPerSecond;

		// Token: 0x040002F6 RID: 758
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x4000204")]
		[SerializeField]
		private float m_RepeatDelay;

		// Token: 0x040002F7 RID: 759
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x4000205")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x35030", Offset = "0x34430")]
		private bool m_ForceModuleActive;

		// Token: 0x020000B9 RID: 185
		[Token(Token = "0x20000C2")]
		[Obsolete]
		public enum InputMode
		{
			// Token: 0x040002F9 RID: 761
			[Token(Token = "0x4000318")]
			Mouse,
			// Token: 0x040002FA RID: 762
			[Token(Token = "0x4000319")]
			Buttons
		}
	}
}
