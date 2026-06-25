using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LeoLuz.PlugAndPlayJoystick
{
	// Token: 0x0200000A RID: 10
	[Token(Token = "0x2000007")]
	[RequireComponent(typeof(Rect))]
	public class Swipe : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
	{
		// Token: 0x0600005C RID: 92 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000058")]
		[Address(RVA = "0x1040CF0", Offset = "0x10400F0", VA = "0x11040CF0")]
		private void Start()
		{
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000059")]
		[Address(RVA = "0x1040DC0", Offset = "0x10401C0", VA = "0x11040DC0")]
		public void Update()
		{
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005A")]
		[Address(RVA = "0x1040AC0", Offset = "0x103FEC0", VA = "0x11040AC0", Slot = "6")]
		public virtual void OnPointerDown(PointerEventData data)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005B")]
		[Address(RVA = "0x1040BC0", Offset = "0x103FFC0", VA = "0x11040BC0", Slot = "7")]
		public virtual void OnPointerUp(PointerEventData data)
		{
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600005C")]
		[Address(RVA = "0x1040EE0", Offset = "0x10402E0", VA = "0x11040EE0")]
		public Swipe()
		{
		}

		// Token: 0x04000035 RID: 53
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400002F")]
		[Attribute(Name = "InputAxesListDropdownAttribute", RVA = "0x1B5C0", Offset = "0x1A9C0")]
		public string SwipeAxisHorizontal;

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000030")]
		[Attribute(Name = "InputAxesListDropdownAttribute", RVA = "0x1B5C0", Offset = "0x1A9C0")]
		public string SwipeAxisVertical;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000031")]
		private bool pressed;

		// Token: 0x04000038 RID: 56
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000032")]
		public Vector2 StartPosition;

		// Token: 0x04000039 RID: 57
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000033")]
		public Vector2 AxisResult;
	}
}
