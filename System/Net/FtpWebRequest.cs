using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Implements a File Transfer Protocol (FTP) client.</summary>
	// Token: 0x020001C5 RID: 453
	[Token(Token = "0x20001C5")]
	public sealed class FtpWebRequest : WebRequest
	{
		// Token: 0x060009E1 RID: 2529 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009E1")]
		[Address(RVA = "0x60E8A0", Offset = "0x60DCA0", VA = "0x1060E8A0")]
		internal FtpWebRequest(Uri uri)
		{
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009E2")]
		[Address(RVA = "0x60B840", Offset = "0x60AC40", VA = "0x1060B840")]
		private static Exception GetMustImplement()
		{
			return null;
		}

		/// <summary>Gets or sets a value that is ignored by the <see cref="T:System.Net.FtpWebRequest" /> class.</summary>
		/// <returns>An <see cref="T:System.Int64" /> value that should be ignored.</returns>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00005730 File Offset: 0x00003930
		[Token(Token = "0x170001CB")]
		public override long ContentLength
		{
			[Token(Token = "0x60009E3")]
			[Address(RVA = "0x60EA00", Offset = "0x60DE00", VA = "0x1060EA00", Slot = "13")]
			get
			{
				return 0L;
			}
		}

		/// <summary>Gets or sets the credentials used to communicate with the FTP server.</summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> instance; otherwise, <see langword="null" /> if the property has not been set.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value specified for a set operation is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">An <see cref="T:System.Net.ICredentials" /> of a type other than <see cref="T:System.Net.NetworkCredential" /> was specified for a set operation.</exception>
		/// <exception cref="T:System.InvalidOperationException">A new value was specified for this property for a request that is already in progress.</exception>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001CC")]
		public override ICredentials Credentials
		{
			[Token(Token = "0x60009E4")]
			[Address(RVA = "0x1F1F00", Offset = "0x1F1300", VA = "0x101F1F00", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x60009E5")]
			[Address(RVA = "0x60EB90", Offset = "0x60DF90", VA = "0x1060EB90", Slot = "15")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> that specifies that an SSL connection should be used.</summary>
		/// <returns>
		///   <see langword="true" /> if control and data transmissions are encrypted; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The connection to the FTP server has already been established.</exception>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00005748 File Offset: 0x00003948
		[Token(Token = "0x170001CD")]
		public bool EnableSsl
		{
			[Token(Token = "0x60009E6")]
			[Address(RVA = "0x60EA50", Offset = "0x60DE50", VA = "0x1060EA50")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets an empty <see cref="T:System.Net.WebHeaderCollection" /> object.</summary>
		/// <returns>An empty <see cref="T:System.Net.WebHeaderCollection" /> object.</returns>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001CE")]
		[MonoTODO]
		public override WebHeaderCollection Headers
		{
			[Token(Token = "0x60009E7")]
			[Address(RVA = "0x60EA60", Offset = "0x60DE60", VA = "0x1060EA60", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the command to send to the FTP server.</summary>
		/// <returns>A <see cref="T:System.String" /> value that contains the FTP command to send to the server. The default value is <see cref="F:System.Net.WebRequestMethods.Ftp.DownloadFile" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">A new value was specified for this property for a request that is already in progress.</exception>
		/// <exception cref="T:System.ArgumentException">The method is invalid.  
		/// -or-
		///  The method is not supported.  
		/// -or-
		///  Multiple methods were specified.</exception>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060009E9 RID: 2537 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001CF")]
		public override string Method
		{
			[Token(Token = "0x60009E8")]
			[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x60009E9")]
			[Address(RVA = "0x60EC50", Offset = "0x60E050", VA = "0x1060EC50", Slot = "10")]
			set
			{
			}
		}

		/// <summary>Gets or sets the proxy used to communicate with the FTP server.</summary>
		/// <returns>An <see cref="T:System.Net.IWebProxy" /> instance responsible for communicating with the FTP server. On .NET Core, its value is <see langword="null" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">This property cannot be set to <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">A new value was specified for this property for a request that is already in progress.</exception>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001D0")]
		public override IWebProxy Proxy
		{
			[Token(Token = "0x60009EA")]
			[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360", Slot = "16")]
			get
			{
				return null;
			}
			[Token(Token = "0x60009EB")]
			[Address(RVA = "0x60ED30", Offset = "0x60E130", VA = "0x1060ED30", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets or sets a time-out when reading from or writing to a stream.</summary>
		/// <returns>The number of milliseconds before the reading or writing times out. The default value is 300,000 milliseconds (5 minutes).</returns>
		/// <exception cref="T:System.InvalidOperationException">The request has already been sent.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for a set operation is less than or equal to zero and is not equal to <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x00005760 File Offset: 0x00003960
		[Token(Token = "0x170001D1")]
		public int ReadWriteTimeout
		{
			[Token(Token = "0x60009EC")]
			[Address(RVA = "0x1DD420", Offset = "0x1DC820", VA = "0x101DD420")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the URI requested by this instance.</summary>
		/// <returns>A <see cref="T:System.Uri" /> instance that identifies a resource that is accessed using the File Transfer Protocol.</returns>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D2")]
		public override Uri RequestUri
		{
			[Token(Token = "0x60009ED")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the <see cref="T:System.Net.ServicePoint" /> object used to connect to the FTP server.</summary>
		/// <returns>A <see cref="T:System.Net.ServicePoint" /> object that can be used to customize connection behavior.</returns>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D3")]
		public ServicePoint ServicePoint
		{
			[Token(Token = "0x60009EE")]
			[Address(RVA = "0x60EAC0", Offset = "0x60DEC0", VA = "0x1060EAC0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the number of milliseconds to wait for a request.</summary>
		/// <returns>An <see cref="T:System.Int32" /> value that contains the number of milliseconds to wait before a request times out. The default value is <see cref="F:System.Threading.Timeout.Infinite" />.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified is less than zero and is not <see cref="F:System.Threading.Timeout.Infinite" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">A new value was specified for this property for a request that is already in progress.</exception>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x00005778 File Offset: 0x00003978
		[Token(Token = "0x170001D4")]
		public override int Timeout
		{
			[Token(Token = "0x60009EF")]
			[Address(RVA = "0x1DD370", Offset = "0x1DC770", VA = "0x101DD370", Slot = "18")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D5")]
		private string DataType
		{
			[Token(Token = "0x60009F0")]
			[Address(RVA = "0x60EA10", Offset = "0x60DE10", VA = "0x1060EA10")]
			get
			{
				return null;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00005790 File Offset: 0x00003990
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001D6")]
		private FtpWebRequest.RequestState State
		{
			[Token(Token = "0x60009F1")]
			[Address(RVA = "0x60EAD0", Offset = "0x60DED0", VA = "0x1060EAD0")]
			get
			{
				return FtpWebRequest.RequestState.Before;
			}
			[Token(Token = "0x60009F2")]
			[Address(RVA = "0x60ED50", Offset = "0x60E150", VA = "0x1060ED50")]
			set
			{
			}
		}

		/// <summary>Terminates an asynchronous FTP operation.</summary>
		// Token: 0x060009F3 RID: 2547 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009F3")]
		[Address(RVA = "0x60A3A0", Offset = "0x6097A0", VA = "0x1060A3A0", Slot = "22")]
		public override void Abort()
		{
		}

		/// <summary>Begins sending a request and receiving a response from an FTP server asynchronously.</summary>
		/// <param name="callback">An <see cref="T:System.AsyncCallback" /> delegate that references the method to invoke when the operation is complete.</param>
		/// <param name="state">A user-defined object that contains information about the operation. This object is passed to the <paramref name="callback" /> delegate when the operation completes.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> instance that indicates the status of the operation.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.FtpWebRequest.GetResponse" /> or <see cref="M:System.Net.FtpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" /> has already been called for this instance.</exception>
		// Token: 0x060009F4 RID: 2548 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F4")]
		[Address(RVA = "0x60A9C0", Offset = "0x609DC0", VA = "0x1060A9C0", Slot = "20")]
		public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>Ends a pending asynchronous operation started with <see cref="M:System.Net.FtpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />.</summary>
		/// <param name="asyncResult">The <see cref="T:System.IAsyncResult" /> that was returned when the operation started.</param>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> reference that contains an <see cref="T:System.Net.FtpWebResponse" /> instance. This object contains the FTP server's response to the request.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="asyncResult" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="asyncResult" /> was not obtained by calling <see cref="M:System.Net.FtpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">This method was already called for the operation identified by <paramref name="asyncResult" />.</exception>
		/// <exception cref="T:System.Net.WebException">An error occurred using an HTTP proxy.</exception>
		// Token: 0x060009F5 RID: 2549 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F5")]
		[Address(RVA = "0x60B360", Offset = "0x60A760", VA = "0x1060B360", Slot = "21")]
		public override WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			return null;
		}

		/// <summary>Returns the FTP server response.</summary>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> reference that contains an <see cref="T:System.Net.FtpWebResponse" /> instance. This object contains the FTP server's response to the request.</returns>
		/// <exception cref="T:System.InvalidOperationException">
		///   <see cref="M:System.Net.FtpWebRequest.GetResponse" /> or <see cref="M:System.Net.FtpWebRequest.BeginGetResponse(System.AsyncCallback,System.Object)" /> has already been called for this instance.  
		/// -or-
		///  An HTTP proxy is enabled, and you attempted to use an FTP command other than <see cref="F:System.Net.WebRequestMethods.Ftp.DownloadFile" />, <see cref="F:System.Net.WebRequestMethods.Ftp.ListDirectory" />, or <see cref="F:System.Net.WebRequestMethods.Ftp.ListDirectoryDetails" />.</exception>
		/// <exception cref="T:System.Net.WebException">
		///   <see cref="P:System.Net.FtpWebRequest.EnableSsl" /> is set to <see langword="true" />, but the server does not support this feature.  
		/// -or-
		///  A <see cref="P:System.Net.FtpWebRequest.Timeout" /> was specified and the timeout has expired.</exception>
		// Token: 0x060009F6 RID: 2550 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F6")]
		[Address(RVA = "0x60BF90", Offset = "0x60B390", VA = "0x1060BF90", Slot = "19")]
		public override WebResponse GetResponse()
		{
			return null;
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009F7")]
		[Address(RVA = "0x60BFD0", Offset = "0x60B3D0", VA = "0x1060BFD0")]
		private ServicePoint GetServicePoint()
		{
			return null;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009F8")]
		[Address(RVA = "0x60DCD0", Offset = "0x60D0D0", VA = "0x1060DCD0")]
		private void ResolveHost()
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009F9")]
		[Address(RVA = "0x60D5D0", Offset = "0x60C9D0", VA = "0x1060D5D0")]
		private void ProcessRequest()
		{
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x60E0D0", Offset = "0x60D4D0", VA = "0x1060E0D0")]
		private void SetType()
		{
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x60BBD0", Offset = "0x60AFD0", VA = "0x1060BBD0")]
		private string GetRemoteFolderPath(Uri uri)
		{
			return null;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x60AC30", Offset = "0x60A030", VA = "0x1060AC30")]
		private void CWDAndSetFileName(Uri uri)
		{
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009FD")]
		[Address(RVA = "0x60CE40", Offset = "0x60C240", VA = "0x1060CE40")]
		private void ProcessMethod()
		{
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009FE")]
		[Address(RVA = "0x60B140", Offset = "0x60A540", VA = "0x1060B140")]
		private void CloseControlConnection()
		{
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60009FF")]
		[Address(RVA = "0x60B1C0", Offset = "0x60A5C0", VA = "0x1060B1C0")]
		internal void CloseDataConnection()
		{
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A00")]
		[Address(RVA = "0x60B0A0", Offset = "0x60A4A0", VA = "0x1060B0A0")]
		private void CloseConnection()
		{
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A01")]
		[Address(RVA = "0x60D860", Offset = "0x60CC60", VA = "0x1060D860")]
		private void ProcessSimpleMethod()
		{
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A02")]
		[Address(RVA = "0x60E3A0", Offset = "0x60D7A0", VA = "0x1060E3A0")]
		private void UploadData()
		{
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A03")]
		[Address(RVA = "0x60B290", Offset = "0x60A690", VA = "0x1060B290")]
		private void DownloadData()
		{
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A04")]
		[Address(RVA = "0x60B030", Offset = "0x60A430", VA = "0x1060B030")]
		private void CheckRequestStarted()
		{
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A05")]
		[Address(RVA = "0x60C6E0", Offset = "0x60BAE0", VA = "0x1060C6E0")]
		private void OpenControlConnection()
		{
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A06")]
		[Address(RVA = "0x60B6D0", Offset = "0x60AAD0", VA = "0x1060B6D0")]
		private static string GetInitialPath(FtpStatus status)
		{
			return null;
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A07")]
		[Address(RVA = "0x60E1D0", Offset = "0x60D5D0", VA = "0x1060E1D0")]
		private Socket SetupPassiveConnection(string statusDescription, bool ipv6)
		{
			return null;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000057A8 File Offset: 0x000039A8
		[Token(Token = "0x6000A08")]
		[Address(RVA = "0x60B880", Offset = "0x60AC80", VA = "0x1060B880")]
		private int GetPortV4(string responseString)
		{
			return 0;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000057C0 File Offset: 0x000039C0
		[Token(Token = "0x6000A09")]
		[Address(RVA = "0x60BA60", Offset = "0x60AE60", VA = "0x1060BA60")]
		private int GetPortV6(string responseString)
		{
			return 0;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A0A")]
		[Address(RVA = "0x60B5D0", Offset = "0x60A9D0", VA = "0x1060B5D0")]
		private string FormatAddress(IPAddress address, int Port)
		{
			return null;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A0B")]
		[Address(RVA = "0x60B500", Offset = "0x60A900", VA = "0x1060B500")]
		private string FormatAddressV6(IPAddress address, int port)
		{
			return null;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A0C")]
		[Address(RVA = "0x60B1F0", Offset = "0x60A5F0", VA = "0x1060B1F0")]
		private Exception CreateExceptionFromResponse(FtpStatus status)
		{
			return null;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A0D")]
		[Address(RVA = "0x60E050", Offset = "0x60D450", VA = "0x1060E050")]
		internal void SetTransferCompleted()
		{
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A0E")]
		[Address(RVA = "0x60CE20", Offset = "0x60C220", VA = "0x1060CE20")]
		internal void OperationCompleted()
		{
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A0F")]
		[Address(RVA = "0x60E020", Offset = "0x60D420", VA = "0x1060E020")]
		private void SetCompleteWithError(Exception exc)
		{
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A10")]
		[Address(RVA = "0x60C0D0", Offset = "0x60B4D0", VA = "0x1060C0D0")]
		private Socket InitDataConnection()
		{
			return null;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A11")]
		[Address(RVA = "0x60CAE0", Offset = "0x60BEE0", VA = "0x1060CAE0")]
		private void OpenDataConnection()
		{
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A12")]
		[Address(RVA = "0x60A520", Offset = "0x609920", VA = "0x1060A520")]
		private void Authenticate()
		{
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A13")]
		[Address(RVA = "0x60DFA0", Offset = "0x60D3A0", VA = "0x1060DFA0")]
		private FtpStatus SendCommand(string command, params string[] parameters)
		{
			return null;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A14")]
		[Address(RVA = "0x60DDC0", Offset = "0x60D1C0", VA = "0x1060DDC0")]
		private FtpStatus SendCommand(bool waitResponse, string command, params string[] parameters)
		{
			return null;
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A15")]
		[Address(RVA = "0x60DFC0", Offset = "0x60D3C0", VA = "0x1060DFC0")]
		internal static FtpStatus ServiceNotAvailable()
		{
			return null;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000A16")]
		[Address(RVA = "0x60BD40", Offset = "0x60B140", VA = "0x1060BD40")]
		internal FtpStatus GetResponseStatus()
		{
			return null;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A17")]
		[Address(RVA = "0x60C610", Offset = "0x60BA10", VA = "0x1060C610")]
		private void InitiateSecureConnection(ref Stream stream)
		{
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x000057D8 File Offset: 0x000039D8
		[Token(Token = "0x6000A18")]
		[Address(RVA = "0x60ADA0", Offset = "0x60A1A0", VA = "0x1060ADA0")]
		internal bool ChangeToSSLSocket(ref Stream stream)
		{
			return default(bool);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x000057F0 File Offset: 0x000039F0
		[Token(Token = "0x6000A19")]
		[Address(RVA = "0x60C040", Offset = "0x60B440", VA = "0x1060C040")]
		private bool InFinalState()
		{
			return default(bool);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00005808 File Offset: 0x00003A08
		[Token(Token = "0x6000A1A")]
		[Address(RVA = "0x60C080", Offset = "0x60B480", VA = "0x1060C080")]
		private bool InProgress()
		{
			return default(bool);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A1B")]
		[Address(RVA = "0x60AFC0", Offset = "0x60A3C0", VA = "0x1060AFC0")]
		internal void CheckIfAborted()
		{
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A1C")]
		[Address(RVA = "0x60AF30", Offset = "0x60A330", VA = "0x1060AF30")]
		private void CheckFinalState()
		{
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000A1D")]
		[Address(RVA = "0x60E460", Offset = "0x60D860", VA = "0x1060E460")]
		static FtpWebRequest()
		{
		}

		// Token: 0x040006B3 RID: 1715
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40006B3")]
		private Uri requestUri;

		// Token: 0x040006B4 RID: 1716
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40006B4")]
		private string file_name;

		// Token: 0x040006B5 RID: 1717
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40006B5")]
		private ServicePoint servicePoint;

		// Token: 0x040006B6 RID: 1718
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40006B6")]
		private Stream origDataStream;

		// Token: 0x040006B7 RID: 1719
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40006B7")]
		private Stream dataStream;

		// Token: 0x040006B8 RID: 1720
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40006B8")]
		private Stream controlStream;

		// Token: 0x040006B9 RID: 1721
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40006B9")]
		private StreamReader controlReader;

		// Token: 0x040006BA RID: 1722
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40006BA")]
		private NetworkCredential credentials;

		// Token: 0x040006BB RID: 1723
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40006BB")]
		private IPHostEntry hostEntry;

		// Token: 0x040006BC RID: 1724
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40006BC")]
		private IPEndPoint localEndPoint;

		// Token: 0x040006BD RID: 1725
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x40006BD")]
		private IPEndPoint remoteEndPoint;

		// Token: 0x040006BE RID: 1726
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x40006BE")]
		private IWebProxy proxy;

		// Token: 0x040006BF RID: 1727
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x40006BF")]
		private int timeout;

		// Token: 0x040006C0 RID: 1728
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x40006C0")]
		private int rwTimeout;

		// Token: 0x040006C1 RID: 1729
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x40006C1")]
		private long offset;

		// Token: 0x040006C2 RID: 1730
		[FieldOffset(Offset = "0x60")]
		[Token(Token = "0x40006C2")]
		private bool binary;

		// Token: 0x040006C3 RID: 1731
		[FieldOffset(Offset = "0x61")]
		[Token(Token = "0x40006C3")]
		private bool enableSsl;

		// Token: 0x040006C4 RID: 1732
		[FieldOffset(Offset = "0x62")]
		[Token(Token = "0x40006C4")]
		private bool usePassive;

		// Token: 0x040006C5 RID: 1733
		[FieldOffset(Offset = "0x63")]
		[Token(Token = "0x40006C5")]
		private bool keepAlive;

		// Token: 0x040006C6 RID: 1734
		[FieldOffset(Offset = "0x64")]
		[Token(Token = "0x40006C6")]
		private string method;

		// Token: 0x040006C7 RID: 1735
		[FieldOffset(Offset = "0x68")]
		[Token(Token = "0x40006C7")]
		private string renameTo;

		// Token: 0x040006C8 RID: 1736
		[FieldOffset(Offset = "0x6C")]
		[Token(Token = "0x40006C8")]
		private object locker;

		// Token: 0x040006C9 RID: 1737
		[FieldOffset(Offset = "0x70")]
		[Token(Token = "0x40006C9")]
		private FtpWebRequest.RequestState requestState;

		// Token: 0x040006CA RID: 1738
		[FieldOffset(Offset = "0x74")]
		[Token(Token = "0x40006CA")]
		private FtpAsyncResult asyncResult;

		// Token: 0x040006CB RID: 1739
		[FieldOffset(Offset = "0x78")]
		[Token(Token = "0x40006CB")]
		private FtpWebResponse ftpResponse;

		// Token: 0x040006CC RID: 1740
		[FieldOffset(Offset = "0x7C")]
		[Token(Token = "0x40006CC")]
		private Stream requestStream;

		// Token: 0x040006CD RID: 1741
		[FieldOffset(Offset = "0x80")]
		[Token(Token = "0x40006CD")]
		private string initial_path;

		// Token: 0x040006CE RID: 1742
		[Token(Token = "0x40006CE")]
		private static readonly string[] supportedCommands;

		// Token: 0x040006CF RID: 1743
		[FieldOffset(Offset = "0x84")]
		[Token(Token = "0x40006CF")]
		private Encoding dataEncoding;

		// Token: 0x020001C6 RID: 454
		[Token(Token = "0x20001C6")]
		private enum RequestState
		{
			// Token: 0x040006D1 RID: 1745
			[Token(Token = "0x40006D1")]
			Before,
			// Token: 0x040006D2 RID: 1746
			[Token(Token = "0x40006D2")]
			Scheduled,
			// Token: 0x040006D3 RID: 1747
			[Token(Token = "0x40006D3")]
			Connecting,
			// Token: 0x040006D4 RID: 1748
			[Token(Token = "0x40006D4")]
			Authenticating,
			// Token: 0x040006D5 RID: 1749
			[Token(Token = "0x40006D5")]
			OpeningData,
			// Token: 0x040006D6 RID: 1750
			[Token(Token = "0x40006D6")]
			TransferInProgress,
			// Token: 0x040006D7 RID: 1751
			[Token(Token = "0x40006D7")]
			Finished,
			// Token: 0x040006D8 RID: 1752
			[Token(Token = "0x40006D8")]
			Aborted,
			// Token: 0x040006D9 RID: 1753
			[Token(Token = "0x40006D9")]
			Error
		}
	}
}
