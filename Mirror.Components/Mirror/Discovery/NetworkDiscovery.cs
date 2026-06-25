using System;
using System.Net;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.Discovery
{
	// Token: 0x02000024 RID: 36
	[Token(Token = "0x2000024")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x553E0", Offset = "0x547E0")]
	public class NetworkDiscovery : NetworkDiscoveryBase<ServerRequest, ServerResponse>
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00002508 File Offset: 0x00000708
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000020")]
		public long ServerId
		{
			[Token(Token = "0x60001A7")]
			[Address(RVA = "0x1F1F40", Offset = "0x1F1340", VA = "0x101F1F40")]
			[CompilerGenerated]
			get
			{
				return 0L;
			}
			[Token(Token = "0x60001A8")]
			[Address(RVA = "0x2F6A90", Offset = "0x2F5E90", VA = "0x102F6A90")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A9")]
		[Address(RVA = "0x2F69C0", Offset = "0x2F5DC0", VA = "0x102F69C0", Slot = "4")]
		public override void Start()
		{
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00002520 File Offset: 0x00000720
		[Token(Token = "0x60001AA")]
		[Address(RVA = "0x2F67D0", Offset = "0x2F5BD0", VA = "0x102F67D0", Slot = "6")]
		protected override ServerResponse ProcessRequest(ServerRequest request, IPEndPoint endpoint)
		{
			return default(ServerResponse);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002538 File Offset: 0x00000738
		[Token(Token = "0x60001AB")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
		protected override ServerRequest GetRequest()
		{
			return default(ServerRequest);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AC")]
		[Address(RVA = "0x2F6910", Offset = "0x2F5D10", VA = "0x102F6910", Slot = "8")]
		protected override void ProcessResponse(ServerResponse response, IPEndPoint endpoint)
		{
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001AD")]
		[Address(RVA = "0x2F6A50", Offset = "0x2F5E50", VA = "0x102F6A50")]
		public NetworkDiscovery()
		{
		}

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000C8")]
		[CompilerGenerated]
		private long <ServerId>k__BackingField;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000C9")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x55510", Offset = "0x54910")]
		public Transport transport;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000CA")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x55540", Offset = "0x54940")]
		public ServerFoundUnityEvent OnServerFound;
	}
}
