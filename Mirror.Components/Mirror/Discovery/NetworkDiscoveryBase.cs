using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Cpp2IlInjected;
using UnityEngine;

namespace Mirror.Discovery
{
	// Token: 0x02000025 RID: 37
	[Token(Token = "0x2000025")]
	[DisallowMultipleComponent]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x55890", Offset = "0x54C90")]
	public abstract class NetworkDiscoveryBase<Request, Response> : MonoBehaviour where Request : NetworkMessage where Response : NetworkMessage
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00002550 File Offset: 0x00000750
		[Token(Token = "0x17000021")]
		public static bool SupportedOnThisPlatform
		{
			[Token(Token = "0x60001AE")]
			[Address(RVA = "0x873820", Offset = "0x872C20", VA = "0x10873820")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00002568 File Offset: 0x00000768
		[Token(Token = "0x60001AF")]
		[Address(RVA = "0x872C60", Offset = "0x872060", VA = "0x10872C60")]
		public static long RandomLong()
		{
			return 0L;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "4")]
		public virtual void Start()
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B1")]
		[Address(RVA = "0x3AE4B0", Offset = "0x3AD8B0", VA = "0x103AE4B0")]
		private void OnApplicationQuit()
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B2")]
		[Address(RVA = "0x3AE4B0", Offset = "0x3AD8B0", VA = "0x103AE4B0")]
		private void OnDisable()
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B3")]
		[Address(RVA = "0x3AE4B0", Offset = "0x3AD8B0", VA = "0x103AE4B0")]
		private void OnDestroy()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B4")]
		[Address(RVA = "0x873270", Offset = "0x872670", VA = "0x10873270")]
		private void Shutdown()
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B5")]
		[Address(RVA = "0x871E40", Offset = "0x871240", VA = "0x10871E40")]
		public void AdvertiseServer()
		{
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x60001B6")]
		[Address(RVA = "0x873050", Offset = "0x872450", VA = "0x10873050")]
		public Task ServerListenAsync()
		{
			return null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x60001B7")]
		[Address(RVA = "0x872EE0", Offset = "0x8722E0", VA = "0x10872EE0")]
		private Task ReceiveRequestAsync(UdpClient udpClient)
		{
			return null;
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001B8")]
		[Address(RVA = "0x8727E0", Offset = "0x871BE0", VA = "0x108727E0", Slot = "5")]
		protected virtual void ProcessClientRequest(Request request, IPEndPoint endpoint)
		{
		}

		// Token: 0x060001B9 RID: 441
		[Token(Token = "0x60001B9")]
		[Address(Slot = "6")]
		protected abstract Response ProcessRequest(Request request, IPEndPoint endpoint);

		// Token: 0x060001BA RID: 442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BA")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void BeginMulticastLock()
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BB")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		private void EndpMulticastLock()
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BC")]
		[Address(RVA = "0x8733E0", Offset = "0x8727E0", VA = "0x108733E0")]
		public void StartDiscovery()
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BD")]
		[Address(RVA = "0x3AE4B0", Offset = "0x3AD8B0", VA = "0x103AE4B0")]
		public void StopDiscovery()
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x60001BE")]
		[Address(RVA = "0x872730", Offset = "0x871B30", VA = "0x10872730")]
		public Task ClientListenAsync()
		{
			return null;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001BF")]
		[Address(RVA = "0x872000", Offset = "0x871400", VA = "0x10872000")]
		public void BroadcastDiscoveryRequest()
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x60001C0")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "7")]
		protected virtual Request GetRequest()
		{
			return null;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000020FA File Offset: 0x000002FA
		[Token(Token = "0x60001C1")]
		[Address(RVA = "0x872D60", Offset = "0x872160", VA = "0x10872D60")]
		private Task ReceiveGameBroadcastAsync(UdpClient udpClient)
		{
			return null;
		}

		// Token: 0x060001C2 RID: 450
		[Token(Token = "0x60001C2")]
		[Address(Slot = "8")]
		protected abstract void ProcessResponse(Response response, IPEndPoint endpoint);

		// Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001C3")]
		[Address(RVA = "0x873780", Offset = "0x872B80", VA = "0x10873780")]
		protected NetworkDiscoveryBase()
		{
		}

		// Token: 0x040000CB RID: 203
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CB")]
		[HideInInspector]
		public long secretHandshake;

		// Token: 0x040000CC RID: 204
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CC")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x55960", Offset = "0x54D60")]
		protected int serverBroadcastListenPort;

		// Token: 0x040000CD RID: 205
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CD")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x559D0", Offset = "0x54DD0")]
		public bool enableActiveDiscovery;

		// Token: 0x040000CE RID: 206
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CE")]
		[SerializeField]
		[Attribute(Name = "TooltipAttribute", RVA = "0x23C0", Offset = "0x17C0")]
		[Attribute(Name = "RangeAttribute", RVA = "0x23C0", Offset = "0x17C0")]
		private float ActiveDiscoveryInterval;

		// Token: 0x040000CF RID: 207
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000CF")]
		public string BroadcastAddress;

		// Token: 0x040000D0 RID: 208
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D0")]
		protected UdpClient serverUdpClient;

		// Token: 0x040000D1 RID: 209
		[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D1")]
		protected UdpClient clientUdpClient;

		// Token: 0x02000026 RID: 38
		[Token(Token = "0x2000026")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ServerListenAsync>d__16 : IAsyncStateMachine
		{
			// Token: 0x060001C4 RID: 452 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C4")]
			[Address(RVA = "0x87A380", Offset = "0x879780", VA = "0x1087A380", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x060001C5 RID: 453 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C5")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000D2 RID: 210
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D2")]
			public int <>1__state;

			// Token: 0x040000D3 RID: 211
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D3")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040000D4 RID: 212
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D4")]
			public NetworkDiscoveryBase<Request, Response> <>4__this;

			// Token: 0x040000D5 RID: 213
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D5")]
			private TaskAwaiter <>u__1;
		}

		// Token: 0x02000027 RID: 39
		[Token(Token = "0x2000027")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ReceiveRequestAsync>d__17 : IAsyncStateMachine
		{
			// Token: 0x060001C6 RID: 454 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C6")]
			[Address(RVA = "0x879A10", Offset = "0x878E10", VA = "0x10879A10", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x060001C7 RID: 455 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C7")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000D6 RID: 214
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D6")]
			public int <>1__state;

			// Token: 0x040000D7 RID: 215
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D7")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040000D8 RID: 216
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D8")]
			public UdpClient udpClient;

			// Token: 0x040000D9 RID: 217
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000D9")]
			public NetworkDiscoveryBase<Request, Response> <>4__this;

			// Token: 0x040000DA RID: 218
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DA")]
			private TaskAwaiter<UdpReceiveResult> <>u__1;
		}

		// Token: 0x02000028 RID: 40
		[Token(Token = "0x2000028")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ClientListenAsync>d__24 : IAsyncStateMachine
		{
			// Token: 0x060001C8 RID: 456 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C8")]
			[Address(RVA = "0x8790B0", Offset = "0x8784B0", VA = "0x108790B0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x060001C9 RID: 457 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001C9")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000DB RID: 219
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DB")]
			public int <>1__state;

			// Token: 0x040000DC RID: 220
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DC")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040000DD RID: 221
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DD")]
			public NetworkDiscoveryBase<Request, Response> <>4__this;

			// Token: 0x040000DE RID: 222
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DE")]
			private TaskAwaiter <>u__1;
		}

		// Token: 0x02000029 RID: 41
		[Token(Token = "0x2000029")]
		[CompilerGenerated]
		[StructLayout(3)]
		private struct <ReceiveGameBroadcastAsync>d__27 : IAsyncStateMachine
		{
			// Token: 0x060001CA RID: 458 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001CA")]
			[Address(RVA = "0x8796C0", Offset = "0x878AC0", VA = "0x108796C0", Slot = "4")]
			private void MoveNext()
			{
			}

			// Token: 0x060001CB RID: 459 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60001CB")]
			[Address(RVA = "0x5DCC70", Offset = "0x5DC070", VA = "0x105DCC70", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			// Token: 0x040000DF RID: 223
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000DF")]
			public int <>1__state;

			// Token: 0x040000E0 RID: 224
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000E0")]
			public AsyncTaskMethodBuilder <>t__builder;

			// Token: 0x040000E1 RID: 225
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000E1")]
			public UdpClient udpClient;

			// Token: 0x040000E2 RID: 226
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000E2")]
			public NetworkDiscoveryBase<Request, Response> <>4__this;

			// Token: 0x040000E3 RID: 227
			[Cpp2IlInjected.FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40000E3")]
			private TaskAwaiter<UdpReceiveResult> <>u__1;
		}
	}
}
