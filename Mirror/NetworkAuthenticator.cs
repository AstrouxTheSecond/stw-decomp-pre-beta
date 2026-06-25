using System;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.Events;

namespace Mirror
{
	// Token: 0x02000028 RID: 40
	[Token(Token = "0x2000028")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x1B790", Offset = "0x1AB90")]
	public abstract class NetworkAuthenticator : MonoBehaviour
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000034")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public virtual void OnStartServer()
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000035")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		public virtual void OnStopServer()
		{
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000036")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		public virtual void OnServerAuthenticate(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000037")]
		[Address(RVA = "0x62F0C0", Offset = "0x62E4C0", VA = "0x1062F0C0")]
		protected void ServerAccept(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000038")]
		[Address(RVA = "0x62F110", Offset = "0x62E510", VA = "0x1062F110")]
		protected void ServerReject(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000039")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		public virtual void OnStartClient()
		{
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "8")]
		public virtual void OnStopClient()
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "9")]
		public virtual void OnClientAuthenticate()
		{
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003C")]
		[Address(RVA = "0x62EF90", Offset = "0x62E390", VA = "0x1062EF90")]
		protected void ClientAccept()
		{
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003D")]
		[Address(RVA = "0x62EFC0", Offset = "0x62E3C0", VA = "0x1062EFC0")]
		protected void ClientReject()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void Reset()
		{
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600003F")]
		[Address(RVA = "0x62F140", Offset = "0x62E540", VA = "0x1062F140")]
		protected NetworkAuthenticator()
		{
		}

		// Token: 0x04000036 RID: 54
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000036")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x1B870", Offset = "0x1AC70")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1B870", Offset = "0x1AC70")]
		public UnityEventNetworkConnection OnServerAuthenticated;

		// Token: 0x04000037 RID: 55
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000037")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x1B9C0", Offset = "0x1ADC0")]
		public UnityEvent OnClientAuthenticated;
	}
}
