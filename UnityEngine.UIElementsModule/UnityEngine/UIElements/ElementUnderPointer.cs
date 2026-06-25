using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements
{
	// Token: 0x02000042 RID: 66
	[Token(Token = "0x2000042")]
	internal class ElementUnderPointer
	{
		// Token: 0x0600011B RID: 283 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x368490", Offset = "0x367890", VA = "0x10368490")]
		internal VisualElement GetTopElementUnderPointer(int pointerId, out Vector2 pickPosition, out bool isTemporary)
		{
			return null;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000218A File Offset: 0x0000038A
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x1C9F50", Offset = "0x1C9350", VA = "0x101C9F50")]
		internal VisualElement GetTopElementUnderPointer(int pointerId)
		{
			return null;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x368390", Offset = "0x367790", VA = "0x10368390")]
		private Vector2 GetEventPointerPosition(EventBase triggerEvent)
		{
			return default(Vector2);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011E")]
		[Address(RVA = "0x368990", Offset = "0x367D90", VA = "0x10368990")]
		internal void SetTemporaryElementUnderPointer(VisualElement newElementUnderPointer, EventBase triggerEvent)
		{
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011F")]
		[Address(RVA = "0x368520", Offset = "0x367920", VA = "0x10368520")]
		internal void SetElementUnderPointer(VisualElement newElementUnderPointer, EventBase triggerEvent)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000120")]
		[Address(RVA = "0x368540", Offset = "0x367940", VA = "0x10368540")]
		private void SetElementUnderPointer(VisualElement newElementUnderPointer, EventBase triggerEvent, bool temporary)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000121")]
		[Address(RVA = "0x367610", Offset = "0x366A10", VA = "0x10367610")]
		internal void CommitElementUnderPointers(EventDispatcher dispatcher)
		{
		}

		// Token: 0x040000BA RID: 186
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000BA")]
		private VisualElement[] m_PendingTopElementUnderPointer;

		// Token: 0x040000BB RID: 187
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000BB")]
		private VisualElement[] m_TopElementUnderPointer;

		// Token: 0x040000BC RID: 188
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000BC")]
		private IPointerEvent[] m_TriggerPointerEvent;

		// Token: 0x040000BD RID: 189
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000BD")]
		private IMouseEvent[] m_TriggerMouseEvent;

		// Token: 0x040000BE RID: 190
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000BE")]
		private Vector2[] m_PickingPointerPositions;

		// Token: 0x040000BF RID: 191
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000BF")]
		private bool[] m_IsPickingPointerTemporaries;
	}
}
