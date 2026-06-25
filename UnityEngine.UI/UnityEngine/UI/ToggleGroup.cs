using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000075 RID: 117
	[Token(Token = "0x200003B")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x2DB40", Offset = "0x2CF40")]
	public class ToggleGroup : UIBehaviour
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x00003DE0 File Offset: 0x00001FE0
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000139")]
		public bool allowSwitchOff
		{
			[Token(Token = "0x600045E")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600045F")]
			[Address(RVA = "0x31F9B0", Offset = "0x31EDB0", VA = "0x1031F9B0")]
			set
			{
			}
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000460")]
		[Address(RVA = "0x102B040", Offset = "0x102A440", VA = "0x1102B040")]
		protected ToggleGroup()
		{
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000461")]
		[Address(RVA = "0x102AEB0", Offset = "0x102A2B0", VA = "0x1102AEB0", Slot = "6")]
		protected override void Start()
		{
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000462")]
		[Address(RVA = "0x102AF40", Offset = "0x102A340", VA = "0x1102AF40")]
		private void ValidateToggleIsInGroup(Toggle toggle)
		{
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000463")]
		[Address(RVA = "0x102AB30", Offset = "0x1029F30", VA = "0x1102AB30")]
		public void NotifyToggleOn(Toggle toggle, bool sendCallback = true)
		{
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000464")]
		[Address(RVA = "0x102AED0", Offset = "0x102A2D0", VA = "0x1102AED0")]
		public void UnregisterToggle(Toggle toggle)
		{
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000465")]
		[Address(RVA = "0x102AD30", Offset = "0x102A130", VA = "0x1102AD30")]
		public void RegisterToggle(Toggle toggle)
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000466")]
		[Address(RVA = "0x102AA90", Offset = "0x1029E90", VA = "0x1102AA90")]
		public void EnsureValidState()
		{
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[Token(Token = "0x6000467")]
		[Address(RVA = "0x102A990", Offset = "0x1029D90", VA = "0x1102A990")]
		public bool AnyTogglesOn()
		{
			return default(bool);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000468")]
		[Address(RVA = "0x102A8D0", Offset = "0x1029CD0", VA = "0x1102A8D0")]
		public IEnumerable<Toggle> ActiveToggles()
		{
			return null;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000469")]
		[Address(RVA = "0x102ADA0", Offset = "0x102A1A0", VA = "0x1102ADA0")]
		public void SetAllTogglesOff(bool sendCallback = true)
		{
		}

		// Token: 0x04000247 RID: 583
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000171")]
		[SerializeField]
		private bool m_AllowSwitchOff;

		// Token: 0x04000248 RID: 584
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000172")]
		protected List<Toggle> m_Toggles;

		// Token: 0x02000076 RID: 118
		[Token(Token = "0x20000AE")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060004CD RID: 1229 RVA: 0x00002053 File Offset: 0x00000253
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x6000685")]
			[Address(RVA = "0x102B880", Offset = "0x102AC80", VA = "0x1102B880")]
			static <>c()
			{
			}

			// Token: 0x060004CE RID: 1230 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000686")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060004CF RID: 1231 RVA: 0x00003E10 File Offset: 0x00002010
			[Token(Token = "0x6000687")]
			[Address(RVA = "0x102B860", Offset = "0x102AC60", VA = "0x1102B860")]
			internal bool <AnyTogglesOn>b__12_0(Toggle x)
			{
				return default(bool);
			}

			// Token: 0x060004D0 RID: 1232 RVA: 0x00003E28 File Offset: 0x00002028
			[Token(Token = "0x6000688")]
			[Address(RVA = "0x102B860", Offset = "0x102AC60", VA = "0x1102B860")]
			internal bool <ActiveToggles>b__13_0(Toggle x)
			{
				return default(bool);
			}

			// Token: 0x04000249 RID: 585
			[Token(Token = "0x40002FB")]
			public static readonly ToggleGroup.<>c <>9;

			// Token: 0x0400024A RID: 586
			[Token(Token = "0x40002FC")]
			public static Predicate<Toggle> <>9__12_0;

			// Token: 0x0400024B RID: 587
			[Token(Token = "0x40002FD")]
			public static Func<Toggle, bool> <>9__13_0;
		}
	}
}
