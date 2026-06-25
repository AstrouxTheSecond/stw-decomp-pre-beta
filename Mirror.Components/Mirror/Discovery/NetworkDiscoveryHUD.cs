using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.Discovery
{
	// Token: 0x0200002A RID: 42
	[Token(Token = "0x200002A")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x3F50", Offset = "0x3350")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x3F50", Offset = "0x3350")]
	[RequireComponent(typeof(NetworkDiscovery))]
	public class NetworkDiscoveryHUD : MonoBehaviour
	{
		// Token: 0x060001CC RID: 460 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CC")]
		[Address(RVA = "0x2F6290", Offset = "0x2F5690", VA = "0x102F6290")]
		private void OnGUI()
		{
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CD")]
		[Address(RVA = "0x2F5D00", Offset = "0x2F5100", VA = "0x102F5D00")]
		private void DrawGUI()
		{
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CE")]
		[Address(RVA = "0x2F6480", Offset = "0x2F5880", VA = "0x102F6480")]
		private void StopButtons()
		{
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001CF")]
		[Address(RVA = "0x2F5C40", Offset = "0x2F5040", VA = "0x102F5C40")]
		private void Connect(ServerResponse info)
		{
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D0")]
		[Address(RVA = "0x2F6220", Offset = "0x2F5620", VA = "0x102F6220")]
		public void OnDiscoveredServer(ServerResponse info)
		{
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001D1")]
		[Address(RVA = "0x2F6730", Offset = "0x2F5B30", VA = "0x102F6730")]
		public NetworkDiscoveryHUD()
		{
		}

		// Token: 0x040000E4 RID: 228
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000E4")]
		private readonly Dictionary<long, ServerResponse> discoveredServers;

		// Token: 0x040000E5 RID: 229
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000E5")]
		private Vector2 scrollViewPos;

		// Token: 0x040000E6 RID: 230
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000E6")]
		public NetworkDiscovery networkDiscovery;
	}
}
