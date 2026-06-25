using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000026 RID: 38
	[Token(Token = "0x2000026")]
	public class TextEditor
	{
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000216E File Offset: 0x0000036E
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000076")]
		public string text
		{
			[Token(Token = "0x600020D")]
			[Address(RVA = "0x1057A80", Offset = "0x1056E80", VA = "0x11057A80")]
			get
			{
				return null;
			}
			[Token(Token = "0x600020E")]
			[Address(RVA = "0x1057BF0", Offset = "0x1056FF0", VA = "0x11057BF0")]
			set
			{
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00002F6C File Offset: 0x0000116C
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000077")]
		public Rect position
		{
			[Token(Token = "0x600020F")]
			[Address(RVA = "0x1057A60", Offset = "0x1056E60", VA = "0x11057A60")]
			get
			{
				return default(Rect);
			}
			[Token(Token = "0x6000210")]
			[Address(RVA = "0x1057B00", Offset = "0x1056F00", VA = "0x11057B00")]
			set
			{
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000211 RID: 529 RVA: 0x00002F84 File Offset: 0x00001184
		[Token(Token = "0x17000078")]
		internal virtual Rect localPosition
		{
			[Token(Token = "0x6000211")]
			[Address(RVA = "0x1057A60", Offset = "0x1056E60", VA = "0x11057A60", Slot = "4")]
			[VisibleToOtherModules]
			get
			{
				return default(Rect);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00002F9C File Offset: 0x0000119C
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x17000079")]
		public int cursorIndex
		{
			[Token(Token = "0x6000212")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000213")]
			[Address(RVA = "0x1057AB0", Offset = "0x1056EB0", VA = "0x11057AB0")]
			set
			{
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00002FB4 File Offset: 0x000011B4
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x1700007A")]
		public int selectIndex
		{
			[Token(Token = "0x6000214")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			get
			{
				return 0;
			}
			[Token(Token = "0x6000215")]
			[Address(RVA = "0x1057BB0", Offset = "0x1056FB0", VA = "0x11057BB0")]
			set
			{
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000216")]
		[Address(RVA = "0x1051E30", Offset = "0x1051230", VA = "0x11051E30")]
		private void ClearCursorPos()
		{
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000217")]
		[Address(RVA = "0x1057940", Offset = "0x1056D40", VA = "0x11057940")]
		[RequiredByNativeCode]
		public TextEditor()
		{
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000218")]
		[Address(RVA = "0x1054EE0", Offset = "0x10542E0", VA = "0x11054EE0")]
		public void OnFocus()
		{
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000219")]
		[Address(RVA = "0x1054F70", Offset = "0x1054370", VA = "0x11054F70")]
		public void OnLostFocus()
		{
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600021A")]
		[Address(RVA = "0x1053230", Offset = "0x1052630", VA = "0x11053230")]
		private void GrabGraphicalCursorPos()
		{
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00002FCC File Offset: 0x000011CC
		[Token(Token = "0x600021B")]
		[Address(RVA = "0x1053310", Offset = "0x1052710", VA = "0x11053310")]
		public bool HandleKeyEvent(Event e)
		{
			return default(bool);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00002FE4 File Offset: 0x000011E4
		[Token(Token = "0x600021C")]
		[Address(RVA = "0x10533F0", Offset = "0x10527F0", VA = "0x110533F0")]
		[VisibleToOtherModules]
		internal bool HandleKeyEvent(Event e, bool textIsReadOnly)
		{
			return default(bool);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00002FFC File Offset: 0x000011FC
		[Token(Token = "0x600021D")]
		[Address(RVA = "0x1051F00", Offset = "0x1051300", VA = "0x11051F00")]
		public bool DeleteLineBack()
		{
			return default(bool);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00003014 File Offset: 0x00001214
		[Token(Token = "0x600021E")]
		[Address(RVA = "0x1052210", Offset = "0x1051610", VA = "0x11052210")]
		public bool DeleteWordBack()
		{
			return default(bool);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000302C File Offset: 0x0000122C
		[Token(Token = "0x600021F")]
		[Address(RVA = "0x1052310", Offset = "0x1051710", VA = "0x11052310")]
		public bool DeleteWordForward()
		{
			return default(bool);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00003044 File Offset: 0x00001244
		[Token(Token = "0x6000220")]
		[Address(RVA = "0x10523B0", Offset = "0x10517B0", VA = "0x110523B0")]
		public bool Delete()
		{
			return default(bool);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000305C File Offset: 0x0000125C
		[Token(Token = "0x6000221")]
		[Address(RVA = "0x1051BA0", Offset = "0x1050FA0", VA = "0x11051BA0")]
		public bool Backspace()
		{
			return default(bool);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000222")]
		[Address(RVA = "0x1056330", Offset = "0x1055730", VA = "0x11056330")]
		public void SelectAll()
		{
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000223")]
		[Address(RVA = "0x10567E0", Offset = "0x1055BE0", VA = "0x110567E0")]
		public void SelectNone()
		{
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00003074 File Offset: 0x00001274
		[Token(Token = "0x1700007B")]
		public bool hasSelection
		{
			[Token(Token = "0x6000224")]
			[Address(RVA = "0x1057A40", Offset = "0x1056E40", VA = "0x11057A40")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000308C File Offset: 0x0000128C
		[Token(Token = "0x6000225")]
		[Address(RVA = "0x1052030", Offset = "0x1051430", VA = "0x11052030")]
		public bool DeleteSelection()
		{
			return default(bool);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000226")]
		[Address(RVA = "0x1056220", Offset = "0x1055620", VA = "0x11056220")]
		public void ReplaceSelection(string replace)
		{
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000227")]
		[Address(RVA = "0x1053A20", Offset = "0x1052E20", VA = "0x11053A20")]
		public void Insert(char c)
		{
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000228")]
		[Address(RVA = "0x10545B0", Offset = "0x10539B0", VA = "0x110545B0")]
		public void MoveRight()
		{
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000229")]
		[Address(RVA = "0x10540E0", Offset = "0x10534E0", VA = "0x110540E0")]
		public void MoveLeft()
		{
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600022A")]
		[Address(RVA = "0x1054900", Offset = "0x1053D00", VA = "0x11054900")]
		public void MoveUp()
		{
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600022B")]
		[Address(RVA = "0x1053E40", Offset = "0x1053240", VA = "0x11053E40")]
		public void MoveDown()
		{
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600022C")]
		[Address(RVA = "0x10542C0", Offset = "0x10536C0", VA = "0x110542C0")]
		public void MoveLineStart()
		{
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600022D")]
		[Address(RVA = "0x10541C0", Offset = "0x10535C0", VA = "0x110541C0")]
		public void MoveLineEnd()
		{
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600022E")]
		[Address(RVA = "0x1054060", Offset = "0x1053460", VA = "0x11054060")]
		public void MoveGraphicalLineStart()
		{
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600022F")]
		[Address(RVA = "0x1053FE0", Offset = "0x10533E0", VA = "0x11053FE0")]
		public void MoveGraphicalLineEnd()
		{
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000230")]
		[Address(RVA = "0x1054740", Offset = "0x1053B40", VA = "0x11054740")]
		public void MoveTextStart()
		{
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000231")]
		[Address(RVA = "0x10546B0", Offset = "0x1053AB0", VA = "0x110546B0")]
		public void MoveTextEnd()
		{
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000030A4 File Offset: 0x000012A4
		[Token(Token = "0x6000232")]
		[Address(RVA = "0x10534D0", Offset = "0x10528D0", VA = "0x110534D0")]
		private int IndexOfEndOfLine(int startIndex)
		{
			return 0;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000233")]
		[Address(RVA = "0x10544D0", Offset = "0x10538D0", VA = "0x110544D0")]
		public void MoveParagraphForward()
		{
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000234")]
		[Address(RVA = "0x10543A0", Offset = "0x10537A0", VA = "0x110543A0")]
		public void MoveParagraphBackward()
		{
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000235")]
		[Address(RVA = "0x1053CE0", Offset = "0x10530E0", VA = "0x11053CE0")]
		public void MoveCursorToPosition(Vector2 cursorPosition)
		{
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000236")]
		[Address(RVA = "0x1053BA0", Offset = "0x1052FA0", VA = "0x11053BA0")]
		protected internal void MoveCursorToPosition_Internal(Vector2 cursorPosition, bool shift)
		{
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000237")]
		[Address(RVA = "0x1056C10", Offset = "0x1056010", VA = "0x11056C10")]
		public void SelectToPosition(Vector2 cursorPosition)
		{
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000238")]
		[Address(RVA = "0x1056720", Offset = "0x1055B20", VA = "0x11056720")]
		public void SelectLeft()
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000239")]
		[Address(RVA = "0x1056A40", Offset = "0x1055E40", VA = "0x11056A40")]
		public void SelectRight()
		{
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600023A")]
		[Address(RVA = "0x10570D0", Offset = "0x10564D0", VA = "0x110570D0")]
		public void SelectUp()
		{
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600023B")]
		[Address(RVA = "0x1056590", Offset = "0x1055990", VA = "0x11056590")]
		public void SelectDown()
		{
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600023C")]
		[Address(RVA = "0x1056B00", Offset = "0x1055F00", VA = "0x11056B00")]
		public void SelectTextEnd()
		{
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600023D")]
		[Address(RVA = "0x1056B60", Offset = "0x1055F60", VA = "0x11056B60")]
		public void SelectTextStart()
		{
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600023E")]
		[Address(RVA = "0x1053B80", Offset = "0x1052F80", VA = "0x11053B80")]
		public void MouseDragSelectsWholeWords(bool on)
		{
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600023F")]
		[Address(RVA = "0x1051EF0", Offset = "0x10512F0", VA = "0x11051EF0")]
		public void DblClickSnap(TextEditor.DblClickSnapping snapping)
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000030BC File Offset: 0x000012BC
		[Token(Token = "0x6000240")]
		[Address(RVA = "0x1053140", Offset = "0x1052540", VA = "0x11053140")]
		private int GetGraphicalLineStart(int p)
		{
			return 0;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000030D4 File Offset: 0x000012D4
		[Token(Token = "0x6000241")]
		[Address(RVA = "0x1053060", Offset = "0x1052460", VA = "0x11053060")]
		private int GetGraphicalLineEnd(int p)
		{
			return 0;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x000030EC File Offset: 0x000012EC
		[Token(Token = "0x6000242")]
		[Address(RVA = "0x1052DA0", Offset = "0x10521A0", VA = "0x11052DA0")]
		private int FindNextSeperator(int startPos)
		{
			return 0;
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00003104 File Offset: 0x00001304
		[Token(Token = "0x6000243")]
		[Address(RVA = "0x1052E20", Offset = "0x1052220", VA = "0x11052E20")]
		private int FindPrevSeperator(int startPos)
		{
			return 0;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000244")]
		[Address(RVA = "0x1054B90", Offset = "0x1053F90", VA = "0x11054B90")]
		public void MoveWordRight()
		{
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000245")]
		[Address(RVA = "0x1054860", Offset = "0x1053C60", VA = "0x11054860")]
		public void MoveToStartOfNextWord()
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000246")]
		[Address(RVA = "0x10547C0", Offset = "0x1053BC0", VA = "0x110547C0")]
		public void MoveToEndOfPreviousWord()
		{
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000247")]
		[Address(RVA = "0x1057070", Offset = "0x1056470", VA = "0x11057070")]
		public void SelectToStartOfNextWord()
		{
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000248")]
		[Address(RVA = "0x1056BB0", Offset = "0x1055FB0", VA = "0x11056BB0")]
		public void SelectToEndOfPreviousWord()
		{
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000311C File Offset: 0x0000131C
		[Token(Token = "0x6000249")]
		[Address(RVA = "0x1051D30", Offset = "0x1051130", VA = "0x11051D30")]
		private TextEditor.CharacterType ClassifyChar(int index)
		{
			return TextEditor.CharacterType.LetterLike;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00003134 File Offset: 0x00001334
		[Token(Token = "0x600024A")]
		[Address(RVA = "0x1052EB0", Offset = "0x10522B0", VA = "0x11052EB0")]
		public int FindStartOfNextWord(int p)
		{
			return 0;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000314C File Offset: 0x0000134C
		[Token(Token = "0x600024B")]
		[Address(RVA = "0x1052CF0", Offset = "0x10520F0", VA = "0x11052CF0")]
		private int FindEndOfPreviousWord(int p)
		{
			return 0;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600024C")]
		[Address(RVA = "0x1054A70", Offset = "0x1053E70", VA = "0x11054A70")]
		public void MoveWordLeft()
		{
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600024D")]
		[Address(RVA = "0x10572B0", Offset = "0x10566B0", VA = "0x110572B0")]
		public void SelectWordRight()
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600024E")]
		[Address(RVA = "0x1057190", Offset = "0x1056590", VA = "0x11057190")]
		public void SelectWordLeft()
		{
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600024F")]
		[Address(RVA = "0x1052AE0", Offset = "0x1051EE0", VA = "0x11052AE0")]
		public void ExpandSelectGraphicalLineStart()
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000250")]
		[Address(RVA = "0x1052A10", Offset = "0x1051E10", VA = "0x11052A10")]
		public void ExpandSelectGraphicalLineEnd()
		{
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000251")]
		[Address(RVA = "0x10566C0", Offset = "0x1055AC0", VA = "0x110566C0")]
		public void SelectGraphicalLineStart()
		{
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000252")]
		[Address(RVA = "0x1056660", Offset = "0x1055A60", VA = "0x11056660")]
		public void SelectGraphicalLineEnd()
		{
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000253")]
		[Address(RVA = "0x1056970", Offset = "0x1055D70", VA = "0x11056970")]
		public void SelectParagraphForward()
		{
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000254")]
		[Address(RVA = "0x1056830", Offset = "0x1055C30", VA = "0x11056830")]
		public void SelectParagraphBackward()
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x10564B0", Offset = "0x10558B0", VA = "0x110564B0")]
		public void SelectCurrentWord()
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00003164 File Offset: 0x00001364
		[Token(Token = "0x6000256")]
		[Address(RVA = "0x1052BB0", Offset = "0x1051FB0", VA = "0x11052BB0")]
		private int FindEndOfClassification(int p, TextEditor.Direction dir)
		{
			return 0;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000257")]
		[Address(RVA = "0x10563D0", Offset = "0x10557D0", VA = "0x110563D0")]
		public void SelectCurrentParagraph()
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x10573D0", Offset = "0x10567D0", VA = "0x110573D0")]
		public void UpdateScrollOffsetIfNeeded(Event evt)
		{
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000259")]
		[Address(RVA = "0x1057420", Offset = "0x1056820", VA = "0x11057420")]
		[VisibleToOtherModules]
		internal void UpdateScrollOffset()
		{
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600025A")]
		[Address(RVA = "0x1052450", Offset = "0x1051850", VA = "0x11052450")]
		public void DrawCursor(string newText)
		{
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000317C File Offset: 0x0000137C
		[Token(Token = "0x600025B")]
		[Address(RVA = "0x10550D0", Offset = "0x10544D0", VA = "0x110550D0")]
		private bool PerformOperation(TextEditor.TextEditOp operation, bool textIsReadOnly)
		{
			return default(bool);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600025C")]
		[Address(RVA = "0x10562F0", Offset = "0x10556F0", VA = "0x110562F0")]
		public void SaveBackup()
		{
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00003194 File Offset: 0x00001394
		[Token(Token = "0x600025D")]
		[Address(RVA = "0x1051EC0", Offset = "0x10512C0", VA = "0x11051EC0")]
		public bool Cut()
		{
			return default(bool);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x600025E")]
		[Address(RVA = "0x1051E50", Offset = "0x1051250", VA = "0x11051E50")]
		public void Copy()
		{
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000216E File Offset: 0x0000036E
		[Token(Token = "0x600025F")]
		[Address(RVA = "0x10561B0", Offset = "0x10555B0", VA = "0x110561B0")]
		private static string ReplaceNewlinesWithSpaces(string value)
		{
			return null;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000031AC File Offset: 0x000013AC
		[Token(Token = "0x6000260")]
		[Address(RVA = "0x1055000", Offset = "0x1054400", VA = "0x11055000")]
		public bool Paste()
		{
			return default(bool);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000261")]
		[Address(RVA = "0x1053B20", Offset = "0x1052F20", VA = "0x11053B20")]
		private static void MapKey(string key, TextEditor.TextEditOp action)
		{
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000262")]
		[Address(RVA = "0x1053530", Offset = "0x1052930", VA = "0x11053530")]
		private void InitKeyActions()
		{
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000263")]
		[Address(RVA = "0x37F3E0", Offset = "0x37E7E0", VA = "0x1037F3E0")]
		public void DetectFocusChange()
		{
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000264")]
		[Address(RVA = "0x1054DB0", Offset = "0x10541B0", VA = "0x11054DB0", Slot = "5")]
		internal virtual void OnDetectFocusChange()
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000265")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		internal virtual void OnCursorIndexChange()
		{
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000266")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		internal virtual void OnSelectIndexChange()
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000267")]
		[Address(RVA = "0x1051CB0", Offset = "0x10510B0", VA = "0x11051CB0")]
		private void ClampTextIndex(ref int index)
		{
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000207E File Offset: 0x0000027E
		[Token(Token = "0x6000268")]
		[Address(RVA = "0x10528B0", Offset = "0x1051CB0", VA = "0x110528B0")]
		private void EnsureValidCodePointIndex(ref int index)
		{
		}

		// Token: 0x06000269 RID: 617 RVA: 0x000031C4 File Offset: 0x000013C4
		[Token(Token = "0x6000269")]
		[Address(RVA = "0x1053A40", Offset = "0x1052E40", VA = "0x11053A40")]
		private bool IsValidCodePointIndex(int index)
		{
			return default(bool);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x000031DC File Offset: 0x000013DC
		[Token(Token = "0x600026A")]
		[Address(RVA = "0x1056110", Offset = "0x1055510", VA = "0x11056110")]
		private int PreviousCodePointIndex(int index)
		{
			return 0;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x000031F4 File Offset: 0x000013F4
		[Token(Token = "0x600026B")]
		[Address(RVA = "0x1054CC0", Offset = "0x10540C0", VA = "0x11054CC0")]
		private int NextCodePointIndex(int index)
		{
			return 0;
		}

		// Token: 0x040000F6 RID: 246
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000F6")]
		public TouchScreenKeyboard keyboardOnScreen;

		// Token: 0x040000F7 RID: 247
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000F7")]
		public int controlID;

		// Token: 0x040000F8 RID: 248
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000F8")]
		public GUIStyle style;

		// Token: 0x040000F9 RID: 249
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000F9")]
		public bool multiline;

		// Token: 0x040000FA RID: 250
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FA")]
		public bool hasHorizontalCursorPos;

		// Token: 0x040000FB RID: 251
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FB")]
		public bool isPasswordField;

		// Token: 0x040000FC RID: 252
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FC")]
		[VisibleToOtherModules]
		internal bool m_HasFocus;

		// Token: 0x040000FD RID: 253
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000FD")]
		public Vector2 scrollOffset;

		// Token: 0x040000FE RID: 254
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000FE")]
		private GUIContent m_Content;

		// Token: 0x040000FF RID: 255
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000FF")]
		private Rect m_Position;

		// Token: 0x04000100 RID: 256
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000100")]
		private int m_CursorIndex;

		// Token: 0x04000101 RID: 257
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000101")]
		private int m_SelectIndex;

		// Token: 0x04000102 RID: 258
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000102")]
		private bool m_RevealCursor;

		// Token: 0x04000103 RID: 259
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000103")]
		public Vector2 graphicalCursorPos;

		// Token: 0x04000104 RID: 260
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000104")]
		public Vector2 graphicalSelectCursorPos;

		// Token: 0x04000105 RID: 261
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000105")]
		private bool m_MouseDragSelectsWholeWords;

		// Token: 0x04000106 RID: 262
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000106")]
		private int m_DblClickInitPos;

		// Token: 0x04000107 RID: 263
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000107")]
		private TextEditor.DblClickSnapping m_DblClickSnap;

		// Token: 0x04000108 RID: 264
		[FieldOffset(Offset = "0x59")]
		[Token(Token = "0x4000108")]
		private bool m_bJustSelected;

		// Token: 0x04000109 RID: 265
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000109")]
		private int m_iAltCursorPos;

		// Token: 0x0400010A RID: 266
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x400010A")]
		private string oldText;

		// Token: 0x0400010B RID: 267
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x400010B")]
		private int oldPos;

		// Token: 0x0400010C RID: 268
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x400010C")]
		private int oldSelectPos;

		// Token: 0x0400010D RID: 269
		[Token(Token = "0x400010D")]
		private static Dictionary<Event, TextEditor.TextEditOp> s_Keyactions;

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x2000027")]
		public enum DblClickSnapping : byte
		{
			// Token: 0x0400010F RID: 271
			[Token(Token = "0x400010F")]
			WORDS,
			// Token: 0x04000110 RID: 272
			[Token(Token = "0x4000110")]
			PARAGRAPHS
		}

		// Token: 0x02000028 RID: 40
		[Token(Token = "0x2000028")]
		private enum CharacterType
		{
			// Token: 0x04000112 RID: 274
			[Token(Token = "0x4000112")]
			LetterLike,
			// Token: 0x04000113 RID: 275
			[Token(Token = "0x4000113")]
			Symbol,
			// Token: 0x04000114 RID: 276
			[Token(Token = "0x4000114")]
			Symbol2,
			// Token: 0x04000115 RID: 277
			[Token(Token = "0x4000115")]
			WhiteSpace
		}

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x2000029")]
		private enum Direction
		{
			// Token: 0x04000117 RID: 279
			[Token(Token = "0x4000117")]
			Forward,
			// Token: 0x04000118 RID: 280
			[Token(Token = "0x4000118")]
			Backward
		}

		// Token: 0x0200002A RID: 42
		[Token(Token = "0x200002A")]
		private enum TextEditOp
		{
			// Token: 0x0400011A RID: 282
			[Token(Token = "0x400011A")]
			MoveLeft,
			// Token: 0x0400011B RID: 283
			[Token(Token = "0x400011B")]
			MoveRight,
			// Token: 0x0400011C RID: 284
			[Token(Token = "0x400011C")]
			MoveUp,
			// Token: 0x0400011D RID: 285
			[Token(Token = "0x400011D")]
			MoveDown,
			// Token: 0x0400011E RID: 286
			[Token(Token = "0x400011E")]
			MoveLineStart,
			// Token: 0x0400011F RID: 287
			[Token(Token = "0x400011F")]
			MoveLineEnd,
			// Token: 0x04000120 RID: 288
			[Token(Token = "0x4000120")]
			MoveTextStart,
			// Token: 0x04000121 RID: 289
			[Token(Token = "0x4000121")]
			MoveTextEnd,
			// Token: 0x04000122 RID: 290
			[Token(Token = "0x4000122")]
			MovePageUp,
			// Token: 0x04000123 RID: 291
			[Token(Token = "0x4000123")]
			MovePageDown,
			// Token: 0x04000124 RID: 292
			[Token(Token = "0x4000124")]
			MoveGraphicalLineStart,
			// Token: 0x04000125 RID: 293
			[Token(Token = "0x4000125")]
			MoveGraphicalLineEnd,
			// Token: 0x04000126 RID: 294
			[Token(Token = "0x4000126")]
			MoveWordLeft,
			// Token: 0x04000127 RID: 295
			[Token(Token = "0x4000127")]
			MoveWordRight,
			// Token: 0x04000128 RID: 296
			[Token(Token = "0x4000128")]
			MoveParagraphForward,
			// Token: 0x04000129 RID: 297
			[Token(Token = "0x4000129")]
			MoveParagraphBackward,
			// Token: 0x0400012A RID: 298
			[Token(Token = "0x400012A")]
			MoveToStartOfNextWord,
			// Token: 0x0400012B RID: 299
			[Token(Token = "0x400012B")]
			MoveToEndOfPreviousWord,
			// Token: 0x0400012C RID: 300
			[Token(Token = "0x400012C")]
			SelectLeft,
			// Token: 0x0400012D RID: 301
			[Token(Token = "0x400012D")]
			SelectRight,
			// Token: 0x0400012E RID: 302
			[Token(Token = "0x400012E")]
			SelectUp,
			// Token: 0x0400012F RID: 303
			[Token(Token = "0x400012F")]
			SelectDown,
			// Token: 0x04000130 RID: 304
			[Token(Token = "0x4000130")]
			SelectTextStart,
			// Token: 0x04000131 RID: 305
			[Token(Token = "0x4000131")]
			SelectTextEnd,
			// Token: 0x04000132 RID: 306
			[Token(Token = "0x4000132")]
			SelectPageUp,
			// Token: 0x04000133 RID: 307
			[Token(Token = "0x4000133")]
			SelectPageDown,
			// Token: 0x04000134 RID: 308
			[Token(Token = "0x4000134")]
			ExpandSelectGraphicalLineStart,
			// Token: 0x04000135 RID: 309
			[Token(Token = "0x4000135")]
			ExpandSelectGraphicalLineEnd,
			// Token: 0x04000136 RID: 310
			[Token(Token = "0x4000136")]
			SelectGraphicalLineStart,
			// Token: 0x04000137 RID: 311
			[Token(Token = "0x4000137")]
			SelectGraphicalLineEnd,
			// Token: 0x04000138 RID: 312
			[Token(Token = "0x4000138")]
			SelectWordLeft,
			// Token: 0x04000139 RID: 313
			[Token(Token = "0x4000139")]
			SelectWordRight,
			// Token: 0x0400013A RID: 314
			[Token(Token = "0x400013A")]
			SelectToEndOfPreviousWord,
			// Token: 0x0400013B RID: 315
			[Token(Token = "0x400013B")]
			SelectToStartOfNextWord,
			// Token: 0x0400013C RID: 316
			[Token(Token = "0x400013C")]
			SelectParagraphBackward,
			// Token: 0x0400013D RID: 317
			[Token(Token = "0x400013D")]
			SelectParagraphForward,
			// Token: 0x0400013E RID: 318
			[Token(Token = "0x400013E")]
			Delete,
			// Token: 0x0400013F RID: 319
			[Token(Token = "0x400013F")]
			Backspace,
			// Token: 0x04000140 RID: 320
			[Token(Token = "0x4000140")]
			DeleteWordBack,
			// Token: 0x04000141 RID: 321
			[Token(Token = "0x4000141")]
			DeleteWordForward,
			// Token: 0x04000142 RID: 322
			[Token(Token = "0x4000142")]
			DeleteLineBack,
			// Token: 0x04000143 RID: 323
			[Token(Token = "0x4000143")]
			Cut,
			// Token: 0x04000144 RID: 324
			[Token(Token = "0x4000144")]
			Copy,
			// Token: 0x04000145 RID: 325
			[Token(Token = "0x4000145")]
			Paste,
			// Token: 0x04000146 RID: 326
			[Token(Token = "0x4000146")]
			SelectAll,
			// Token: 0x04000147 RID: 327
			[Token(Token = "0x4000147")]
			SelectNone,
			// Token: 0x04000148 RID: 328
			[Token(Token = "0x4000148")]
			ScrollStart,
			// Token: 0x04000149 RID: 329
			[Token(Token = "0x4000149")]
			ScrollEnd,
			// Token: 0x0400014A RID: 330
			[Token(Token = "0x400014A")]
			ScrollPageUp,
			// Token: 0x0400014B RID: 331
			[Token(Token = "0x400014B")]
			ScrollPageDown
		}
	}
}
