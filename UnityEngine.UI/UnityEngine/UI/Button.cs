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
	// Token: 0x02000003 RID: 3
	[Token(Token = "0x2000003")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x22530", Offset = "0x21930")]
	public class Button : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000C")]
		[Address(RVA = "0x48CFD0", Offset = "0x48C3D0", VA = "0x1048CFD0")]
		protected Button()
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000006")]
		public Button.ButtonClickedEvent onClick
		{
			[Token(Token = "0x600000D")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600000E")]
			[Address(RVA = "0x2C1E40", Offset = "0x2C1240", VA = "0x102C1E40")]
			set
			{
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600000F")]
		[Address(RVA = "0x48CF40", Offset = "0x48C340", VA = "0x1048CF40")]
		private void Press()
		{
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000010")]
		[Address(RVA = "0x48CE60", Offset = "0x48C260", VA = "0x1048CE60", Slot = "41")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000011")]
		[Address(RVA = "0x48CE90", Offset = "0x48C290", VA = "0x1048CE90", Slot = "42")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0x48CE10", Offset = "0x48C210", VA = "0x1048CE10")]
		private IEnumerator OnFinishSubmit()
		{
			return null;
		}

		// Token: 0x0400000B RID: 11
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x400000B")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22560", Offset = "0x21960")]
		private Button.ButtonClickedEvent m_OnClick;

		// Token: 0x02000004 RID: 4
		[Token(Token = "0x2000074")]
		[Serializable]
		public class ButtonClickedEvent : UnityEvent
		{
			// Token: 0x06000013 RID: 19 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000622")]
			[Address(RVA = "0x48CE00", Offset = "0x48C200", VA = "0x1048CE00")]
			public ButtonClickedEvent()
			{
			}
		}

		// Token: 0x02000005 RID: 5
		[Token(Token = "0x2000075")]
		[CompilerGenerated]
		private sealed class <OnFinishSubmit>d__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000014 RID: 20 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000623")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <OnFinishSubmit>d__9(int <>1__state)
			{
			}

			// Token: 0x06000015 RID: 21 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000624")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000016 RID: 22 RVA: 0x00002058 File Offset: 0x00000258
			[Token(Token = "0x6000625")]
			[Address(RVA = "0x4A2060", Offset = "0x4A1460", VA = "0x104A2060", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000007 RID: 7
			// (get) Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001AC")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000626")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000018 RID: 24 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000627")]
			[Address(RVA = "0x4A2140", Offset = "0x4A1540", VA = "0x104A2140", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001AD")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000628")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0400000C RID: 12
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000225")]
			private int <>1__state;

			// Token: 0x0400000D RID: 13
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000226")]
			private object <>2__current;

			// Token: 0x0400000E RID: 14
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000227")]
			public Button <>4__this;

			// Token: 0x0400000F RID: 15
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000228")]
			private float <fadeTime>5__2;

			// Token: 0x04000010 RID: 16
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000229")]
			private float <elapsedTime>5__3;
		}
	}
}
