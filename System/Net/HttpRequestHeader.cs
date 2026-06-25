using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>The HTTP headers that may be specified in a client request.</summary>
	// Token: 0x02000168 RID: 360
	[Token(Token = "0x2000168")]
	public enum HttpRequestHeader
	{
		/// <summary>The Cache-Control header, which specifies directives that must be obeyed by all cache control mechanisms along the request/response chain.</summary>
		// Token: 0x04000506 RID: 1286
		[Token(Token = "0x4000506")]
		CacheControl,
		/// <summary>The Connection header, which specifies options that are desired for a particular connection.</summary>
		// Token: 0x04000507 RID: 1287
		[Token(Token = "0x4000507")]
		Connection,
		/// <summary>The Date header, which specifies the date and time at which the request originated.</summary>
		// Token: 0x04000508 RID: 1288
		[Token(Token = "0x4000508")]
		Date,
		/// <summary>The Keep-Alive header, which specifies a parameter used into order to maintain a persistent connection.</summary>
		// Token: 0x04000509 RID: 1289
		[Token(Token = "0x4000509")]
		KeepAlive,
		/// <summary>The Pragma header, which specifies implementation-specific directives that might apply to any agent along the request/response chain.</summary>
		// Token: 0x0400050A RID: 1290
		[Token(Token = "0x400050A")]
		Pragma,
		/// <summary>The Trailer header, which specifies the header fields present in the trailer of a message encoded with chunked transfer-coding.</summary>
		// Token: 0x0400050B RID: 1291
		[Token(Token = "0x400050B")]
		Trailer,
		/// <summary>The Transfer-Encoding header, which specifies what (if any) type of transformation that has been applied to the message body.</summary>
		// Token: 0x0400050C RID: 1292
		[Token(Token = "0x400050C")]
		TransferEncoding,
		/// <summary>The Upgrade header, which specifies additional communications protocols that the client supports.</summary>
		// Token: 0x0400050D RID: 1293
		[Token(Token = "0x400050D")]
		Upgrade,
		/// <summary>The Via header, which specifies intermediate protocols to be used by gateway and proxy agents.</summary>
		// Token: 0x0400050E RID: 1294
		[Token(Token = "0x400050E")]
		Via,
		/// <summary>The Warning header, which specifies additional information about that status or transformation of a message that might not be reflected in the message.</summary>
		// Token: 0x0400050F RID: 1295
		[Token(Token = "0x400050F")]
		Warning,
		/// <summary>The Allow header, which specifies the set of HTTP methods supported.</summary>
		// Token: 0x04000510 RID: 1296
		[Token(Token = "0x4000510")]
		Allow,
		/// <summary>The Content-Length header, which specifies the length, in bytes, of the accompanying body data.</summary>
		// Token: 0x04000511 RID: 1297
		[Token(Token = "0x4000511")]
		ContentLength,
		/// <summary>The Content-Type header, which specifies the MIME type of the accompanying body data.</summary>
		// Token: 0x04000512 RID: 1298
		[Token(Token = "0x4000512")]
		ContentType,
		/// <summary>The Content-Encoding header, which specifies the encodings that have been applied to the accompanying body data.</summary>
		// Token: 0x04000513 RID: 1299
		[Token(Token = "0x4000513")]
		ContentEncoding,
		/// <summary>The Content-Langauge header, which specifies the natural language(s) of the accompanying body data.</summary>
		// Token: 0x04000514 RID: 1300
		[Token(Token = "0x4000514")]
		ContentLanguage,
		/// <summary>The Content-Location header, which specifies a URI from which the accompanying body may be obtained.</summary>
		// Token: 0x04000515 RID: 1301
		[Token(Token = "0x4000515")]
		ContentLocation,
		/// <summary>The Content-MD5 header, which specifies the MD5 digest of the accompanying body data, for the purpose of providing an end-to-end message integrity check.</summary>
		// Token: 0x04000516 RID: 1302
		[Token(Token = "0x4000516")]
		ContentMd5,
		/// <summary>The Content-Range header, which specifies where in the full body the accompanying partial body data should be applied.</summary>
		// Token: 0x04000517 RID: 1303
		[Token(Token = "0x4000517")]
		ContentRange,
		/// <summary>The Expires header, which specifies the date and time after which the accompanying body data should be considered stale.</summary>
		// Token: 0x04000518 RID: 1304
		[Token(Token = "0x4000518")]
		Expires,
		/// <summary>The Last-Modified header, which specifies the date and time at which the accompanying body data was last modified.</summary>
		// Token: 0x04000519 RID: 1305
		[Token(Token = "0x4000519")]
		LastModified,
		/// <summary>The Accept header, which specifies the MIME types that are acceptable for the response.</summary>
		// Token: 0x0400051A RID: 1306
		[Token(Token = "0x400051A")]
		Accept,
		/// <summary>The Accept-Charset header, which specifies the character sets that are acceptable for the response.</summary>
		// Token: 0x0400051B RID: 1307
		[Token(Token = "0x400051B")]
		AcceptCharset,
		/// <summary>The Accept-Encoding header, which specifies the content encodings that are acceptable for the response.</summary>
		// Token: 0x0400051C RID: 1308
		[Token(Token = "0x400051C")]
		AcceptEncoding,
		/// <summary>The Accept-Langauge header, which specifies that natural languages that are preferred for the response.</summary>
		// Token: 0x0400051D RID: 1309
		[Token(Token = "0x400051D")]
		AcceptLanguage,
		/// <summary>The Authorization header, which specifies the credentials that the client presents in order to authenticate itself to the server.</summary>
		// Token: 0x0400051E RID: 1310
		[Token(Token = "0x400051E")]
		Authorization,
		/// <summary>The Cookie header, which specifies cookie data presented to the server.</summary>
		// Token: 0x0400051F RID: 1311
		[Token(Token = "0x400051F")]
		Cookie,
		/// <summary>The Expect header, which specifies particular server behaviors that are required by the client.</summary>
		// Token: 0x04000520 RID: 1312
		[Token(Token = "0x4000520")]
		Expect,
		/// <summary>The From header, which specifies an Internet Email address for the human user who controls the requesting user agent.</summary>
		// Token: 0x04000521 RID: 1313
		[Token(Token = "0x4000521")]
		From,
		/// <summary>The Host header, which specifies the host name and port number of the resource being requested.</summary>
		// Token: 0x04000522 RID: 1314
		[Token(Token = "0x4000522")]
		Host,
		/// <summary>The If-Match header, which specifies that the requested operation should be performed only if the client's cached copy of the indicated resource is current.</summary>
		// Token: 0x04000523 RID: 1315
		[Token(Token = "0x4000523")]
		IfMatch,
		/// <summary>The If-Modified-Since header, which specifies that the requested operation should be performed only if the requested resource has been modified since the indicated data and time.</summary>
		// Token: 0x04000524 RID: 1316
		[Token(Token = "0x4000524")]
		IfModifiedSince,
		/// <summary>The If-None-Match header, which specifies that the requested operation should be performed only if none of client's cached copies of the indicated resources are current.</summary>
		// Token: 0x04000525 RID: 1317
		[Token(Token = "0x4000525")]
		IfNoneMatch,
		/// <summary>The If-Range header, which specifies that only the specified range of the requested resource should be sent, if the client's cached copy is current.</summary>
		// Token: 0x04000526 RID: 1318
		[Token(Token = "0x4000526")]
		IfRange,
		/// <summary>The If-Unmodified-Since header, which specifies that the requested operation should be performed only if the requested resource has not been modified since the indicated date and time.</summary>
		// Token: 0x04000527 RID: 1319
		[Token(Token = "0x4000527")]
		IfUnmodifiedSince,
		/// <summary>The Max-Forwards header, which specifies an integer indicating the remaining number of times that this request may be forwarded.</summary>
		// Token: 0x04000528 RID: 1320
		[Token(Token = "0x4000528")]
		MaxForwards,
		/// <summary>The Proxy-Authorization header, which specifies the credentials that the client presents in order to authenticate itself to a proxy.</summary>
		// Token: 0x04000529 RID: 1321
		[Token(Token = "0x4000529")]
		ProxyAuthorization,
		/// <summary>The Referer header, which specifies the URI of the resource from which the request URI was obtained.</summary>
		// Token: 0x0400052A RID: 1322
		[Token(Token = "0x400052A")]
		Referer,
		/// <summary>The Range header, which specifies the sub-range(s) of the response that the client requests be returned in lieu of the entire response.</summary>
		// Token: 0x0400052B RID: 1323
		[Token(Token = "0x400052B")]
		Range,
		/// <summary>The TE header, which specifies the transfer encodings that are acceptable for the response.</summary>
		// Token: 0x0400052C RID: 1324
		[Token(Token = "0x400052C")]
		Te,
		/// <summary>The Translate header, a Microsoft extension to the HTTP specification used in conjunction with WebDAV functionality.</summary>
		// Token: 0x0400052D RID: 1325
		[Token(Token = "0x400052D")]
		Translate,
		/// <summary>The User-Agent header, which specifies information about the client agent.</summary>
		// Token: 0x0400052E RID: 1326
		[Token(Token = "0x400052E")]
		UserAgent
	}
}
