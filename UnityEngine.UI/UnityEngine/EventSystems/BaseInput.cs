using System;
using Cpp2IlInjected;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000B2 RID: 178
	[Token(Token = "0x2000067")]
	public class BaseInput : UIBehaviour
	{
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700018A")]
		public virtual string compositionString
		{
			[Token(Token = "0x6000589")]
			[Address(RVA = "0x48C470", Offset = "0x48B870", VA = "0x1048C470", Slot = "17")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x000043E0 File Offset: 0x000025E0
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700018B")]
		public virtual IMECompositionMode imeCompositionMode
		{
			[Token(Token = "0x600058A")]
			[Address(RVA = "0x48C480", Offset = "0x48B880", VA = "0x1048C480", Slot = "18")]
			get
			{
				return IMECompositionMode.Auto;
			}
			[Token(Token = "0x600058B")]
			[Address(RVA = "0x48C500", Offset = "0x48B900", VA = "0x1048C500", Slot = "19")]
			set
			{
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x000043F8 File Offset: 0x000025F8
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700018C")]
		public virtual Vector2 compositionCursorPos
		{
			[Token(Token = "0x600058C")]
			[Address(RVA = "0x48C460", Offset = "0x48B860", VA = "0x1048C460", Slot = "20")]
			get
			{
				return default(Vector2);
			}
			[Token(Token = "0x600058D")]
			[Address(RVA = "0x48C4E0", Offset = "0x48B8E0", VA = "0x1048C4E0", Slot = "21")]
			set
			{
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00004410 File Offset: 0x00002610
		[Token(Token = "0x1700018D")]
		public virtual bool mousePresent
		{
			[Token(Token = "0x600058E")]
			[Address(RVA = "0x48C4A0", Offset = "0x48B8A0", VA = "0x1048C4A0", Slot = "22")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00004428 File Offset: 0x00002628
		[Token(Token = "0x600058F")]
		[Address(RVA = "0x48C3B0", Offset = "0x48B7B0", VA = "0x1048C3B0", Slot = "23")]
		public virtual bool GetMouseButtonDown(int button)
		{
			return default(bool);
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x00004440 File Offset: 0x00002640
		[Token(Token = "0x6000590")]
		[Address(RVA = "0x48C3D0", Offset = "0x48B7D0", VA = "0x1048C3D0", Slot = "24")]
		public virtual bool GetMouseButtonUp(int button)
		{
			return default(bool);
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00004458 File Offset: 0x00002658
		[Token(Token = "0x6000591")]
		[Address(RVA = "0x48C3F0", Offset = "0x48B7F0", VA = "0x1048C3F0", Slot = "25")]
		public virtual bool GetMouseButton(int button)
		{
			return default(bool);
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00004470 File Offset: 0x00002670
		[Token(Token = "0x1700018E")]
		public virtual Vector2 mousePosition
		{
			[Token(Token = "0x6000592")]
			[Address(RVA = "0x48C490", Offset = "0x48B890", VA = "0x1048C490", Slot = "26")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00004488 File Offset: 0x00002688
		[Token(Token = "0x1700018F")]
		public virtual Vector2 mouseScrollDelta
		{
			[Token(Token = "0x6000593")]
			[Address(RVA = "0x48C4B0", Offset = "0x48B8B0", VA = "0x1048C4B0", Slot = "27")]
			get
			{
				return default(Vector2);
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x000044A0 File Offset: 0x000026A0
		[Token(Token = "0x17000190")]
		public virtual bool touchSupported
		{
			[Token(Token = "0x6000594")]
			[Address(RVA = "0x48C4D0", Offset = "0x48B8D0", VA = "0x1048C4D0", Slot = "28")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x000044B8 File Offset: 0x000026B8
		[Token(Token = "0x17000191")]
		public virtual int touchCount
		{
			[Token(Token = "0x6000595")]
			[Address(RVA = "0x48C4C0", Offset = "0x48B8C0", VA = "0x1048C4C0", Slot = "29")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x000044D0 File Offset: 0x000026D0
		[Token(Token = "0x6000596")]
		[Address(RVA = "0x48C410", Offset = "0x48B810", VA = "0x1048C410", Slot = "30")]
		public virtual Touch GetTouch(int index)
		{
			return default(Touch);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x000044E8 File Offset: 0x000026E8
		[Token(Token = "0x6000597")]
		[Address(RVA = "0x48C370", Offset = "0x48B770", VA = "0x1048C370", Slot = "31")]
		public virtual float GetAxisRaw(string axisName)
		{
			return 0f;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x00004500 File Offset: 0x00002700
		[Token(Token = "0x6000598")]
		[Address(RVA = "0x48C390", Offset = "0x48B790", VA = "0x1048C390", Slot = "32")]
		public virtual bool GetButtonDown(string buttonName)
		{
			return default(bool);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000599")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public BaseInput()
		{
		}
	}
}
