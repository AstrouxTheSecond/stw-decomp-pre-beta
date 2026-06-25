using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mirror
{
	// Token: 0x02000044 RID: 68
	[Token(Token = "0x2000039")]
	[DisallowMultipleComponent]
	[Attribute(Name = "AddComponentMenu", RVA = "0x20EB0", Offset = "0x202B0")]
	[Attribute(Name = "HelpURLAttribute", RVA = "0x20EB0", Offset = "0x202B0")]
	public class NetworkManager : MonoBehaviour
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000026E8 File Offset: 0x000008E8
		[Token(Token = "0x17000034")]
		[Obsolete]
		public int serverTickRate
		{
			[Token(Token = "0x6000157")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00002700 File Offset: 0x00000900
		[Token(Token = "0x17000035")]
		[Obsolete]
		public float serverTickInterval
		{
			[Token(Token = "0x6000158")]
			[Address(RVA = "0x6456A0", Offset = "0x644AA0", VA = "0x106456A0")]
			get
			{
				return 0f;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000036")]
		public static NetworkManager singleton
		{
			[Token(Token = "0x6000159")]
			[Address(RVA = "0x6456F0", Offset = "0x644AF0", VA = "0x106456F0")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600015A")]
			[Address(RVA = "0x645800", Offset = "0x644C00", VA = "0x10645800")]
			[CompilerGenerated]
			internal set
			{
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00002718 File Offset: 0x00000918
		[Token(Token = "0x17000037")]
		public int numPlayers
		{
			[Token(Token = "0x600015B")]
			[Address(RVA = "0x6455C0", Offset = "0x6449C0", VA = "0x106455C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00002730 File Offset: 0x00000930
		[Token(Token = "0x17000038")]
		public bool isNetworkActive
		{
			[Token(Token = "0x600015C")]
			[Address(RVA = "0x645460", Offset = "0x644860", VA = "0x10645460")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00002748 File Offset: 0x00000948
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000039")]
		public NetworkManagerMode mode
		{
			[Token(Token = "0x600015D")]
			[Address(RVA = "0x1EC0C0", Offset = "0x1EB4C0", VA = "0x101EC0C0")]
			[CompilerGenerated]
			get
			{
				return NetworkManagerMode.Offline;
			}
			[Token(Token = "0x600015E")]
			[Address(RVA = "0x1DD470", Offset = "0x1DC870", VA = "0x101DD470")]
			[CompilerGenerated]
			private set
			{
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600015F")]
		[Address(RVA = "0x6434B0", Offset = "0x6428B0", VA = "0x106434B0", Slot = "4")]
		public virtual void OnValidate()
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000160")]
		[Address(RVA = "0x643EF0", Offset = "0x6432F0", VA = "0x10643EF0", Slot = "5")]
		public virtual void Reset()
		{
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000161")]
		[Address(RVA = "0x640C90", Offset = "0x640090", VA = "0x10640C90", Slot = "6")]
		public virtual void Awake()
		{
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000162")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		public virtual void Start()
		{
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000163")]
		[Address(RVA = "0x640C30", Offset = "0x640030", VA = "0x10640C30", Slot = "8")]
		public virtual void Update()
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000164")]
		[Address(RVA = "0x641F70", Offset = "0x641370", VA = "0x10641F70", Slot = "9")]
		public virtual void LateUpdate()
		{
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00002760 File Offset: 0x00000960
		[Token(Token = "0x6000165")]
		[Address(RVA = "0x641F20", Offset = "0x641320", VA = "0x10641F20")]
		private bool IsServerOnlineSceneChangeNeeded()
		{
			return default(bool);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00002778 File Offset: 0x00000978
		[Token(Token = "0x6000166")]
		[Address(RVA = "0x641F10", Offset = "0x641310", VA = "0x10641F10")]
		[Obsolete]
		public static bool IsSceneActive(string scene)
		{
			return default(bool);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000167")]
		[Address(RVA = "0x640C30", Offset = "0x640030", VA = "0x10640C30")]
		private void ApplyConfiguration()
		{
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000168")]
		[Address(RVA = "0x644390", Offset = "0x643790", VA = "0x10644390")]
		private void SetupServer()
		{
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000169")]
		[Address(RVA = "0x644B40", Offset = "0x643F40", VA = "0x10644B40")]
		public void StartServer()
		{
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016A")]
		[Address(RVA = "0x6442B0", Offset = "0x6436B0", VA = "0x106442B0")]
		private void SetupClient()
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016B")]
		[Address(RVA = "0x6447C0", Offset = "0x643BC0", VA = "0x106447C0")]
		public void StartClient()
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016C")]
		[Address(RVA = "0x6445E0", Offset = "0x6439E0", VA = "0x106445E0")]
		public void StartClient(Uri uri)
		{
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016D")]
		[Address(RVA = "0x6449E0", Offset = "0x643DE0", VA = "0x106449E0")]
		public void StartHost()
		{
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016E")]
		[Address(RVA = "0x641830", Offset = "0x640C30", VA = "0x10641830")]
		private void FinishStartHost()
		{
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600016F")]
		[Address(RVA = "0x644E10", Offset = "0x644210", VA = "0x10644E10")]
		public void StopHost()
		{
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000170")]
		[Address(RVA = "0x644E90", Offset = "0x644290", VA = "0x10644E90")]
		public void StopServer()
		{
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000171")]
		[Address(RVA = "0x644CA0", Offset = "0x6440A0", VA = "0x10644CA0")]
		public void StopClient()
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000172")]
		[Address(RVA = "0x641F80", Offset = "0x641380", VA = "0x10641F80", Slot = "10")]
		public virtual void OnApplicationQuit()
		{
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000173")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "11")]
		public virtual void ConfigureHeadlessFrameRate()
		{
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00002790 File Offset: 0x00000990
		[Token(Token = "0x6000174")]
		[Address(RVA = "0x641C20", Offset = "0x641020", VA = "0x10641C20")]
		private bool InitializeSingleton()
		{
			return default(bool);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000175")]
		[Address(RVA = "0x6439C0", Offset = "0x642DC0", VA = "0x106439C0")]
		private void RegisterServerMessages()
		{
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000176")]
		[Address(RVA = "0x643640", Offset = "0x642A40", VA = "0x10643640")]
		private void RegisterClientMessages()
		{
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000177")]
		[Address(RVA = "0x643C50", Offset = "0x643050", VA = "0x10643C50")]
		[RuntimeInitializeOnLoadMethod]
		public static void ResetStatics()
		{
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000178")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "12")]
		public virtual void OnDestroy()
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000020B2 File Offset: 0x000002B2
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003A")]
		public static string networkSceneName
		{
			[Token(Token = "0x6000179")]
			[Address(RVA = "0x645520", Offset = "0x644920", VA = "0x10645520")]
			[CompilerGenerated]
			get
			{
				return null;
			}
			[Token(Token = "0x600017A")]
			[Address(RVA = "0x645740", Offset = "0x644B40", VA = "0x10645740")]
			[CompilerGenerated]
			protected set
			{
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017B")]
		[Address(RVA = "0x644060", Offset = "0x643460", VA = "0x10644060", Slot = "13")]
		public virtual void ServerChangeScene(string newSceneName)
		{
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017C")]
		[Address(RVA = "0x640D50", Offset = "0x640150", VA = "0x10640D50")]
		internal void ClientChangeScene(string newSceneName, SceneOperation sceneOperation = SceneOperation.Normal, bool customHandling = false)
		{
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017D")]
		[Address(RVA = "0x642B60", Offset = "0x641F60", VA = "0x10642B60")]
		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017E")]
		[Address(RVA = "0x645200", Offset = "0x644600", VA = "0x10645200")]
		private void UpdateScene()
		{
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600017F")]
		[Address(RVA = "0x6415B0", Offset = "0x6409B0", VA = "0x106415B0")]
		protected void FinishLoadScene()
		{
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000180")]
		[Address(RVA = "0x641280", Offset = "0x640680", VA = "0x10641280")]
		private void FinishLoadSceneHost()
		{
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000181")]
		[Address(RVA = "0x6414E0", Offset = "0x6408E0", VA = "0x106414E0")]
		private void FinishLoadSceneServerOnly()
		{
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000182")]
		[Address(RVA = "0x641160", Offset = "0x640560", VA = "0x10641160")]
		private void FinishLoadSceneClientOnly()
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000183")]
		[Address(RVA = "0x643B10", Offset = "0x642F10", VA = "0x10643B10")]
		public static void RegisterStartPosition(Transform start)
		{
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000184")]
		[Address(RVA = "0x645190", Offset = "0x644590", VA = "0x10645190")]
		public static void UnRegisterStartPosition(Transform start)
		{
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000020B2 File Offset: 0x000002B2
		[Token(Token = "0x6000185")]
		[Address(RVA = "0x641A30", Offset = "0x640E30", VA = "0x10641A30", Slot = "14")]
		public virtual Transform GetStartPosition()
		{
			return null;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000186")]
		[Address(RVA = "0x643160", Offset = "0x642560", VA = "0x10643160")]
		private void OnServerConnectInternal(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000187")]
		[Address(RVA = "0x642FC0", Offset = "0x6423C0", VA = "0x10642FC0")]
		private void OnServerAuthenticated(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000188")]
		[Address(RVA = "0x62A6F0", Offset = "0x629AF0", VA = "0x1062A6F0")]
		private void OnServerReadyMessageInternal(NetworkConnectionToClient conn, ReadyMessage msg)
		{
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000189")]
		[Address(RVA = "0x642C70", Offset = "0x642070", VA = "0x10642C70")]
		private void OnServerAddPlayerInternal(NetworkConnectionToClient conn, AddPlayerMessage msg)
		{
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018A")]
		[Address(RVA = "0x642210", Offset = "0x641610", VA = "0x10642210")]
		private void OnClientConnectInternal()
		{
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018B")]
		[Address(RVA = "0x6420C0", Offset = "0x6414C0", VA = "0x106420C0")]
		private void OnClientAuthenticated()
		{
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018C")]
		[Address(RVA = "0x642480", Offset = "0x641880", VA = "0x10642480")]
		private void OnClientDisconnectInternal()
		{
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018D")]
		[Address(RVA = "0x6427E0", Offset = "0x641BE0", VA = "0x106427E0")]
		private void OnClientNotReadyMessageInternal(NotReadyMessage msg)
		{
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018E")]
		[Address(RVA = "0x642A50", Offset = "0x641E50", VA = "0x10642A50")]
		private void OnClientSceneInternal(SceneMessage msg)
		{
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600018F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
		public virtual void OnServerConnect(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000190")]
		[Address(RVA = "0x643370", Offset = "0x642770", VA = "0x10643370", Slot = "16")]
		public virtual void OnServerDisconnect(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000191")]
		[Address(RVA = "0x643420", Offset = "0x642820", VA = "0x10643420", Slot = "17")]
		public virtual void OnServerReady(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000192")]
		[Address(RVA = "0x642E00", Offset = "0x642200", VA = "0x10642E00", Slot = "18")]
		public virtual void OnServerAddPlayer(NetworkConnectionToClient conn)
		{
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000193")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "19")]
		[Obsolete]
		public virtual void OnServerError(NetworkConnectionToClient conn, Exception exception)
		{
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000194")]
		[Address(RVA = "0x6433C0", Offset = "0x6427C0", VA = "0x106433C0", Slot = "20")]
		public virtual void OnServerError(NetworkConnectionToClient conn, TransportError error, string reason)
		{
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000195")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "21")]
		public virtual void OnServerChangeScene(string newSceneName)
		{
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000196")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "22")]
		public virtual void OnServerSceneChanged(string sceneName)
		{
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000197")]
		[Address(RVA = "0x6423D0", Offset = "0x6417D0", VA = "0x106423D0", Slot = "23")]
		public virtual void OnClientConnect()
		{
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000198")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "24")]
		public virtual void OnClientDisconnect()
		{
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000199")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "25")]
		[Obsolete]
		public virtual void OnClientError(Exception exception)
		{
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019A")]
		[Address(RVA = "0x642780", Offset = "0x641B80", VA = "0x10642780", Slot = "26")]
		public virtual void OnClientError(TransportError error, string reason)
		{
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019B")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "27")]
		public virtual void OnClientNotReady()
		{
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019C")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "28")]
		public virtual void OnClientChangeScene(string newSceneName, SceneOperation sceneOperation, bool customHandling)
		{
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019D")]
		[Address(RVA = "0x642850", Offset = "0x641C50", VA = "0x10642850", Slot = "29")]
		public virtual void OnClientSceneChanged()
		{
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019E")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "30")]
		public virtual void OnStartHost()
		{
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600019F")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "31")]
		public virtual void OnStartServer()
		{
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A0")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "32")]
		public virtual void OnStartClient()
		{
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A1")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "33")]
		public virtual void OnStopServer()
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "34")]
		public virtual void OnStopClient()
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "35")]
		public virtual void OnStopHost()
		{
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A4")]
		[Address(RVA = "0x642B00", Offset = "0x641F00", VA = "0x10642B00")]
		private void OnGUI()
		{
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60001A5")]
		[Address(RVA = "0x6453D0", Offset = "0x6447D0", VA = "0x106453D0")]
		public NetworkManager()
		{
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60001A6")]
		[Address(RVA = "0x645370", Offset = "0x644770", VA = "0x10645370")]
		static NetworkManager()
		{
		}

		// Token: 0x040000C5 RID: 197
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000B0")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x21030", Offset = "0x20430")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21030", Offset = "0x20430")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21030", Offset = "0x20430")]
		public bool dontDestroyOnLoad;

		// Token: 0x040000C6 RID: 198
		[FieldOffset(Offset = "0xD")]
		[Token(Token = "0x40000B1")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21190", Offset = "0x20590")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21190", Offset = "0x20590")]
		public bool runInBackground;

		// Token: 0x040000C7 RID: 199
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x40000B2")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x21300", Offset = "0x20700")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21300", Offset = "0x20700")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21300", Offset = "0x20700")]
		public bool autoStartServerBuild;

		// Token: 0x040000C8 RID: 200
		[FieldOffset(Offset = "0xF")]
		[Token(Token = "0x40000B3")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21420", Offset = "0x20820")]
		public bool autoConnectClientBuild;

		// Token: 0x040000C9 RID: 201
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000B4")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x214F0", Offset = "0x208F0")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x214F0", Offset = "0x208F0")]
		public int sendRate;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000B5")]
		[Scene]
		[Attribute(Name = "HeaderAttribute", RVA = "0x21570", Offset = "0x20970")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21570", Offset = "0x20970")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21570", Offset = "0x20970")]
		public string offlineScene;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40000B6")]
		[Scene]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x217F0", Offset = "0x20BF0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x217F0", Offset = "0x20BF0")]
		public string onlineScene;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000B7")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x21B20", Offset = "0x20F20")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21B20", Offset = "0x20F20")]
		public Transport transport;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000B8")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21B70", Offset = "0x20F70")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21B70", Offset = "0x20F70")]
		public string networkAddress;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000B9")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21C70", Offset = "0x21070")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21C70", Offset = "0x21070")]
		public int maxConnections;

		// Token: 0x040000CF RID: 207
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000BA")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x21DD0", Offset = "0x211D0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21DD0", Offset = "0x211D0")]
		public NetworkAuthenticator authenticator;

		// Token: 0x040000D0 RID: 208
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000BB")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x21ED0", Offset = "0x212D0")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x21ED0", Offset = "0x212D0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x21ED0", Offset = "0x212D0")]
		public GameObject playerPrefab;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000BC")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x220A0", Offset = "0x214A0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x220A0", Offset = "0x214A0")]
		public bool autoCreatePlayer;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000BD")]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x221E0", Offset = "0x215E0")]
		[Attribute(Name = "TooltipAttribute", RVA = "0x221E0", Offset = "0x215E0")]
		public PlayerSpawnMethod playerSpawnMethod;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000BE")]
		[HideInInspector]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x22380", Offset = "0x21780")]
		public List<GameObject> spawnPrefabs;

		// Token: 0x040000D4 RID: 212
		[Token(Token = "0x40000BF")]
		public static List<Transform> startPositions;

		// Token: 0x040000D5 RID: 213
		[Token(Token = "0x40000C0")]
		public static int startPositionIndex;

		// Token: 0x040000D6 RID: 214
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000C1")]
		[Attribute(Name = "HeaderAttribute", RVA = "0x224B0", Offset = "0x218B0")]
		public bool timeInterpolationGui;

		// Token: 0x040000D7 RID: 215
		[Token(Token = "0x40000C2")]
		[CompilerGenerated]
		private static NetworkManager <singleton>k__BackingField;

		// Token: 0x040000D8 RID: 216
		[Token(Token = "0x40000C3")]
		internal static NetworkConnection clientReadyConnection;

		// Token: 0x040000D9 RID: 217
		[FieldOffset(Offset = "0x3D")]
		[Token(Token = "0x40000C4")]
		protected bool clientLoadedScene;

		// Token: 0x040000DA RID: 218
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40000C5")]
		[CompilerGenerated]
		private NetworkManagerMode <mode>k__BackingField;

		// Token: 0x040000DB RID: 219
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40000C6")]
		private bool finishStartHostPending;

		// Token: 0x040000DC RID: 220
		[Token(Token = "0x40000C7")]
		[CompilerGenerated]
		private static string <networkSceneName>k__BackingField;

		// Token: 0x040000DD RID: 221
		[Token(Token = "0x40000C8")]
		public static AsyncOperation loadingSceneAsync;

		// Token: 0x040000DE RID: 222
		[FieldOffset(Offset = "0x45")]
		[Token(Token = "0x40000C9")]
		private SceneOperation clientSceneOperation;

		// Token: 0x02000045 RID: 69
		[Token(Token = "0x2000078")]
		[CompilerGenerated]
		[Serializable]
		private sealed class <>c
		{
			// Token: 0x060001C3 RID: 451 RVA: 0x00002050 File Offset: 0x00000250
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60003E8")]
			[Address(RVA = "0x62A9B0", Offset = "0x629DB0", VA = "0x1062A9B0")]
			static <>c()
			{
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x60003E9")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public <>c()
			{
			}

			// Token: 0x060001C5 RID: 453 RVA: 0x000027A8 File Offset: 0x000009A8
			[Token(Token = "0x60003EA")]
			[Address(RVA = "0x62A860", Offset = "0x629C60", VA = "0x1062A860")]
			internal bool <get_numPlayers>b__27_0(KeyValuePair<int, NetworkConnectionToClient> kv)
			{
				return default(bool);
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x000027C0 File Offset: 0x000009C0
			[Token(Token = "0x60003EB")]
			[Address(RVA = "0x62A760", Offset = "0x629B60", VA = "0x1062A760")]
			internal bool <RegisterClientMessages>b__60_0(GameObject t)
			{
				return default(bool);
			}

			// Token: 0x060001C7 RID: 455 RVA: 0x000027D8 File Offset: 0x000009D8
			[Token(Token = "0x60003EC")]
			[Address(RVA = "0x62A7B0", Offset = "0x629BB0", VA = "0x1062A7B0")]
			internal int <RegisterStartPosition>b__77_0(Transform transform)
			{
				return 0;
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x000027F0 File Offset: 0x000009F0
			[Token(Token = "0x60003ED")]
			[Address(RVA = "0x62A710", Offset = "0x629B10", VA = "0x1062A710")]
			internal bool <GetStartPosition>b__79_0(Transform t)
			{
				return default(bool);
			}

			// Token: 0x040000DF RID: 223
			[Token(Token = "0x4000155")]
			public static readonly NetworkManager.<>c <>9;

			// Token: 0x040000E0 RID: 224
			[Token(Token = "0x4000156")]
			public static Func<KeyValuePair<int, NetworkConnectionToClient>, bool> <>9__27_0;

			// Token: 0x040000E1 RID: 225
			[Token(Token = "0x4000157")]
			public static Func<GameObject, bool> <>9__60_0;

			// Token: 0x040000E2 RID: 226
			[Token(Token = "0x4000158")]
			public static Func<Transform, int> <>9__77_0;

			// Token: 0x040000E3 RID: 227
			[Token(Token = "0x4000159")]
			public static Predicate<Transform> <>9__79_0;
		}
	}
}
