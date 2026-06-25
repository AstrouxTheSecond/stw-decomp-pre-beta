using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides simple domain name resolution functionality.</summary>
	// Token: 0x020001BE RID: 446
	[Token(Token = "0x20001BE")]
	public static class Dns
	{
		// Token: 0x060009A4 RID: 2468 RVA: 0x00005598 File Offset: 0x00003798
		[Token(Token = "0x60009A4")]
		[Address(RVA = "0x6061C0", Offset = "0x6055C0", VA = "0x106061C0")]
		private static bool GetHostByName_internal(string host, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint)
		{
			return default(bool);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x000055B0 File Offset: 0x000037B0
		[Token(Token = "0x60009A5")]
		[Address(RVA = "0x606060", Offset = "0x605460", VA = "0x10606060")]
		private static bool GetHostByAddr_internal(string addr, out string h_name, out string[] h_aliases, out string[] h_addr_list, int hint)
		{
			return default(bool);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x000055C8 File Offset: 0x000037C8
		[Token(Token = "0x60009A6")]
		[Address(RVA = "0x606690", Offset = "0x605A90", VA = "0x10606690")]
		private static bool GetHostName_internal(out string h_name)
		{
			return default(bool);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009A7")]
		[Address(RVA = "0x605E80", Offset = "0x605280", VA = "0x10605E80")]
		private static void Error_11001(string hostName)
		{
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A8")]
		[Address(RVA = "0x6066D0", Offset = "0x605AD0", VA = "0x106066D0")]
		private static IPHostEntry hostent_to_IPHostEntry(string originalHostName, string h_name, string[] h_aliases, string[] h_addrlist)
		{
			return null;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009A9")]
		[Address(RVA = "0x606080", Offset = "0x605480", VA = "0x10606080")]
		private static IPHostEntry GetHostByAddressFromString(string address, bool parse)
		{
			return null;
		}

		/// <summary>Resolves a host name or IP address to an <see cref="T:System.Net.IPHostEntry" /> instance.</summary>
		/// <param name="hostNameOrAddress">The host name or IP address to resolve.</param>
		/// <returns>An <see cref="T:System.Net.IPHostEntry" /> instance that contains address information about the host specified in <paramref name="hostNameOrAddress" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="hostNameOrAddress" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="hostNameOrAddress" /> parameter is greater than 255 characters.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error was encountered when resolving the <paramref name="hostNameOrAddress" /> parameter.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="hostNameOrAddress" /> parameter is an invalid IP address.</exception>
		// Token: 0x060009AA RID: 2474 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AA")]
		[Address(RVA = "0x6062B0", Offset = "0x6056B0", VA = "0x106062B0")]
		public static IPHostEntry GetHostEntry(string hostNameOrAddress)
		{
			return null;
		}

		/// <summary>Resolves an IP address to an <see cref="T:System.Net.IPHostEntry" /> instance.</summary>
		/// <param name="address">An IP address.</param>
		/// <returns>An <see cref="T:System.Net.IPHostEntry" /> instance that contains address information about the host specified in <paramref name="address" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="address" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error is encountered when resolving <paramref name="address" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="address" /> is an invalid IP address.</exception>
		// Token: 0x060009AB RID: 2475 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AB")]
		[Address(RVA = "0x606560", Offset = "0x605960", VA = "0x10606560")]
		public static IPHostEntry GetHostEntry(IPAddress address)
		{
			return null;
		}

		/// <summary>Returns the Internet Protocol (IP) addresses for the specified host.</summary>
		/// <param name="hostNameOrAddress">The host name or IP address to resolve.</param>
		/// <returns>An array of type <see cref="T:System.Net.IPAddress" /> that holds the IP addresses for the host that is specified by the <paramref name="hostNameOrAddress" /> parameter.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="hostNameOrAddress" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="hostNameOrAddress" /> is greater than 255 characters.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error is encountered when resolving <paramref name="hostNameOrAddress" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="hostNameOrAddress" /> is an invalid IP address.</exception>
		// Token: 0x060009AC RID: 2476 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AC")]
		[Address(RVA = "0x605EE0", Offset = "0x6052E0", VA = "0x10605EE0")]
		public static IPAddress[] GetHostAddresses(string hostNameOrAddress)
		{
			return null;
		}

		/// <summary>Gets the DNS information for the specified DNS host name.</summary>
		/// <param name="hostName">The DNS name of the host.</param>
		/// <returns>An <see cref="T:System.Net.IPHostEntry" /> object that contains host information for the address specified in <paramref name="hostName" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="hostName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The length of <paramref name="hostName" /> is greater than 255 characters.</exception>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error is encountered when resolving <paramref name="hostName" />.</exception>
		// Token: 0x060009AD RID: 2477 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AD")]
		[Address(RVA = "0x6061E0", Offset = "0x6055E0", VA = "0x106061E0")]
		[Obsolete]
		public static IPHostEntry GetHostByName(string hostName)
		{
			return null;
		}

		/// <summary>Gets the host name of the local computer.</summary>
		/// <returns>A string that contains the DNS host name of the local computer.</returns>
		/// <exception cref="T:System.Net.Sockets.SocketException">An error is encountered when resolving the local host name.</exception>
		// Token: 0x060009AE RID: 2478 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009AE")]
		[Address(RVA = "0x6066A0", Offset = "0x605AA0", VA = "0x106066A0")]
		public static string GetHostName()
		{
			return null;
		}
	}
}
