using System;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror
{
	// Token: 0x02000046 RID: 70
	[Token(Token = "0x200003A")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x22D90", Offset = "0x22190")]
	[RequireComponent(typeof(NetworkManager))]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x22D90", Offset = "0x22190")]
	public class NetworkManagerHUD : MonoBehaviour
	{
		// Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A7")]
		[Address(RVA = "0x618FB0", Offset = "0x6183B0", VA = "0x10618FB0")]
		private void Awake()
		{
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A8")]
		[Address(RVA = "0x618FF0", Offset = "0x6183F0", VA = "0x10618FF0")]
		private void OnGUI()
		{
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x619250", Offset = "0x618650", VA = "0x10619250")]
		private void StartButtons()
		{
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x619440", Offset = "0x618840", VA = "0x10619440")]
		private void StatusLabels()
		{
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x619630", Offset = "0x618A30", VA = "0x10619630")]
		private void StopButtons()
		{
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		public NetworkManagerHUD()
		{
		}

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000CA")]
		private NetworkManager manager;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CB")]
		public int offsetX;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000CC")]
		public int offsetY;
	}
}
