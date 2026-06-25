using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace TMPro
{
	// Token: 0x0200003D RID: 61
	[Token(Token = "0x200002B")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x95E0", Offset = "0x89E0")]
	public class TMP_InputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement, ILayoutElement, IScrollHandler
	{
		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x17000049")]
		private BaseInput inputSystem
		{
			[Token(Token = "0x6000160")]
			[Address(RVA = "0x342310", Offset = "0x341710", VA = "0x10342310")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700004A")]
		private string compositionString
		{
			[Token(Token = "0x6000161")]
			[Address(RVA = "0x3421B0", Offset = "0x3415B0", VA = "0x103421B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x1700004B")]
		private int compositionLength
		{
			[Token(Token = "0x6000162")]
			[Address(RVA = "0x342180", Offset = "0x341580", VA = "0x10342180")]
			get
			{
				return 0;
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x341CD0", Offset = "0x3410D0", VA = "0x10341CD0")]
		protected TMP_InputField()
		{
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700004C")]
		protected Mesh mesh
		{
			[Token(Token = "0x6000164")]
			[Address(RVA = "0x342490", Offset = "0x341890", VA = "0x10342490")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00002A48 File Offset: 0x00000C48
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004D")]
		public bool shouldHideMobileInput
		{
			[Token(Token = "0x6000165")]
			[Address(RVA = "0x3429C0", Offset = "0x341DC0", VA = "0x103429C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000166")]
			[Address(RVA = "0x343C90", Offset = "0x343090", VA = "0x10343C90")]
			set
			{
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00002A60 File Offset: 0x00000C60
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004E")]
		public bool shouldHideSoftKeyboard
		{
			[Token(Token = "0x6000167")]
			[Address(RVA = "0x3429F0", Offset = "0x341DF0", VA = "0x103429F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000168")]
			[Address(RVA = "0x343D00", Offset = "0x343100", VA = "0x10343D00")]
			set
			{
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x342A40", Offset = "0x341E40", VA = "0x10342A40")]
		private bool isKeyboardUsingEvents()
		{
			return default(bool);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700004F")]
		public string text
		{
			[Token(Token = "0x600016A")]
			[Address(RVA = "0x342A30", Offset = "0x341E30", VA = "0x10342A30")]
			get
			{
				return null;
			}
			[Token(Token = "0x600016B")]
			[Address(RVA = "0x343FD0", Offset = "0x3433D0", VA = "0x10343FD0")]
			set
			{
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x340800", Offset = "0x33FC00", VA = "0x10340800")]
		public void SetTextWithoutNotify(string input)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x340820", Offset = "0x33FC20", VA = "0x10340820")]
		private void SetText(string value, bool sendCallback = true)
		{
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x17000050")]
		public bool isFocused
		{
			[Token(Token = "0x600016E")]
			[Address(RVA = "0x342450", Offset = "0x341850", VA = "0x10342450")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00002AA8 File Offset: 0x00000CA8
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000051")]
		public float caretBlinkRate
		{
			[Token(Token = "0x600016F")]
			[Address(RVA = "0x342070", Offset = "0x341470", VA = "0x10342070")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000170")]
			[Address(RVA = "0x342AC0", Offset = "0x341EC0", VA = "0x10342AC0")]
			set
			{
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00002AC0 File Offset: 0x00000CC0
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000052")]
		public int caretWidth
		{
			[Token(Token = "0x6000171")]
			[Address(RVA = "0x342160", Offset = "0x341560", VA = "0x10342160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000172")]
			[Address(RVA = "0x342D30", Offset = "0x342130", VA = "0x10342D30")]
			set
			{
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000053")]
		public RectTransform textViewport
		{
			[Token(Token = "0x6000173")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000174")]
			[Address(RVA = "0x343F90", Offset = "0x343390", VA = "0x10343F90")]
			set
			{
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000054")]
		public TMP_Text textComponent
		{
			[Token(Token = "0x6000175")]
			[Address(RVA = "0x2A3170", Offset = "0x2A2570", VA = "0x102A3170")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000176")]
			[Address(RVA = "0x343F40", Offset = "0x343340", VA = "0x10343F40")]
			set
			{
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000055")]
		public Graphic placeholder
		{
			[Token(Token = "0x6000177")]
			[Address(RVA = "0x3425B0", Offset = "0x3419B0", VA = "0x103425B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000178")]
			[Address(RVA = "0x3436F0", Offset = "0x342AF0", VA = "0x103436F0")]
			set
			{
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000056")]
		public Scrollbar verticalScrollbar
		{
			[Token(Token = "0x6000179")]
			[Address(RVA = "0x2DE5B0", Offset = "0x2DD9B0", VA = "0x102DE5B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600017A")]
			[Address(RVA = "0x344000", Offset = "0x343400", VA = "0x10344000")]
			set
			{
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00002AD8 File Offset: 0x00000CD8
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000057")]
		public float scrollSensitivity
		{
			[Token(Token = "0x600017B")]
			[Address(RVA = "0x1A1FE0", Offset = "0x1A13E0", VA = "0x101A1FE0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600017C")]
			[Address(RVA = "0x343990", Offset = "0x342D90", VA = "0x10343990")]
			set
			{
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00002AF0 File Offset: 0x00000CF0
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000058")]
		public Color caretColor
		{
			[Token(Token = "0x600017D")]
			[Address(RVA = "0x342080", Offset = "0x341480", VA = "0x10342080")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x600017E")]
			[Address(RVA = "0x342B20", Offset = "0x341F20", VA = "0x10342B20")]
			set
			{
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00002B08 File Offset: 0x00000D08
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000059")]
		public bool customCaretColor
		{
			[Token(Token = "0x600017F")]
			[Address(RVA = "0x342260", Offset = "0x341660", VA = "0x10342260")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000180")]
			[Address(RVA = "0x3430A0", Offset = "0x3424A0", VA = "0x103430A0")]
			set
			{
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00002B20 File Offset: 0x00000D20
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005A")]
		public Color selectionColor
		{
			[Token(Token = "0x6000181")]
			[Address(RVA = "0x342920", Offset = "0x341D20", VA = "0x10342920")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000182")]
			[Address(RVA = "0x343AB0", Offset = "0x342EB0", VA = "0x10343AB0")]
			set
			{
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005B")]
		public TMP_InputField.SubmitEvent onEndEdit
		{
			[Token(Token = "0x6000183")]
			[Address(RVA = "0x342550", Offset = "0x341950", VA = "0x10342550")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000184")]
			[Address(RVA = "0x3434D0", Offset = "0x3428D0", VA = "0x103434D0")]
			set
			{
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005C")]
		public TMP_InputField.SubmitEvent onSubmit
		{
			[Token(Token = "0x6000185")]
			[Address(RVA = "0x210AD0", Offset = "0x20FED0", VA = "0x10210AD0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000186")]
			[Address(RVA = "0x3435B0", Offset = "0x3429B0", VA = "0x103435B0")]
			set
			{
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005D")]
		public TMP_InputField.SelectionEvent onSelect
		{
			[Token(Token = "0x6000187")]
			[Address(RVA = "0x2DE8D0", Offset = "0x2DDCD0", VA = "0x102DE8D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000188")]
			[Address(RVA = "0x343570", Offset = "0x342970", VA = "0x10343570")]
			set
			{
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		public TMP_InputField.SelectionEvent onDeselect
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0x2DE7E0", Offset = "0x2DDBE0", VA = "0x102DE7E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600018A")]
			[Address(RVA = "0x343490", Offset = "0x342890", VA = "0x10343490")]
			set
			{
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005F")]
		public TMP_InputField.TextSelectionEvent onTextSelection
		{
			[Token(Token = "0x600018B")]
			[Address(RVA = "0x342580", Offset = "0x341980", VA = "0x10342580")]
			get
			{
				return null;
			}
			[Token(Token = "0x600018C")]
			[Address(RVA = "0x3435F0", Offset = "0x3429F0", VA = "0x103435F0")]
			set
			{
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000060")]
		public TMP_InputField.TextSelectionEvent onEndTextSelection
		{
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x342560", Offset = "0x341960", VA = "0x10342560")]
			get
			{
				return null;
			}
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x343510", Offset = "0x342910", VA = "0x10343510")]
			set
			{
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000061")]
		public TMP_InputField.OnChangeEvent onValueChanged
		{
			[Token(Token = "0x600018F")]
			[Address(RVA = "0x3425A0", Offset = "0x3419A0", VA = "0x103425A0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000190")]
			[Address(RVA = "0x3436B0", Offset = "0x342AB0", VA = "0x103436B0")]
			set
			{
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001CA RID: 458 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000062")]
		public TMP_InputField.TouchScreenKeyboardEvent onTouchScreenKeyboardStatusChanged
		{
			[Token(Token = "0x6000191")]
			[Address(RVA = "0x342590", Offset = "0x341990", VA = "0x10342590")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000192")]
			[Address(RVA = "0x343630", Offset = "0x342A30", VA = "0x10343630")]
			set
			{
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000063")]
		public TMP_InputField.OnValidateInput onValidateInput
		{
			[Token(Token = "0x6000193")]
			[Address(RVA = "0x210D50", Offset = "0x210150", VA = "0x10210D50")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000194")]
			[Address(RVA = "0x343670", Offset = "0x342A70", VA = "0x10343670")]
			set
			{
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00002B38 File Offset: 0x00000D38
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000064")]
		public int characterLimit
		{
			[Token(Token = "0x6000195")]
			[Address(RVA = "0x1C6E90", Offset = "0x1C6290", VA = "0x101C6E90")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000196")]
			[Address(RVA = "0x342DC0", Offset = "0x3421C0", VA = "0x10342DC0")]
			set
			{
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00002B50 File Offset: 0x00000D50
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000065")]
		public float pointSize
		{
			[Token(Token = "0x6000197")]
			[Address(RVA = "0x3425C0", Offset = "0x3419C0", VA = "0x103425C0")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x6000198")]
			[Address(RVA = "0x343730", Offset = "0x342B30", VA = "0x10343730")]
			set
			{
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000066")]
		public TMP_FontAsset fontAsset
		{
			[Token(Token = "0x6000199")]
			[Address(RVA = "0x342280", Offset = "0x341680", VA = "0x10342280")]
			get
			{
				return null;
			}
			[Token(Token = "0x600019A")]
			[Address(RVA = "0x343110", Offset = "0x342510", VA = "0x10343110")]
			set
			{
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00002B68 File Offset: 0x00000D68
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000067")]
		public bool onFocusSelectAll
		{
			[Token(Token = "0x600019B")]
			[Address(RVA = "0x342570", Offset = "0x341970", VA = "0x10342570")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600019C")]
			[Address(RVA = "0x343550", Offset = "0x342950", VA = "0x10343550")]
			set
			{
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00002B80 File Offset: 0x00000D80
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000068")]
		public bool resetOnDeActivation
		{
			[Token(Token = "0x600019D")]
			[Address(RVA = "0x3428F0", Offset = "0x341CF0", VA = "0x103428F0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600019E")]
			[Address(RVA = "0x3438C0", Offset = "0x342CC0", VA = "0x103438C0")]
			set
			{
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00002B98 File Offset: 0x00000D98
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000069")]
		public bool restoreOriginalTextOnEscape
		{
			[Token(Token = "0x600019F")]
			[Address(RVA = "0x342900", Offset = "0x341D00", VA = "0x10342900")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001A0")]
			[Address(RVA = "0x3438E0", Offset = "0x342CE0", VA = "0x103438E0")]
			set
			{
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00002BB0 File Offset: 0x00000DB0
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006A")]
		public bool isRichTextEditingAllowed
		{
			[Token(Token = "0x60001A1")]
			[Address(RVA = "0x342460", Offset = "0x341860", VA = "0x10342460")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001A2")]
			[Address(RVA = "0x3432E0", Offset = "0x3426E0", VA = "0x103432E0")]
			set
			{
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006B")]
		public TMP_InputField.ContentType contentType
		{
			[Token(Token = "0x60001A3")]
			[Address(RVA = "0x342250", Offset = "0x341650", VA = "0x10342250")]
			get
			{
				return TMP_InputField.ContentType.Standard;
			}
			[Token(Token = "0x60001A4")]
			[Address(RVA = "0x342ED0", Offset = "0x3422D0", VA = "0x10342ED0")]
			set
			{
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00002BE0 File Offset: 0x00000DE0
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006C")]
		public TMP_InputField.LineType lineType
		{
			[Token(Token = "0x60001A5")]
			[Address(RVA = "0x342480", Offset = "0x341880", VA = "0x10342480")]
			get
			{
				return TMP_InputField.LineType.SingleLine;
			}
			[Token(Token = "0x60001A6")]
			[Address(RVA = "0x3433B0", Offset = "0x3427B0", VA = "0x103433B0")]
			set
			{
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00002BF8 File Offset: 0x00000DF8
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006D")]
		public int lineLimit
		{
			[Token(Token = "0x60001A7")]
			[Address(RVA = "0x1A28A0", Offset = "0x1A1CA0", VA = "0x101A28A0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001A8")]
			[Address(RVA = "0x343360", Offset = "0x342760", VA = "0x10343360")]
			set
			{
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00002C10 File Offset: 0x00000E10
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006E")]
		public TMP_InputField.InputType inputType
		{
			[Token(Token = "0x60001A9")]
			[Address(RVA = "0x342430", Offset = "0x341830", VA = "0x10342430")]
			get
			{
				return TMP_InputField.InputType.Standard;
			}
			[Token(Token = "0x60001AA")]
			[Address(RVA = "0x343220", Offset = "0x342620", VA = "0x10343220")]
			set
			{
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00002C28 File Offset: 0x00000E28
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700006F")]
		public TouchScreenKeyboardType keyboardType
		{
			[Token(Token = "0x60001AB")]
			[Address(RVA = "0x342470", Offset = "0x341870", VA = "0x10342470")]
			get
			{
				return TouchScreenKeyboardType.Default;
			}
			[Token(Token = "0x60001AC")]
			[Address(RVA = "0x343300", Offset = "0x342700", VA = "0x10343300")]
			set
			{
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00002C40 File Offset: 0x00000E40
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000070")]
		public TMP_InputField.CharacterValidation characterValidation
		{
			[Token(Token = "0x60001AD")]
			[Address(RVA = "0x1C6E80", Offset = "0x1C6280", VA = "0x101C6E80")]
			get
			{
				return TMP_InputField.CharacterValidation.None;
			}
			[Token(Token = "0x60001AE")]
			[Address(RVA = "0x342E60", Offset = "0x342260", VA = "0x10342E60")]
			set
			{
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000071")]
		public TMP_InputValidator inputValidator
		{
			[Token(Token = "0x60001AF")]
			[Address(RVA = "0x342440", Offset = "0x341840", VA = "0x10342440")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001B0")]
			[Address(RVA = "0x343280", Offset = "0x342680", VA = "0x10343280")]
			set
			{
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00002C58 File Offset: 0x00000E58
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000072")]
		public bool readOnly
		{
			[Token(Token = "0x60001B1")]
			[Address(RVA = "0x210C00", Offset = "0x210000", VA = "0x10210C00")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001B2")]
			[Address(RVA = "0x3438A0", Offset = "0x342CA0", VA = "0x103438A0")]
			set
			{
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000073")]
		public bool richText
		{
			[Token(Token = "0x60001B3")]
			[Address(RVA = "0x342910", Offset = "0x341D10", VA = "0x10342910")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60001B4")]
			[Address(RVA = "0x343900", Offset = "0x342D00", VA = "0x10343900")]
			set
			{
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00002C88 File Offset: 0x00000E88
		[Token(Token = "0x17000074")]
		public bool multiLine
		{
			[Token(Token = "0x60001B5")]
			[Address(RVA = "0x342530", Offset = "0x341930", VA = "0x10342530")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00002CA0 File Offset: 0x00000EA0
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000075")]
		public char asteriskChar
		{
			[Token(Token = "0x60001B6")]
			[Address(RVA = "0x342060", Offset = "0x341460", VA = "0x10342060")]
			get
			{
				return '\0';
			}
			[Token(Token = "0x60001B7")]
			[Address(RVA = "0x342A70", Offset = "0x341E70", VA = "0x10342A70")]
			set
			{
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00002CB8 File Offset: 0x00000EB8
		[Token(Token = "0x17000076")]
		public bool wasCanceled
		{
			[Token(Token = "0x60001B8")]
			[Address(RVA = "0x1A2190", Offset = "0x1A1590", VA = "0x101A2190")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x3378E0", Offset = "0x336CE0", VA = "0x103378E0")]
		protected void ClampStringPos(ref int pos)
		{
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x3378A0", Offset = "0x336CA0", VA = "0x103378A0")]
		protected void ClampCaretPos(ref int pos)
		{
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00002CD0 File Offset: 0x00000ED0
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000077")]
		protected int caretPositionInternal
		{
			[Token(Token = "0x60001BB")]
			[Address(RVA = "0x3420E0", Offset = "0x3414E0", VA = "0x103420E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001BC")]
			[Address(RVA = "0x342BA0", Offset = "0x341FA0", VA = "0x10342BA0")]
			set
			{
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00002CE8 File Offset: 0x00000EE8
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000078")]
		protected int stringPositionInternal
		{
			[Token(Token = "0x60001BD")]
			[Address(RVA = "0x342940", Offset = "0x341D40", VA = "0x10342940")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001BE")]
			[Address(RVA = "0x343DF0", Offset = "0x3431F0", VA = "0x10343DF0")]
			set
			{
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00002D00 File Offset: 0x00000F00
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000079")]
		protected int caretSelectPositionInternal
		{
			[Token(Token = "0x60001BF")]
			[Address(RVA = "0x342120", Offset = "0x341520", VA = "0x10342120")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C0")]
			[Address(RVA = "0x342CE0", Offset = "0x3420E0", VA = "0x10342CE0")]
			set
			{
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00002D18 File Offset: 0x00000F18
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007A")]
		protected int stringSelectPositionInternal
		{
			[Token(Token = "0x60001C1")]
			[Address(RVA = "0x342980", Offset = "0x341D80", VA = "0x10342980")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C2")]
			[Address(RVA = "0x343F00", Offset = "0x343300", VA = "0x10343F00")]
			set
			{
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00002D30 File Offset: 0x00000F30
		[Token(Token = "0x1700007B")]
		private bool hasSelection
		{
			[Token(Token = "0x60001C3")]
			[Address(RVA = "0x342290", Offset = "0x341690", VA = "0x10342290")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00002D48 File Offset: 0x00000F48
		// (set) Token: 0x060001FE RID: 510 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007C")]
		public int caretPosition
		{
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0x342120", Offset = "0x341520", VA = "0x10342120")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0x342BF0", Offset = "0x341FF0", VA = "0x10342BF0")]
			set
			{
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00002D60 File Offset: 0x00000F60
		// (set) Token: 0x06000200 RID: 512 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007D")]
		public int selectionAnchorPosition
		{
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0x3420E0", Offset = "0x3414E0", VA = "0x103420E0")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0x343A30", Offset = "0x342E30", VA = "0x10343A30")]
			set
			{
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00002D78 File Offset: 0x00000F78
		// (set) Token: 0x06000202 RID: 514 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007E")]
		public int selectionFocusPosition
		{
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0x342120", Offset = "0x341520", VA = "0x10342120")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001C9")]
			[Address(RVA = "0x343B30", Offset = "0x342F30", VA = "0x10343B30")]
			set
			{
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00002D90 File Offset: 0x00000F90
		// (set) Token: 0x06000204 RID: 516 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007F")]
		public int stringPosition
		{
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0x342980", Offset = "0x341D80", VA = "0x10342980")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001CB")]
			[Address(RVA = "0x343E30", Offset = "0x343230", VA = "0x10343E30")]
			set
			{
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00002DA8 File Offset: 0x00000FA8
		// (set) Token: 0x06000206 RID: 518 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000080")]
		public int selectionStringAnchorPosition
		{
			[Token(Token = "0x60001CC")]
			[Address(RVA = "0x342940", Offset = "0x341D40", VA = "0x10342940")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001CD")]
			[Address(RVA = "0x343BB0", Offset = "0x342FB0", VA = "0x10343BB0")]
			set
			{
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00002DC0 File Offset: 0x00000FC0
		// (set) Token: 0x06000208 RID: 520 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000081")]
		public int selectionStringFocusPosition
		{
			[Token(Token = "0x60001CE")]
			[Address(RVA = "0x342980", Offset = "0x341D80", VA = "0x10342980")]
			get
			{
				return 0;
			}
			[Token(Token = "0x60001CF")]
			[Address(RVA = "0x343C20", Offset = "0x343020", VA = "0x10343C20")]
			set
			{
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x33DFD0", Offset = "0x33D3D0", VA = "0x1033DFD0", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x33D8E0", Offset = "0x33CCE0", VA = "0x1033D8E0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x33D640", Offset = "0x33CA40", VA = "0x1033D640")]
		private void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x337850", Offset = "0x336C50", VA = "0x10337850")]
		private IEnumerator CaretBlink()
		{
			return null;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x3404E0", Offset = "0x33F8E0", VA = "0x103404E0")]
		private void SetCaretVisible()
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x340450", Offset = "0x33F850", VA = "0x10340450")]
		private void SetCaretActive()
		{
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x33EA50", Offset = "0x33DE50", VA = "0x1033EA50")]
		protected void OnFocus()
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x340010", Offset = "0x33F410", VA = "0x10340010")]
		protected void SelectAll()
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x33CA80", Offset = "0x33BE80", VA = "0x1033CA80")]
		public void MoveTextEnd(bool shift)
		{
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x33CC30", Offset = "0x33C030", VA = "0x1033CC30")]
		public void MoveTextStart(bool shift)
		{
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x33CDB0", Offset = "0x33C1B0", VA = "0x1033CDB0")]
		public void MoveToEndOfLine(bool shift, bool ctrl)
		{
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x33D070", Offset = "0x33C470", VA = "0x1033D070")]
		public void MoveToStartOfLine(bool shift, bool ctrl)
		{
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000216 RID: 534 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000082")]
		private static string clipboard
		{
			[Token(Token = "0x60001DC")]
			[Address(RVA = "0x342170", Offset = "0x341570", VA = "0x10342170")]
			get
			{
				return null;
			}
			[Token(Token = "0x60001DD")]
			[Address(RVA = "0x342EC0", Offset = "0x3422C0", VA = "0x10342EC0")]
			set
			{
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x339BC0", Offset = "0x338FC0", VA = "0x10339BC0")]
		private bool InPlaceEditing()
		{
			return default(bool);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x341130", Offset = "0x340530", VA = "0x10341130")]
		private void UpdateStringPositionFromKeyboard()
		{
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x33A280", Offset = "0x339680", VA = "0x1033A280", Slot = "60")]
		protected virtual void LateUpdate()
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00002DF0 File Offset: 0x00000FF0
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x33AF10", Offset = "0x33A310", VA = "0x1033AF10")]
		private bool MayDrag(PointerEventData eventData)
		{
			return default(bool);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E2")]
		[Address(RVA = "0x33D850", Offset = "0x33CC50", VA = "0x1033D850", Slot = "61")]
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E3")]
		[Address(RVA = "0x33DBA0", Offset = "0x33CFA0", VA = "0x1033DBA0", Slot = "62")]
		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001E4")]
		[Address(RVA = "0x33B000", Offset = "0x33A400", VA = "0x1033B000")]
		private IEnumerator MouseDragOutsideRect(PointerEventData eventData)
		{
			return null;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E5")]
		[Address(RVA = "0x33E5C0", Offset = "0x33D9C0", VA = "0x1033E5C0", Slot = "63")]
		public virtual void OnEndDrag(PointerEventData eventData)
		{
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E6")]
		[Address(RVA = "0x33EAB0", Offset = "0x33DEB0", VA = "0x1033EAB0", Slot = "32")]
		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00002E08 File Offset: 0x00001008
		[Token(Token = "0x60001E7")]
		[Address(RVA = "0x339DF0", Offset = "0x3391F0", VA = "0x10339DF0")]
		protected TMP_InputField.EditState KeyPressed(Event evt)
		{
			return TMP_InputField.EditState.Continue;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00002E20 File Offset: 0x00001020
		[Token(Token = "0x60001E8")]
		[Address(RVA = "0x339DD0", Offset = "0x3391D0", VA = "0x10339DD0", Slot = "64")]
		protected virtual bool IsValidChar(char c)
		{
			return default(bool);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x33FEA0", Offset = "0x33F2A0", VA = "0x1033FEA0")]
		public void ProcessEvent(Event e)
		{
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x33F650", Offset = "0x33EA50", VA = "0x1033F650", Slot = "65")]
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EB")]
		[Address(RVA = "0x33F2E0", Offset = "0x33E6E0", VA = "0x1033F2E0", Slot = "66")]
		public virtual void OnScroll(PointerEventData eventData)
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00002E38 File Offset: 0x00001038
		[Token(Token = "0x60001EC")]
		[Address(RVA = "0x339940", Offset = "0x338D40", VA = "0x10339940")]
		private float GetScrollPositionRelativeToViewport()
		{
			return 0f;
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60001ED")]
		[Address(RVA = "0x339A90", Offset = "0x338E90", VA = "0x10339A90")]
		private string GetSelectedString()
		{
			return null;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00002E50 File Offset: 0x00001050
		[Token(Token = "0x60001EE")]
		[Address(RVA = "0x338350", Offset = "0x337750", VA = "0x10338350")]
		private int FindNextWordBegin()
		{
			return 0;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EF")]
		[Address(RVA = "0x33C3C0", Offset = "0x33B7C0", VA = "0x1033C3C0")]
		private void MoveRight(bool shift, bool ctrl)
		{
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00002E68 File Offset: 0x00001068
		[Token(Token = "0x60001F0")]
		[Address(RVA = "0x338450", Offset = "0x337850", VA = "0x10338450")]
		private int FindPrevWordBegin()
		{
			return 0;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F1")]
		[Address(RVA = "0x33B390", Offset = "0x33A790", VA = "0x1033B390")]
		private void MoveLeft(bool shift, bool ctrl)
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00002E80 File Offset: 0x00001080
		[Token(Token = "0x60001F2")]
		[Address(RVA = "0x33AC10", Offset = "0x33A010", VA = "0x1033AC10")]
		private int LineUpCharacterPosition(int originalPos, bool goToFirstChar)
		{
			return 0;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00002E98 File Offset: 0x00001098
		[Token(Token = "0x60001F3")]
		[Address(RVA = "0x33A970", Offset = "0x339D70", VA = "0x1033A970")]
		private int LineDownCharacterPosition(int originalPos, bool goToLastChar)
		{
			return 0;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00002EB0 File Offset: 0x000010B0
		[Token(Token = "0x60001F4")]
		[Address(RVA = "0x33FB50", Offset = "0x33EF50", VA = "0x1033FB50")]
		private int PageUpCharacterPosition(int originalPos, bool goToFirstChar)
		{
			return 0;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00002EC8 File Offset: 0x000010C8
		[Token(Token = "0x60001F5")]
		[Address(RVA = "0x33F800", Offset = "0x33EC00", VA = "0x1033F800")]
		private int PageDownCharacterPosition(int originalPos, bool goToLastChar)
		{
			return 0;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F6")]
		[Address(RVA = "0x33B370", Offset = "0x33A770", VA = "0x1033B370")]
		private void MoveDown(bool shift)
		{
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F7")]
		[Address(RVA = "0x33B060", Offset = "0x33A460", VA = "0x1033B060")]
		private void MoveDown(bool shift, bool goToLastChar)
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F8")]
		[Address(RVA = "0x33D620", Offset = "0x33CA20", VA = "0x1033D620")]
		private void MoveUp(bool shift)
		{
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001F9")]
		[Address(RVA = "0x33D320", Offset = "0x33C720", VA = "0x1033D320")]
		private void MoveUp(bool shift, bool goToFirstChar)
		{
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FA")]
		[Address(RVA = "0x33BEB0", Offset = "0x33B2B0", VA = "0x1033BEB0")]
		private void MovePageUp(bool shift)
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FB")]
		[Address(RVA = "0x33BED0", Offset = "0x33B2D0", VA = "0x1033BED0")]
		private void MovePageUp(bool shift, bool goToFirstChar)
		{
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FC")]
		[Address(RVA = "0x33BE90", Offset = "0x33B290", VA = "0x1033BE90")]
		private void MovePageDown(bool shift)
		{
		}

		// Token: 0x06000236 RID: 566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FD")]
		[Address(RVA = "0x33B990", Offset = "0x33AD90", VA = "0x1033B990")]
		private void MovePageDown(bool shift, bool goToLastChar)
		{
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FE")]
		[Address(RVA = "0x337EB0", Offset = "0x3372B0", VA = "0x10337EB0")]
		private void Delete()
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001FF")]
		[Address(RVA = "0x337CB0", Offset = "0x3370B0", VA = "0x10337CB0")]
		private void DeleteKey()
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000200")]
		[Address(RVA = "0x337570", Offset = "0x336970", VA = "0x10337570")]
		private void Backspace()
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000201")]
		[Address(RVA = "0x336820", Offset = "0x335C20", VA = "0x10336820", Slot = "67")]
		protected virtual void Append(string input)
		{
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000202")]
		[Address(RVA = "0x3368A0", Offset = "0x335CA0", VA = "0x103368A0", Slot = "68")]
		protected virtual void Append(char input)
		{
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000203")]
		[Address(RVA = "0x339C60", Offset = "0x339060", VA = "0x10339C60")]
		private void Insert(char c)
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000204")]
		[Address(RVA = "0x341350", Offset = "0x340750", VA = "0x10341350")]
		private void UpdateTouchKeyboardFromEditChanges()
		{
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000205")]
		[Address(RVA = "0x340340", Offset = "0x33F740", VA = "0x10340340")]
		private void SendOnValueChangedAndUpdateLabel()
		{
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000206")]
		[Address(RVA = "0x3403A0", Offset = "0x33F7A0", VA = "0x103403A0")]
		private void SendOnValueChanged()
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000207")]
		[Address(RVA = "0x340070", Offset = "0x33F470", VA = "0x10340070")]
		protected void SendOnEndEdit()
		{
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000208")]
		[Address(RVA = "0x340230", Offset = "0x33F630", VA = "0x10340230")]
		protected void SendOnSubmit()
		{
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000209")]
		[Address(RVA = "0x3401E0", Offset = "0x33F5E0", VA = "0x103401E0")]
		protected void SendOnFocus()
		{
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020A")]
		[Address(RVA = "0x340190", Offset = "0x33F590", VA = "0x10340190")]
		protected void SendOnFocusLost()
		{
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020B")]
		[Address(RVA = "0x340280", Offset = "0x33F680", VA = "0x10340280")]
		protected void SendOnTextSelection()
		{
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020C")]
		[Address(RVA = "0x3400C0", Offset = "0x33F4C0", VA = "0x103400C0")]
		protected void SendOnEndTextSelection()
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020D")]
		[Address(RVA = "0x3403F0", Offset = "0x33F7F0", VA = "0x103403F0")]
		protected void SendTouchScreenKeyboardStatusChanged()
		{
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020E")]
		[Address(RVA = "0x340A80", Offset = "0x33FE80", VA = "0x10340A80")]
		protected void UpdateLabel()
		{
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600020F")]
		[Address(RVA = "0x341020", Offset = "0x340420", VA = "0x10341020")]
		private void UpdateScrollbar()
		{
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000210")]
		[Address(RVA = "0x33F550", Offset = "0x33E950", VA = "0x1033F550")]
		private void OnScrollbarValueChange(float value)
		{
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000211")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void UpdateMaskRegions()
		{
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000212")]
		[Address(RVA = "0x3365A0", Offset = "0x3359A0", VA = "0x103365A0")]
		private void AdjustTextPositionRelativeToViewport(float relativePosition)
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002EE0 File Offset: 0x000010E0
		[Token(Token = "0x6000213")]
		[Address(RVA = "0x339860", Offset = "0x338C60", VA = "0x10339860")]
		private int GetCaretPositionFromStringIndex(int stringIndex)
		{
			return 0;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Token(Token = "0x6000214")]
		[Address(RVA = "0x3398D0", Offset = "0x338CD0", VA = "0x103398D0")]
		private int GetMinCaretPositionFromStringIndex(int stringIndex)
		{
			return 0;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00002F10 File Offset: 0x00001110
		[Token(Token = "0x6000215")]
		[Address(RVA = "0x339860", Offset = "0x338C60", VA = "0x10339860")]
		private int GetMaxCaretPositionFromStringIndex(int stringIndex)
		{
			return 0;
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002F28 File Offset: 0x00001128
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x339B50", Offset = "0x338F50", VA = "0x10339B50")]
		private int GetStringIndexFromCaretPosition(int caretPosition)
		{
			return 0;
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x338530", Offset = "0x337930", VA = "0x10338530")]
		public void ForceLabelUpdate()
		{
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x33AEC0", Offset = "0x33A2C0", VA = "0x1033AEC0")]
		private void MarkGeometryAsDirty()
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x33FEB0", Offset = "0x33F2B0", VA = "0x1033FEB0", Slot = "69")]
		public virtual void Rebuild(CanvasUpdate update)
		{
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "70")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "71")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021C")]
		[Address(RVA = "0x3409D0", Offset = "0x33FDD0", VA = "0x103409D0")]
		private void UpdateGeometry()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021D")]
		[Address(RVA = "0x336DC0", Offset = "0x3361C0", VA = "0x10336DC0")]
		private void AssignPositioningIfNeeded()
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021E")]
		[Address(RVA = "0x33E5F0", Offset = "0x33D9F0", VA = "0x1033E5F0")]
		private void OnFillVBO(Mesh vbo)
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600021F")]
		[Address(RVA = "0x338540", Offset = "0x337940", VA = "0x10338540")]
		private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset)
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000220")]
		[Address(RVA = "0x337920", Offset = "0x336D20", VA = "0x10337920")]
		private void CreateCursorVerts()
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000221")]
		[Address(RVA = "0x338FF0", Offset = "0x3383F0", VA = "0x10338FF0")]
		private void GenerateHightlight(VertexHelper vbo, Vector2 roundingOffset)
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000222")]
		[Address(RVA = "0x335CA0", Offset = "0x3350A0", VA = "0x10335CA0")]
		private void AdjustRectTransformRelativeToViewport(Vector2 startPosition, float height, bool isCharVisible)
		{
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00002F40 File Offset: 0x00001140
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x3413A0", Offset = "0x3407A0", VA = "0x103413A0")]
		protected char Validate(string text, int pos, char ch)
		{
			return '\0';
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000224")]
		[Address(RVA = "0x335B60", Offset = "0x334F60", VA = "0x10335B60")]
		public void ActivateInputField()
		{
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x335720", Offset = "0x334B20", VA = "0x10335720")]
		private void ActivateInputFieldInternal()
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000226")]
		[Address(RVA = "0x33F590", Offset = "0x33E990", VA = "0x1033F590", Slot = "36")]
		public override void OnSelect(BaseEventData eventData)
		{
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x33EA80", Offset = "0x33DE80", VA = "0x1033EA80", Slot = "72")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000228")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void OnControlClick()
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x33FF60", Offset = "0x33F360", VA = "0x1033FF60")]
		public void ReleaseSelection()
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x337A60", Offset = "0x336E60", VA = "0x10337A60")]
		public void DeactivateInputField(bool clearSelection = false)
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x33D880", Offset = "0x33CC80", VA = "0x1033D880", Slot = "37")]
		public override void OnDeselect(BaseEventData eventData)
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022C")]
		[Address(RVA = "0x33F5F0", Offset = "0x33E9F0", VA = "0x1033F5F0", Slot = "73")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022D")]
		[Address(RVA = "0x3381C0", Offset = "0x3375C0", VA = "0x103381C0")]
		private void EnforceContentType()
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x340760", Offset = "0x33FB60", VA = "0x10340760")]
		private void SetTextComponentWrapMode()
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600022F")]
		[Address(RVA = "0x3406D0", Offset = "0x33FAD0", VA = "0x103406D0")]
		private void SetTextComponentRichTextMode()
		{
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x340910", Offset = "0x33FD10", VA = "0x10340910")]
		private void SetToCustomIfContentTypeIsNot(params TMP_InputField.ContentType[] allowedContentTypes)
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000231")]
		[Address(RVA = "0x3409A0", Offset = "0x33FDA0", VA = "0x103409A0")]
		private void SetToCustom()
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000232")]
		[Address(RVA = "0x340970", Offset = "0x33FD70", VA = "0x10340970")]
		private void SetToCustom(TMP_InputField.CharacterValidation characterValidation)
		{
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x338170", Offset = "0x337570", VA = "0x10338170", Slot = "26")]
		protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "74")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000235")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "75")]
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00002F58 File Offset: 0x00001158
		[Token(Token = "0x17000083")]
		public virtual float minWidth
		{
			[Token(Token = "0x6000236")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "76")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00002F70 File Offset: 0x00001170
		[Token(Token = "0x17000084")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x6000237")]
			[Address(RVA = "0x342760", Offset = "0x341B60", VA = "0x10342760", Slot = "77")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00002F88 File Offset: 0x00001188
		[Token(Token = "0x17000085")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x6000238")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "78")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00002FA0 File Offset: 0x000011A0
		[Token(Token = "0x17000086")]
		public virtual float minHeight
		{
			[Token(Token = "0x6000239")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "79")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00002FB8 File Offset: 0x000011B8
		[Token(Token = "0x17000087")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x600023A")]
			[Address(RVA = "0x3425D0", Offset = "0x3419D0", VA = "0x103425D0", Slot = "80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Token(Token = "0x17000088")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x600023B")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "81")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00002FE8 File Offset: 0x000011E8
		[Token(Token = "0x17000089")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x600023C")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "82")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x3405F0", Offset = "0x33F9F0", VA = "0x103405F0")]
		public void SetGlobalPointSize(float pointSize)
		{
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x340520", Offset = "0x33F920", VA = "0x10340520")]
		public void SetGlobalFontAsset(TMP_FontAsset fontAsset)
		{
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x600023F")]
		[Address(RVA = "0x341C80", Offset = "0x341080", VA = "0x10341C80")]
		static TMP_InputField()
		{
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "46")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x04000149 RID: 329
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000112")]
		protected TouchScreenKeyboard m_SoftKeyboard;

		// Token: 0x0400014A RID: 330
		[Token(Token = "0x4000113")]
		private static readonly char[] kSeparators;

		// Token: 0x0400014B RID: 331
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000114")]
		protected RectTransform m_RectTransform;

		// Token: 0x0400014C RID: 332
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000115")]
		[SerializeField]
		protected RectTransform m_TextViewport;

		// Token: 0x0400014D RID: 333
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000116")]
		protected RectMask2D m_TextComponentRectMask;

		// Token: 0x0400014E RID: 334
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000117")]
		protected RectMask2D m_TextViewportRectMask;

		// Token: 0x0400014F RID: 335
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000118")]
		private Rect m_CachedViewportRect;

		// Token: 0x04000150 RID: 336
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000119")]
		[SerializeField]
		protected TMP_Text m_TextComponent;

		// Token: 0x04000151 RID: 337
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400011A")]
		protected RectTransform m_TextComponentRectTransform;

		// Token: 0x04000152 RID: 338
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400011B")]
		[SerializeField]
		protected Graphic m_Placeholder;

		// Token: 0x04000153 RID: 339
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400011C")]
		[SerializeField]
		protected Scrollbar m_VerticalScrollbar;

		// Token: 0x04000154 RID: 340
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x400011D")]
		[SerializeField]
		protected TMP_ScrollbarEventHandler m_VerticalScrollbarEventHandler;

		// Token: 0x04000155 RID: 341
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x400011E")]
		private bool m_IsDrivenByLayoutComponents;

		// Token: 0x04000156 RID: 342
		[FieldOffset(Offset = "0xE8")]
		[Token(Token = "0x400011F")]
		[SerializeField]
		private LayoutGroup m_LayoutGroup;

		// Token: 0x04000157 RID: 343
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x4000120")]
		private IScrollHandler m_IScrollHandlerParent;

		// Token: 0x04000158 RID: 344
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x4000121")]
		private float m_ScrollPosition;

		// Token: 0x04000159 RID: 345
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x4000122")]
		[SerializeField]
		protected float m_ScrollSensitivity;

		// Token: 0x0400015A RID: 346
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x4000123")]
		[SerializeField]
		private TMP_InputField.ContentType m_ContentType;

		// Token: 0x0400015B RID: 347
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x4000124")]
		[SerializeField]
		private TMP_InputField.InputType m_InputType;

		// Token: 0x0400015C RID: 348
		[FieldOffset(Offset = "0x100")]
		[Token(Token = "0x4000125")]
		[SerializeField]
		private char m_AsteriskChar;

		// Token: 0x0400015D RID: 349
		[FieldOffset(Offset = "0x104")]
		[Token(Token = "0x4000126")]
		[SerializeField]
		private TouchScreenKeyboardType m_KeyboardType;

		// Token: 0x0400015E RID: 350
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x4000127")]
		[SerializeField]
		private TMP_InputField.LineType m_LineType;

		// Token: 0x0400015F RID: 351
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x4000128")]
		[SerializeField]
		private bool m_HideMobileInput;

		// Token: 0x04000160 RID: 352
		[FieldOffset(Offset = "0x10D")]
		[Token(Token = "0x4000129")]
		[SerializeField]
		private bool m_HideSoftKeyboard;

		// Token: 0x04000161 RID: 353
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x400012A")]
		[SerializeField]
		private TMP_InputField.CharacterValidation m_CharacterValidation;

		// Token: 0x04000162 RID: 354
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x400012B")]
		[SerializeField]
		private string m_RegexValue;

		// Token: 0x04000163 RID: 355
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x400012C")]
		[SerializeField]
		private float m_GlobalPointSize;

		// Token: 0x04000164 RID: 356
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x400012D")]
		[SerializeField]
		private int m_CharacterLimit;

		// Token: 0x04000165 RID: 357
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x400012E")]
		[SerializeField]
		private TMP_InputField.SubmitEvent m_OnEndEdit;

		// Token: 0x04000166 RID: 358
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x400012F")]
		[SerializeField]
		private TMP_InputField.SubmitEvent m_OnSubmit;

		// Token: 0x04000167 RID: 359
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x4000130")]
		[SerializeField]
		private TMP_InputField.SelectionEvent m_OnSelect;

		// Token: 0x04000168 RID: 360
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x4000131")]
		[SerializeField]
		private TMP_InputField.SelectionEvent m_OnDeselect;

		// Token: 0x04000169 RID: 361
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x4000132")]
		[SerializeField]
		private TMP_InputField.TextSelectionEvent m_OnTextSelection;

		// Token: 0x0400016A RID: 362
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x4000133")]
		[SerializeField]
		private TMP_InputField.TextSelectionEvent m_OnEndTextSelection;

		// Token: 0x0400016B RID: 363
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x4000134")]
		[SerializeField]
		private TMP_InputField.OnChangeEvent m_OnValueChanged;

		// Token: 0x0400016C RID: 364
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x4000135")]
		[SerializeField]
		private TMP_InputField.TouchScreenKeyboardEvent m_OnTouchScreenKeyboardStatusChanged;

		// Token: 0x0400016D RID: 365
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x4000136")]
		[SerializeField]
		private TMP_InputField.OnValidateInput m_OnValidateInput;

		// Token: 0x0400016E RID: 366
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x4000137")]
		[SerializeField]
		private Color m_CaretColor;

		// Token: 0x0400016F RID: 367
		[FieldOffset(Offset = "0x154")]
		[Token(Token = "0x4000138")]
		[SerializeField]
		private bool m_CustomCaretColor;

		// Token: 0x04000170 RID: 368
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x4000139")]
		[SerializeField]
		private Color m_SelectionColor;

		// Token: 0x04000171 RID: 369
		[FieldOffset(Offset = "0x168")]
		[Token(Token = "0x400013A")]
		[SerializeField]
		[Attribute(Name = "TextAreaAttribute", RVA = "0xC6D0", Offset = "0xBAD0")]
		protected string m_Text;

		// Token: 0x04000172 RID: 370
		[FieldOffset(Offset = "0x16C")]
		[Token(Token = "0x400013B")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0xC750", Offset = "0xBB50")]
		private float m_CaretBlinkRate;

		// Token: 0x04000173 RID: 371
		[FieldOffset(Offset = "0x170")]
		[Token(Token = "0x400013C")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0xC7E0", Offset = "0xBBE0")]
		private int m_CaretWidth;

		// Token: 0x04000174 RID: 372
		[FieldOffset(Offset = "0x174")]
		[Token(Token = "0x400013D")]
		[SerializeField]
		private bool m_ReadOnly;

		// Token: 0x04000175 RID: 373
		[FieldOffset(Offset = "0x175")]
		[Token(Token = "0x400013E")]
		[SerializeField]
		private bool m_RichText;

		// Token: 0x04000176 RID: 374
		[FieldOffset(Offset = "0x178")]
		[Token(Token = "0x400013F")]
		protected int m_StringPosition;

		// Token: 0x04000177 RID: 375
		[FieldOffset(Offset = "0x17C")]
		[Token(Token = "0x4000140")]
		protected int m_StringSelectPosition;

		// Token: 0x04000178 RID: 376
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x4000141")]
		protected int m_CaretPosition;

		// Token: 0x04000179 RID: 377
		[FieldOffset(Offset = "0x184")]
		[Token(Token = "0x4000142")]
		protected int m_CaretSelectPosition;

		// Token: 0x0400017A RID: 378
		[FieldOffset(Offset = "0x188")]
		[Token(Token = "0x4000143")]
		private RectTransform caretRectTrans;

		// Token: 0x0400017B RID: 379
		[FieldOffset(Offset = "0x18C")]
		[Token(Token = "0x4000144")]
		protected UIVertex[] m_CursorVerts;

		// Token: 0x0400017C RID: 380
		[FieldOffset(Offset = "0x190")]
		[Token(Token = "0x4000145")]
		private CanvasRenderer m_CachedInputRenderer;

		// Token: 0x0400017D RID: 381
		[FieldOffset(Offset = "0x194")]
		[Token(Token = "0x4000146")]
		private Vector2 m_LastPosition;

		// Token: 0x0400017E RID: 382
		[FieldOffset(Offset = "0x19C")]
		[Token(Token = "0x4000147")]
		[NonSerialized]
		protected Mesh m_Mesh;

		// Token: 0x0400017F RID: 383
		[FieldOffset(Offset = "0x1A0")]
		[Token(Token = "0x4000148")]
		private bool m_AllowInput;

		// Token: 0x04000180 RID: 384
		[FieldOffset(Offset = "0x1A1")]
		[Token(Token = "0x4000149")]
		private bool m_ShouldActivateNextUpdate;

		// Token: 0x04000181 RID: 385
		[FieldOffset(Offset = "0x1A2")]
		[Token(Token = "0x400014A")]
		private bool m_UpdateDrag;

		// Token: 0x04000182 RID: 386
		[FieldOffset(Offset = "0x1A3")]
		[Token(Token = "0x400014B")]
		private bool m_DragPositionOutOfBounds;

		// Token: 0x04000183 RID: 387
		[Token(Token = "0x400014C")]
		private const float kHScrollSpeed = 0.05f;

		// Token: 0x04000184 RID: 388
		[Token(Token = "0x400014D")]
		private const float kVScrollSpeed = 0.1f;

		// Token: 0x04000185 RID: 389
		[FieldOffset(Offset = "0x1A4")]
		[Token(Token = "0x400014E")]
		protected bool m_CaretVisible;

		// Token: 0x04000186 RID: 390
		[FieldOffset(Offset = "0x1A8")]
		[Token(Token = "0x400014F")]
		private Coroutine m_BlinkCoroutine;

		// Token: 0x04000187 RID: 391
		[FieldOffset(Offset = "0x1AC")]
		[Token(Token = "0x4000150")]
		private float m_BlinkStartTime;

		// Token: 0x04000188 RID: 392
		[FieldOffset(Offset = "0x1B0")]
		[Token(Token = "0x4000151")]
		private Coroutine m_DragCoroutine;

		// Token: 0x04000189 RID: 393
		[FieldOffset(Offset = "0x1B4")]
		[Token(Token = "0x4000152")]
		private string m_OriginalText;

		// Token: 0x0400018A RID: 394
		[FieldOffset(Offset = "0x1B8")]
		[Token(Token = "0x4000153")]
		private bool m_WasCanceled;

		// Token: 0x0400018B RID: 395
		[FieldOffset(Offset = "0x1B9")]
		[Token(Token = "0x4000154")]
		private bool m_HasDoneFocusTransition;

		// Token: 0x0400018C RID: 396
		[FieldOffset(Offset = "0x1BC")]
		[Token(Token = "0x4000155")]
		private WaitForSecondsRealtime m_WaitForSecondsRealtime;

		// Token: 0x0400018D RID: 397
		[FieldOffset(Offset = "0x1C0")]
		[Token(Token = "0x4000156")]
		private bool m_PreventCallback;

		// Token: 0x0400018E RID: 398
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000157")]
		private bool m_TouchKeyboardAllowsInPlaceEditing;

		// Token: 0x0400018F RID: 399
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000158")]
		private bool m_IsTextComponentUpdateRequired;

		// Token: 0x04000190 RID: 400
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000159")]
		private bool m_isLastKeyBackspace;

		// Token: 0x04000191 RID: 401
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400015A")]
		private float m_PointerDownClickStartTime;

		// Token: 0x04000192 RID: 402
		[FieldOffset(Offset = "0x1C8")]
		[Token(Token = "0x400015B")]
		private float m_KeyDownStartTime;

		// Token: 0x04000193 RID: 403
		[FieldOffset(Offset = "0x1CC")]
		[Token(Token = "0x400015C")]
		private float m_DoubleClickDelay;

		// Token: 0x04000194 RID: 404
		[Token(Token = "0x400015D")]
		private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~";

		// Token: 0x04000195 RID: 405
		[FieldOffset(Offset = "0x1D0")]
		[Token(Token = "0x400015E")]
		private bool m_IsCompositionActive;

		// Token: 0x04000196 RID: 406
		[FieldOffset(Offset = "0x1D1")]
		[Token(Token = "0x400015F")]
		private bool m_ShouldUpdateIMEWindowPosition;

		// Token: 0x04000197 RID: 407
		[FieldOffset(Offset = "0x1D4")]
		[Token(Token = "0x4000160")]
		private int m_PreviousIMEInsertionLine;

		// Token: 0x04000198 RID: 408
		[FieldOffset(Offset = "0x1D8")]
		[Token(Token = "0x4000161")]
		[SerializeField]
		protected TMP_FontAsset m_GlobalFontAsset;

		// Token: 0x04000199 RID: 409
		[FieldOffset(Offset = "0x1DC")]
		[Token(Token = "0x4000162")]
		[SerializeField]
		protected bool m_OnFocusSelectAll;

		// Token: 0x0400019A RID: 410
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000163")]
		protected bool m_isSelectAll;

		// Token: 0x0400019B RID: 411
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000164")]
		[SerializeField]
		protected bool m_ResetOnDeActivation;

		// Token: 0x0400019C RID: 412
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000165")]
		private bool m_SelectionStillActive;

		// Token: 0x0400019D RID: 413
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000166")]
		private bool m_ReleaseSelection;

		// Token: 0x0400019E RID: 414
		[FieldOffset(Offset = "0x1E4")]
		[Token(Token = "0x4000167")]
		private GameObject m_PreviouslySelectedObject;

		// Token: 0x0400019F RID: 415
		[FieldOffset(Offset = "0x1E8")]
		[Token(Token = "0x4000168")]
		[SerializeField]
		private bool m_RestoreOriginalTextOnEscape;

		// Token: 0x040001A0 RID: 416
		[FieldOffset(Offset = "0x1E9")]
		[Token(Token = "0x4000169")]
		[SerializeField]
		protected bool m_isRichTextEditingAllowed;

		// Token: 0x040001A1 RID: 417
		[FieldOffset(Offset = "0x1EC")]
		[Token(Token = "0x400016A")]
		[SerializeField]
		protected int m_LineLimit;

		// Token: 0x040001A2 RID: 418
		[FieldOffset(Offset = "0x1F0")]
		[Token(Token = "0x400016B")]
		[SerializeField]
		protected TMP_InputValidator m_InputValidator;

		// Token: 0x040001A3 RID: 419
		[FieldOffset(Offset = "0x1F4")]
		[Token(Token = "0x400016C")]
		private bool m_isSelected;

		// Token: 0x040001A4 RID: 420
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400016D")]
		private bool m_IsStringPositionDirty;

		// Token: 0x040001A5 RID: 421
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400016E")]
		private bool m_IsCaretPositionDirty;

		// Token: 0x040001A6 RID: 422
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400016F")]
		private bool m_forceRectTransformAdjustment;

		// Token: 0x040001A7 RID: 423
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000170")]
		private Event m_ProcessingEvent;

		// Token: 0x0200003E RID: 62
		[Token(Token = "0x2000088")]
		public enum ContentType
		{
			// Token: 0x040001A9 RID: 425
			[Token(Token = "0x40005A7")]
			Standard,
			// Token: 0x040001AA RID: 426
			[Token(Token = "0x40005A8")]
			Autocorrected,
			// Token: 0x040001AB RID: 427
			[Token(Token = "0x40005A9")]
			IntegerNumber,
			// Token: 0x040001AC RID: 428
			[Token(Token = "0x40005AA")]
			DecimalNumber,
			// Token: 0x040001AD RID: 429
			[Token(Token = "0x40005AB")]
			Alphanumeric,
			// Token: 0x040001AE RID: 430
			[Token(Token = "0x40005AC")]
			Name,
			// Token: 0x040001AF RID: 431
			[Token(Token = "0x40005AD")]
			EmailAddress,
			// Token: 0x040001B0 RID: 432
			[Token(Token = "0x40005AE")]
			Password,
			// Token: 0x040001B1 RID: 433
			[Token(Token = "0x40005AF")]
			Pin,
			// Token: 0x040001B2 RID: 434
			[Token(Token = "0x40005B0")]
			Custom
		}

		// Token: 0x0200003F RID: 63
		[Token(Token = "0x2000089")]
		public enum InputType
		{
			// Token: 0x040001B4 RID: 436
			[Token(Token = "0x40005B2")]
			Standard,
			// Token: 0x040001B5 RID: 437
			[Token(Token = "0x40005B3")]
			AutoCorrect,
			// Token: 0x040001B6 RID: 438
			[Token(Token = "0x40005B4")]
			Password
		}

		// Token: 0x02000040 RID: 64
		[Token(Token = "0x200008A")]
		public enum CharacterValidation
		{
			// Token: 0x040001B8 RID: 440
			[Token(Token = "0x40005B6")]
			None,
			// Token: 0x040001B9 RID: 441
			[Token(Token = "0x40005B7")]
			Digit,
			// Token: 0x040001BA RID: 442
			[Token(Token = "0x40005B8")]
			Integer,
			// Token: 0x040001BB RID: 443
			[Token(Token = "0x40005B9")]
			Decimal,
			// Token: 0x040001BC RID: 444
			[Token(Token = "0x40005BA")]
			Alphanumeric,
			// Token: 0x040001BD RID: 445
			[Token(Token = "0x40005BB")]
			Name,
			// Token: 0x040001BE RID: 446
			[Token(Token = "0x40005BC")]
			Regex,
			// Token: 0x040001BF RID: 447
			[Token(Token = "0x40005BD")]
			EmailAddress,
			// Token: 0x040001C0 RID: 448
			[Token(Token = "0x40005BE")]
			CustomValidator
		}

		// Token: 0x02000041 RID: 65
		[Token(Token = "0x200008B")]
		public enum LineType
		{
			// Token: 0x040001C2 RID: 450
			[Token(Token = "0x40005C0")]
			SingleLine,
			// Token: 0x040001C3 RID: 451
			[Token(Token = "0x40005C1")]
			MultiLineSubmit,
			// Token: 0x040001C4 RID: 452
			[Token(Token = "0x40005C2")]
			MultiLineNewline
		}

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x0600027B RID: 635
		[Token(Token = "0x200008C")]
		public delegate char OnValidateInput(string text, int charIndex, char addedChar);

		// Token: 0x02000043 RID: 67
		[Token(Token = "0x200008D")]
		[Serializable]
		public class SubmitEvent : UnityEvent<string>
		{
			// Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600060F")]
			[Address(RVA = "0x334050", Offset = "0x333450", VA = "0x10334050")]
			public SubmitEvent()
			{
			}
		}

		// Token: 0x02000044 RID: 68
		[Token(Token = "0x200008E")]
		[Serializable]
		public class OnChangeEvent : UnityEvent<string>
		{
			// Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000610")]
			[Address(RVA = "0x333AC0", Offset = "0x332EC0", VA = "0x10333AC0")]
			public OnChangeEvent()
			{
			}
		}

		// Token: 0x02000045 RID: 69
		[Token(Token = "0x200008F")]
		[Serializable]
		public class SelectionEvent : UnityEvent<string>
		{
			// Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000611")]
			[Address(RVA = "0x334010", Offset = "0x333410", VA = "0x10334010")]
			public SelectionEvent()
			{
			}
		}

		// Token: 0x02000046 RID: 70
		[Token(Token = "0x2000090")]
		[Serializable]
		public class TextSelectionEvent : UnityEvent<string, int, int>
		{
			// Token: 0x06000281 RID: 641 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000612")]
			[Address(RVA = "0x349510", Offset = "0x348910", VA = "0x10349510")]
			public TextSelectionEvent()
			{
			}
		}

		// Token: 0x02000047 RID: 71
		[Token(Token = "0x2000091")]
		[Serializable]
		public class TouchScreenKeyboardEvent : UnityEvent<TouchScreenKeyboard.Status>
		{
			// Token: 0x06000282 RID: 642 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000613")]
			[Address(RVA = "0x349550", Offset = "0x348950", VA = "0x10349550")]
			public TouchScreenKeyboardEvent()
			{
			}
		}

		// Token: 0x02000048 RID: 72
		[Token(Token = "0x2000092")]
		protected enum EditState
		{
			// Token: 0x040001C6 RID: 454
			[Token(Token = "0x40005C4")]
			Continue,
			// Token: 0x040001C7 RID: 455
			[Token(Token = "0x40005C5")]
			Finish
		}

		// Token: 0x02000049 RID: 73
		[Token(Token = "0x2000093")]
		[CompilerGenerated]
		private sealed class <CaretBlink>d__276 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000283 RID: 643 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000614")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <CaretBlink>d__276(int <>1__state)
			{
			}

			// Token: 0x06000284 RID: 644 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000615")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000285 RID: 645 RVA: 0x00003000 File Offset: 0x00001200
			[Token(Token = "0x6000616")]
			[Address(RVA = "0x349590", Offset = "0x348990", VA = "0x10349590", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000286 RID: 646 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000166")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000617")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000618")]
			[Address(RVA = "0x3496E0", Offset = "0x348AE0", VA = "0x103496E0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000288 RID: 648 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000167")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000619")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040001C8 RID: 456
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005C6")]
			private int <>1__state;

			// Token: 0x040001C9 RID: 457
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005C7")]
			private object <>2__current;

			// Token: 0x040001CA RID: 458
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005C8")]
			public TMP_InputField <>4__this;
		}

		// Token: 0x0200004A RID: 74
		[Token(Token = "0x2000094")]
		[CompilerGenerated]
		private sealed class <MouseDragOutsideRect>d__294 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600061A")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <MouseDragOutsideRect>d__294(int <>1__state)
			{
			}

			// Token: 0x0600028A RID: 650 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600061B")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x0600028B RID: 651 RVA: 0x00003018 File Offset: 0x00001218
			[Token(Token = "0x600061C")]
			[Address(RVA = "0x349730", Offset = "0x348B30", VA = "0x10349730", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x0600028C RID: 652 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000168")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600061D")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600028D RID: 653 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600061E")]
			[Address(RVA = "0x3499C0", Offset = "0x348DC0", VA = "0x103499C0", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x0600028E RID: 654 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000169")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600061F")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x040001CB RID: 459
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005C9")]
			private int <>1__state;

			// Token: 0x040001CC RID: 460
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40005CA")]
			private object <>2__current;

			// Token: 0x040001CD RID: 461
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40005CB")]
			public TMP_InputField <>4__this;

			// Token: 0x040001CE RID: 462
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40005CC")]
			public PointerEventData eventData;
		}
	}
}
