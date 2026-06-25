using System;
using Cpp2IlInjected;
using LeoLuz.PropertyAttributes;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x0200000C RID: 12
	[Token(Token = "0x2000009")]
	[RequireComponent(typeof(Rect))]
	public class UIButtonToButton : ButtonBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000064")]
		[Address(RVA = "0x1041FC0", Offset = "0x10413C0", VA = "0x11041FC0", Slot = "4")]
		public override void Start()
		{
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000065")]
		[Address(RVA = "0x1041FE0", Offset = "0x10413E0", VA = "0x11041FE0")]
		public void Update()
		{
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000066")]
		[Address(RVA = "0x1041EA0", Offset = "0x10412A0", VA = "0x11041EA0")]
		public void FixedUpdate()
		{
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000067")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void LateUpdate()
		{
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000068")]
		[Address(RVA = "0x1041F00", Offset = "0x1041300", VA = "0x11041F00", Slot = "9")]
		public virtual void OnPointerDown(PointerEventData data)
		{
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000069")]
		[Address(RVA = "0x1041F60", Offset = "0x1041360", VA = "0x11041F60", Slot = "10")]
		public virtual void OnPointerUp(PointerEventData data)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600006A")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public UIButtonToButton()
		{
		}

		// Token: 0x0400003E RID: 62
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000038")]
		[Attribute(Name = "InputAxesListDropdownAttribute", RVA = "0x1B5C0", Offset = "0x1A9C0")]
		public string ButtonName;

		// Token: 0x0400003F RID: 63
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000039")]
		[ReadOnlyInPlayMode]
		public bool pressed;
	}
}
