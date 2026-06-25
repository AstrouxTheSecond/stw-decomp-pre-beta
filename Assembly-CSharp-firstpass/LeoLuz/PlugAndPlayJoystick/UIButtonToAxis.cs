using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x0200000B RID: 11
	[Token(Token = "0x2000008")]
	[RequireComponent(typeof(Rect))]
	public class UIButtonToAxis : ButtonBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005D")]
		[Address(RVA = "0x1041E00", Offset = "0x1041200", VA = "0x11041E00", Slot = "4")]
		public override void Start()
		{
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005E")]
		[Address(RVA = "0x1041B80", Offset = "0x1040F80", VA = "0x11041B80")]
		public void FixedUpdate()
		{
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005F")]
		[Address(RVA = "0x1041C00", Offset = "0x1041000", VA = "0x11041C00", Slot = "11")]
		public virtual void OnPointerDown(PointerEventData data)
		{
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000060")]
		[Address(RVA = "0x1041D80", Offset = "0x1041180", VA = "0x11041D80", Slot = "12")]
		public virtual void OnPointerUp(PointerEventData data)
		{
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000061")]
		[Address(RVA = "0x1041C80", Offset = "0x1041080", VA = "0x11041C80", Slot = "9")]
		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000062")]
		[Address(RVA = "0x1041D00", Offset = "0x1041100", VA = "0x11041D00", Slot = "10")]
		public void OnPointerExit(PointerEventData eventData)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000063")]
		[Address(RVA = "0x1041E60", Offset = "0x1041260", VA = "0x11041E60")]
		public UIButtonToAxis()
		{
		}

		// Token: 0x0400003A RID: 58
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000034")]
		[Attribute(Name = "InputAxesListDropdownAttribute", RVA = "0x1B5C0", Offset = "0x1A9C0")]
		public string AxisName;

		// Token: 0x0400003B RID: 59
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000035")]
		[Attribute(Name = "RangeAttribute", RVA = "0x1D380", Offset = "0x1C780")]
		public float Value;

		// Token: 0x0400003C RID: 60
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000036")]
		private float CurrentValue;

		// Token: 0x0400003D RID: 61
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000037")]
		private bool pressed;
	}
}
