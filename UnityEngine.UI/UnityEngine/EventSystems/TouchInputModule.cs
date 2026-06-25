using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000BA RID: 186
	[Token(Token = "0x200006B")]
	[Obsolete]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x35430", Offset = "0x34830")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x35430", Offset = "0x34830")]
	public class TouchInputModule : PointerInputModule
	{
		// Token: 0x06000681 RID: 1665 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E4")]
		[Address(RVA = "0x4A1FF0", Offset = "0x4A13F0", VA = "0x104A1FF0")]
		protected TouchInputModule()
		{
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x000047D0 File Offset: 0x000029D0
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019E")]
		[Obsolete]
		public bool allowActivationOnStandalone
		{
			[Token(Token = "0x60005E5")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60005E6")]
			[Address(RVA = "0x4A2010", Offset = "0x4A1410", VA = "0x104A2010")]
			set
			{
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x000047E8 File Offset: 0x000029E8
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700019F")]
		public bool forceModuleActive
		{
			[Token(Token = "0x60005E7")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60005E8")]
			[Address(RVA = "0x4A2010", Offset = "0x4A1410", VA = "0x104A2010")]
			set
			{
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005E9")]
		[Address(RVA = "0x4A1E80", Offset = "0x4A1280", VA = "0x104A1E80", Slot = "24")]
		public override void UpdateModule()
		{
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00004800 File Offset: 0x00002A00
		[Token(Token = "0x60005EA")]
		[Address(RVA = "0x4A0C90", Offset = "0x4A0090", VA = "0x104A0C90", Slot = "25")]
		public override bool IsModuleSupported()
		{
			return default(bool);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00004818 File Offset: 0x00002A18
		[Token(Token = "0x60005EB")]
		[Address(RVA = "0x4A1AA0", Offset = "0x4A0EA0", VA = "0x104A1AA0", Slot = "21")]
		public override bool ShouldActivateModule()
		{
			return default(bool);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00004830 File Offset: 0x00002A30
		[Token(Token = "0x60005EC")]
		[Address(RVA = "0x4A1FB0", Offset = "0x4A13B0", VA = "0x104A1FB0")]
		private bool UseFakeInput()
		{
			return default(bool);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005ED")]
		[Address(RVA = "0x4A1A50", Offset = "0x4A0E50", VA = "0x104A1A50", Slot = "17")]
		public override void Process()
		{
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EE")]
		[Address(RVA = "0x4A0B30", Offset = "0x49FF30", VA = "0x104A0B30")]
		private void FakeTouches()
		{
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005EF")]
		[Address(RVA = "0x4A0CD0", Offset = "0x4A00D0", VA = "0x104A0CD0")]
		private void ProcessTouchEvents()
		{
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F0")]
		[Address(RVA = "0x4A1440", Offset = "0x4A0840", VA = "0x104A1440")]
		protected void ProcessTouchPress(PointerEventData pointerEvent, bool pressed, bool released)
		{
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60005F1")]
		[Address(RVA = "0x49E4F0", Offset = "0x49D8F0", VA = "0x1049E4F0", Slot = "22")]
		public override void DeactivateModule()
		{
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60005F2")]
		[Address(RVA = "0x4A1C40", Offset = "0x4A1040", VA = "0x104A1C40", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040002FB RID: 763
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000206")]
		private Vector2 m_LastMousePosition;

		// Token: 0x040002FC RID: 764
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000207")]
		private Vector2 m_MousePosition;

		// Token: 0x040002FD RID: 765
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000208")]
		private PointerEventData m_InputPointerEvent;

		// Token: 0x040002FE RID: 766
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000209")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x355B0", Offset = "0x349B0")]
		private bool m_ForceModuleActive;
	}
}
