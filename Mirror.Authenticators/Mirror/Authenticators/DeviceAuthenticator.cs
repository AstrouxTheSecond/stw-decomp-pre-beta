using System;
using Cpp2IlInjected;

namespace Mirror.Authenticators
{
	// Token: 0x02000006 RID: 6
	[Token(Token = "0x2000006")]
	[Attribute(Name = "AddComponentMenu", RVA = "0x49B80", Offset = "0x48F80")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x49B80", Offset = "0x48F80")]
	public class DeviceAuthenticator : NetworkAuthenticator
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000011")]
		[Address(RVA = "0xFE6E60", Offset = "0xFE6260", VA = "0x10FE6E60", Slot = "4")]
		public override void OnStartServer()
		{
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000012")]
		[Address(RVA = "0xFE6F30", Offset = "0xFE6330", VA = "0x10FE6F30", Slot = "5")]
		public override void OnStopServer()
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000013")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		public override void OnServerAuthenticate(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000014")]
		[Address(RVA = "0xFE6BE0", Offset = "0xFE5FE0", VA = "0x10FE6BE0")]
		private void OnAuthRequestMessage(NetworkConnectionToClient conn, DeviceAuthenticator.AuthRequestMessage msg)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000015")]
		[Address(RVA = "0xFE6DE0", Offset = "0xFE61E0", VA = "0x10FE6DE0", Slot = "7")]
		public override void OnStartClient()
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000016")]
		[Address(RVA = "0xFE6EE0", Offset = "0xFE62E0", VA = "0x10FE6EE0", Slot = "8")]
		public override void OnStopClient()
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000017")]
		[Address(RVA = "0xFE6D00", Offset = "0xFE6100", VA = "0x10FE6D00", Slot = "9")]
		public override void OnClientAuthenticate()
		{
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000018")]
		[Address(RVA = "0xFE6CA0", Offset = "0xFE60A0", VA = "0x10FE6CA0")]
		public void OnAuthResponseMessage(DeviceAuthenticator.AuthResponseMessage msg)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000019")]
		[Address(RVA = "0xFE6F80", Offset = "0xFE6380", VA = "0x10FE6F80")]
		public DeviceAuthenticator()
		{
		}

		// Token: 0x02000007 RID: 7
		[Token(Token = "0x2000007")]
		public struct AuthRequestMessage : NetworkMessage
		{
			// Token: 0x0400000F RID: 15
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400000F")]
			public string clientDeviceID;
		}

		// Token: 0x02000008 RID: 8
		[Token(Token = "0x2000008")]
		public struct AuthResponseMessage : NetworkMessage
		{
		}
	}
}
