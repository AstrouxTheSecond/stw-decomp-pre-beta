using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200009C RID: 156
	[Token(Token = "0x200006C")]
	public struct WordWrapState
	{
		// Token: 0x04000551 RID: 1361
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40004BC")]
		public int previous_WordBreak;

		// Token: 0x04000552 RID: 1362
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40004BD")]
		public int total_CharacterCount;

		// Token: 0x04000553 RID: 1363
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004BE")]
		public int visible_CharacterCount;

		// Token: 0x04000554 RID: 1364
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004BF")]
		public int visible_SpriteCount;

		// Token: 0x04000555 RID: 1365
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004C0")]
		public int visible_LinkCount;

		// Token: 0x04000556 RID: 1366
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40004C1")]
		public int firstCharacterIndex;

		// Token: 0x04000557 RID: 1367
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40004C2")]
		public int firstVisibleCharacterIndex;

		// Token: 0x04000558 RID: 1368
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40004C3")]
		public int lastCharacterIndex;

		// Token: 0x04000559 RID: 1369
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40004C4")]
		public int lastVisibleCharIndex;

		// Token: 0x0400055A RID: 1370
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40004C5")]
		public int lineNumber;

		// Token: 0x0400055B RID: 1371
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40004C6")]
		public float maxCapHeight;

		// Token: 0x0400055C RID: 1372
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40004C7")]
		public float maxAscender;

		// Token: 0x0400055D RID: 1373
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40004C8")]
		public float maxDescender;

		// Token: 0x0400055E RID: 1374
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40004C9")]
		public float startOfLineAscender;

		// Token: 0x0400055F RID: 1375
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40004CA")]
		public float maxLineAscender;

		// Token: 0x04000560 RID: 1376
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40004CB")]
		public float maxLineDescender;

		// Token: 0x04000561 RID: 1377
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40004CC")]
		public float pageAscender;

		// Token: 0x04000562 RID: 1378
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40004CD")]
		public HorizontalAlignmentOptions horizontalAlignment;

		// Token: 0x04000563 RID: 1379
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40004CE")]
		public float marginLeft;

		// Token: 0x04000564 RID: 1380
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40004CF")]
		public float marginRight;

		// Token: 0x04000565 RID: 1381
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40004D0")]
		public float xAdvance;

		// Token: 0x04000566 RID: 1382
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40004D1")]
		public float preferredWidth;

		// Token: 0x04000567 RID: 1383
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40004D2")]
		public float preferredHeight;

		// Token: 0x04000568 RID: 1384
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x40004D3")]
		public float previousLineScale;

		// Token: 0x04000569 RID: 1385
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40004D4")]
		public int wordCount;

		// Token: 0x0400056A RID: 1386
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40004D5")]
		public FontStyles fontStyle;

		// Token: 0x0400056B RID: 1387
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40004D6")]
		public int italicAngle;

		// Token: 0x0400056C RID: 1388
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40004D7")]
		public float fontScaleMultiplier;

		// Token: 0x0400056D RID: 1389
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40004D8")]
		public float currentFontSize;

		// Token: 0x0400056E RID: 1390
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40004D9")]
		public float baselineOffset;

		// Token: 0x0400056F RID: 1391
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40004DA")]
		public float lineOffset;

		// Token: 0x04000570 RID: 1392
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40004DB")]
		public bool isDrivenLineSpacing;

		// Token: 0x04000571 RID: 1393
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40004DC")]
		public float glyphHorizontalAdvanceAdjustment;

		// Token: 0x04000572 RID: 1394
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40004DD")]
		public float cSpace;

		// Token: 0x04000573 RID: 1395
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x40004DE")]
		public float mSpace;

		// Token: 0x04000574 RID: 1396
		[FieldOffset(Offset = "0x8C")]
		[Token(Token = "0x40004DF")]
		public TMP_TextInfo textInfo;

		// Token: 0x04000575 RID: 1397
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40004E0")]
		public TMP_LineInfo lineInfo;

		// Token: 0x04000576 RID: 1398
		[FieldOffset(Offset = "0xEC")]
		[Token(Token = "0x40004E1")]
		public Color32 vertexColor;

		// Token: 0x04000577 RID: 1399
		[FieldOffset(Offset = "0xF0")]
		[Token(Token = "0x40004E2")]
		public Color32 underlineColor;

		// Token: 0x04000578 RID: 1400
		[FieldOffset(Offset = "0xF4")]
		[Token(Token = "0x40004E3")]
		public Color32 strikethroughColor;

		// Token: 0x04000579 RID: 1401
		[FieldOffset(Offset = "0xF8")]
		[Token(Token = "0x40004E4")]
		public Color32 highlightColor;

		// Token: 0x0400057A RID: 1402
		[FieldOffset(Offset = "0xFC")]
		[Token(Token = "0x40004E5")]
		public TMP_FontStyleStack basicStyleStack;

		// Token: 0x0400057B RID: 1403
		[FieldOffset(Offset = "0x108")]
		[Token(Token = "0x40004E6")]
		public TMP_TextProcessingStack<int> italicAngleStack;

		// Token: 0x0400057C RID: 1404
		[FieldOffset(Offset = "0x120")]
		[Token(Token = "0x40004E7")]
		public TMP_TextProcessingStack<Color32> colorStack;

		// Token: 0x0400057D RID: 1405
		[FieldOffset(Offset = "0x138")]
		[Token(Token = "0x40004E8")]
		public TMP_TextProcessingStack<Color32> underlineColorStack;

		// Token: 0x0400057E RID: 1406
		[FieldOffset(Offset = "0x150")]
		[Token(Token = "0x40004E9")]
		public TMP_TextProcessingStack<Color32> strikethroughColorStack;

		// Token: 0x0400057F RID: 1407
		[FieldOffset(Offset = "0x168")]
		[Token(Token = "0x40004EA")]
		public TMP_TextProcessingStack<Color32> highlightColorStack;

		// Token: 0x04000580 RID: 1408
		[FieldOffset(Offset = "0x180")]
		[Token(Token = "0x40004EB")]
		public TMP_TextProcessingStack<HighlightState> highlightStateStack;

		// Token: 0x04000581 RID: 1409
		[FieldOffset(Offset = "0x1A8")]
		[Token(Token = "0x40004EC")]
		public TMP_TextProcessingStack<TMP_ColorGradient> colorGradientStack;

		// Token: 0x04000582 RID: 1410
		[FieldOffset(Offset = "0x1C0")]
		[Token(Token = "0x40004ED")]
		public TMP_TextProcessingStack<float> sizeStack;

		// Token: 0x04000583 RID: 1411
		[FieldOffset(Offset = "0x1D8")]
		[Token(Token = "0x40004EE")]
		public TMP_TextProcessingStack<float> indentStack;

		// Token: 0x04000584 RID: 1412
		[FieldOffset(Offset = "0x1F0")]
		[Token(Token = "0x40004EF")]
		public TMP_TextProcessingStack<FontWeight> fontWeightStack;

		// Token: 0x04000585 RID: 1413
		[FieldOffset(Offset = "0x208")]
		[Token(Token = "0x40004F0")]
		public TMP_TextProcessingStack<int> styleStack;

		// Token: 0x04000586 RID: 1414
		[FieldOffset(Offset = "0x220")]
		[Token(Token = "0x40004F1")]
		public TMP_TextProcessingStack<float> baselineStack;

		// Token: 0x04000587 RID: 1415
		[FieldOffset(Offset = "0x238")]
		[Token(Token = "0x40004F2")]
		public TMP_TextProcessingStack<int> actionStack;

		// Token: 0x04000588 RID: 1416
		[FieldOffset(Offset = "0x250")]
		[Token(Token = "0x40004F3")]
		public TMP_TextProcessingStack<MaterialReference> materialReferenceStack;

		// Token: 0x04000589 RID: 1417
		[FieldOffset(Offset = "0x284")]
		[Token(Token = "0x40004F4")]
		public TMP_TextProcessingStack<HorizontalAlignmentOptions> lineJustificationStack;

		// Token: 0x0400058A RID: 1418
		[FieldOffset(Offset = "0x29C")]
		[Token(Token = "0x40004F5")]
		public int spriteAnimationID;

		// Token: 0x0400058B RID: 1419
		[FieldOffset(Offset = "0x2A0")]
		[Token(Token = "0x40004F6")]
		public TMP_FontAsset currentFontAsset;

		// Token: 0x0400058C RID: 1420
		[FieldOffset(Offset = "0x2A4")]
		[Token(Token = "0x40004F7")]
		public TMP_SpriteAsset currentSpriteAsset;

		// Token: 0x0400058D RID: 1421
		[FieldOffset(Offset = "0x2A8")]
		[Token(Token = "0x40004F8")]
		public Material currentMaterial;

		// Token: 0x0400058E RID: 1422
		[FieldOffset(Offset = "0x2AC")]
		[Token(Token = "0x40004F9")]
		public int currentMaterialIndex;

		// Token: 0x0400058F RID: 1423
		[FieldOffset(Offset = "0x2B0")]
		[Token(Token = "0x40004FA")]
		public Extents meshExtents;

		// Token: 0x04000590 RID: 1424
		[FieldOffset(Offset = "0x2C0")]
		[Token(Token = "0x40004FB")]
		public bool tagNoParsing;

		// Token: 0x04000591 RID: 1425
		[FieldOffset(Offset = "0x2C1")]
		[Token(Token = "0x40004FC")]
		public bool isNonBreakingSpace;
	}
}
