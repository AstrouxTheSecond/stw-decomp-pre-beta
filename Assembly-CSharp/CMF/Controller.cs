using System;
using Cpp2IlInjected;
using UnityEngine;

namespace CMF
{
	// Token: 0x02000124 RID: 292
	[Token(Token = "0x2000124")]
	public abstract class Controller : MonoBehaviour
	{
		// Token: 0x0600331A RID: 13082
		[Token(Token = "0x600331A")]
		[Address(Slot = "4")]
		public abstract Vector3 GetVelocity();

		// Token: 0x0600331B RID: 13083
		[Token(Token = "0x600331B")]
		[Address(Slot = "5")]
		public abstract Vector3 GetMovementVelocity();

		// Token: 0x0600331C RID: 13084
		[Token(Token = "0x600331C")]
		[Address(Slot = "6")]
		public abstract bool IsGrounded();

		// Token: 0x0600331D RID: 13085 RVA: 0x00127758 File Offset: 0x00125958
		[Token(Token = "0x600331D")]
		[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
		protected Controller()
		{
		}

		// Token: 0x04000863 RID: 2147
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000863")]
		public Controller.OJKGBPPDEGI OnJump;

		// Token: 0x04000864 RID: 2148
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000864")]
		public Controller.OJKGBPPDEGI OnLand;

		// Token: 0x02000125 RID: 293
		[Token(Token = "0x2000125")]
		public sealed class OJKGBPPDEGI : MulticastDelegate
		{
			// Token: 0x0600331E RID: 13086 RVA: 0x00127768 File Offset: 0x00125968
			[Token(Token = "0x600331E")]
			[Address(RVA = "0x1EC8A0", Offset = "0x1EBCA0", VA = "0x101EC8A0")]
			public OJKGBPPDEGI(object OHEBKHAPIME, IntPtr NINIMIKIFGH)
			{
				this.method = NINIMIKIFGH;
				this.m_target = OHEBKHAPIME;
			}

			// Token: 0x0600331F RID: 13087 RVA: 0x00127784 File Offset: 0x00125984
			[Token(Token = "0x600331F")]
			[Address(RVA = "0xE2DA20", Offset = "0xE2CE20", VA = "0x10E2DA20", Slot = "12")]
			public void Invoke(Vector3 IGBJAPAEELL)
			{
				Delegate[] delegates = this.delegates;
				if (delegates == 0 || delegates.Length != 0)
				{
					int num = 0;
					if (num != 0)
					{
					}
					uint num2;
					if (num2 == (uint)1)
					{
						int num3 = 0;
						uint num4;
						if (num3 < (int)num4)
						{
							num3++;
						}
						if (num3 != 0)
						{
							int num5 = 0;
							num5++;
						}
					}
					int num6 = num;
					num6++;
				}
			}

			// Token: 0x06003320 RID: 13088 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6003320")]
			[Address(RVA = "0xE2D9C0", Offset = "0xE2CDC0", VA = "0x10E2D9C0", Slot = "13")]
			public IAsyncResult BeginInvoke(Vector3 IGBJAPAEELL, AsyncCallback LKMOCDMGMFG, object OHEBKHAPIME)
			{
				throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
			}

			// Token: 0x06003321 RID: 13089 RVA: 0x001277DC File Offset: 0x001259DC
			[Token(Token = "0x6003321")]
			[Address(RVA = "0x28BFF0", Offset = "0x28B3F0", VA = "0x1028BFF0", Slot = "14")]
			public void EndInvoke(IAsyncResult GPDGFABOBAI)
			{
			}
		}
	}
}
