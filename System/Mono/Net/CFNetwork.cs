using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using Cpp2IlInjected;

namespace Mono.Net
{
	// Token: 0x0200004A RID: 74
	[Token(Token = "0x200004A")]
	internal static class CFNetwork
	{
		// Token: 0x06000105 RID: 261
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x5D2A10", Offset = "0x5D1E10", VA = "0x105D2A10")]
		private static extern IntPtr CFNetworkCopyProxiesForAutoConfigurationScriptSequential(IntPtr proxyAutoConfigurationScript, IntPtr targetURL, out IntPtr error);

		// Token: 0x06000106 RID: 262
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x5D31E0", Offset = "0x5D25E0", VA = "0x105D31E0")]
		private static extern IntPtr CFNetworkExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, IntPtr targetURL, CFNetwork.CFProxyAutoConfigurationResultCallback cb, ref CFStreamClientContext clientContext);

		// Token: 0x06000107 RID: 263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x5D2A70", Offset = "0x5D1E70", VA = "0x105D2A70")]
		private static void CFNetworkCopyProxiesForAutoConfigurationScriptThread()
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x5D2DA0", Offset = "0x5D21A0", VA = "0x105D2DA0")]
		private static IntPtr CFNetworkCopyProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, IntPtr targetURL, out IntPtr error)
		{
			return 0;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x5D3260", Offset = "0x5D2660", VA = "0x105D3260")]
		private static CFArray CopyProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, CFUrl targetURL)
		{
			return null;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x5D38D0", Offset = "0x5D2CD0", VA = "0x105D38D0")]
		public static CFProxy[] GetProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, CFUrl targetURL)
		{
			return null;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x5D37C0", Offset = "0x5D2BC0", VA = "0x105D37C0")]
		public static CFProxy[] GetProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, Uri targetUri)
		{
			return null;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x5D3410", Offset = "0x5D2810", VA = "0x105D3410")]
		public static CFProxy[] ExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, Uri targetURL)
		{
			return null;
		}

		// Token: 0x0600010D RID: 269
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x5D3120", Offset = "0x5D2520", VA = "0x105D3120")]
		private static extern IntPtr CFNetworkCopyProxiesForURL(IntPtr url, IntPtr proxySettings);

		// Token: 0x0600010E RID: 270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x5D3310", Offset = "0x5D2710", VA = "0x105D3310")]
		private static CFArray CopyProxiesForURL(CFUrl url, CFDictionary proxySettings)
		{
			return null;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x5D3BA0", Offset = "0x5D2FA0", VA = "0x105D3BA0")]
		public static CFProxy[] GetProxiesForURL(CFUrl url, CFProxySettings proxySettings)
		{
			return null;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x5D3ED0", Offset = "0x5D32D0", VA = "0x105D3ED0")]
		public static CFProxy[] GetProxiesForUri(Uri uri, CFProxySettings proxySettings)
		{
			return null;
		}

		// Token: 0x06000111 RID: 273
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x5D3180", Offset = "0x5D2580", VA = "0x105D3180")]
		private static extern IntPtr CFNetworkCopySystemProxySettings();

		// Token: 0x06000112 RID: 274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x5D3FC0", Offset = "0x5D33C0", VA = "0x105D3FC0")]
		public static CFProxySettings GetSystemProxySettings()
		{
			return null;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x5D3780", Offset = "0x5D2B80", VA = "0x105D3780")]
		public static IWebProxy GetDefaultProxy()
		{
			return null;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x5D40A0", Offset = "0x5D34A0", VA = "0x105D40A0")]
		static CFNetwork()
		{
		}

		// Token: 0x04000092 RID: 146
		[Token(Token = "0x4000092")]
		private static object lock_obj;

		// Token: 0x04000093 RID: 147
		[Token(Token = "0x4000093")]
		private static Queue<CFNetwork.GetProxyData> get_proxy_queue;

		// Token: 0x04000094 RID: 148
		[Token(Token = "0x4000094")]
		private static AutoResetEvent proxy_event;

		// Token: 0x0200004B RID: 75
		[Token(Token = "0x200004B")]
		private class GetProxyData : IDisposable
		{
			// Token: 0x06000115 RID: 277 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000115")]
			[Address(RVA = "0x5D7E10", Offset = "0x5D7210", VA = "0x105D7E10", Slot = "4")]
			public void Dispose()
			{
			}

			// Token: 0x06000116 RID: 278 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000116")]
			[Address(RVA = "0x5D7E40", Offset = "0x5D7240", VA = "0x105D7E40")]
			public GetProxyData()
			{
			}

			// Token: 0x04000095 RID: 149
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000095")]
			public IntPtr script;

			// Token: 0x04000096 RID: 150
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000096")]
			public IntPtr targetUri;

			// Token: 0x04000097 RID: 151
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000097")]
			public IntPtr error;

			// Token: 0x04000098 RID: 152
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x4000098")]
			public IntPtr result;

			// Token: 0x04000099 RID: 153
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000099")]
			public ManualResetEvent evt;
		}

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000118 RID: 280
		[Token(Token = "0x200004C")]
		private delegate void CFProxyAutoConfigurationResultCallback(IntPtr client, IntPtr proxyList, IntPtr error);

		// Token: 0x0200004D RID: 77
		[Token(Token = "0x200004D")]
		private class CFWebProxy : IWebProxy
		{
			// Token: 0x0600011B RID: 283 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600011B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public CFWebProxy()
			{
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x0600011C RID: 284 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000019")]
			public ICredentials Credentials
			{
				[Token(Token = "0x600011C")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x0600011D RID: 285 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600011D")]
			[Address(RVA = "0x5D6190", Offset = "0x5D5590", VA = "0x105D6190")]
			private static Uri GetProxyUri(CFProxy proxy, out NetworkCredential credentials)
			{
				return null;
			}

			// Token: 0x0600011E RID: 286 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600011E")]
			[Address(RVA = "0x5D6030", Offset = "0x5D5430", VA = "0x105D6030")]
			private static Uri GetProxyUriFromScript(IntPtr script, Uri targetUri, out NetworkCredential credentials)
			{
				return null;
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600011F")]
			[Address(RVA = "0x5D5FD0", Offset = "0x5D53D0", VA = "0x105D5FD0")]
			private static Uri ExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, Uri targetUri, out NetworkCredential credentials)
			{
				return null;
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000120")]
			[Address(RVA = "0x5D6A10", Offset = "0x5D5E10", VA = "0x105D6A10")]
			private static Uri SelectProxy(CFProxy[] proxies, Uri targetUri, out NetworkCredential credentials)
			{
				return null;
			}

			// Token: 0x06000121 RID: 289 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000121")]
			[Address(RVA = "0x5D65C0", Offset = "0x5D59C0", VA = "0x105D65C0", Slot = "4")]
			public Uri GetProxy(Uri targetUri)
			{
				return null;
			}

			// Token: 0x06000122 RID: 290 RVA: 0x00002400 File Offset: 0x00000600
			[Token(Token = "0x6000122")]
			[Address(RVA = "0x5D6950", Offset = "0x5D5D50", VA = "0x105D6950", Slot = "5")]
			public bool IsBypassed(Uri targetUri)
			{
				return default(bool);
			}

			// Token: 0x0400009A RID: 154
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400009A")]
			private ICredentials credentials;

			// Token: 0x0400009B RID: 155
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400009B")]
			private bool userSpecified;
		}

		// Token: 0x0200004E RID: 78
		[Token(Token = "0x200004E")]
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			// Token: 0x06000123 RID: 291 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000123")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c__DisplayClass13_0()
			{
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000124")]
			[Address(RVA = "0x5DE310", Offset = "0x5DD710", VA = "0x105DE310")]
			internal void <ExecuteProxyAutoConfigurationURL>b__0(IntPtr client, IntPtr proxyList, IntPtr error)
			{
			}

			// Token: 0x0400009C RID: 156
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400009C")]
			public CFProxy[] proxies;

			// Token: 0x0400009D RID: 157
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400009D")]
			public CFRunLoop runLoop;
		}
	}
}
