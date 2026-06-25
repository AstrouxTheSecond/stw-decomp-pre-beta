using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	internal struct SliderHandler
	{
		// Token: 0x060001F1 RID: 497 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0xBB6160", Offset = "0xBB5560", VA = "0x10BB6160")]
		public SliderHandler(Rect position, float currentValue, float size, float start, float end, GUIStyle slider, GUIStyle thumb, bool horiz, int id, [Optional] GUIStyle thumbExtent)
		{
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00002D2C File Offset: 0x00000F2C
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0xBB44A0", Offset = "0xBB38A0", VA = "0x10BB44A0")]
		public float Handle()
		{
			return 0f;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002D44 File Offset: 0x00000F44
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0xBB4A20", Offset = "0xBB3E20", VA = "0x10BB4A20")]
		private float OnMouseDown()
		{
			return 0f;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002D5C File Offset: 0x00000F5C
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0xBB4F70", Offset = "0xBB4370", VA = "0x10BB4F70")]
		private float OnMouseDrag()
		{
			return 0f;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002D74 File Offset: 0x00000F74
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0xBB50D0", Offset = "0xBB44D0", VA = "0x10BB50D0")]
		private float OnMouseUp()
		{
			return 0f;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002D8C File Offset: 0x00000F8C
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0xBB5160", Offset = "0xBB4560", VA = "0x10BB5160")]
		private float OnRepaint()
		{
			return 0f;
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00002DA4 File Offset: 0x00000FA4
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0xBB42F0", Offset = "0xBB36F0", VA = "0x10BB42F0")]
		private EventType CurrentEventType()
		{
			return EventType.MouseDown;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002DBC File Offset: 0x00000FBC
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0xBB4360", Offset = "0xBB3760", VA = "0x10BB4360")]
		private int CurrentScrollTroughSide()
		{
			return 0;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002DD4 File Offset: 0x00000FD4
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0xBB47E0", Offset = "0xBB3BE0", VA = "0x10BB47E0")]
		private bool IsEmptySlider()
		{
			return default(bool);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002DEC File Offset: 0x00000FEC
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0xBB5920", Offset = "0xBB4D20", VA = "0x10BB5920")]
		private bool SupportsPageMovements()
		{
			return default(bool);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002E04 File Offset: 0x00001004
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0xBB56F0", Offset = "0xBB4AF0", VA = "0x10BB56F0")]
		private float PageMovementValue()
		{
			return 0f;
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002E1C File Offset: 0x0000101C
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0xBB5790", Offset = "0xBB4B90", VA = "0x10BB5790")]
		private float PageUpMovementBound()
		{
			return 0f;
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0xB9CA90", Offset = "0xB9BE90", VA = "0x10B9CA90")]
		private Event CurrentEvent()
		{
			return null;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002E34 File Offset: 0x00001034
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0xBB5CE0", Offset = "0xBB50E0", VA = "0x10BB5CE0")]
		private float ValueForCurrentMousePosition()
		{
			return 0f;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00002E4C File Offset: 0x0000104C
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0xBB41D0", Offset = "0xBB35D0", VA = "0x10BB41D0")]
		private float Clamp(float value)
		{
			return 0f;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00002E64 File Offset: 0x00001064
		[Token(Token = "0x6000200")]
		[Address(RVA = "0xBB5B10", Offset = "0xBB4F10", VA = "0x10BB5B10")]
		private Rect ThumbSelectionRect()
		{
			return default(Rect);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000201")]
		[Address(RVA = "0xBB58D0", Offset = "0xBB4CD0", VA = "0x10BB58D0")]
		private void StartDraggingWithValue(float dragStartValue)
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x6000202")]
		[Address(RVA = "0xBB5830", Offset = "0xBB4C30", VA = "0x10BB5830")]
		private SliderState SliderState()
		{
			return null;
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002E7C File Offset: 0x0000107C
		[Token(Token = "0x6000203")]
		[Address(RVA = "0xBB59B0", Offset = "0xBB4DB0", VA = "0x10BB59B0")]
		private Rect ThumbExtRect()
		{
			return default(Rect);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002E94 File Offset: 0x00001094
		[Token(Token = "0x6000204")]
		[Address(RVA = "0xBB5AC0", Offset = "0xBB4EC0", VA = "0x10BB5AC0")]
		private Rect ThumbRect()
		{
			return default(Rect);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002EAC File Offset: 0x000010AC
		[Token(Token = "0x6000205")]
		[Address(RVA = "0xBB5EB0", Offset = "0xBB52B0", VA = "0x10BB5EB0")]
		private Rect VerticalThumbRect()
		{
			return default(Rect);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002EC4 File Offset: 0x000010C4
		[Token(Token = "0x6000206")]
		[Address(RVA = "0xBB4540", Offset = "0xBB3940", VA = "0x10BB4540")]
		private Rect HorizontalThumbRect()
		{
			return default(Rect);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002EDC File Offset: 0x000010DC
		[Token(Token = "0x6000207")]
		[Address(RVA = "0xBB42D0", Offset = "0xBB36D0", VA = "0x10BB42D0")]
		private float ClampedCurrentValue()
		{
			return 0f;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002EF4 File Offset: 0x000010F4
		[Token(Token = "0x6000208")]
		[Address(RVA = "0xBB4910", Offset = "0xBB3D10", VA = "0x10BB4910")]
		private float MousePosition()
		{
			return 0f;
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002F0C File Offset: 0x0000110C
		[Token(Token = "0x6000209")]
		[Address(RVA = "0xBB5DF0", Offset = "0xBB51F0", VA = "0x10BB5DF0")]
		private float ValuesPerPixel()
		{
			return 0f;
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002F24 File Offset: 0x00001124
		[Token(Token = "0x600020A")]
		[Address(RVA = "0xBB5B60", Offset = "0xBB4F60", VA = "0x10BB5B60")]
		private float ThumbSize()
		{
			return 0f;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002F3C File Offset: 0x0000113C
		[Token(Token = "0x600020B")]
		[Address(RVA = "0xBB4800", Offset = "0xBB3C00", VA = "0x10BB4800")]
		private float MaxValue()
		{
			return 0f;
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002F54 File Offset: 0x00001154
		[Token(Token = "0x600020C")]
		[Address(RVA = "0xBB4890", Offset = "0xBB3C90", VA = "0x10BB4890")]
		private float MinValue()
		{
			return 0f;
		}

		// Token: 0x040000EC RID: 236
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000EC")]
		private readonly Rect position;

		// Token: 0x040000ED RID: 237
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000ED")]
		private readonly float currentValue;

		// Token: 0x040000EE RID: 238
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000EE")]
		private readonly float size;

		// Token: 0x040000EF RID: 239
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000EF")]
		private readonly float start;

		// Token: 0x040000F0 RID: 240
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000F0")]
		private readonly float end;

		// Token: 0x040000F1 RID: 241
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000F1")]
		private readonly GUIStyle slider;

		// Token: 0x040000F2 RID: 242
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000F2")]
		private readonly GUIStyle thumb;

		// Token: 0x040000F3 RID: 243
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000F3")]
		private readonly GUIStyle thumbExtent;

		// Token: 0x040000F4 RID: 244
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000F4")]
		private readonly bool horiz;

		// Token: 0x040000F5 RID: 245
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000F5")]
		private readonly int id;
	}
}
