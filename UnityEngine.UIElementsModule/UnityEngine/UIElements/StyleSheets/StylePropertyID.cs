using System;
using Cpp2IlInjected;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200009A RID: 154
	[Token(Token = "0x200009A")]
	internal enum StylePropertyID
	{
		// Token: 0x04000170 RID: 368
		[Token(Token = "0x4000170")]
		Unknown = -1,
		// Token: 0x04000171 RID: 369
		[Token(Token = "0x4000171")]
		MarginLeft,
		// Token: 0x04000172 RID: 370
		[Token(Token = "0x4000172")]
		MarginTop,
		// Token: 0x04000173 RID: 371
		[Token(Token = "0x4000173")]
		MarginRight,
		// Token: 0x04000174 RID: 372
		[Token(Token = "0x4000174")]
		MarginBottom,
		// Token: 0x04000175 RID: 373
		[Token(Token = "0x4000175")]
		PaddingLeft,
		// Token: 0x04000176 RID: 374
		[Token(Token = "0x4000176")]
		PaddingTop,
		// Token: 0x04000177 RID: 375
		[Token(Token = "0x4000177")]
		PaddingRight,
		// Token: 0x04000178 RID: 376
		[Token(Token = "0x4000178")]
		PaddingBottom,
		// Token: 0x04000179 RID: 377
		[Token(Token = "0x4000179")]
		Position,
		// Token: 0x0400017A RID: 378
		[Token(Token = "0x400017A")]
		PositionLeft,
		// Token: 0x0400017B RID: 379
		[Token(Token = "0x400017B")]
		PositionTop,
		// Token: 0x0400017C RID: 380
		[Token(Token = "0x400017C")]
		PositionRight,
		// Token: 0x0400017D RID: 381
		[Token(Token = "0x400017D")]
		PositionBottom,
		// Token: 0x0400017E RID: 382
		[Token(Token = "0x400017E")]
		Width,
		// Token: 0x0400017F RID: 383
		[Token(Token = "0x400017F")]
		Height,
		// Token: 0x04000180 RID: 384
		[Token(Token = "0x4000180")]
		MinWidth,
		// Token: 0x04000181 RID: 385
		[Token(Token = "0x4000181")]
		MinHeight,
		// Token: 0x04000182 RID: 386
		[Token(Token = "0x4000182")]
		MaxWidth,
		// Token: 0x04000183 RID: 387
		[Token(Token = "0x4000183")]
		MaxHeight,
		// Token: 0x04000184 RID: 388
		[Token(Token = "0x4000184")]
		FlexBasis,
		// Token: 0x04000185 RID: 389
		[Token(Token = "0x4000185")]
		FlexGrow,
		// Token: 0x04000186 RID: 390
		[Token(Token = "0x4000186")]
		FlexShrink,
		// Token: 0x04000187 RID: 391
		[Token(Token = "0x4000187")]
		BorderLeftColor,
		// Token: 0x04000188 RID: 392
		[Token(Token = "0x4000188")]
		BorderTopColor,
		// Token: 0x04000189 RID: 393
		[Token(Token = "0x4000189")]
		BorderRightColor,
		// Token: 0x0400018A RID: 394
		[Token(Token = "0x400018A")]
		BorderBottomColor,
		// Token: 0x0400018B RID: 395
		[Token(Token = "0x400018B")]
		BorderLeftWidth,
		// Token: 0x0400018C RID: 396
		[Token(Token = "0x400018C")]
		BorderTopWidth,
		// Token: 0x0400018D RID: 397
		[Token(Token = "0x400018D")]
		BorderRightWidth,
		// Token: 0x0400018E RID: 398
		[Token(Token = "0x400018E")]
		BorderBottomWidth,
		// Token: 0x0400018F RID: 399
		[Token(Token = "0x400018F")]
		BorderTopLeftRadius,
		// Token: 0x04000190 RID: 400
		[Token(Token = "0x4000190")]
		BorderTopRightRadius,
		// Token: 0x04000191 RID: 401
		[Token(Token = "0x4000191")]
		BorderBottomRightRadius,
		// Token: 0x04000192 RID: 402
		[Token(Token = "0x4000192")]
		BorderBottomLeftRadius,
		// Token: 0x04000193 RID: 403
		[Token(Token = "0x4000193")]
		FlexDirection,
		// Token: 0x04000194 RID: 404
		[Token(Token = "0x4000194")]
		FlexWrap,
		// Token: 0x04000195 RID: 405
		[Token(Token = "0x4000195")]
		JustifyContent,
		// Token: 0x04000196 RID: 406
		[Token(Token = "0x4000196")]
		AlignContent,
		// Token: 0x04000197 RID: 407
		[Token(Token = "0x4000197")]
		AlignSelf,
		// Token: 0x04000198 RID: 408
		[Token(Token = "0x4000198")]
		AlignItems,
		// Token: 0x04000199 RID: 409
		[Token(Token = "0x4000199")]
		UnityTextAlign,
		// Token: 0x0400019A RID: 410
		[Token(Token = "0x400019A")]
		WhiteSpace,
		// Token: 0x0400019B RID: 411
		[Token(Token = "0x400019B")]
		Font,
		// Token: 0x0400019C RID: 412
		[Token(Token = "0x400019C")]
		FontSize,
		// Token: 0x0400019D RID: 413
		[Token(Token = "0x400019D")]
		FontStyleAndWeight,
		// Token: 0x0400019E RID: 414
		[Token(Token = "0x400019E")]
		BackgroundScaleMode,
		// Token: 0x0400019F RID: 415
		[Token(Token = "0x400019F")]
		Visibility,
		// Token: 0x040001A0 RID: 416
		[Token(Token = "0x40001A0")]
		Overflow,
		// Token: 0x040001A1 RID: 417
		[Token(Token = "0x40001A1")]
		OverflowClipBox,
		// Token: 0x040001A2 RID: 418
		[Token(Token = "0x40001A2")]
		Display,
		// Token: 0x040001A3 RID: 419
		[Token(Token = "0x40001A3")]
		BackgroundImage,
		// Token: 0x040001A4 RID: 420
		[Token(Token = "0x40001A4")]
		Color,
		// Token: 0x040001A5 RID: 421
		[Token(Token = "0x40001A5")]
		BackgroundColor,
		// Token: 0x040001A6 RID: 422
		[Token(Token = "0x40001A6")]
		BackgroundImageTintColor,
		// Token: 0x040001A7 RID: 423
		[Token(Token = "0x40001A7")]
		SliceLeft,
		// Token: 0x040001A8 RID: 424
		[Token(Token = "0x40001A8")]
		SliceTop,
		// Token: 0x040001A9 RID: 425
		[Token(Token = "0x40001A9")]
		SliceRight,
		// Token: 0x040001AA RID: 426
		[Token(Token = "0x40001AA")]
		SliceBottom,
		// Token: 0x040001AB RID: 427
		[Token(Token = "0x40001AB")]
		Opacity,
		// Token: 0x040001AC RID: 428
		[Token(Token = "0x40001AC")]
		BorderColor,
		// Token: 0x040001AD RID: 429
		[Token(Token = "0x40001AD")]
		BorderRadius,
		// Token: 0x040001AE RID: 430
		[Token(Token = "0x40001AE")]
		BorderWidth,
		// Token: 0x040001AF RID: 431
		[Token(Token = "0x40001AF")]
		Flex,
		// Token: 0x040001B0 RID: 432
		[Token(Token = "0x40001B0")]
		Margin,
		// Token: 0x040001B1 RID: 433
		[Token(Token = "0x40001B1")]
		Padding,
		// Token: 0x040001B2 RID: 434
		[Token(Token = "0x40001B2")]
		Cursor,
		// Token: 0x040001B3 RID: 435
		[Token(Token = "0x40001B3")]
		Custom
	}
}
