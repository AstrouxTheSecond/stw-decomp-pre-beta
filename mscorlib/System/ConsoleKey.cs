using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Specifies the standard keys on a console.</summary>
	// Token: 0x020000C2 RID: 194
	[Token(Token = "0x20000C2")]
	[Serializable]
	public enum ConsoleKey
	{
		/// <summary>The BACKSPACE key.</summary>
		// Token: 0x04000234 RID: 564
		[Token(Token = "0x4000234")]
		Backspace = 8,
		/// <summary>The TAB key.</summary>
		// Token: 0x04000235 RID: 565
		[Token(Token = "0x4000235")]
		Tab,
		/// <summary>The CLEAR key.</summary>
		// Token: 0x04000236 RID: 566
		[Token(Token = "0x4000236")]
		Clear = 12,
		/// <summary>The ENTER key.</summary>
		// Token: 0x04000237 RID: 567
		[Token(Token = "0x4000237")]
		Enter,
		/// <summary>The PAUSE key.</summary>
		// Token: 0x04000238 RID: 568
		[Token(Token = "0x4000238")]
		Pause = 19,
		/// <summary>The ESC (ESCAPE) key.</summary>
		// Token: 0x04000239 RID: 569
		[Token(Token = "0x4000239")]
		Escape = 27,
		/// <summary>The SPACEBAR key.</summary>
		// Token: 0x0400023A RID: 570
		[Token(Token = "0x400023A")]
		Spacebar = 32,
		/// <summary>The PAGE UP key.</summary>
		// Token: 0x0400023B RID: 571
		[Token(Token = "0x400023B")]
		PageUp,
		/// <summary>The PAGE DOWN key.</summary>
		// Token: 0x0400023C RID: 572
		[Token(Token = "0x400023C")]
		PageDown,
		/// <summary>The END key.</summary>
		// Token: 0x0400023D RID: 573
		[Token(Token = "0x400023D")]
		End,
		/// <summary>The HOME key.</summary>
		// Token: 0x0400023E RID: 574
		[Token(Token = "0x400023E")]
		Home,
		/// <summary>The LEFT ARROW key.</summary>
		// Token: 0x0400023F RID: 575
		[Token(Token = "0x400023F")]
		LeftArrow,
		/// <summary>The UP ARROW key.</summary>
		// Token: 0x04000240 RID: 576
		[Token(Token = "0x4000240")]
		UpArrow,
		/// <summary>The RIGHT ARROW key.</summary>
		// Token: 0x04000241 RID: 577
		[Token(Token = "0x4000241")]
		RightArrow,
		/// <summary>The DOWN ARROW key.</summary>
		// Token: 0x04000242 RID: 578
		[Token(Token = "0x4000242")]
		DownArrow,
		/// <summary>The SELECT key.</summary>
		// Token: 0x04000243 RID: 579
		[Token(Token = "0x4000243")]
		Select,
		/// <summary>The PRINT key.</summary>
		// Token: 0x04000244 RID: 580
		[Token(Token = "0x4000244")]
		Print,
		/// <summary>The EXECUTE key.</summary>
		// Token: 0x04000245 RID: 581
		[Token(Token = "0x4000245")]
		Execute,
		/// <summary>The PRINT SCREEN key.</summary>
		// Token: 0x04000246 RID: 582
		[Token(Token = "0x4000246")]
		PrintScreen,
		/// <summary>The INS (INSERT) key.</summary>
		// Token: 0x04000247 RID: 583
		[Token(Token = "0x4000247")]
		Insert,
		/// <summary>The DEL (DELETE) key.</summary>
		// Token: 0x04000248 RID: 584
		[Token(Token = "0x4000248")]
		Delete,
		/// <summary>The HELP key.</summary>
		// Token: 0x04000249 RID: 585
		[Token(Token = "0x4000249")]
		Help,
		/// <summary>The 0 key.</summary>
		// Token: 0x0400024A RID: 586
		[Token(Token = "0x400024A")]
		D0,
		/// <summary>The 1 key.</summary>
		// Token: 0x0400024B RID: 587
		[Token(Token = "0x400024B")]
		D1,
		/// <summary>The 2 key.</summary>
		// Token: 0x0400024C RID: 588
		[Token(Token = "0x400024C")]
		D2,
		/// <summary>The 3 key.</summary>
		// Token: 0x0400024D RID: 589
		[Token(Token = "0x400024D")]
		D3,
		/// <summary>The 4 key.</summary>
		// Token: 0x0400024E RID: 590
		[Token(Token = "0x400024E")]
		D4,
		/// <summary>The 5 key.</summary>
		// Token: 0x0400024F RID: 591
		[Token(Token = "0x400024F")]
		D5,
		/// <summary>The 6 key.</summary>
		// Token: 0x04000250 RID: 592
		[Token(Token = "0x4000250")]
		D6,
		/// <summary>The 7 key.</summary>
		// Token: 0x04000251 RID: 593
		[Token(Token = "0x4000251")]
		D7,
		/// <summary>The 8 key.</summary>
		// Token: 0x04000252 RID: 594
		[Token(Token = "0x4000252")]
		D8,
		/// <summary>The 9 key.</summary>
		// Token: 0x04000253 RID: 595
		[Token(Token = "0x4000253")]
		D9,
		/// <summary>The A key.</summary>
		// Token: 0x04000254 RID: 596
		[Token(Token = "0x4000254")]
		A = 65,
		/// <summary>The B key.</summary>
		// Token: 0x04000255 RID: 597
		[Token(Token = "0x4000255")]
		B,
		/// <summary>The C key.</summary>
		// Token: 0x04000256 RID: 598
		[Token(Token = "0x4000256")]
		C,
		/// <summary>The D key.</summary>
		// Token: 0x04000257 RID: 599
		[Token(Token = "0x4000257")]
		D,
		/// <summary>The E key.</summary>
		// Token: 0x04000258 RID: 600
		[Token(Token = "0x4000258")]
		E,
		/// <summary>The F key.</summary>
		// Token: 0x04000259 RID: 601
		[Token(Token = "0x4000259")]
		F,
		/// <summary>The G key.</summary>
		// Token: 0x0400025A RID: 602
		[Token(Token = "0x400025A")]
		G,
		/// <summary>The H key.</summary>
		// Token: 0x0400025B RID: 603
		[Token(Token = "0x400025B")]
		H,
		/// <summary>The I key.</summary>
		// Token: 0x0400025C RID: 604
		[Token(Token = "0x400025C")]
		I,
		/// <summary>The J key.</summary>
		// Token: 0x0400025D RID: 605
		[Token(Token = "0x400025D")]
		J,
		/// <summary>The K key.</summary>
		// Token: 0x0400025E RID: 606
		[Token(Token = "0x400025E")]
		K,
		/// <summary>The L key.</summary>
		// Token: 0x0400025F RID: 607
		[Token(Token = "0x400025F")]
		L,
		/// <summary>The M key.</summary>
		// Token: 0x04000260 RID: 608
		[Token(Token = "0x4000260")]
		M,
		/// <summary>The N key.</summary>
		// Token: 0x04000261 RID: 609
		[Token(Token = "0x4000261")]
		N,
		/// <summary>The O key.</summary>
		// Token: 0x04000262 RID: 610
		[Token(Token = "0x4000262")]
		O,
		/// <summary>The P key.</summary>
		// Token: 0x04000263 RID: 611
		[Token(Token = "0x4000263")]
		P,
		/// <summary>The Q key.</summary>
		// Token: 0x04000264 RID: 612
		[Token(Token = "0x4000264")]
		Q,
		/// <summary>The R key.</summary>
		// Token: 0x04000265 RID: 613
		[Token(Token = "0x4000265")]
		R,
		/// <summary>The S key.</summary>
		// Token: 0x04000266 RID: 614
		[Token(Token = "0x4000266")]
		S,
		/// <summary>The T key.</summary>
		// Token: 0x04000267 RID: 615
		[Token(Token = "0x4000267")]
		T,
		/// <summary>The U key.</summary>
		// Token: 0x04000268 RID: 616
		[Token(Token = "0x4000268")]
		U,
		/// <summary>The V key.</summary>
		// Token: 0x04000269 RID: 617
		[Token(Token = "0x4000269")]
		V,
		/// <summary>The W key.</summary>
		// Token: 0x0400026A RID: 618
		[Token(Token = "0x400026A")]
		W,
		/// <summary>The X key.</summary>
		// Token: 0x0400026B RID: 619
		[Token(Token = "0x400026B")]
		X,
		/// <summary>The Y key.</summary>
		// Token: 0x0400026C RID: 620
		[Token(Token = "0x400026C")]
		Y,
		/// <summary>The Z key.</summary>
		// Token: 0x0400026D RID: 621
		[Token(Token = "0x400026D")]
		Z,
		/// <summary>The left Windows logo key (Microsoft Natural Keyboard).</summary>
		// Token: 0x0400026E RID: 622
		[Token(Token = "0x400026E")]
		LeftWindows,
		/// <summary>The right Windows logo key (Microsoft Natural Keyboard).</summary>
		// Token: 0x0400026F RID: 623
		[Token(Token = "0x400026F")]
		RightWindows,
		/// <summary>The Application key (Microsoft Natural Keyboard).</summary>
		// Token: 0x04000270 RID: 624
		[Token(Token = "0x4000270")]
		Applications,
		/// <summary>The Computer Sleep key.</summary>
		// Token: 0x04000271 RID: 625
		[Token(Token = "0x4000271")]
		Sleep = 95,
		/// <summary>The 0 key on the numeric keypad.</summary>
		// Token: 0x04000272 RID: 626
		[Token(Token = "0x4000272")]
		NumPad0,
		/// <summary>The 1 key on the numeric keypad.</summary>
		// Token: 0x04000273 RID: 627
		[Token(Token = "0x4000273")]
		NumPad1,
		/// <summary>The 2 key on the numeric keypad.</summary>
		// Token: 0x04000274 RID: 628
		[Token(Token = "0x4000274")]
		NumPad2,
		/// <summary>The 3 key on the numeric keypad.</summary>
		// Token: 0x04000275 RID: 629
		[Token(Token = "0x4000275")]
		NumPad3,
		/// <summary>The 4 key on the numeric keypad.</summary>
		// Token: 0x04000276 RID: 630
		[Token(Token = "0x4000276")]
		NumPad4,
		/// <summary>The 5 key on the numeric keypad.</summary>
		// Token: 0x04000277 RID: 631
		[Token(Token = "0x4000277")]
		NumPad5,
		/// <summary>The 6 key on the numeric keypad.</summary>
		// Token: 0x04000278 RID: 632
		[Token(Token = "0x4000278")]
		NumPad6,
		/// <summary>The 7 key on the numeric keypad.</summary>
		// Token: 0x04000279 RID: 633
		[Token(Token = "0x4000279")]
		NumPad7,
		/// <summary>The 8 key on the numeric keypad.</summary>
		// Token: 0x0400027A RID: 634
		[Token(Token = "0x400027A")]
		NumPad8,
		/// <summary>The 9 key on the numeric keypad.</summary>
		// Token: 0x0400027B RID: 635
		[Token(Token = "0x400027B")]
		NumPad9,
		/// <summary>The Multiply key (the multiplication key on the numeric keypad).</summary>
		// Token: 0x0400027C RID: 636
		[Token(Token = "0x400027C")]
		Multiply,
		/// <summary>The Add key (the addition key on the numeric keypad).</summary>
		// Token: 0x0400027D RID: 637
		[Token(Token = "0x400027D")]
		Add,
		/// <summary>The Separator key.</summary>
		// Token: 0x0400027E RID: 638
		[Token(Token = "0x400027E")]
		Separator,
		/// <summary>The Subtract key (the subtraction key on the numeric keypad).</summary>
		// Token: 0x0400027F RID: 639
		[Token(Token = "0x400027F")]
		Subtract,
		/// <summary>The Decimal key (the decimal key on the numeric keypad).</summary>
		// Token: 0x04000280 RID: 640
		[Token(Token = "0x4000280")]
		Decimal,
		/// <summary>The Divide key (the division key on the numeric keypad).</summary>
		// Token: 0x04000281 RID: 641
		[Token(Token = "0x4000281")]
		Divide,
		/// <summary>The F1 key.</summary>
		// Token: 0x04000282 RID: 642
		[Token(Token = "0x4000282")]
		F1,
		/// <summary>The F2 key.</summary>
		// Token: 0x04000283 RID: 643
		[Token(Token = "0x4000283")]
		F2,
		/// <summary>The F3 key.</summary>
		// Token: 0x04000284 RID: 644
		[Token(Token = "0x4000284")]
		F3,
		/// <summary>The F4 key.</summary>
		// Token: 0x04000285 RID: 645
		[Token(Token = "0x4000285")]
		F4,
		/// <summary>The F5 key.</summary>
		// Token: 0x04000286 RID: 646
		[Token(Token = "0x4000286")]
		F5,
		/// <summary>The F6 key.</summary>
		// Token: 0x04000287 RID: 647
		[Token(Token = "0x4000287")]
		F6,
		/// <summary>The F7 key.</summary>
		// Token: 0x04000288 RID: 648
		[Token(Token = "0x4000288")]
		F7,
		/// <summary>The F8 key.</summary>
		// Token: 0x04000289 RID: 649
		[Token(Token = "0x4000289")]
		F8,
		/// <summary>The F9 key.</summary>
		// Token: 0x0400028A RID: 650
		[Token(Token = "0x400028A")]
		F9,
		/// <summary>The F10 key.</summary>
		// Token: 0x0400028B RID: 651
		[Token(Token = "0x400028B")]
		F10,
		/// <summary>The F11 key.</summary>
		// Token: 0x0400028C RID: 652
		[Token(Token = "0x400028C")]
		F11,
		/// <summary>The F12 key.</summary>
		// Token: 0x0400028D RID: 653
		[Token(Token = "0x400028D")]
		F12,
		/// <summary>The F13 key.</summary>
		// Token: 0x0400028E RID: 654
		[Token(Token = "0x400028E")]
		F13,
		/// <summary>The F14 key.</summary>
		// Token: 0x0400028F RID: 655
		[Token(Token = "0x400028F")]
		F14,
		/// <summary>The F15 key.</summary>
		// Token: 0x04000290 RID: 656
		[Token(Token = "0x4000290")]
		F15,
		/// <summary>The F16 key.</summary>
		// Token: 0x04000291 RID: 657
		[Token(Token = "0x4000291")]
		F16,
		/// <summary>The F17 key.</summary>
		// Token: 0x04000292 RID: 658
		[Token(Token = "0x4000292")]
		F17,
		/// <summary>The F18 key.</summary>
		// Token: 0x04000293 RID: 659
		[Token(Token = "0x4000293")]
		F18,
		/// <summary>The F19 key.</summary>
		// Token: 0x04000294 RID: 660
		[Token(Token = "0x4000294")]
		F19,
		/// <summary>The F20 key.</summary>
		// Token: 0x04000295 RID: 661
		[Token(Token = "0x4000295")]
		F20,
		/// <summary>The F21 key.</summary>
		// Token: 0x04000296 RID: 662
		[Token(Token = "0x4000296")]
		F21,
		/// <summary>The F22 key.</summary>
		// Token: 0x04000297 RID: 663
		[Token(Token = "0x4000297")]
		F22,
		/// <summary>The F23 key.</summary>
		// Token: 0x04000298 RID: 664
		[Token(Token = "0x4000298")]
		F23,
		/// <summary>The F24 key.</summary>
		// Token: 0x04000299 RID: 665
		[Token(Token = "0x4000299")]
		F24,
		/// <summary>The Browser Back key (Windows 2000 or later).</summary>
		// Token: 0x0400029A RID: 666
		[Token(Token = "0x400029A")]
		BrowserBack = 166,
		/// <summary>The Browser Forward key (Windows 2000 or later).</summary>
		// Token: 0x0400029B RID: 667
		[Token(Token = "0x400029B")]
		BrowserForward,
		/// <summary>The Browser Refresh key (Windows 2000 or later).</summary>
		// Token: 0x0400029C RID: 668
		[Token(Token = "0x400029C")]
		BrowserRefresh,
		/// <summary>The Browser Stop key (Windows 2000 or later).</summary>
		// Token: 0x0400029D RID: 669
		[Token(Token = "0x400029D")]
		BrowserStop,
		/// <summary>The Browser Search key (Windows 2000 or later).</summary>
		// Token: 0x0400029E RID: 670
		[Token(Token = "0x400029E")]
		BrowserSearch,
		/// <summary>The Browser Favorites key (Windows 2000 or later).</summary>
		// Token: 0x0400029F RID: 671
		[Token(Token = "0x400029F")]
		BrowserFavorites,
		/// <summary>The Browser Home key (Windows 2000 or later).</summary>
		// Token: 0x040002A0 RID: 672
		[Token(Token = "0x40002A0")]
		BrowserHome,
		/// <summary>The Volume Mute key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002A1 RID: 673
		[Token(Token = "0x40002A1")]
		VolumeMute,
		/// <summary>The Volume Down key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002A2 RID: 674
		[Token(Token = "0x40002A2")]
		VolumeDown,
		/// <summary>The Volume Up key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002A3 RID: 675
		[Token(Token = "0x40002A3")]
		VolumeUp,
		/// <summary>The Media Next Track key (Windows 2000 or later).</summary>
		// Token: 0x040002A4 RID: 676
		[Token(Token = "0x40002A4")]
		MediaNext,
		/// <summary>The Media Previous Track key (Windows 2000 or later).</summary>
		// Token: 0x040002A5 RID: 677
		[Token(Token = "0x40002A5")]
		MediaPrevious,
		/// <summary>The Media Stop key (Windows 2000 or later).</summary>
		// Token: 0x040002A6 RID: 678
		[Token(Token = "0x40002A6")]
		MediaStop,
		/// <summary>The Media Play/Pause key (Windows 2000 or later).</summary>
		// Token: 0x040002A7 RID: 679
		[Token(Token = "0x40002A7")]
		MediaPlay,
		/// <summary>The Start Mail key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002A8 RID: 680
		[Token(Token = "0x40002A8")]
		LaunchMail,
		/// <summary>The Select Media key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002A9 RID: 681
		[Token(Token = "0x40002A9")]
		LaunchMediaSelect,
		/// <summary>The Start Application 1 key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002AA RID: 682
		[Token(Token = "0x40002AA")]
		LaunchApp1,
		/// <summary>The Start Application 2 key (Microsoft Natural Keyboard, Windows 2000 or later).</summary>
		// Token: 0x040002AB RID: 683
		[Token(Token = "0x40002AB")]
		LaunchApp2,
		/// <summary>The OEM 1 key (OEM specific).</summary>
		// Token: 0x040002AC RID: 684
		[Token(Token = "0x40002AC")]
		Oem1 = 186,
		/// <summary>The OEM Plus key on any country/region keyboard (Windows 2000 or later).</summary>
		// Token: 0x040002AD RID: 685
		[Token(Token = "0x40002AD")]
		OemPlus,
		/// <summary>The OEM Comma key on any country/region keyboard (Windows 2000 or later).</summary>
		// Token: 0x040002AE RID: 686
		[Token(Token = "0x40002AE")]
		OemComma,
		/// <summary>The OEM Minus key on any country/region keyboard (Windows 2000 or later).</summary>
		// Token: 0x040002AF RID: 687
		[Token(Token = "0x40002AF")]
		OemMinus,
		/// <summary>The OEM Period key on any country/region keyboard (Windows 2000 or later).</summary>
		// Token: 0x040002B0 RID: 688
		[Token(Token = "0x40002B0")]
		OemPeriod,
		/// <summary>The OEM 2 key (OEM specific).</summary>
		// Token: 0x040002B1 RID: 689
		[Token(Token = "0x40002B1")]
		Oem2,
		/// <summary>The OEM 3 key (OEM specific).</summary>
		// Token: 0x040002B2 RID: 690
		[Token(Token = "0x40002B2")]
		Oem3,
		/// <summary>The OEM 4 key (OEM specific).</summary>
		// Token: 0x040002B3 RID: 691
		[Token(Token = "0x40002B3")]
		Oem4 = 219,
		/// <summary>The OEM 5 (OEM specific).</summary>
		// Token: 0x040002B4 RID: 692
		[Token(Token = "0x40002B4")]
		Oem5,
		/// <summary>The OEM 6 key (OEM specific).</summary>
		// Token: 0x040002B5 RID: 693
		[Token(Token = "0x40002B5")]
		Oem6,
		/// <summary>The OEM 7 key (OEM specific).</summary>
		// Token: 0x040002B6 RID: 694
		[Token(Token = "0x40002B6")]
		Oem7,
		/// <summary>The OEM 8 key (OEM specific).</summary>
		// Token: 0x040002B7 RID: 695
		[Token(Token = "0x40002B7")]
		Oem8,
		/// <summary>The OEM 102 key (OEM specific).</summary>
		// Token: 0x040002B8 RID: 696
		[Token(Token = "0x40002B8")]
		Oem102 = 226,
		/// <summary>The IME PROCESS key.</summary>
		// Token: 0x040002B9 RID: 697
		[Token(Token = "0x40002B9")]
		Process = 229,
		/// <summary>The PACKET key (used to pass Unicode characters with keystrokes).</summary>
		// Token: 0x040002BA RID: 698
		[Token(Token = "0x40002BA")]
		Packet = 231,
		/// <summary>The ATTN key.</summary>
		// Token: 0x040002BB RID: 699
		[Token(Token = "0x40002BB")]
		Attention = 246,
		/// <summary>The CRSEL (CURSOR SELECT) key.</summary>
		// Token: 0x040002BC RID: 700
		[Token(Token = "0x40002BC")]
		CrSel,
		/// <summary>The EXSEL (EXTEND SELECTION) key.</summary>
		// Token: 0x040002BD RID: 701
		[Token(Token = "0x40002BD")]
		ExSel,
		/// <summary>The ERASE EOF key.</summary>
		// Token: 0x040002BE RID: 702
		[Token(Token = "0x40002BE")]
		EraseEndOfFile,
		/// <summary>The PLAY key.</summary>
		// Token: 0x040002BF RID: 703
		[Token(Token = "0x40002BF")]
		Play,
		/// <summary>The ZOOM key.</summary>
		// Token: 0x040002C0 RID: 704
		[Token(Token = "0x40002C0")]
		Zoom,
		/// <summary>A constant reserved for future use.</summary>
		// Token: 0x040002C1 RID: 705
		[Token(Token = "0x40002C1")]
		NoName,
		/// <summary>The PA1 key.</summary>
		// Token: 0x040002C2 RID: 706
		[Token(Token = "0x40002C2")]
		Pa1,
		/// <summary>The CLEAR key (OEM specific).</summary>
		// Token: 0x040002C3 RID: 707
		[Token(Token = "0x40002C3")]
		OemClear
	}
}
