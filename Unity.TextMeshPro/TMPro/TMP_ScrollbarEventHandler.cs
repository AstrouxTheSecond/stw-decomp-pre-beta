using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TMPro
{
	// Token: 0x0200005F RID: 95
	[Token(Token = "0x2000039")]
	public class TMP_ScrollbarEventHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, ISelectHandler, IDeselectHandler
	{
		// Token: 0x060002D3 RID: 723 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000278")]
		[Address(RVA = "0x1A6A90", Offset = "0x1A5E90", VA = "0x101A6A90", Slot = "4")]
		public void OnPointerClick(PointerEventData eventData)
		{
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000279")]
		[Address(RVA = "0x1A6AE0", Offset = "0x1A5EE0", VA = "0x101A6AE0", Slot = "5")]
		public void OnSelect(BaseEventData eventData)
		{
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027A")]
		[Address(RVA = "0x1A6A30", Offset = "0x1A5E30", VA = "0x101A6A30", Slot = "6")]
		public void OnDeselect(BaseEventData eventData)
		{
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027B")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public TMP_ScrollbarEventHandler()
		{
		}

		// Token: 0x040002AC RID: 684
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000240")]
		public bool isSelected;
	}
}
