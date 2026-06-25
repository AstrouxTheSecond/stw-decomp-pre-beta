using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Specifies the status codes returned for a File Transfer Protocol (FTP) operation.</summary>
	// Token: 0x02000166 RID: 358
	[Token(Token = "0x2000166")]
	public enum FtpStatusCode
	{
		/// <summary>Included for completeness, this value is never returned by servers.</summary>
		// Token: 0x040004E0 RID: 1248
		[Token(Token = "0x40004E0")]
		Undefined,
		/// <summary>Specifies that the response contains a restart marker reply. The text of the description that accompanies this status contains the user data stream marker and the server marker.</summary>
		// Token: 0x040004E1 RID: 1249
		[Token(Token = "0x40004E1")]
		RestartMarker = 110,
		/// <summary>Specifies that the service is not available now; try your request later.</summary>
		// Token: 0x040004E2 RID: 1250
		[Token(Token = "0x40004E2")]
		ServiceTemporarilyNotAvailable = 120,
		/// <summary>Specifies that the data connection is already open and the requested transfer is starting.</summary>
		// Token: 0x040004E3 RID: 1251
		[Token(Token = "0x40004E3")]
		DataAlreadyOpen = 125,
		/// <summary>Specifies that the server is opening the data connection.</summary>
		// Token: 0x040004E4 RID: 1252
		[Token(Token = "0x40004E4")]
		OpeningData = 150,
		/// <summary>Specifies that the command completed successfully.</summary>
		// Token: 0x040004E5 RID: 1253
		[Token(Token = "0x40004E5")]
		CommandOK = 200,
		/// <summary>Specifies that the command is not implemented by the server because it is not needed.</summary>
		// Token: 0x040004E6 RID: 1254
		[Token(Token = "0x40004E6")]
		CommandExtraneous = 202,
		/// <summary>Specifies the status of a directory.</summary>
		// Token: 0x040004E7 RID: 1255
		[Token(Token = "0x40004E7")]
		DirectoryStatus = 212,
		/// <summary>Specifies the status of a file.</summary>
		// Token: 0x040004E8 RID: 1256
		[Token(Token = "0x40004E8")]
		FileStatus,
		/// <summary>Specifies the system type name using the system names published in the Assigned Numbers document published by the Internet Assigned Numbers Authority.</summary>
		// Token: 0x040004E9 RID: 1257
		[Token(Token = "0x40004E9")]
		SystemType = 215,
		/// <summary>Specifies that the server is ready for a user login operation.</summary>
		// Token: 0x040004EA RID: 1258
		[Token(Token = "0x40004EA")]
		SendUserCommand = 220,
		/// <summary>Specifies that the server is closing the control connection.</summary>
		// Token: 0x040004EB RID: 1259
		[Token(Token = "0x40004EB")]
		ClosingControl,
		/// <summary>Specifies that the server is closing the data connection and that the requested file action was successful.</summary>
		// Token: 0x040004EC RID: 1260
		[Token(Token = "0x40004EC")]
		ClosingData = 226,
		/// <summary>Specifies that the server is entering passive mode.</summary>
		// Token: 0x040004ED RID: 1261
		[Token(Token = "0x40004ED")]
		EnteringPassive,
		/// <summary>Specifies that the user is logged in and can send commands.</summary>
		// Token: 0x040004EE RID: 1262
		[Token(Token = "0x40004EE")]
		LoggedInProceed = 230,
		/// <summary>Specifies that the server accepts the authentication mechanism specified by the client, and the exchange of security data is complete.</summary>
		// Token: 0x040004EF RID: 1263
		[Token(Token = "0x40004EF")]
		ServerWantsSecureSession = 234,
		/// <summary>Specifies that the requested file action completed successfully.</summary>
		// Token: 0x040004F0 RID: 1264
		[Token(Token = "0x40004F0")]
		FileActionOK = 250,
		/// <summary>Specifies that the requested path name was created.</summary>
		// Token: 0x040004F1 RID: 1265
		[Token(Token = "0x40004F1")]
		PathnameCreated = 257,
		/// <summary>Specifies that the server expects a password to be supplied.</summary>
		// Token: 0x040004F2 RID: 1266
		[Token(Token = "0x40004F2")]
		SendPasswordCommand = 331,
		/// <summary>Specifies that the server requires a login account to be supplied.</summary>
		// Token: 0x040004F3 RID: 1267
		[Token(Token = "0x40004F3")]
		NeedLoginAccount,
		/// <summary>Specifies that the requested file action requires additional information.</summary>
		// Token: 0x040004F4 RID: 1268
		[Token(Token = "0x40004F4")]
		FileCommandPending = 350,
		/// <summary>Specifies that the service is not available.</summary>
		// Token: 0x040004F5 RID: 1269
		[Token(Token = "0x40004F5")]
		ServiceNotAvailable = 421,
		/// <summary>Specifies that the data connection cannot be opened.</summary>
		// Token: 0x040004F6 RID: 1270
		[Token(Token = "0x40004F6")]
		CantOpenData = 425,
		/// <summary>Specifies that the connection has been closed.</summary>
		// Token: 0x040004F7 RID: 1271
		[Token(Token = "0x40004F7")]
		ConnectionClosed,
		/// <summary>Specifies that the requested action cannot be performed on the specified file because the file is not available or is being used.</summary>
		// Token: 0x040004F8 RID: 1272
		[Token(Token = "0x40004F8")]
		ActionNotTakenFileUnavailableOrBusy = 450,
		/// <summary>Specifies that an error occurred that prevented the request action from completing.</summary>
		// Token: 0x040004F9 RID: 1273
		[Token(Token = "0x40004F9")]
		ActionAbortedLocalProcessingError,
		/// <summary>Specifies that the requested action cannot be performed because there is not enough space on the server.</summary>
		// Token: 0x040004FA RID: 1274
		[Token(Token = "0x40004FA")]
		ActionNotTakenInsufficientSpace,
		/// <summary>Specifies that the command has a syntax error or is not a command recognized by the server.</summary>
		// Token: 0x040004FB RID: 1275
		[Token(Token = "0x40004FB")]
		CommandSyntaxError = 500,
		/// <summary>Specifies that one or more command arguments has a syntax error.</summary>
		// Token: 0x040004FC RID: 1276
		[Token(Token = "0x40004FC")]
		ArgumentSyntaxError,
		/// <summary>Specifies that the command is not implemented by the FTP server.</summary>
		// Token: 0x040004FD RID: 1277
		[Token(Token = "0x40004FD")]
		CommandNotImplemented,
		/// <summary>Specifies that the sequence of commands is not in the correct order.</summary>
		// Token: 0x040004FE RID: 1278
		[Token(Token = "0x40004FE")]
		BadCommandSequence,
		/// <summary>Specifies that login information must be sent to the server.</summary>
		// Token: 0x040004FF RID: 1279
		[Token(Token = "0x40004FF")]
		NotLoggedIn = 530,
		/// <summary>Specifies that a user account on the server is required.</summary>
		// Token: 0x04000500 RID: 1280
		[Token(Token = "0x4000500")]
		AccountNeeded = 532,
		/// <summary>Specifies that the requested action cannot be performed on the specified file because the file is not available.</summary>
		// Token: 0x04000501 RID: 1281
		[Token(Token = "0x4000501")]
		ActionNotTakenFileUnavailable = 550,
		/// <summary>Specifies that the requested action cannot be taken because the specified page type is unknown. Page types are described in RFC 959 Section 3.1.2.3</summary>
		// Token: 0x04000502 RID: 1282
		[Token(Token = "0x4000502")]
		ActionAbortedUnknownPageType,
		/// <summary>Specifies that the requested action cannot be performed.</summary>
		// Token: 0x04000503 RID: 1283
		[Token(Token = "0x4000503")]
		FileActionAborted,
		/// <summary>Specifies that the requested action cannot be performed on the specified file.</summary>
		// Token: 0x04000504 RID: 1284
		[Token(Token = "0x4000504")]
		ActionNotTakenFilenameNotAllowed
	}
}
