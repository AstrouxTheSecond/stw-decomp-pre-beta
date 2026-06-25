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
	// Token: 0x0200002C RID: 44
	[Token(Token = "0x2000018")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x24D80", Offset = "0x24180")]
	public class InputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement, ILayoutElement
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005B")]
		private BaseInput input
		{
			[Token(Token = "0x600014C")]
			[Address(RVA = "0x8142A0", Offset = "0x8136A0", VA = "0x108142A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005C")]
		private string compositionString
		{
			[Token(Token = "0x600014D")]
			[Address(RVA = "0x814190", Offset = "0x813590", VA = "0x10814190")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600014E")]
		[Address(RVA = "0x813EE0", Offset = "0x8132E0", VA = "0x10813EE0")]
		protected InputField()
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005D")]
		protected Mesh mesh
		{
			[Token(Token = "0x600014F")]
			[Address(RVA = "0x8143D0", Offset = "0x8137D0", VA = "0x108143D0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700005E")]
		protected TextGenerator cachedInputTextGenerator
		{
			[Token(Token = "0x6000150")]
			[Address(RVA = "0x814070", Offset = "0x813470", VA = "0x10814070")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600017F RID: 383 RVA: 0x000027A8 File Offset: 0x000009A8
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700005F")]
		public bool shouldHideMobileInput
		{
			[Token(Token = "0x6000152")]
			[Address(RVA = "0x814830", Offset = "0x813C30", VA = "0x10814830")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000151")]
			[Address(RVA = "0x8152A0", Offset = "0x8146A0", VA = "0x108152A0")]
			set
			{
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000181 RID: 385 RVA: 0x000027C0 File Offset: 0x000009C0
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000060")]
		public virtual bool shouldActivateOnSelect
		{
			[Token(Token = "0x6000154")]
			[Address(RVA = "0x814800", Offset = "0x813C00", VA = "0x10814800", Slot = "60")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000153")]
			[Address(RVA = "0x815280", Offset = "0x814680", VA = "0x10815280", Slot = "59")]
			set
			{
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000061")]
		public string text
		{
			[Token(Token = "0x6000155")]
			[Address(RVA = "0x342480", Offset = "0x341880", VA = "0x10342480")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000156")]
			[Address(RVA = "0x8154E0", Offset = "0x8148E0", VA = "0x108154E0")]
			set
			{
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000157")]
		[Address(RVA = "0x8129A0", Offset = "0x811DA0", VA = "0x108129A0")]
		public void SetTextWithoutNotify(string input)
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000158")]
		[Address(RVA = "0x8129C0", Offset = "0x811DC0", VA = "0x108129C0")]
		private void SetText(string value, bool sendCallback = true)
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000027D8 File Offset: 0x000009D8
		[Token(Token = "0x17000062")]
		public bool isFocused
		{
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x8143C0", Offset = "0x8137C0", VA = "0x108143C0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000027F0 File Offset: 0x000009F0
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000063")]
		public float caretBlinkRate
		{
			[Token(Token = "0x600015A")]
			[Address(RVA = "0x1A1F60", Offset = "0x1A1360", VA = "0x101A1F60")]
			get
			{
				return 0f;
			}
			[Token(Token = "0x600015B")]
			[Address(RVA = "0x8148C0", Offset = "0x813CC0", VA = "0x108148C0")]
			set
			{
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00002808 File Offset: 0x00000A08
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000064")]
		public int caretWidth
		{
			[Token(Token = "0x600015C")]
			[Address(RVA = "0x1C6E80", Offset = "0x1C6280", VA = "0x101C6E80")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600015D")]
			[Address(RVA = "0x814AC0", Offset = "0x813EC0", VA = "0x10814AC0")]
			set
			{
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000065")]
		public Text textComponent
		{
			[Token(Token = "0x600015E")]
			[Address(RVA = "0x1A24C0", Offset = "0x1A18C0", VA = "0x101A24C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600015F")]
			[Address(RVA = "0x8152E0", Offset = "0x8146E0", VA = "0x108152E0")]
			set
			{
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000066")]
		public Graphic placeholder
		{
			[Token(Token = "0x6000160")]
			[Address(RVA = "0x2BA7E0", Offset = "0x2B9BE0", VA = "0x102BA7E0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000161")]
			[Address(RVA = "0x8150E0", Offset = "0x8144E0", VA = "0x108150E0")]
			set
			{
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00002820 File Offset: 0x00000A20
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000067")]
		public Color caretColor
		{
			[Token(Token = "0x6000162")]
			[Address(RVA = "0x8140D0", Offset = "0x8134D0", VA = "0x108140D0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000163")]
			[Address(RVA = "0x814920", Offset = "0x813D20", VA = "0x10814920")]
			set
			{
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00002838 File Offset: 0x00000A38
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000068")]
		public bool customCaretColor
		{
			[Token(Token = "0x6000164")]
			[Address(RVA = "0x814230", Offset = "0x813630", VA = "0x10814230")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000165")]
			[Address(RVA = "0x814E10", Offset = "0x814210", VA = "0x10814E10")]
			set
			{
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00002850 File Offset: 0x00000A50
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000069")]
		public Color selectionColor
		{
			[Token(Token = "0x6000166")]
			[Address(RVA = "0x8147E0", Offset = "0x813BE0", VA = "0x108147E0")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x6000167")]
			[Address(RVA = "0x8151A0", Offset = "0x8145A0", VA = "0x108151A0")]
			set
			{
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006A")]
		public InputField.SubmitEvent onEndEdit
		{
			[Token(Token = "0x6000168")]
			[Address(RVA = "0x3425B0", Offset = "0x3419B0", VA = "0x103425B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000169")]
			[Address(RVA = "0x815020", Offset = "0x814420", VA = "0x10815020")]
			set
			{
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006B")]
		[Obsolete]
		public InputField.OnChangeEvent onValueChange
		{
			[Token(Token = "0x600016A")]
			[Address(RVA = "0x2DE5B0", Offset = "0x2DD9B0", VA = "0x102DE5B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600016B")]
			[Address(RVA = "0x8150A0", Offset = "0x8144A0", VA = "0x108150A0")]
			set
			{
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006C")]
		public InputField.OnChangeEvent onValueChanged
		{
			[Token(Token = "0x600016C")]
			[Address(RVA = "0x2DE5B0", Offset = "0x2DD9B0", VA = "0x102DE5B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600016D")]
			[Address(RVA = "0x8150A0", Offset = "0x8144A0", VA = "0x108150A0")]
			set
			{
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006D")]
		public InputField.OnValidateInput onValidateInput
		{
			[Token(Token = "0x600016E")]
			[Address(RVA = "0x814480", Offset = "0x813880", VA = "0x10814480")]
			get
			{
				return null;
			}
			[Token(Token = "0x600016F")]
			[Address(RVA = "0x815060", Offset = "0x814460", VA = "0x10815060")]
			set
			{
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00002868 File Offset: 0x00000A68
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006E")]
		public int characterLimit
		{
			[Token(Token = "0x6000170")]
			[Address(RVA = "0x210A90", Offset = "0x20FE90", VA = "0x10210A90")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000171")]
			[Address(RVA = "0x814B50", Offset = "0x813F50", VA = "0x10814B50")]
			set
			{
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00002880 File Offset: 0x00000A80
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700006F")]
		public InputField.ContentType contentType
		{
			[Token(Token = "0x6000172")]
			[Address(RVA = "0x2A3120", Offset = "0x2A2520", VA = "0x102A3120")]
			get
			{
				return InputField.ContentType.Standard;
			}
			[Token(Token = "0x6000173")]
			[Address(RVA = "0x814C50", Offset = "0x814050", VA = "0x10814C50")]
			set
			{
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00002898 File Offset: 0x00000A98
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000070")]
		public InputField.LineType lineType
		{
			[Token(Token = "0x6000174")]
			[Address(RVA = "0x2A32C0", Offset = "0x2A26C0", VA = "0x102A32C0")]
			get
			{
				return InputField.LineType.SingleLine;
			}
			[Token(Token = "0x6000175")]
			[Address(RVA = "0x814F40", Offset = "0x814340", VA = "0x10814F40")]
			set
			{
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x000028B0 File Offset: 0x00000AB0
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000071")]
		public InputField.InputType inputType
		{
			[Token(Token = "0x6000176")]
			[Address(RVA = "0x2A3110", Offset = "0x2A2510", VA = "0x102A3110")]
			get
			{
				return InputField.InputType.Standard;
			}
			[Token(Token = "0x6000177")]
			[Address(RVA = "0x814E80", Offset = "0x814280", VA = "0x10814E80")]
			set
			{
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000072")]
		public TouchScreenKeyboard touchScreenKeyboard
		{
			[Token(Token = "0x6000178")]
			[Address(RVA = "0x1FE1E0", Offset = "0x1FD5E0", VA = "0x101FE1E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x000028C8 File Offset: 0x00000AC8
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000073")]
		public TouchScreenKeyboardType keyboardType
		{
			[Token(Token = "0x6000179")]
			[Address(RVA = "0x2A32A0", Offset = "0x2A26A0", VA = "0x102A32A0")]
			get
			{
				return TouchScreenKeyboardType.Default;
			}
			[Token(Token = "0x600017A")]
			[Address(RVA = "0x814EE0", Offset = "0x8142E0", VA = "0x10814EE0")]
			set
			{
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000028E0 File Offset: 0x00000AE0
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000074")]
		public InputField.CharacterValidation characterValidation
		{
			[Token(Token = "0x600017B")]
			[Address(RVA = "0x2A3170", Offset = "0x2A2570", VA = "0x102A3170")]
			get
			{
				return InputField.CharacterValidation.None;
			}
			[Token(Token = "0x600017C")]
			[Address(RVA = "0x814BF0", Offset = "0x813FF0", VA = "0x10814BF0")]
			set
			{
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000028F8 File Offset: 0x00000AF8
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000075")]
		public bool readOnly
		{
			[Token(Token = "0x600017D")]
			[Address(RVA = "0x1C7070", Offset = "0x1C6470", VA = "0x101C7070")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x600017E")]
			[Address(RVA = "0x815120", Offset = "0x814520", VA = "0x10815120")]
			set
			{
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00002910 File Offset: 0x00000B10
		[Token(Token = "0x17000076")]
		public bool multiLine
		{
			[Token(Token = "0x600017F")]
			[Address(RVA = "0x814460", Offset = "0x813860", VA = "0x10814460")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00002928 File Offset: 0x00000B28
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000077")]
		public char asteriskChar
		{
			[Token(Token = "0x6000180")]
			[Address(RVA = "0x814060", Offset = "0x813460", VA = "0x10814060")]
			get
			{
				return '\0';
			}
			[Token(Token = "0x6000181")]
			[Address(RVA = "0x814870", Offset = "0x813C70", VA = "0x10814870")]
			set
			{
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00002940 File Offset: 0x00000B40
		[Token(Token = "0x17000078")]
		public bool wasCanceled
		{
			[Token(Token = "0x6000182")]
			[Address(RVA = "0x814860", Offset = "0x813C60", VA = "0x10814860")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x80C580", Offset = "0x80B980", VA = "0x1080C580")]
		protected void ClampPos(ref int pos)
		{
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00002958 File Offset: 0x00000B58
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000079")]
		protected int caretPositionInternal
		{
			[Token(Token = "0x6000184")]
			[Address(RVA = "0x814130", Offset = "0x813530", VA = "0x10814130")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000185")]
			[Address(RVA = "0x8149A0", Offset = "0x813DA0", VA = "0x108149A0")]
			set
			{
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00002970 File Offset: 0x00000B70
		// (set) Token: 0x060001B4 RID: 436 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700007A")]
		protected int caretSelectPositionInternal
		{
			[Token(Token = "0x6000186")]
			[Address(RVA = "0x814160", Offset = "0x813560", VA = "0x10814160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000187")]
			[Address(RVA = "0x814A80", Offset = "0x813E80", VA = "0x10814A80")]
			set
			{
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00002988 File Offset: 0x00000B88
		[Token(Token = "0x1700007B")]
		private bool hasSelection
		{
			[Token(Token = "0x6000188")]
			[Address(RVA = "0x814240", Offset = "0x813640", VA = "0x10814240")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x000029A0 File Offset: 0x00000BA0
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700007C")]
		public int caretPosition
		{
			[Token(Token = "0x6000189")]
			[Address(RVA = "0x814160", Offset = "0x813560", VA = "0x10814160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600018A")]
			[Address(RVA = "0x8149E0", Offset = "0x813DE0", VA = "0x108149E0")]
			set
			{
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000029B8 File Offset: 0x00000BB8
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700007D")]
		public int selectionAnchorPosition
		{
			[Token(Token = "0x600018B")]
			[Address(RVA = "0x814130", Offset = "0x813530", VA = "0x10814130")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600018C")]
			[Address(RVA = "0x815140", Offset = "0x814540", VA = "0x10815140")]
			set
			{
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000029D0 File Offset: 0x00000BD0
		// (set) Token: 0x060001BB RID: 443 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700007E")]
		public int selectionFocusPosition
		{
			[Token(Token = "0x600018D")]
			[Address(RVA = "0x814160", Offset = "0x813560", VA = "0x10814160")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600018E")]
			[Address(RVA = "0x815220", Offset = "0x814620", VA = "0x10815220")]
			set
			{
			}
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x811380", Offset = "0x810780", VA = "0x10811380", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000190")]
		[Address(RVA = "0x810EE0", Offset = "0x8102E0", VA = "0x10810EE0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000191")]
		[Address(RVA = "0x80C520", Offset = "0x80B920", VA = "0x1080C520")]
		private IEnumerator CaretBlink()
		{
			return null;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x812240", Offset = "0x811640", VA = "0x10812240")]
		private void SetCaretVisible()
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x8121B0", Offset = "0x8115B0", VA = "0x108121B0")]
		private void SetCaretActive()
		{
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x812EA0", Offset = "0x8122A0", VA = "0x10812EA0")]
		private void UpdateCaretMaterial()
		{
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x811890", Offset = "0x810C90", VA = "0x10811890")]
		protected void OnFocus()
		{
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x811890", Offset = "0x810C90", VA = "0x10811890")]
		protected void SelectAll()
		{
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x810AE0", Offset = "0x80FEE0", VA = "0x10810AE0")]
		public void MoveTextEnd(bool shift)
		{
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x810BA0", Offset = "0x80FFA0", VA = "0x10810BA0")]
		public void MoveTextStart(bool shift)
		{
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700007F")]
		private static string clipboard
		{
			[Token(Token = "0x6000199")]
			[Address(RVA = "0x342170", Offset = "0x341570", VA = "0x10342170")]
			get
			{
				return null;
			}
			[Token(Token = "0x600019A")]
			[Address(RVA = "0x342EC0", Offset = "0x3422C0", VA = "0x10342EC0")]
			set
			{
			}
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000029E8 File Offset: 0x00000BE8
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x812D10", Offset = "0x812110", VA = "0x10812D10")]
		private bool TouchScreenKeyboardShouldBeUsed()
		{
			return default(bool);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00002A00 File Offset: 0x00000C00
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x80ED80", Offset = "0x80E180", VA = "0x1080ED80")]
		private bool InPlaceEditing()
		{
			return default(bool);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00002A18 File Offset: 0x00000C18
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x80ED10", Offset = "0x80E110", VA = "0x1080ED10")]
		private bool InPlaceEditingChanged()
		{
			return default(bool);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x812D90", Offset = "0x812190", VA = "0x10812D90")]
		private void UpdateCaretFromKeyboard()
		{
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x80F670", Offset = "0x80EA70", VA = "0x1080F670", Slot = "61")]
		protected virtual void LateUpdate()
		{
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002A30 File Offset: 0x00000C30
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x811D20", Offset = "0x811120", VA = "0x10811D20")]
		[Obsolete]
		public Vector2 ScreenToLocal(Vector2 screen)
		{
			return default(Vector2);
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00002A48 File Offset: 0x00000C48
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x80EBB0", Offset = "0x80DFB0", VA = "0x1080EBB0")]
		private int GetUnclampedCharacterLineFromPosition(Vector2 pos, TextGenerator generator)
		{
			return 0;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00002A60 File Offset: 0x00000C60
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x80E600", Offset = "0x80DA00", VA = "0x1080E600")]
		protected int GetCharacterIndexFromPosition(Vector2 pos)
		{
			return 0;
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00002A78 File Offset: 0x00000C78
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x8101E0", Offset = "0x80F5E0", VA = "0x108101E0")]
		private bool MayDrag(PointerEventData eventData)
		{
			return default(bool);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x810E90", Offset = "0x810290", VA = "0x10810E90", Slot = "62")]
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x8110F0", Offset = "0x8104F0", VA = "0x108110F0", Slot = "63")]
		public virtual void OnDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x8102B0", Offset = "0x80F6B0", VA = "0x108102B0")]
		private IEnumerator MouseDragOutsideRect(PointerEventData eventData)
		{
			return null;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x811570", Offset = "0x810970", VA = "0x10811570", Slot = "64")]
		public virtual void OnEndDrag(PointerEventData eventData)
		{
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x811920", Offset = "0x810D20", VA = "0x10811920", Slot = "32")]
		public override void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00002A90 File Offset: 0x00000C90
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x80EFD0", Offset = "0x80E3D0", VA = "0x1080EFD0")]
		protected InputField.EditState KeyPressed(Event evt)
		{
			return InputField.EditState.Continue;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x80EF70", Offset = "0x80E370", VA = "0x1080EF70")]
		private bool IsValidChar(char c)
		{
			return default(bool);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x811CF0", Offset = "0x8110F0", VA = "0x10811CF0")]
		public void ProcessEvent(Event e)
		{
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x811BB0", Offset = "0x810FB0", VA = "0x10811BB0", Slot = "65")]
		public virtual void OnUpdateSelected(BaseEventData eventData)
		{
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x80EAD0", Offset = "0x80DED0", VA = "0x1080EAD0")]
		private string GetSelectedString()
		{
			return null;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00002AC0 File Offset: 0x00000CC0
		[Token(Token = "0x60001AE")]
		[Address(RVA = "0x80CEF0", Offset = "0x80C2F0", VA = "0x1080CEF0")]
		private int FindtNextWordBegin()
		{
			return 0;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x810810", Offset = "0x80FC10", VA = "0x10810810")]
		private void MoveRight(bool shift, bool ctrl)
		{
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00002AD8 File Offset: 0x00000CD8
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x80CFD0", Offset = "0x80C3D0", VA = "0x1080CFD0")]
		private int FindtPrevWordBegin()
		{
			return 0;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x810570", Offset = "0x80F970", VA = "0x10810570")]
		private void MoveLeft(bool shift, bool ctrl)
		{
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x80CBD0", Offset = "0x80BFD0", VA = "0x1080CBD0")]
		private int DetermineCharacterLine(int charPos, TextGenerator generator)
		{
			return 0;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00002B08 File Offset: 0x00000D08
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x80FF40", Offset = "0x80F340", VA = "0x1080FF40")]
		private int LineUpCharacterPosition(int originalPos, bool goToFirstChar)
		{
			return 0;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00002B20 File Offset: 0x00000D20
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x80FCE0", Offset = "0x80F0E0", VA = "0x1080FCE0")]
		private int LineDownCharacterPosition(int originalPos, bool goToLastChar)
		{
			return 0;
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x810310", Offset = "0x80F710", VA = "0x10810310")]
		private void MoveDown(bool shift)
		{
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x810330", Offset = "0x80F730", VA = "0x10810330")]
		private void MoveDown(bool shift, bool goToLastChar)
		{
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x810C60", Offset = "0x810060", VA = "0x10810C60")]
		private void MoveUp(bool shift)
		{
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x810C80", Offset = "0x810080", VA = "0x10810C80")]
		private void MoveUp(bool shift, bool goToFirstChar)
		{
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001B9")]
		[Address(RVA = "0x80C950", Offset = "0x80BD50", VA = "0x1080C950")]
		private void Delete()
		{
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x80D0A0", Offset = "0x80C4A0", VA = "0x1080D0A0")]
		private void ForwardSpace()
		{
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x80C400", Offset = "0x80B800", VA = "0x1080C400")]
		private void Backspace()
		{
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x80EDA0", Offset = "0x80E1A0", VA = "0x1080EDA0")]
		private void Insert(char c)
		{
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x813810", Offset = "0x812C10", VA = "0x10813810")]
		private void UpdateTouchKeyboardFromEditChanges()
		{
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x8120E0", Offset = "0x8114E0", VA = "0x108120E0")]
		private void SendOnValueChangedAndUpdateLabel()
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x812150", Offset = "0x811550", VA = "0x10812150")]
		private void SendOnValueChanged()
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x812080", Offset = "0x811480", VA = "0x10812080")]
		protected void SendOnSubmit()
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x80B7E0", Offset = "0x80ABE0", VA = "0x1080B7E0", Slot = "66")]
		protected virtual void Append(string input)
		{
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C2")]
		[Address(RVA = "0x80B860", Offset = "0x80AC60", VA = "0x1080B860", Slot = "67")]
		protected virtual void Append(char input)
		{
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x813390", Offset = "0x812790", VA = "0x10813390")]
		protected void UpdateLabel()
		{
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00002B38 File Offset: 0x00000D38
		[Token(Token = "0x60001C4")]
		[Address(RVA = "0x80EEB0", Offset = "0x80E2B0", VA = "0x1080EEB0")]
		private bool IsSelectionVisible()
		{
			return default(bool);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00002B50 File Offset: 0x00000D50
		[Token(Token = "0x60001C5")]
		[Address(RVA = "0x80EA10", Offset = "0x80DE10", VA = "0x1080EA10")]
		private static int GetLineStartPosition(TextGenerator gen, int line)
		{
			return 0;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00002B68 File Offset: 0x00000D68
		[Token(Token = "0x60001C6")]
		[Address(RVA = "0x80E940", Offset = "0x80DD40", VA = "0x1080E940")]
		private static int GetLineEndPosition(TextGenerator gen, int line)
		{
			return 0;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C7")]
		[Address(RVA = "0x812280", Offset = "0x811680", VA = "0x10812280")]
		private void SetDrawRangeToContainCaretPosition(int caretPos)
		{
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C8")]
		[Address(RVA = "0x80D090", Offset = "0x80C490", VA = "0x1080D090")]
		public void ForceLabelUpdate()
		{
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001C9")]
		[Address(RVA = "0x810190", Offset = "0x80F590", VA = "0x10810190")]
		private void MarkGeometryAsDirty()
		{
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CA")]
		[Address(RVA = "0x811D00", Offset = "0x811100", VA = "0x10811D00", Slot = "68")]
		public virtual void Rebuild(CanvasUpdate update)
		{
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "69")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "70")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x812FB0", Offset = "0x8123B0", VA = "0x10812FB0")]
		private void UpdateGeometry()
		{
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x80BAC0", Offset = "0x80AEC0", VA = "0x1080BAC0")]
		private void AssignPositioningIfNeeded()
		{
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x8115A0", Offset = "0x8109A0", VA = "0x108115A0")]
		private void OnFillVBO(Mesh vbo)
		{
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x80D190", Offset = "0x80C590", VA = "0x1080D190")]
		private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset)
		{
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x80C5C0", Offset = "0x80B9C0", VA = "0x1080C5C0")]
		private void CreateCursorVerts()
		{
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D2")]
		[Address(RVA = "0x80DC40", Offset = "0x80D040", VA = "0x1080DC40")]
		private void GenerateHighlight(VertexHelper vbo, Vector2 roundingOffset)
		{
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00002B80 File Offset: 0x00000D80
		[Token(Token = "0x60001D3")]
		[Address(RVA = "0x813860", Offset = "0x812C60", VA = "0x10813860")]
		protected char Validate(string text, int pos, char ch)
		{
			return '\0';
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D4")]
		[Address(RVA = "0x80B690", Offset = "0x80AA90", VA = "0x1080B690")]
		public void ActivateInputField()
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D5")]
		[Address(RVA = "0x80B250", Offset = "0x80A650", VA = "0x1080B250")]
		private void ActivateInputFieldInternal()
		{
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D6")]
		[Address(RVA = "0x811B20", Offset = "0x810F20", VA = "0x10811B20", Slot = "36")]
		public override void OnSelect(BaseEventData eventData)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D7")]
		[Address(RVA = "0x8118F0", Offset = "0x810CF0", VA = "0x108118F0", Slot = "71")]
		public virtual void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D8")]
		[Address(RVA = "0x80C700", Offset = "0x80BB00", VA = "0x1080C700")]
		public void DeactivateInputField()
		{
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001D9")]
		[Address(RVA = "0x810EC0", Offset = "0x8102C0", VA = "0x10810EC0", Slot = "37")]
		public override void OnDeselect(BaseEventData eventData)
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DA")]
		[Address(RVA = "0x811B60", Offset = "0x810F60", VA = "0x10811B60", Slot = "72")]
		public virtual void OnSubmit(BaseEventData eventData)
		{
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DB")]
		[Address(RVA = "0x80CCC0", Offset = "0x80C0C0", VA = "0x1080CCC0")]
		private void EnforceContentType()
		{
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DC")]
		[Address(RVA = "0x80CE50", Offset = "0x80C250", VA = "0x1080CE50")]
		private void EnforceTextHOverflow()
		{
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DD")]
		[Address(RVA = "0x812C90", Offset = "0x812090", VA = "0x10812C90")]
		private void SetToCustomIfContentTypeIsNot(params InputField.ContentType[] allowedContentTypes)
		{
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DE")]
		[Address(RVA = "0x812CF0", Offset = "0x8120F0", VA = "0x10812CF0")]
		private void SetToCustom()
		{
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001DF")]
		[Address(RVA = "0x80CC70", Offset = "0x80C070", VA = "0x1080CC70", Slot = "26")]
		protected override void DoStateTransition(Selectable.SelectionState state, bool instant)
		{
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001E0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "73")]
		public virtual void CalculateLayoutInputHorizontal()
		{
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60001E1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "74")]
		public virtual void CalculateLayoutInputVertical()
		{
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00002B98 File Offset: 0x00000D98
		[Token(Token = "0x17000080")]
		public virtual float minWidth
		{
			[Token(Token = "0x60001E2")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "75")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[Token(Token = "0x17000081")]
		public virtual float preferredWidth
		{
			[Token(Token = "0x60001E3")]
			[Address(RVA = "0x814670", Offset = "0x813A70", VA = "0x10814670", Slot = "76")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[Token(Token = "0x17000082")]
		public virtual float flexibleWidth
		{
			[Token(Token = "0x60001E4")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "77")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00002BE0 File Offset: 0x00000DE0
		[Token(Token = "0x17000083")]
		public virtual float minHeight
		{
			[Token(Token = "0x60001E5")]
			[Address(RVA = "0x342520", Offset = "0x341920", VA = "0x10342520", Slot = "78")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000213 RID: 531 RVA: 0x00002BF8 File Offset: 0x00000DF8
		[Token(Token = "0x17000084")]
		public virtual float preferredHeight
		{
			[Token(Token = "0x60001E6")]
			[Address(RVA = "0x814490", Offset = "0x813890", VA = "0x10814490", Slot = "79")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00002C10 File Offset: 0x00000E10
		[Token(Token = "0x17000085")]
		public virtual float flexibleHeight
		{
			[Token(Token = "0x60001E7")]
			[Address(RVA = "0x342270", Offset = "0x341670", VA = "0x10342270", Slot = "80")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000215 RID: 533 RVA: 0x00002C28 File Offset: 0x00000E28
		[Token(Token = "0x17000086")]
		public virtual int layoutPriority
		{
			[Token(Token = "0x60001E8")]
			[Address(RVA = "0x2CC0A0", Offset = "0x2CB4A0", VA = "0x102CC0A0", Slot = "81")]
			get
			{
				return 0;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001E9")]
		[Address(RVA = "0x813E80", Offset = "0x813280", VA = "0x10813E80")]
		static InputField()
		{
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001EA")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "46")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x040000C2 RID: 194
		[FieldOffset(Offset = "0xAC")]
		[Token(Token = "0x4000081")]
		protected TouchScreenKeyboard m_Keyboard;

		// Token: 0x040000C3 RID: 195
		[Token(Token = "0x4000082")]
		private static readonly char[] kSeparators;

		// Token: 0x040000C4 RID: 196
		[Token(Token = "0x4000083")]
		private static bool s_IsQuestDevice;

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0xB0")]
		[Token(Token = "0x4000084")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24DB0", Offset = "0x241B0")]
		protected Text m_TextComponent;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0xB4")]
		[Token(Token = "0x4000085")]
		[SerializeField]
		protected Graphic m_Placeholder;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0xB8")]
		[Token(Token = "0x4000086")]
		[SerializeField]
		private InputField.ContentType m_ContentType;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0xBC")]
		[Token(Token = "0x4000087")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24F50", Offset = "0x24350")]
		private InputField.InputType m_InputType;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0xC0")]
		[Token(Token = "0x4000088")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24FF0", Offset = "0x243F0")]
		private char m_AsteriskChar;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0xC4")]
		[Token(Token = "0x4000089")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25060", Offset = "0x24460")]
		private TouchScreenKeyboardType m_KeyboardType;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0xC8")]
		[Token(Token = "0x400008A")]
		[SerializeField]
		private InputField.LineType m_LineType;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0xCC")]
		[Token(Token = "0x400008B")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25100", Offset = "0x24500")]
		private bool m_HideMobileInput;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x400008C")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25190", Offset = "0x24590")]
		private InputField.CharacterValidation m_CharacterValidation;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0xD4")]
		[Token(Token = "0x400008D")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25240", Offset = "0x24640")]
		private int m_CharacterLimit;

		// Token: 0x040000CF RID: 207
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x400008E")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25300", Offset = "0x24700")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25300", Offset = "0x24700")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25300", Offset = "0x24700")]
		private InputField.SubmitEvent m_OnEndEdit;

		// Token: 0x040000D0 RID: 208
		[FieldOffset(Offset = "0xDC")]
		[Token(Token = "0x400008F")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x254A0", Offset = "0x248A0")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x254A0", Offset = "0x248A0")]
		private InputField.OnChangeEvent m_OnValueChanged;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(Offset = "0xE0")]
		[Token(Token = "0x4000090")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x25500", Offset = "0x24900")]
		private InputField.OnValidateInput m_OnValidateInput;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0xE4")]
		[Token(Token = "0x4000091")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x255B0", Offset = "0x249B0")]
		private Color m_CaretColor;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x4000092")]
		[SerializeField]
		private bool m_CustomCaretColor;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x4000093")]
		[SerializeField]
		private Color m_SelectionColor;

		// Token: 0x040000D5 RID: 213
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x4000094")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x256F0", Offset = "0x24AF0")]
		protected string m_Text;

		// Token: 0x040000D6 RID: 214
		[FieldOffset(Offset = "0x10C")]
		[Token(Token = "0x4000095")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0xC750", Offset = "0xBB50")]
		private float m_CaretBlinkRate;

		// Token: 0x040000D7 RID: 215
		[FieldOffset(Offset = "0x110")]
		[Token(Token = "0x4000096")]
		[SerializeField]
		[Attribute(Name = "RangeAttribute", RVA = "0xC7E0", Offset = "0xBBE0")]
		private int m_CaretWidth;

		// Token: 0x040000D8 RID: 216
		[FieldOffset(Offset = "0x114")]
		[Token(Token = "0x4000097")]
		[SerializeField]
		private bool m_ReadOnly;

		// Token: 0x040000D9 RID: 217
		[FieldOffset(Offset = "0x115")]
		[Token(Token = "0x4000098")]
		[SerializeField]
		private bool m_ShouldActivateOnSelect;

		// Token: 0x040000DA RID: 218
		[FieldOffset(Offset = "0x118")]
		[Token(Token = "0x4000099")]
		protected int m_CaretPosition;

		// Token: 0x040000DB RID: 219
		[FieldOffset(Offset = "0x11C")]
		[Token(Token = "0x400009A")]
		protected int m_CaretSelectPosition;

		// Token: 0x040000DC RID: 220
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x400009B")]
		private RectTransform caretRectTrans;

		// Token: 0x040000DD RID: 221
		[FieldOffset(Offset = "0x124")]
		[Token(Token = "0x400009C")]
		protected UIVertex[] m_CursorVerts;

		// Token: 0x040000DE RID: 222
		[FieldOffset(Offset = "0x128")]
		[Token(Token = "0x400009D")]
		private TextGenerator m_InputTextCache;

		// Token: 0x040000DF RID: 223
		[FieldOffset(Offset = "0x12C")]
		[Token(Token = "0x400009E")]
		private CanvasRenderer m_CachedInputRenderer;

		// Token: 0x040000E0 RID: 224
		[FieldOffset(Offset = "0x130")]
		[Token(Token = "0x400009F")]
		private bool m_PreventFontCallback;

		// Token: 0x040000E1 RID: 225
		[FieldOffset(Offset = "0x134")]
		[Token(Token = "0x40000A0")]
		[NonSerialized]
		protected Mesh m_Mesh;

		// Token: 0x040000E2 RID: 226
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x40000A1")]
		private bool m_AllowInput;

		// Token: 0x040000E3 RID: 227
		[FieldOffset(Offset = "0x139")]
		[Token(Token = "0x40000A2")]
		private bool m_ShouldActivateNextUpdate;

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0x13A")]
		[Token(Token = "0x40000A3")]
		private bool m_UpdateDrag;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x13B")]
		[Token(Token = "0x40000A4")]
		private bool m_DragPositionOutOfBounds;

		// Token: 0x040000E6 RID: 230
		[Token(Token = "0x40000A5")]
		private const float kHScrollSpeed = 0.05f;

		// Token: 0x040000E7 RID: 231
		[Token(Token = "0x40000A6")]
		private const float kVScrollSpeed = 0.1f;

		// Token: 0x040000E8 RID: 232
		[FieldOffset(Offset = "0x13C")]
		[Token(Token = "0x40000A7")]
		protected bool m_CaretVisible;

		// Token: 0x040000E9 RID: 233
		[FieldOffset(Offset = "0x140")]
		[Token(Token = "0x40000A8")]
		private Coroutine m_BlinkCoroutine;

		// Token: 0x040000EA RID: 234
		[FieldOffset(Offset = "0x144")]
		[Token(Token = "0x40000A9")]
		private float m_BlinkStartTime;

		// Token: 0x040000EB RID: 235
		[FieldOffset(Offset = "0x148")]
		[Token(Token = "0x40000AA")]
		protected int m_DrawStart;

		// Token: 0x040000EC RID: 236
		[FieldOffset(Offset = "0x14C")]
		[Token(Token = "0x40000AB")]
		protected int m_DrawEnd;

		// Token: 0x040000ED RID: 237
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x40000AC")]
		private Coroutine m_DragCoroutine;

		// Token: 0x040000EE RID: 238
		[FieldOffset(Offset = "0x154")]
		[Token(Token = "0x40000AD")]
		private string m_OriginalText;

		// Token: 0x040000EF RID: 239
		[FieldOffset(Offset = "0x158")]
		[Token(Token = "0x40000AE")]
		private bool m_WasCanceled;

		// Token: 0x040000F0 RID: 240
		[FieldOffset(Offset = "0x159")]
		[Token(Token = "0x40000AF")]
		private bool m_HasDoneFocusTransition;

		// Token: 0x040000F1 RID: 241
		[FieldOffset(Offset = "0x15C")]
		[Token(Token = "0x40000B0")]
		private WaitForSecondsRealtime m_WaitForSecondsRealtime;

		// Token: 0x040000F2 RID: 242
		[FieldOffset(Offset = "0x160")]
		[Token(Token = "0x40000B1")]
		private bool m_TouchKeyboardAllowsInPlaceEditing;

		// Token: 0x040000F3 RID: 243
		[Token(Token = "0x40000B2")]
		private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~";

		// Token: 0x040000F4 RID: 244
		[Token(Token = "0x40000B3")]
		private const string kOculusQuestDeviceModel = "Oculus Quest";

		// Token: 0x040000F5 RID: 245
		[FieldOffset(Offset = "0x164")]
		[Token(Token = "0x40000B4")]
		private Event m_ProcessingEvent;

		// Token: 0x040000F6 RID: 246
		[Token(Token = "0x40000B5")]
		private const int k_MaxTextLength = 16382;

		// Token: 0x0200002D RID: 45
		[Token(Token = "0x2000088")]
		public enum ContentType
		{
			// Token: 0x040000F8 RID: 248
			[Token(Token = "0x4000267")]
			Standard,
			// Token: 0x040000F9 RID: 249
			[Token(Token = "0x4000268")]
			Autocorrected,
			// Token: 0x040000FA RID: 250
			[Token(Token = "0x4000269")]
			IntegerNumber,
			// Token: 0x040000FB RID: 251
			[Token(Token = "0x400026A")]
			DecimalNumber,
			// Token: 0x040000FC RID: 252
			[Token(Token = "0x400026B")]
			Alphanumeric,
			// Token: 0x040000FD RID: 253
			[Token(Token = "0x400026C")]
			Name,
			// Token: 0x040000FE RID: 254
			[Token(Token = "0x400026D")]
			EmailAddress,
			// Token: 0x040000FF RID: 255
			[Token(Token = "0x400026E")]
			Password,
			// Token: 0x04000100 RID: 256
			[Token(Token = "0x400026F")]
			Pin,
			// Token: 0x04000101 RID: 257
			[Token(Token = "0x4000270")]
			Custom
		}

		// Token: 0x0200002E RID: 46
		[Token(Token = "0x2000089")]
		public enum InputType
		{
			// Token: 0x04000103 RID: 259
			[Token(Token = "0x4000272")]
			Standard,
			// Token: 0x04000104 RID: 260
			[Token(Token = "0x4000273")]
			AutoCorrect,
			// Token: 0x04000105 RID: 261
			[Token(Token = "0x4000274")]
			Password
		}

		// Token: 0x0200002F RID: 47
		[Token(Token = "0x200008A")]
		public enum CharacterValidation
		{
			// Token: 0x04000107 RID: 263
			[Token(Token = "0x4000276")]
			None,
			// Token: 0x04000108 RID: 264
			[Token(Token = "0x4000277")]
			Integer,
			// Token: 0x04000109 RID: 265
			[Token(Token = "0x4000278")]
			Decimal,
			// Token: 0x0400010A RID: 266
			[Token(Token = "0x4000279")]
			Alphanumeric,
			// Token: 0x0400010B RID: 267
			[Token(Token = "0x400027A")]
			Name,
			// Token: 0x0400010C RID: 268
			[Token(Token = "0x400027B")]
			EmailAddress
		}

		// Token: 0x02000030 RID: 48
		[Token(Token = "0x200008B")]
		public enum LineType
		{
			// Token: 0x0400010E RID: 270
			[Token(Token = "0x400027D")]
			SingleLine,
			// Token: 0x0400010F RID: 271
			[Token(Token = "0x400027E")]
			MultiLineSubmit,
			// Token: 0x04000110 RID: 272
			[Token(Token = "0x400027F")]
			MultiLineNewline
		}

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x06000219 RID: 537
		[Token(Token = "0x200008C")]
		public delegate char OnValidateInput(string text, int charIndex, char addedChar);

		// Token: 0x02000032 RID: 50
		[Token(Token = "0x200008D")]
		[Serializable]
		public class SubmitEvent : UnityEvent<string>
		{
			// Token: 0x0600021C RID: 540 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000653")]
			[Address(RVA = "0x8F01A0", Offset = "0x8EF5A0", VA = "0x108F01A0")]
			public SubmitEvent()
			{
			}
		}

		// Token: 0x02000033 RID: 51
		[Token(Token = "0x200008E")]
		[Serializable]
		public class OnChangeEvent : UnityEvent<string>
		{
			// Token: 0x0600021D RID: 541 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000654")]
			[Address(RVA = "0x8E14C0", Offset = "0x8E08C0", VA = "0x108E14C0")]
			public OnChangeEvent()
			{
			}
		}

		// Token: 0x02000034 RID: 52
		[Token(Token = "0x200008F")]
		protected enum EditState
		{
			// Token: 0x04000112 RID: 274
			[Token(Token = "0x4000281")]
			Continue,
			// Token: 0x04000113 RID: 275
			[Token(Token = "0x4000282")]
			Finish
		}

		// Token: 0x02000035 RID: 53
		[Token(Token = "0x2000090")]
		[CompilerGenerated]
		private sealed class <CaretBlink>d__163 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x0600021E RID: 542 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000655")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <CaretBlink>d__163(int <>1__state)
			{
			}

			// Token: 0x0600021F RID: 543 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000656")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000220 RID: 544 RVA: 0x00002C40 File Offset: 0x00000E40
			[Token(Token = "0x6000657")]
			[Address(RVA = "0x8F01E0", Offset = "0x8EF5E0", VA = "0x108F01E0", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x06000221 RID: 545 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B7")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x6000658")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000222 RID: 546 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000659")]
			[Address(RVA = "0x8F0330", Offset = "0x8EF730", VA = "0x108F0330", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000223 RID: 547 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B8")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600065A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000114 RID: 276
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000283")]
			private int <>1__state;

			// Token: 0x04000115 RID: 277
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000284")]
			private object <>2__current;

			// Token: 0x04000116 RID: 278
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000285")]
			public InputField <>4__this;
		}

		// Token: 0x02000036 RID: 54
		[Token(Token = "0x2000091")]
		[CompilerGenerated]
		private sealed class <MouseDragOutsideRect>d__185 : IEnumerator<object>, IEnumerator, IDisposable
		{
			// Token: 0x06000224 RID: 548 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600065B")]
			[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
			[DebuggerHidden]
			public <MouseDragOutsideRect>d__185(int <>1__state)
			{
			}

			// Token: 0x06000225 RID: 549 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600065C")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000226 RID: 550 RVA: 0x00002C58 File Offset: 0x00000E58
			[Token(Token = "0x600065D")]
			[Address(RVA = "0x8F0690", Offset = "0x8EFA90", VA = "0x108F0690", Slot = "6")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x06000227 RID: 551 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001B9")]
			object IEnumerator<object>.Current
			{
				[Token(Token = "0x600065E")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x06000228 RID: 552 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600065F")]
			[Address(RVA = "0x8F0970", Offset = "0x8EFD70", VA = "0x108F0970", Slot = "8")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x06000229 RID: 553 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x170001BA")]
			object IEnumerator.Current
			{
				[Token(Token = "0x6000660")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x04000117 RID: 279
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000286")]
			private int <>1__state;

			// Token: 0x04000118 RID: 280
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000287")]
			private object <>2__current;

			// Token: 0x04000119 RID: 281
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000288")]
			public PointerEventData eventData;

			// Token: 0x0400011A RID: 282
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000289")]
			public InputField <>4__this;
		}
	}
}
