using System;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x02000082 RID: 130
	[Token(Token = "0x2000082")]
	public enum KeyCode
	{
		// Token: 0x040001AE RID: 430
		[Token(Token = "0x40001AE")]
		None,
		// Token: 0x040001AF RID: 431
		[Token(Token = "0x40001AF")]
		Backspace = 8,
		// Token: 0x040001B0 RID: 432
		[Token(Token = "0x40001B0")]
		Delete = 127,
		// Token: 0x040001B1 RID: 433
		[Token(Token = "0x40001B1")]
		Tab = 9,
		// Token: 0x040001B2 RID: 434
		[Token(Token = "0x40001B2")]
		Clear = 12,
		// Token: 0x040001B3 RID: 435
		[Token(Token = "0x40001B3")]
		Return,
		// Token: 0x040001B4 RID: 436
		[Token(Token = "0x40001B4")]
		Pause = 19,
		// Token: 0x040001B5 RID: 437
		[Token(Token = "0x40001B5")]
		Escape = 27,
		// Token: 0x040001B6 RID: 438
		[Token(Token = "0x40001B6")]
		Space = 32,
		// Token: 0x040001B7 RID: 439
		[Token(Token = "0x40001B7")]
		Keypad0 = 256,
		// Token: 0x040001B8 RID: 440
		[Token(Token = "0x40001B8")]
		Keypad1,
		// Token: 0x040001B9 RID: 441
		[Token(Token = "0x40001B9")]
		Keypad2,
		// Token: 0x040001BA RID: 442
		[Token(Token = "0x40001BA")]
		Keypad3,
		// Token: 0x040001BB RID: 443
		[Token(Token = "0x40001BB")]
		Keypad4,
		// Token: 0x040001BC RID: 444
		[Token(Token = "0x40001BC")]
		Keypad5,
		// Token: 0x040001BD RID: 445
		[Token(Token = "0x40001BD")]
		Keypad6,
		// Token: 0x040001BE RID: 446
		[Token(Token = "0x40001BE")]
		Keypad7,
		// Token: 0x040001BF RID: 447
		[Token(Token = "0x40001BF")]
		Keypad8,
		// Token: 0x040001C0 RID: 448
		[Token(Token = "0x40001C0")]
		Keypad9,
		// Token: 0x040001C1 RID: 449
		[Token(Token = "0x40001C1")]
		KeypadPeriod,
		// Token: 0x040001C2 RID: 450
		[Token(Token = "0x40001C2")]
		KeypadDivide,
		// Token: 0x040001C3 RID: 451
		[Token(Token = "0x40001C3")]
		KeypadMultiply,
		// Token: 0x040001C4 RID: 452
		[Token(Token = "0x40001C4")]
		KeypadMinus,
		// Token: 0x040001C5 RID: 453
		[Token(Token = "0x40001C5")]
		KeypadPlus,
		// Token: 0x040001C6 RID: 454
		[Token(Token = "0x40001C6")]
		KeypadEnter,
		// Token: 0x040001C7 RID: 455
		[Token(Token = "0x40001C7")]
		KeypadEquals,
		// Token: 0x040001C8 RID: 456
		[Token(Token = "0x40001C8")]
		UpArrow,
		// Token: 0x040001C9 RID: 457
		[Token(Token = "0x40001C9")]
		DownArrow,
		// Token: 0x040001CA RID: 458
		[Token(Token = "0x40001CA")]
		RightArrow,
		// Token: 0x040001CB RID: 459
		[Token(Token = "0x40001CB")]
		LeftArrow,
		// Token: 0x040001CC RID: 460
		[Token(Token = "0x40001CC")]
		Insert,
		// Token: 0x040001CD RID: 461
		[Token(Token = "0x40001CD")]
		Home,
		// Token: 0x040001CE RID: 462
		[Token(Token = "0x40001CE")]
		End,
		// Token: 0x040001CF RID: 463
		[Token(Token = "0x40001CF")]
		PageUp,
		// Token: 0x040001D0 RID: 464
		[Token(Token = "0x40001D0")]
		PageDown,
		// Token: 0x040001D1 RID: 465
		[Token(Token = "0x40001D1")]
		F1,
		// Token: 0x040001D2 RID: 466
		[Token(Token = "0x40001D2")]
		F2,
		// Token: 0x040001D3 RID: 467
		[Token(Token = "0x40001D3")]
		F3,
		// Token: 0x040001D4 RID: 468
		[Token(Token = "0x40001D4")]
		F4,
		// Token: 0x040001D5 RID: 469
		[Token(Token = "0x40001D5")]
		F5,
		// Token: 0x040001D6 RID: 470
		[Token(Token = "0x40001D6")]
		F6,
		// Token: 0x040001D7 RID: 471
		[Token(Token = "0x40001D7")]
		F7,
		// Token: 0x040001D8 RID: 472
		[Token(Token = "0x40001D8")]
		F8,
		// Token: 0x040001D9 RID: 473
		[Token(Token = "0x40001D9")]
		F9,
		// Token: 0x040001DA RID: 474
		[Token(Token = "0x40001DA")]
		F10,
		// Token: 0x040001DB RID: 475
		[Token(Token = "0x40001DB")]
		F11,
		// Token: 0x040001DC RID: 476
		[Token(Token = "0x40001DC")]
		F12,
		// Token: 0x040001DD RID: 477
		[Token(Token = "0x40001DD")]
		F13,
		// Token: 0x040001DE RID: 478
		[Token(Token = "0x40001DE")]
		F14,
		// Token: 0x040001DF RID: 479
		[Token(Token = "0x40001DF")]
		F15,
		// Token: 0x040001E0 RID: 480
		[Token(Token = "0x40001E0")]
		Alpha0 = 48,
		// Token: 0x040001E1 RID: 481
		[Token(Token = "0x40001E1")]
		Alpha1,
		// Token: 0x040001E2 RID: 482
		[Token(Token = "0x40001E2")]
		Alpha2,
		// Token: 0x040001E3 RID: 483
		[Token(Token = "0x40001E3")]
		Alpha3,
		// Token: 0x040001E4 RID: 484
		[Token(Token = "0x40001E4")]
		Alpha4,
		// Token: 0x040001E5 RID: 485
		[Token(Token = "0x40001E5")]
		Alpha5,
		// Token: 0x040001E6 RID: 486
		[Token(Token = "0x40001E6")]
		Alpha6,
		// Token: 0x040001E7 RID: 487
		[Token(Token = "0x40001E7")]
		Alpha7,
		// Token: 0x040001E8 RID: 488
		[Token(Token = "0x40001E8")]
		Alpha8,
		// Token: 0x040001E9 RID: 489
		[Token(Token = "0x40001E9")]
		Alpha9,
		// Token: 0x040001EA RID: 490
		[Token(Token = "0x40001EA")]
		Exclaim = 33,
		// Token: 0x040001EB RID: 491
		[Token(Token = "0x40001EB")]
		DoubleQuote,
		// Token: 0x040001EC RID: 492
		[Token(Token = "0x40001EC")]
		Hash,
		// Token: 0x040001ED RID: 493
		[Token(Token = "0x40001ED")]
		Dollar,
		// Token: 0x040001EE RID: 494
		[Token(Token = "0x40001EE")]
		Percent,
		// Token: 0x040001EF RID: 495
		[Token(Token = "0x40001EF")]
		Ampersand,
		// Token: 0x040001F0 RID: 496
		[Token(Token = "0x40001F0")]
		Quote,
		// Token: 0x040001F1 RID: 497
		[Token(Token = "0x40001F1")]
		LeftParen,
		// Token: 0x040001F2 RID: 498
		[Token(Token = "0x40001F2")]
		RightParen,
		// Token: 0x040001F3 RID: 499
		[Token(Token = "0x40001F3")]
		Asterisk,
		// Token: 0x040001F4 RID: 500
		[Token(Token = "0x40001F4")]
		Plus,
		// Token: 0x040001F5 RID: 501
		[Token(Token = "0x40001F5")]
		Comma,
		// Token: 0x040001F6 RID: 502
		[Token(Token = "0x40001F6")]
		Minus,
		// Token: 0x040001F7 RID: 503
		[Token(Token = "0x40001F7")]
		Period,
		// Token: 0x040001F8 RID: 504
		[Token(Token = "0x40001F8")]
		Slash,
		// Token: 0x040001F9 RID: 505
		[Token(Token = "0x40001F9")]
		Colon = 58,
		// Token: 0x040001FA RID: 506
		[Token(Token = "0x40001FA")]
		Semicolon,
		// Token: 0x040001FB RID: 507
		[Token(Token = "0x40001FB")]
		Less,
		// Token: 0x040001FC RID: 508
		[Token(Token = "0x40001FC")]
		Equals,
		// Token: 0x040001FD RID: 509
		[Token(Token = "0x40001FD")]
		Greater,
		// Token: 0x040001FE RID: 510
		[Token(Token = "0x40001FE")]
		Question,
		// Token: 0x040001FF RID: 511
		[Token(Token = "0x40001FF")]
		At,
		// Token: 0x04000200 RID: 512
		[Token(Token = "0x4000200")]
		LeftBracket = 91,
		// Token: 0x04000201 RID: 513
		[Token(Token = "0x4000201")]
		Backslash,
		// Token: 0x04000202 RID: 514
		[Token(Token = "0x4000202")]
		RightBracket,
		// Token: 0x04000203 RID: 515
		[Token(Token = "0x4000203")]
		Caret,
		// Token: 0x04000204 RID: 516
		[Token(Token = "0x4000204")]
		Underscore,
		// Token: 0x04000205 RID: 517
		[Token(Token = "0x4000205")]
		BackQuote,
		// Token: 0x04000206 RID: 518
		[Token(Token = "0x4000206")]
		A,
		// Token: 0x04000207 RID: 519
		[Token(Token = "0x4000207")]
		B,
		// Token: 0x04000208 RID: 520
		[Token(Token = "0x4000208")]
		C,
		// Token: 0x04000209 RID: 521
		[Token(Token = "0x4000209")]
		D,
		// Token: 0x0400020A RID: 522
		[Token(Token = "0x400020A")]
		E,
		// Token: 0x0400020B RID: 523
		[Token(Token = "0x400020B")]
		F,
		// Token: 0x0400020C RID: 524
		[Token(Token = "0x400020C")]
		G,
		// Token: 0x0400020D RID: 525
		[Token(Token = "0x400020D")]
		H,
		// Token: 0x0400020E RID: 526
		[Token(Token = "0x400020E")]
		I,
		// Token: 0x0400020F RID: 527
		[Token(Token = "0x400020F")]
		J,
		// Token: 0x04000210 RID: 528
		[Token(Token = "0x4000210")]
		K,
		// Token: 0x04000211 RID: 529
		[Token(Token = "0x4000211")]
		L,
		// Token: 0x04000212 RID: 530
		[Token(Token = "0x4000212")]
		M,
		// Token: 0x04000213 RID: 531
		[Token(Token = "0x4000213")]
		N,
		// Token: 0x04000214 RID: 532
		[Token(Token = "0x4000214")]
		O,
		// Token: 0x04000215 RID: 533
		[Token(Token = "0x4000215")]
		P,
		// Token: 0x04000216 RID: 534
		[Token(Token = "0x4000216")]
		Q,
		// Token: 0x04000217 RID: 535
		[Token(Token = "0x4000217")]
		R,
		// Token: 0x04000218 RID: 536
		[Token(Token = "0x4000218")]
		S,
		// Token: 0x04000219 RID: 537
		[Token(Token = "0x4000219")]
		T,
		// Token: 0x0400021A RID: 538
		[Token(Token = "0x400021A")]
		U,
		// Token: 0x0400021B RID: 539
		[Token(Token = "0x400021B")]
		V,
		// Token: 0x0400021C RID: 540
		[Token(Token = "0x400021C")]
		W,
		// Token: 0x0400021D RID: 541
		[Token(Token = "0x400021D")]
		X,
		// Token: 0x0400021E RID: 542
		[Token(Token = "0x400021E")]
		Y,
		// Token: 0x0400021F RID: 543
		[Token(Token = "0x400021F")]
		Z,
		// Token: 0x04000220 RID: 544
		[Token(Token = "0x4000220")]
		LeftCurlyBracket,
		// Token: 0x04000221 RID: 545
		[Token(Token = "0x4000221")]
		Pipe,
		// Token: 0x04000222 RID: 546
		[Token(Token = "0x4000222")]
		RightCurlyBracket,
		// Token: 0x04000223 RID: 547
		[Token(Token = "0x4000223")]
		Tilde,
		// Token: 0x04000224 RID: 548
		[Token(Token = "0x4000224")]
		Numlock = 300,
		// Token: 0x04000225 RID: 549
		[Token(Token = "0x4000225")]
		CapsLock,
		// Token: 0x04000226 RID: 550
		[Token(Token = "0x4000226")]
		ScrollLock,
		// Token: 0x04000227 RID: 551
		[Token(Token = "0x4000227")]
		RightShift,
		// Token: 0x04000228 RID: 552
		[Token(Token = "0x4000228")]
		LeftShift,
		// Token: 0x04000229 RID: 553
		[Token(Token = "0x4000229")]
		RightControl,
		// Token: 0x0400022A RID: 554
		[Token(Token = "0x400022A")]
		LeftControl,
		// Token: 0x0400022B RID: 555
		[Token(Token = "0x400022B")]
		RightAlt,
		// Token: 0x0400022C RID: 556
		[Token(Token = "0x400022C")]
		LeftAlt,
		// Token: 0x0400022D RID: 557
		[Token(Token = "0x400022D")]
		LeftCommand = 310,
		// Token: 0x0400022E RID: 558
		[Token(Token = "0x400022E")]
		LeftApple = 310,
		// Token: 0x0400022F RID: 559
		[Token(Token = "0x400022F")]
		LeftWindows,
		// Token: 0x04000230 RID: 560
		[Token(Token = "0x4000230")]
		RightCommand = 309,
		// Token: 0x04000231 RID: 561
		[Token(Token = "0x4000231")]
		RightApple = 309,
		// Token: 0x04000232 RID: 562
		[Token(Token = "0x4000232")]
		RightWindows = 312,
		// Token: 0x04000233 RID: 563
		[Token(Token = "0x4000233")]
		AltGr,
		// Token: 0x04000234 RID: 564
		[Token(Token = "0x4000234")]
		Help = 315,
		// Token: 0x04000235 RID: 565
		[Token(Token = "0x4000235")]
		Print,
		// Token: 0x04000236 RID: 566
		[Token(Token = "0x4000236")]
		SysReq,
		// Token: 0x04000237 RID: 567
		[Token(Token = "0x4000237")]
		Break,
		// Token: 0x04000238 RID: 568
		[Token(Token = "0x4000238")]
		Menu,
		// Token: 0x04000239 RID: 569
		[Token(Token = "0x4000239")]
		Mouse0 = 323,
		// Token: 0x0400023A RID: 570
		[Token(Token = "0x400023A")]
		Mouse1,
		// Token: 0x0400023B RID: 571
		[Token(Token = "0x400023B")]
		Mouse2,
		// Token: 0x0400023C RID: 572
		[Token(Token = "0x400023C")]
		Mouse3,
		// Token: 0x0400023D RID: 573
		[Token(Token = "0x400023D")]
		Mouse4,
		// Token: 0x0400023E RID: 574
		[Token(Token = "0x400023E")]
		Mouse5,
		// Token: 0x0400023F RID: 575
		[Token(Token = "0x400023F")]
		Mouse6,
		// Token: 0x04000240 RID: 576
		[Token(Token = "0x4000240")]
		JoystickButton0,
		// Token: 0x04000241 RID: 577
		[Token(Token = "0x4000241")]
		JoystickButton1,
		// Token: 0x04000242 RID: 578
		[Token(Token = "0x4000242")]
		JoystickButton2,
		// Token: 0x04000243 RID: 579
		[Token(Token = "0x4000243")]
		JoystickButton3,
		// Token: 0x04000244 RID: 580
		[Token(Token = "0x4000244")]
		JoystickButton4,
		// Token: 0x04000245 RID: 581
		[Token(Token = "0x4000245")]
		JoystickButton5,
		// Token: 0x04000246 RID: 582
		[Token(Token = "0x4000246")]
		JoystickButton6,
		// Token: 0x04000247 RID: 583
		[Token(Token = "0x4000247")]
		JoystickButton7,
		// Token: 0x04000248 RID: 584
		[Token(Token = "0x4000248")]
		JoystickButton8,
		// Token: 0x04000249 RID: 585
		[Token(Token = "0x4000249")]
		JoystickButton9,
		// Token: 0x0400024A RID: 586
		[Token(Token = "0x400024A")]
		JoystickButton10,
		// Token: 0x0400024B RID: 587
		[Token(Token = "0x400024B")]
		JoystickButton11,
		// Token: 0x0400024C RID: 588
		[Token(Token = "0x400024C")]
		JoystickButton12,
		// Token: 0x0400024D RID: 589
		[Token(Token = "0x400024D")]
		JoystickButton13,
		// Token: 0x0400024E RID: 590
		[Token(Token = "0x400024E")]
		JoystickButton14,
		// Token: 0x0400024F RID: 591
		[Token(Token = "0x400024F")]
		JoystickButton15,
		// Token: 0x04000250 RID: 592
		[Token(Token = "0x4000250")]
		JoystickButton16,
		// Token: 0x04000251 RID: 593
		[Token(Token = "0x4000251")]
		JoystickButton17,
		// Token: 0x04000252 RID: 594
		[Token(Token = "0x4000252")]
		JoystickButton18,
		// Token: 0x04000253 RID: 595
		[Token(Token = "0x4000253")]
		JoystickButton19,
		// Token: 0x04000254 RID: 596
		[Token(Token = "0x4000254")]
		Joystick1Button0,
		// Token: 0x04000255 RID: 597
		[Token(Token = "0x4000255")]
		Joystick1Button1,
		// Token: 0x04000256 RID: 598
		[Token(Token = "0x4000256")]
		Joystick1Button2,
		// Token: 0x04000257 RID: 599
		[Token(Token = "0x4000257")]
		Joystick1Button3,
		// Token: 0x04000258 RID: 600
		[Token(Token = "0x4000258")]
		Joystick1Button4,
		// Token: 0x04000259 RID: 601
		[Token(Token = "0x4000259")]
		Joystick1Button5,
		// Token: 0x0400025A RID: 602
		[Token(Token = "0x400025A")]
		Joystick1Button6,
		// Token: 0x0400025B RID: 603
		[Token(Token = "0x400025B")]
		Joystick1Button7,
		// Token: 0x0400025C RID: 604
		[Token(Token = "0x400025C")]
		Joystick1Button8,
		// Token: 0x0400025D RID: 605
		[Token(Token = "0x400025D")]
		Joystick1Button9,
		// Token: 0x0400025E RID: 606
		[Token(Token = "0x400025E")]
		Joystick1Button10,
		// Token: 0x0400025F RID: 607
		[Token(Token = "0x400025F")]
		Joystick1Button11,
		// Token: 0x04000260 RID: 608
		[Token(Token = "0x4000260")]
		Joystick1Button12,
		// Token: 0x04000261 RID: 609
		[Token(Token = "0x4000261")]
		Joystick1Button13,
		// Token: 0x04000262 RID: 610
		[Token(Token = "0x4000262")]
		Joystick1Button14,
		// Token: 0x04000263 RID: 611
		[Token(Token = "0x4000263")]
		Joystick1Button15,
		// Token: 0x04000264 RID: 612
		[Token(Token = "0x4000264")]
		Joystick1Button16,
		// Token: 0x04000265 RID: 613
		[Token(Token = "0x4000265")]
		Joystick1Button17,
		// Token: 0x04000266 RID: 614
		[Token(Token = "0x4000266")]
		Joystick1Button18,
		// Token: 0x04000267 RID: 615
		[Token(Token = "0x4000267")]
		Joystick1Button19,
		// Token: 0x04000268 RID: 616
		[Token(Token = "0x4000268")]
		Joystick2Button0,
		// Token: 0x04000269 RID: 617
		[Token(Token = "0x4000269")]
		Joystick2Button1,
		// Token: 0x0400026A RID: 618
		[Token(Token = "0x400026A")]
		Joystick2Button2,
		// Token: 0x0400026B RID: 619
		[Token(Token = "0x400026B")]
		Joystick2Button3,
		// Token: 0x0400026C RID: 620
		[Token(Token = "0x400026C")]
		Joystick2Button4,
		// Token: 0x0400026D RID: 621
		[Token(Token = "0x400026D")]
		Joystick2Button5,
		// Token: 0x0400026E RID: 622
		[Token(Token = "0x400026E")]
		Joystick2Button6,
		// Token: 0x0400026F RID: 623
		[Token(Token = "0x400026F")]
		Joystick2Button7,
		// Token: 0x04000270 RID: 624
		[Token(Token = "0x4000270")]
		Joystick2Button8,
		// Token: 0x04000271 RID: 625
		[Token(Token = "0x4000271")]
		Joystick2Button9,
		// Token: 0x04000272 RID: 626
		[Token(Token = "0x4000272")]
		Joystick2Button10,
		// Token: 0x04000273 RID: 627
		[Token(Token = "0x4000273")]
		Joystick2Button11,
		// Token: 0x04000274 RID: 628
		[Token(Token = "0x4000274")]
		Joystick2Button12,
		// Token: 0x04000275 RID: 629
		[Token(Token = "0x4000275")]
		Joystick2Button13,
		// Token: 0x04000276 RID: 630
		[Token(Token = "0x4000276")]
		Joystick2Button14,
		// Token: 0x04000277 RID: 631
		[Token(Token = "0x4000277")]
		Joystick2Button15,
		// Token: 0x04000278 RID: 632
		[Token(Token = "0x4000278")]
		Joystick2Button16,
		// Token: 0x04000279 RID: 633
		[Token(Token = "0x4000279")]
		Joystick2Button17,
		// Token: 0x0400027A RID: 634
		[Token(Token = "0x400027A")]
		Joystick2Button18,
		// Token: 0x0400027B RID: 635
		[Token(Token = "0x400027B")]
		Joystick2Button19,
		// Token: 0x0400027C RID: 636
		[Token(Token = "0x400027C")]
		Joystick3Button0,
		// Token: 0x0400027D RID: 637
		[Token(Token = "0x400027D")]
		Joystick3Button1,
		// Token: 0x0400027E RID: 638
		[Token(Token = "0x400027E")]
		Joystick3Button2,
		// Token: 0x0400027F RID: 639
		[Token(Token = "0x400027F")]
		Joystick3Button3,
		// Token: 0x04000280 RID: 640
		[Token(Token = "0x4000280")]
		Joystick3Button4,
		// Token: 0x04000281 RID: 641
		[Token(Token = "0x4000281")]
		Joystick3Button5,
		// Token: 0x04000282 RID: 642
		[Token(Token = "0x4000282")]
		Joystick3Button6,
		// Token: 0x04000283 RID: 643
		[Token(Token = "0x4000283")]
		Joystick3Button7,
		// Token: 0x04000284 RID: 644
		[Token(Token = "0x4000284")]
		Joystick3Button8,
		// Token: 0x04000285 RID: 645
		[Token(Token = "0x4000285")]
		Joystick3Button9,
		// Token: 0x04000286 RID: 646
		[Token(Token = "0x4000286")]
		Joystick3Button10,
		// Token: 0x04000287 RID: 647
		[Token(Token = "0x4000287")]
		Joystick3Button11,
		// Token: 0x04000288 RID: 648
		[Token(Token = "0x4000288")]
		Joystick3Button12,
		// Token: 0x04000289 RID: 649
		[Token(Token = "0x4000289")]
		Joystick3Button13,
		// Token: 0x0400028A RID: 650
		[Token(Token = "0x400028A")]
		Joystick3Button14,
		// Token: 0x0400028B RID: 651
		[Token(Token = "0x400028B")]
		Joystick3Button15,
		// Token: 0x0400028C RID: 652
		[Token(Token = "0x400028C")]
		Joystick3Button16,
		// Token: 0x0400028D RID: 653
		[Token(Token = "0x400028D")]
		Joystick3Button17,
		// Token: 0x0400028E RID: 654
		[Token(Token = "0x400028E")]
		Joystick3Button18,
		// Token: 0x0400028F RID: 655
		[Token(Token = "0x400028F")]
		Joystick3Button19,
		// Token: 0x04000290 RID: 656
		[Token(Token = "0x4000290")]
		Joystick4Button0,
		// Token: 0x04000291 RID: 657
		[Token(Token = "0x4000291")]
		Joystick4Button1,
		// Token: 0x04000292 RID: 658
		[Token(Token = "0x4000292")]
		Joystick4Button2,
		// Token: 0x04000293 RID: 659
		[Token(Token = "0x4000293")]
		Joystick4Button3,
		// Token: 0x04000294 RID: 660
		[Token(Token = "0x4000294")]
		Joystick4Button4,
		// Token: 0x04000295 RID: 661
		[Token(Token = "0x4000295")]
		Joystick4Button5,
		// Token: 0x04000296 RID: 662
		[Token(Token = "0x4000296")]
		Joystick4Button6,
		// Token: 0x04000297 RID: 663
		[Token(Token = "0x4000297")]
		Joystick4Button7,
		// Token: 0x04000298 RID: 664
		[Token(Token = "0x4000298")]
		Joystick4Button8,
		// Token: 0x04000299 RID: 665
		[Token(Token = "0x4000299")]
		Joystick4Button9,
		// Token: 0x0400029A RID: 666
		[Token(Token = "0x400029A")]
		Joystick4Button10,
		// Token: 0x0400029B RID: 667
		[Token(Token = "0x400029B")]
		Joystick4Button11,
		// Token: 0x0400029C RID: 668
		[Token(Token = "0x400029C")]
		Joystick4Button12,
		// Token: 0x0400029D RID: 669
		[Token(Token = "0x400029D")]
		Joystick4Button13,
		// Token: 0x0400029E RID: 670
		[Token(Token = "0x400029E")]
		Joystick4Button14,
		// Token: 0x0400029F RID: 671
		[Token(Token = "0x400029F")]
		Joystick4Button15,
		// Token: 0x040002A0 RID: 672
		[Token(Token = "0x40002A0")]
		Joystick4Button16,
		// Token: 0x040002A1 RID: 673
		[Token(Token = "0x40002A1")]
		Joystick4Button17,
		// Token: 0x040002A2 RID: 674
		[Token(Token = "0x40002A2")]
		Joystick4Button18,
		// Token: 0x040002A3 RID: 675
		[Token(Token = "0x40002A3")]
		Joystick4Button19,
		// Token: 0x040002A4 RID: 676
		[Token(Token = "0x40002A4")]
		Joystick5Button0,
		// Token: 0x040002A5 RID: 677
		[Token(Token = "0x40002A5")]
		Joystick5Button1,
		// Token: 0x040002A6 RID: 678
		[Token(Token = "0x40002A6")]
		Joystick5Button2,
		// Token: 0x040002A7 RID: 679
		[Token(Token = "0x40002A7")]
		Joystick5Button3,
		// Token: 0x040002A8 RID: 680
		[Token(Token = "0x40002A8")]
		Joystick5Button4,
		// Token: 0x040002A9 RID: 681
		[Token(Token = "0x40002A9")]
		Joystick5Button5,
		// Token: 0x040002AA RID: 682
		[Token(Token = "0x40002AA")]
		Joystick5Button6,
		// Token: 0x040002AB RID: 683
		[Token(Token = "0x40002AB")]
		Joystick5Button7,
		// Token: 0x040002AC RID: 684
		[Token(Token = "0x40002AC")]
		Joystick5Button8,
		// Token: 0x040002AD RID: 685
		[Token(Token = "0x40002AD")]
		Joystick5Button9,
		// Token: 0x040002AE RID: 686
		[Token(Token = "0x40002AE")]
		Joystick5Button10,
		// Token: 0x040002AF RID: 687
		[Token(Token = "0x40002AF")]
		Joystick5Button11,
		// Token: 0x040002B0 RID: 688
		[Token(Token = "0x40002B0")]
		Joystick5Button12,
		// Token: 0x040002B1 RID: 689
		[Token(Token = "0x40002B1")]
		Joystick5Button13,
		// Token: 0x040002B2 RID: 690
		[Token(Token = "0x40002B2")]
		Joystick5Button14,
		// Token: 0x040002B3 RID: 691
		[Token(Token = "0x40002B3")]
		Joystick5Button15,
		// Token: 0x040002B4 RID: 692
		[Token(Token = "0x40002B4")]
		Joystick5Button16,
		// Token: 0x040002B5 RID: 693
		[Token(Token = "0x40002B5")]
		Joystick5Button17,
		// Token: 0x040002B6 RID: 694
		[Token(Token = "0x40002B6")]
		Joystick5Button18,
		// Token: 0x040002B7 RID: 695
		[Token(Token = "0x40002B7")]
		Joystick5Button19,
		// Token: 0x040002B8 RID: 696
		[Token(Token = "0x40002B8")]
		Joystick6Button0,
		// Token: 0x040002B9 RID: 697
		[Token(Token = "0x40002B9")]
		Joystick6Button1,
		// Token: 0x040002BA RID: 698
		[Token(Token = "0x40002BA")]
		Joystick6Button2,
		// Token: 0x040002BB RID: 699
		[Token(Token = "0x40002BB")]
		Joystick6Button3,
		// Token: 0x040002BC RID: 700
		[Token(Token = "0x40002BC")]
		Joystick6Button4,
		// Token: 0x040002BD RID: 701
		[Token(Token = "0x40002BD")]
		Joystick6Button5,
		// Token: 0x040002BE RID: 702
		[Token(Token = "0x40002BE")]
		Joystick6Button6,
		// Token: 0x040002BF RID: 703
		[Token(Token = "0x40002BF")]
		Joystick6Button7,
		// Token: 0x040002C0 RID: 704
		[Token(Token = "0x40002C0")]
		Joystick6Button8,
		// Token: 0x040002C1 RID: 705
		[Token(Token = "0x40002C1")]
		Joystick6Button9,
		// Token: 0x040002C2 RID: 706
		[Token(Token = "0x40002C2")]
		Joystick6Button10,
		// Token: 0x040002C3 RID: 707
		[Token(Token = "0x40002C3")]
		Joystick6Button11,
		// Token: 0x040002C4 RID: 708
		[Token(Token = "0x40002C4")]
		Joystick6Button12,
		// Token: 0x040002C5 RID: 709
		[Token(Token = "0x40002C5")]
		Joystick6Button13,
		// Token: 0x040002C6 RID: 710
		[Token(Token = "0x40002C6")]
		Joystick6Button14,
		// Token: 0x040002C7 RID: 711
		[Token(Token = "0x40002C7")]
		Joystick6Button15,
		// Token: 0x040002C8 RID: 712
		[Token(Token = "0x40002C8")]
		Joystick6Button16,
		// Token: 0x040002C9 RID: 713
		[Token(Token = "0x40002C9")]
		Joystick6Button17,
		// Token: 0x040002CA RID: 714
		[Token(Token = "0x40002CA")]
		Joystick6Button18,
		// Token: 0x040002CB RID: 715
		[Token(Token = "0x40002CB")]
		Joystick6Button19,
		// Token: 0x040002CC RID: 716
		[Token(Token = "0x40002CC")]
		Joystick7Button0,
		// Token: 0x040002CD RID: 717
		[Token(Token = "0x40002CD")]
		Joystick7Button1,
		// Token: 0x040002CE RID: 718
		[Token(Token = "0x40002CE")]
		Joystick7Button2,
		// Token: 0x040002CF RID: 719
		[Token(Token = "0x40002CF")]
		Joystick7Button3,
		// Token: 0x040002D0 RID: 720
		[Token(Token = "0x40002D0")]
		Joystick7Button4,
		// Token: 0x040002D1 RID: 721
		[Token(Token = "0x40002D1")]
		Joystick7Button5,
		// Token: 0x040002D2 RID: 722
		[Token(Token = "0x40002D2")]
		Joystick7Button6,
		// Token: 0x040002D3 RID: 723
		[Token(Token = "0x40002D3")]
		Joystick7Button7,
		// Token: 0x040002D4 RID: 724
		[Token(Token = "0x40002D4")]
		Joystick7Button8,
		// Token: 0x040002D5 RID: 725
		[Token(Token = "0x40002D5")]
		Joystick7Button9,
		// Token: 0x040002D6 RID: 726
		[Token(Token = "0x40002D6")]
		Joystick7Button10,
		// Token: 0x040002D7 RID: 727
		[Token(Token = "0x40002D7")]
		Joystick7Button11,
		// Token: 0x040002D8 RID: 728
		[Token(Token = "0x40002D8")]
		Joystick7Button12,
		// Token: 0x040002D9 RID: 729
		[Token(Token = "0x40002D9")]
		Joystick7Button13,
		// Token: 0x040002DA RID: 730
		[Token(Token = "0x40002DA")]
		Joystick7Button14,
		// Token: 0x040002DB RID: 731
		[Token(Token = "0x40002DB")]
		Joystick7Button15,
		// Token: 0x040002DC RID: 732
		[Token(Token = "0x40002DC")]
		Joystick7Button16,
		// Token: 0x040002DD RID: 733
		[Token(Token = "0x40002DD")]
		Joystick7Button17,
		// Token: 0x040002DE RID: 734
		[Token(Token = "0x40002DE")]
		Joystick7Button18,
		// Token: 0x040002DF RID: 735
		[Token(Token = "0x40002DF")]
		Joystick7Button19,
		// Token: 0x040002E0 RID: 736
		[Token(Token = "0x40002E0")]
		Joystick8Button0,
		// Token: 0x040002E1 RID: 737
		[Token(Token = "0x40002E1")]
		Joystick8Button1,
		// Token: 0x040002E2 RID: 738
		[Token(Token = "0x40002E2")]
		Joystick8Button2,
		// Token: 0x040002E3 RID: 739
		[Token(Token = "0x40002E3")]
		Joystick8Button3,
		// Token: 0x040002E4 RID: 740
		[Token(Token = "0x40002E4")]
		Joystick8Button4,
		// Token: 0x040002E5 RID: 741
		[Token(Token = "0x40002E5")]
		Joystick8Button5,
		// Token: 0x040002E6 RID: 742
		[Token(Token = "0x40002E6")]
		Joystick8Button6,
		// Token: 0x040002E7 RID: 743
		[Token(Token = "0x40002E7")]
		Joystick8Button7,
		// Token: 0x040002E8 RID: 744
		[Token(Token = "0x40002E8")]
		Joystick8Button8,
		// Token: 0x040002E9 RID: 745
		[Token(Token = "0x40002E9")]
		Joystick8Button9,
		// Token: 0x040002EA RID: 746
		[Token(Token = "0x40002EA")]
		Joystick8Button10,
		// Token: 0x040002EB RID: 747
		[Token(Token = "0x40002EB")]
		Joystick8Button11,
		// Token: 0x040002EC RID: 748
		[Token(Token = "0x40002EC")]
		Joystick8Button12,
		// Token: 0x040002ED RID: 749
		[Token(Token = "0x40002ED")]
		Joystick8Button13,
		// Token: 0x040002EE RID: 750
		[Token(Token = "0x40002EE")]
		Joystick8Button14,
		// Token: 0x040002EF RID: 751
		[Token(Token = "0x40002EF")]
		Joystick8Button15,
		// Token: 0x040002F0 RID: 752
		[Token(Token = "0x40002F0")]
		Joystick8Button16,
		// Token: 0x040002F1 RID: 753
		[Token(Token = "0x40002F1")]
		Joystick8Button17,
		// Token: 0x040002F2 RID: 754
		[Token(Token = "0x40002F2")]
		Joystick8Button18,
		// Token: 0x040002F3 RID: 755
		[Token(Token = "0x40002F3")]
		Joystick8Button19
	}
}
