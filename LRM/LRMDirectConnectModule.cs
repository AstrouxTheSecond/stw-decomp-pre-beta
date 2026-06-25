using System;
using Cpp2IlInjected;
using LightReflectiveMirror;
using Mirror;
using UnityEngine;

// Token: 0x02000004 RID: 4
[Token(Token = "0x2000004")]
[RequireComponent(typeof(LightReflectiveMirrorTransport))]
public class LRMDirectConnectModule : MonoBehaviour
{
	// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000002")]
	[Address(RVA = "0xC1E370", Offset = "0xC1D770", VA = "0x10C1E370")]
	private void Awake()
	{
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000003")]
	[Address(RVA = "0xC1ED70", Offset = "0xC1E170", VA = "0x10C1ED70")]
	public void StartServer(int port)
	{
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000004")]
	[Address(RVA = "0xC1EE00", Offset = "0xC1E200", VA = "0x10C1EE00")]
	public void StopServer()
	{
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000005")]
	[Address(RVA = "0xC1E6C0", Offset = "0xC1DAC0", VA = "0x10C1E6C0")]
	public void JoinServer(string ip, int port)
	{
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000006")]
	[Address(RVA = "0xC1ED00", Offset = "0xC1E100", VA = "0x10C1ED00")]
	public void SetTransportPort(int port)
	{
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002054 File Offset: 0x00000254
	[Token(Token = "0x6000007")]
	[Address(RVA = "0xC1E660", Offset = "0xC1DA60", VA = "0x10C1E660")]
	public int GetTransportPort()
	{
		return 0;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x0000206C File Offset: 0x0000026C
	[Token(Token = "0x6000008")]
	[Address(RVA = "0xC1EEB0", Offset = "0xC1E2B0", VA = "0x10C1EEB0")]
	private static int ThrowIfNotSupported()
	{
		return 0;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002084 File Offset: 0x00000284
	[Token(Token = "0x6000009")]
	[Address(RVA = "0xC1EE30", Offset = "0xC1E230", VA = "0x10C1EE30")]
	public bool SupportsNATPunch()
	{
		return default(bool);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000A")]
	[Address(RVA = "0xC1E710", Offset = "0xC1DB10", VA = "0x10C1E710")]
	public void KickClient(int clientID)
	{
	}

	// Token: 0x0600000B RID: 11 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000B")]
	[Address(RVA = "0x83D070", Offset = "0x83C470", VA = "0x1083D070")]
	public void ClientDisconnect()
	{
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000C")]
	[Address(RVA = "0xC1ECB0", Offset = "0xC1E0B0", VA = "0x10C1ECB0")]
	public void ServerSend(int clientID, ArraySegment<byte> data, int channel)
	{
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000D")]
	[Address(RVA = "0xC1E610", Offset = "0xC1DA10", VA = "0x10C1E610")]
	public void ClientSend(ArraySegment<byte> data, int channel)
	{
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000E")]
	[Address(RVA = "0xC1EA70", Offset = "0xC1DE70", VA = "0x10C1EA70")]
	private void OnServerConnected(int clientID)
	{
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600000F")]
	[Address(RVA = "0xC1EB50", Offset = "0xC1DF50", VA = "0x10C1EB50")]
	private void OnServerDataReceived(int clientID, ArraySegment<byte> data, int channel)
	{
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000010")]
	[Address(RVA = "0xC1EB90", Offset = "0xC1DF90", VA = "0x10C1EB90")]
	private void OnServerDisconnected(int clientID)
	{
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000011")]
	[Address(RVA = "0xC1EC20", Offset = "0xC1E020", VA = "0x10C1EC20")]
	private void OnServerError(int connectionId, TransportError transportError, string reason)
	{
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000012")]
	[Address(RVA = "0xC1E790", Offset = "0xC1DB90", VA = "0x10C1E790")]
	private void OnClientConnected()
	{
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000013")]
	[Address(RVA = "0xC1E860", Offset = "0xC1DC60", VA = "0x10C1E860")]
	private void OnClientDisconnected()
	{
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000014")]
	[Address(RVA = "0xC1E820", Offset = "0xC1DC20", VA = "0x10C1E820")]
	private void OnClientDataReceived(ArraySegment<byte> data, int channel)
	{
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000015")]
	[Address(RVA = "0xC1E9E0", Offset = "0xC1DDE0", VA = "0x10C1E9E0")]
	private void OnClientError(TransportError transportError, string reason)
	{
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000016")]
	[Address(RVA = "0x1A6B40", Offset = "0x1A5F40", VA = "0x101A6B40")]
	public LRMDirectConnectModule()
	{
	}

	// Token: 0x04000008 RID: 8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000008")]
	[HideInInspector]
	public Transport directConnectTransport;

	// Token: 0x04000009 RID: 9
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000009")]
	public bool showDebugLogs;

	// Token: 0x0400000A RID: 10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400000A")]
	private LightReflectiveMirrorTransport lightMirrorTransport;
}
