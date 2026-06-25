using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Cpp2IlInjected;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000051 RID: 81
[Token(Token = "0x2000051")]
public class SceneMechanics : NetworkBehaviour
{
	// Token: 0x06000BCB RID: 3019 RVA: 0x00052810 File Offset: 0x00050A10
	[Token(Token = "0x6000BCB")]
	[Address(RVA = "0x4F7510", Offset = "0x4F6910", VA = "0x104F7510")]
	[ClientRpc]
	public void SyncCollectTimeIsUp()
	{
	}

	// Token: 0x06000BCC RID: 3020 RVA: 0x00052820 File Offset: 0x00050A20
	[Token(Token = "0x6000BCC")]
	[Address(RVA = "0x4F15D0", Offset = "0x4F09D0", VA = "0x104F15D0", Slot = "16")]
	public virtual void AIHHBNKAMPA(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.OJNEPMLECIP();
		CJOBAGJEJOE.WriteULong((ulong)0L);
		CJOBAGJEJOE.WriteInt(0);
		ulong <syncVarDirtyBits>k__BackingField = this.<syncVarDirtyBits>k__BackingField;
		float num = this.timer;
		CJOBAGJEJOE.WriteFloat((float)<syncVarDirtyBits>k__BackingField);
		bool value = this.allowSandboxForOthers;
		CJOBAGJEJOE.WriteBool(value);
		ulong <syncVarDirtyBits>k__BackingField2 = this.<syncVarDirtyBits>k__BackingField;
		CJOBAGJEJOE.WriteInt(0);
	}

	// Token: 0x06000BCD RID: 3021 RVA: 0x000528A8 File Offset: 0x00050AA8
	[Token(Token = "0x6000BCD")]
	[Address(RVA = "0x4F5E90", Offset = "0x4F5290", VA = "0x104F5E90")]
	protected void MGKBONNHJEE(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI)
	{
		if (GameObject.Find(EIJENNIHPLI))
		{
			GameObject.Find(EIJENNIHPLI).GetComponent<ActorParent>().SetActorObject(BJHFAPEGOEH);
		}
	}

	// Token: 0x06000BCE RID: 3022 RVA: 0x000528DC File Offset: 0x00050ADC
	[Token(Token = "0x6000BCE")]
	[Address(RVA = "0x4F4160", Offset = "0x4F3560", VA = "0x104F4160")]
	protected static void HOFLDCEFJOB(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			return;
		}
		Debug.LogError("RPC SyncCollectTimeIsUp called on server.");
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BCF")]
	[Address(RVA = "0x4F3240", Offset = "0x4F2640", VA = "0x104F3240")]
	private void GHDBKKGIEJD(SceneMechanics.BPJJMDOODMP PDHLCMAPKAG, SceneMechanics.BPJJMDOODMP MFINBBEKDGI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x00052904 File Offset: 0x00050B04
	[Token(Token = "0x6000BD0")]
	[Address(RVA = "0x4F4A70", Offset = "0x4F3E70", VA = "0x104F4A70")]
	protected void KOIEJNENPKN(int LCHIGMLEGPH)
	{
		string message;
		MonoBehaviour.print(message);
		if (this.mainMechanics.gameMode == (MainMechanics.HBGPFEJHCLO)7)
		{
			this.IMJPOAFMNEE = LCHIGMLEGPH;
		}
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x00052934 File Offset: 0x00050B34
	[Token(Token = "0x6000BD1")]
	[Address(RVA = "0x4F7600", Offset = "0x4F6A00", VA = "0x104F7600")]
	private void Update()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameModeSync;
		if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.COLLECT || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.VERSUS)
		{
			float num = this.timer;
			float deltaTime = Time.deltaTime;
			this.CBKGJFDGKGJ = 0f;
			if (0 > (int)this.timer)
			{
				if (!this.BNANFFGPACN)
				{
					this.SyncCollectTimeIsUp();
					this.BNANFFGPACN = true;
				}
				this.CBKGJFDGKGJ = 0f;
			}
			float num2 = this.timer;
			TimeSpan timeSpan = TimeSpan.FromSeconds(0.0);
			Text timerText = this.mainMechanics.timerText;
			string text = timeSpan.ToString("mm':'ss");
		}
		MainMechanics mainMechanics = this.mainMechanics;
		int num3 = this.custardCount;
		mainMechanics.custardCount = num3;
		MainMechanics mainMechanics2 = this.mainMechanics;
		float num4 = this.timer;
		mainMechanics2.timer = num4;
		if (this.gameModeSync == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			Toggle enableConsoleForOthers = this.sandboxUI.enableConsoleForOthers;
			bool isOn = this.allowSandboxForOthers;
			enableConsoleForOthers.isOn = isOn;
		}
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x00052B00 File Offset: 0x00050D00
	[Token(Token = "0x6000BD2")]
	[Address(RVA = "0x4F5990", Offset = "0x4F4D90", VA = "0x104F5990")]
	public void LKDNMGGPILE([In] int JEHJNPJOLCO)
	{
	}

	// Token: 0x1700001F RID: 31
	// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00052B14 File Offset: 0x00050D14
	// (set) Token: 0x06000C0E RID: 3086 RVA: 0x000538A8 File Offset: 0x00051AA8
	[Token(Token = "0x1700001F")]
	public MainMechanics.HBGPFEJHCLO NCOMLDJKELI
	{
		[Token(Token = "0x6000BD3")]
		[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0")]
		get
		{
			return this.gameModeSync;
		}
		[Token(Token = "0x6000C0E")]
		[Address(RVA = "0x4F7E00", Offset = "0x4F7200", VA = "0x104F7E00")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x00052B28 File Offset: 0x00050D28
	[Token(Token = "0x6000BD4")]
	[Address(RVA = "0x4F47B0", Offset = "0x4F3BB0", VA = "0x104F47B0")]
	public void JGEONDFENIG([In] int JEHJNPJOLCO)
	{
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BD5")]
	[Address(RVA = "0x4F4BF0", Offset = "0x4F3FF0", VA = "0x104F4BF0")]
	private void LEDFNIAPAIH(SceneMechanics.BPJJMDOODMP PDHLCMAPKAG, SceneMechanics.BPJJMDOODMP MFINBBEKDGI)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x00052B3C File Offset: 0x00050D3C
	[Token(Token = "0x6000BD6")]
	[Address(RVA = "0x4F7580", Offset = "0x4F6980", VA = "0x104F7580")]
	[Command]
	public void ToggleSandboxAccessForOthers(bool KPAFFAKPAML)
	{
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x00052B4C File Offset: 0x00050D4C
	[Token(Token = "0x6000BD7")]
	[Address(RVA = "0x4F4600", Offset = "0x4F3A00", VA = "0x104F4600")]
	public void IKIICMCADFI(string EIJENNIHPLI)
	{
	}

	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00052B5C File Offset: 0x00050D5C
	// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00053684 File Offset: 0x00051884
	[Token(Token = "0x17000023")]
	public SceneMechanics.BPJJMDOODMP FLFKGHKIJAF
	{
		[Token(Token = "0x6000BD8")]
		[Address(RVA = "0x2A2E50", Offset = "0x2A2250", VA = "0x102A2E50")]
		get
		{
			return this.curEvent;
		}
		[Token(Token = "0x6000C01")]
		[Address(RVA = "0x4F7D00", Offset = "0x4F7100", VA = "0x104F7D00")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x00052B70 File Offset: 0x00050D70
	[Token(Token = "0x6000BD9")]
	[Address(RVA = "0x4F6E30", Offset = "0x4F6230", VA = "0x104F6E30")]
	protected void PIGMDEGLOJK(int LCHIGMLEGPH)
	{
		string message;
		MonoBehaviour.print(message);
		if (this.mainMechanics.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			this.IMJPOAFMNEE = LCHIGMLEGPH;
		}
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x00052BA0 File Offset: 0x00050DA0
	[Token(Token = "0x6000BDA")]
	[Address(RVA = "0x4F2230", Offset = "0x4F1630", VA = "0x104F2230")]
	public void BIGFOFPOBMJ(int DGHLMPAFBJB, Vector3 DECFGGGGNJE, int OJNFOJJMCKF)
	{
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x00052BB0 File Offset: 0x00050DB0
	[Token(Token = "0x6000BDB")]
	[Address(RVA = "0x4F40A0", Offset = "0x4F34A0", VA = "0x104F40A0")]
	private IEnumerator HNAGNIPDHNB()
	{
		/*
An exception occurred when decompiling this method (06000BDB)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator SceneMechanics::HNAGNIPDHNB()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(PEJBOPDAMBK::System.IDisposable.Dispose, ldloc:PEJBOPDAMBK(var_0)); 	stfld:int32(PEJBOPDAMBK::<>1__state, ldloc:PEJBOPDAMBK(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:SceneMechanics(PEJBOPDAMBK::<>4__this, ldloc:PEJBOPDAMBK(var_0), ldloc:SceneMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x00052BD4 File Offset: 0x00050DD4
	[Token(Token = "0x6000BDC")]
	[Address(RVA = "0x4F1730", Offset = "0x4F0B30", VA = "0x104F1730")]
	protected void AOMKFLBAIPB(int DGHLMPAFBJB, int IAJICOFMEGP)
	{
		NetworkIdentity <identity>k__BackingField = NetworkClient.<connection>k__BackingField.<identity>k__BackingField;
		if (IAJICOFMEGP == (int)<identity>k__BackingField.<netId>k__BackingField)
		{
			GameObject gameObject = GameObject.FindWithTag("Player");
			bool flag;
			if (flag)
			{
				PlayerController component = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
				Actor actor = component.actorParent.actor;
				bool flag2;
				if (flag2)
				{
					Actor actor2 = component.actorParent.actor;
					if (!actor2.isDead && !actor2.playingExpression && !actor2.isAttacking)
					{
						actor2.RequestActorID(DGHLMPAFBJB);
					}
				}
			}
		}
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x00052C60 File Offset: 0x00050E60
	[Token(Token = "0x6000BDD")]
	[Address(RVA = "0x4F4680", Offset = "0x4F3A80", VA = "0x104F4680")]
	protected static void IMMJDHEFFND(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x00052C8C File Offset: 0x00050E8C
	[Token(Token = "0x6000BDE")]
	[Address(RVA = "0x4F73E0", Offset = "0x4F67E0", VA = "0x104F73E0")]
	[Command]
	public void SpawnSandboxAI(int DGHLMPAFBJB, Vector3 DECFGGGGNJE, int OJNFOJJMCKF)
	{
	}

	// Token: 0x06000BDF RID: 3039 RVA: 0x00052C9C File Offset: 0x00050E9C
	[Token(Token = "0x6000BDF")]
	[Address(RVA = "0x4F2E30", Offset = "0x4F2230", VA = "0x104F2E30")]
	private void FFCBLLCCPLP()
	{
		MainMechanics.HBGPFEJHCLO hbgpfejhclo = this.gameModeSync;
		if (hbgpfejhclo == MainMechanics.HBGPFEJHCLO.VERSUS || hbgpfejhclo == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
		{
			float num = this.timer;
			float deltaTime = Time.deltaTime;
			this.CBKGJFDGKGJ = 0f;
			if (!this.BNANFFGPACN)
			{
				this.SyncCollectTimeIsUp();
				this.BNANFFGPACN = true;
			}
			this.CBKGJFDGKGJ = 0f;
			float num2 = this.timer;
			TimeSpan timeSpan = TimeSpan.FromSeconds(0.0);
			Text timerText = this.mainMechanics.timerText;
			string text = timeSpan.ToString("Player");
		}
		MainMechanics mainMechanics = this.mainMechanics;
		int num3 = this.custardCount;
		mainMechanics.custardCount = num3;
		MainMechanics mainMechanics2 = this.mainMechanics;
		float num4 = this.timer;
		mainMechanics2.timer = num4;
		if (this.gameModeSync == (MainMechanics.HBGPFEJHCLO)7)
		{
			Toggle enableConsoleForOthers = this.sandboxUI.enableConsoleForOthers;
			bool isOn = this.allowSandboxForOthers;
			enableConsoleForOthers.isOn = isOn;
		}
	}

	// Token: 0x06000BE0 RID: 3040 RVA: 0x00052E54 File Offset: 0x00051054
	[Token(Token = "0x6000BE0")]
	[Address(RVA = "0x4F18D0", Offset = "0x4F0CD0", VA = "0x104F18D0")]
	private void Awake()
	{
		SWNetworkManager component = GameObject.FindWithTag("NetworkManager").GetComponent<SWNetworkManager>();
		this.GHEGIIDBECO = component;
		string extraServerData = this.GHEGIIDBECO.LRMTransport.extraServerData;
		char[] array = new char[1];
		if (array.Length > 0)
		{
			char c;
			array[0] = c;
			int length = extraServerData.Split(array).Length;
			if (length > 2)
			{
				if (length > 3)
				{
					string extraServerData2 = this.GHEGIIDBECO.LRMTransport.extraServerData;
					char[] array2 = new char[1];
					if (array2.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					char c2;
					array2[0] = c2;
					string[] array3 = extraServerData2.Split(array2);
				}
				this.CBKGJFDGKGJ = 0f;
				if (length > 3)
				{
					string extraServerData3 = this.GHEGIIDBECO.LRMTransport.extraServerData;
					char[] array4 = new char[1];
					if (array4.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					char c3;
					array4[0] = c3;
					string[] array5 = extraServerData3.Split(array4);
					bool flag;
					if (flag)
					{
					}
				}
				MainMechanics mainMechanics = this.mainMechanics;
				int num = this.custardCount;
				mainMechanics.custardCount = num;
				string extraServerData4 = this.GHEGIIDBECO.LRMTransport.extraServerData;
				char[] array6 = new char[1];
				if (array6.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				char c4;
				array6[0] = c4;
				string[] array7 = extraServerData4.Split(array6);
				bool flag2;
				if (flag2)
				{
				}
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000BE1 RID: 3041 RVA: 0x00052FD4 File Offset: 0x000511D4
	[Token(Token = "0x6000BE1")]
	[Address(RVA = "0x4F5F30", Offset = "0x4F5330", VA = "0x104F5F30")]
	protected void MIMLBIDBHIP(int LCHIGMLEGPH)
	{
		string message;
		MonoBehaviour.print(message);
		if (this.mainMechanics.gameMode == (MainMechanics.HBGPFEJHCLO)8)
		{
			this.IHADOEONLCM(LCHIGMLEGPH);
		}
	}

	// Token: 0x06000BE2 RID: 3042 RVA: 0x00053004 File Offset: 0x00051204
	[Token(Token = "0x6000BE2")]
	[Address(RVA = "0x4F24E0", Offset = "0x4F18E0", VA = "0x104F24E0")]
	[Command]
	public void ChangeMusicSandbox(int LCHIGMLEGPH)
	{
	}

	// Token: 0x06000BE3 RID: 3043 RVA: 0x00053014 File Offset: 0x00051214
	[Token(Token = "0x6000BE3")]
	[Address(RVA = "0x4F43B0", Offset = "0x4F37B0", VA = "0x104F43B0")]
	public void IAEOJFPPIAC(string EIJENNIHPLI)
	{
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x00053024 File Offset: 0x00051224
	[Token(Token = "0x6000BE4")]
	[Address(RVA = "0x4F6120", Offset = "0x4F5520", VA = "0x104F6120")]
	protected static void NACBGIHLPIA(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int characterID = AFFOKNMECNJ.ReadInt();
		Vector3 vector;
		float z = vector.z;
		int num = AFFOKNMECNJ.ReadInt();
		Quaternion identity = Quaternion.identity;
		Transform transform;
		AI component = transform.GetComponent<AI>();
		component.characterID = characterID;
		component.aiType = (AI.IPOIOIDKMMC)((ulong)2L);
		AI.IPOIOIDKMMC aiType = component.aiType;
		component.disableAI = (aiType != AI.IPOIOIDKMMC.NONE);
		int teamIDOverride = num;
		component.canRespawn = false;
		component.teamIDOverride = teamIDOverride;
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BE5")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void OJNEPMLECIP()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x17000021 RID: 33
	// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x00002050 File Offset: 0x00000250
	// (set) Token: 0x06000C11 RID: 3089 RVA: 0x00053980 File Offset: 0x00051B80
	[Token(Token = "0x17000021")]
	public float CBKGJFDGKGJ
	{
		[Token(Token = "0x6000BE6")]
		[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
		get
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}
		[Token(Token = "0x6000C11")]
		[Address(RVA = "0x4F7EE0", Offset = "0x4F72E0", VA = "0x104F7EE0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x000530A0 File Offset: 0x000512A0
	[Token(Token = "0x6000BE7")]
	[Address(RVA = "0x4F6D60", Offset = "0x4F6160", VA = "0x104F6D60")]
	protected void PDNHMJBNDNM(string EIJENNIHPLI)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.SendActor(connectionToClient2, component, EIJENNIHPLI);
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x000530EC File Offset: 0x000512EC
	[Token(Token = "0x6000BE8")]
	[Address(RVA = "0x4F4950", Offset = "0x4F3D50", VA = "0x104F4950")]
	protected void KOBEDJIOJGL(int DGHLMPAFBJB, Vector3 DECFGGGGNJE, int OJNFOJJMCKF)
	{
		if (this.gameModeSync == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			MainMechanics mainMechanics = this.mainMechanics;
			if (mainMechanics.aiCount < 64)
			{
				Transform aiPrefab = mainMechanics.aiPrefab;
				Quaternion identity = Quaternion.identity;
				Transform transform;
				AI component = transform.GetComponent<AI>();
				component.characterID = DGHLMPAFBJB;
				component.aiType = (AI.IPOIOIDKMMC)((ulong)2L);
				bool isOn = this.sandboxUI.disableAIToggle.m_IsOn;
				component.disableAI = isOn;
				component.canRespawn = false;
				component.teamIDOverride = (isOn ? 1 : 0);
			}
		}
	}

	// Token: 0x17000024 RID: 36
	// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00053B38 File Offset: 0x00051D38
	// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x0005316C File Offset: 0x0005136C
	[Token(Token = "0x17000024")]
	public int IMJPOAFMNEE
	{
		[Token(Token = "0x6000C14")]
		[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
		get
		{
			return this.sandboxMusic;
		}
		[Token(Token = "0x6000BE9")]
		[Address(RVA = "0x4F7E70", Offset = "0x4F7270", VA = "0x104F7E70")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x0005317C File Offset: 0x0005137C
	[Token(Token = "0x6000BEA")]
	[Address(RVA = "0x4F48C0", Offset = "0x4F3CC0", VA = "0x104F48C0")]
	public void KBLGJNHBJCP([In] int JEHJNPJOLCO)
	{
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x00053190 File Offset: 0x00051390
	[Token(Token = "0x6000BEB")]
	[Address(RVA = "0x4F2560", Offset = "0x4F1960", VA = "0x104F2560")]
	protected static void DFPHAPMFFID(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		string text = AFFOKNMECNJ.ReadString();
		Transform transform;
		GameObject gameObject = transform.gameObject;
		NetworkConnectionToClient connectionToClient = EJHILPCIFDP.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = EJHILPCIFDP.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x000531DC File Offset: 0x000513DC
	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0x4F6000", Offset = "0x4F5400", VA = "0x104F6000")]
	protected static void MPOLADDEINO(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x00053204 File Offset: 0x00051404
	[Token(Token = "0x6000BED")]
	[Address(RVA = "0x4F5DA0", Offset = "0x4F51A0", VA = "0x104F5DA0")]
	protected static void MDIMDLCGFGP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			int num2 = AFFOKNMECNJ.ReadInt();
			return;
		}
		Debug.LogError("Screen Space Reflection");
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x00053238 File Offset: 0x00051438
	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0x4F5CD0", Offset = "0x4F50D0", VA = "0x104F5CD0")]
	protected static void MBMJACKOECP(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			return;
		}
		Debug.LogError("RenderType");
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x00053260 File Offset: 0x00051460
	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0x4F5BA0", Offset = "0x4F4FA0", VA = "0x104F5BA0")]
	protected static void LPDHIJPOOKK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000BF0 RID: 3056 RVA: 0x0005328C File Offset: 0x0005148C
	[Token(Token = "0x6000BF0")]
	[Address(RVA = "0x4F4230", Offset = "0x4F3630", VA = "0x104F4230")]
	protected static void HPHBMKHEAAG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06000BF1 RID: 3057 RVA: 0x000532B8 File Offset: 0x000514B8
	[Token(Token = "0x6000BF1")]
	[Address(RVA = "0x4F2360", Offset = "0x4F1760", VA = "0x104F2360")]
	protected static void CNDJLMMJAEJ(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			int num = AFFOKNMECNJ.ReadInt();
			int num2 = AFFOKNMECNJ.ReadInt();
			return;
		}
		Debug.LogError("RPC SyncChangeCharacter called on server.");
	}

	// Token: 0x17000022 RID: 34
	// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x000532EC File Offset: 0x000514EC
	// (set) Token: 0x06000BFB RID: 3067 RVA: 0x000534C0 File Offset: 0x000516C0
	[Token(Token = "0x17000022")]
	public bool OBEAIMAEPDK
	{
		[Token(Token = "0x6000BF2")]
		[Address(RVA = "0x4A7280", Offset = "0x4A6680", VA = "0x104A7280")]
		get
		{
			return this.allowSandboxForOthers;
		}
		[Token(Token = "0x6000BFB")]
		[Address(RVA = "0x4F7C70", Offset = "0x4F7070", VA = "0x104F7C70")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000BF3 RID: 3059 RVA: 0x00053300 File Offset: 0x00051500
	[Token(Token = "0x6000BF3")]
	[Address(RVA = "0x4F2740", Offset = "0x4F1B40", VA = "0x104F2740")]
	protected void DIBMFCDNOOD(string EIJENNIHPLI)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.SendActor(connectionToClient2, component, EIJENNIHPLI);
	}

	// Token: 0x06000BF4 RID: 3060 RVA: 0x0005334C File Offset: 0x0005154C
	[Token(Token = "0x6000BF4")]
	[Address(RVA = "0x4F7010", Offset = "0x4F6410", VA = "0x104F7010")]
	protected void PNFKFBLMJCA(bool KPAFFAKPAML)
	{
		string str;
		MonoBehaviour.print("LobbySample" + str);
		this.OBEAIMAEPDK = KPAFFAKPAML;
	}

	// Token: 0x06000BF5 RID: 3061 RVA: 0x00053370 File Offset: 0x00051570
	[Token(Token = "0x6000BF5")]
	[Address(RVA = "0x4F4AF0", Offset = "0x4F3EF0", VA = "0x104F4AF0")]
	protected static void KPKLNJDIEHL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			return;
		}
		Debug.LogError("_RimDistortion");
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x00053398 File Offset: 0x00051598
	[Token(Token = "0x6000BF6")]
	[Address(RVA = "0x4F7210", Offset = "0x4F6610", VA = "0x104F7210")]
	[TargetRpc]
	public void SendActor(NetworkConnection GDPPLHOADIF, NetworkIdentity BJHFAPEGOEH, string EIJENNIHPLI)
	{
	}

	// Token: 0x06000BF7 RID: 3063 RVA: 0x000533A8 File Offset: 0x000515A8
	[Token(Token = "0x6000BF7")]
	[Address(RVA = "0x4F7480", Offset = "0x4F6880", VA = "0x104F7480")]
	[ClientRpc]
	public void SyncChangeCharacter(int DGHLMPAFBJB, int IAJICOFMEGP)
	{
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x000533B8 File Offset: 0x000515B8
	[Token(Token = "0x6000BF8")]
	[Address(RVA = "0x4F7990", Offset = "0x4F6D90", VA = "0x104F7990")]
	static SceneMechanics()
	{
		RemoteCallDelegate func;
		RemoteProcedureCalls.RegisterCommand(typeof(SceneMechanics), "System.Void SceneMechanics::RequestActorObject(System.String)", func, false);
		Type componentType;
		RemoteCallDelegate func2;
		RemoteProcedureCalls.RegisterCommand(componentType, "System.Void SceneMechanics::ChangeMusicSandbox(System.Int32)", func2, false);
		Type componentType2;
		RemoteCallDelegate func3;
		RemoteProcedureCalls.RegisterCommand(componentType2, "System.Void SceneMechanics::SpawnSandboxAI(System.Int32,UnityEngine.Vector3,System.Int32)", func3, false);
		Type componentType3;
		RemoteCallDelegate func4;
		RemoteProcedureCalls.RegisterCommand(componentType3, "System.Void SceneMechanics::ChangeCharacterSandbox(System.Int32,System.Int32)", func4, false);
		Type componentType4;
		RemoteCallDelegate func5;
		RemoteProcedureCalls.RegisterCommand(componentType4, "System.Void SceneMechanics::ToggleSandboxAccessForOthers(System.Boolean)", func5, false);
		Type componentType5;
		RemoteCallDelegate func6;
		RemoteProcedureCalls.RegisterRpc(componentType5, "System.Void SceneMechanics::SyncChangeCharacter(System.Int32,System.Int32)", func6);
		Type componentType6;
		RemoteCallDelegate func7;
		RemoteProcedureCalls.RegisterRpc(componentType6, "System.Void SceneMechanics::SyncCollectTimeIsUp()", func7);
		Type componentType7;
		RemoteCallDelegate func8;
		RemoteProcedureCalls.RegisterRpc(componentType7, "System.Void SceneMechanics::SendActor(Mirror.NetworkConnection,Mirror.NetworkIdentity,System.String)", func8);
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x00053440 File Offset: 0x00051640
	[Token(Token = "0x6000BF9")]
	[Address(RVA = "0x4F6AE0", Offset = "0x4F5EE0", VA = "0x104F6AE0")]
	protected void OCHJPIGMGGD(int DGHLMPAFBJB, Vector3 DECFGGGGNJE, int OJNFOJJMCKF)
	{
		if (this.gameModeSync == (MainMechanics.HBGPFEJHCLO)8)
		{
			MainMechanics mainMechanics = this.mainMechanics;
			if (mainMechanics.aiCount < 13)
			{
				Transform aiPrefab = mainMechanics.aiPrefab;
				Quaternion identity = Quaternion.identity;
				Transform transform;
				AI component = transform.GetComponent<AI>();
				component.characterID = DGHLMPAFBJB;
				component.aiType = (AI.IPOIOIDKMMC)((ulong)2L);
				bool isOn = this.sandboxUI.disableAIToggle.m_IsOn;
				component.disableAI = isOn;
				component.canRespawn = false;
				component.teamIDOverride = (isOn ? 1 : 0);
			}
		}
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BFA")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NPFJNIOAMBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x000534D4 File Offset: 0x000516D4
	[Token(Token = "0x6000BFC")]
	[Address(RVA = "0x4F6510", Offset = "0x4F5910", VA = "0x104F6510")]
	protected void NIDNGBMLPLJ(string EIJENNIHPLI)
	{
		Transform transform = this.actorPrefab;
		Transform transform2;
		GameObject gameObject = transform2.gameObject;
		NetworkConnectionToClient connectionToClient = base.connectionToClient;
		NetworkServer.Spawn(gameObject, connectionToClient);
		NetworkConnectionToClient connectionToClient2 = base.connectionToClient;
		NetworkIdentity component = gameObject.GetComponent<NetworkIdentity>();
		this.SendActor(connectionToClient2, component, EIJENNIHPLI);
	}

	// Token: 0x06000BFD RID: 3069 RVA: 0x00053520 File Offset: 0x00051720
	[Token(Token = "0x6000BFD")]
	[Address(RVA = "0x4F4430", Offset = "0x4F3830", VA = "0x104F4430", Slot = "17")]
	public virtual void IBLMNKDEHMD(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.OJNEPMLECIP();
		CJOBAGJEJOE.WriteULong((ulong)0L);
		CJOBAGJEJOE.WriteInt(0);
		ulong <syncVarDirtyBits>k__BackingField = this.<syncVarDirtyBits>k__BackingField;
		float num = this.timer;
		CJOBAGJEJOE.WriteFloat((float)<syncVarDirtyBits>k__BackingField);
		bool value = this.allowSandboxForOthers;
		CJOBAGJEJOE.WriteBool(value);
		ulong <syncVarDirtyBits>k__BackingField2 = this.<syncVarDirtyBits>k__BackingField;
		CJOBAGJEJOE.WriteInt(0);
	}

	// Token: 0x06000BFE RID: 3070 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000BFE")]
	[Address(RVA = "0x4F6380", Offset = "0x4F5780", VA = "0x104F6380")]
	private void NEBKLNMJNIM(int OANKJCJDPAK, int LCHIGMLEGPH)
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000BFF RID: 3071 RVA: 0x000535A8 File Offset: 0x000517A8
	[Token(Token = "0x6000BFF")]
	[Address(RVA = "0x4F2810", Offset = "0x4F1C10", VA = "0x104F2810", Slot = "7")]
	public override void DeserializeSyncVars(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.OJNEPMLECIP();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (PCJCALJGNII)
			{
				Actor.LCPDNDEHFJK lcpdndehfjk = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
				this.gameModeSync = (MainMechanics.HBGPFEJHCLO)lcpdndehfjk;
			}
			int num2;
			this.custardCount = num2;
			bool flag;
			this.allowSandboxForOthers = flag;
			Action<SceneMechanics.BPJJMDOODMP, SceneMechanics.BPJJMDOODMP> action;
			this.curEvent = action;
			Action<int, int> action3;
			Action<int, int> action2 = action3;
			int num3;
			this.sandboxMusic = num3;
			if (action2 != 0)
			{
				return;
			}
		}
		else
		{
			Actor.LCPDNDEHFJK lcpdndehfjk2 = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			this.gameModeSync = (MainMechanics.HBGPFEJHCLO)lcpdndehfjk2;
			UTF8Encoding encoding = AFFOKNMECNJ.encoding;
			int num4 = AFFOKNMECNJ.ReadInt();
			this.custardCount = num4;
			float num5 = AFFOKNMECNJ.ReadFloat();
			bool flag2 = AFFOKNMECNJ.ReadBool();
			this.allowSandboxForOthers = flag2;
			Actor.LCPDNDEHFJK lcpdndehfjk3 = Mirror.GeneratedNetworkCode.GKDIOOECJBH(AFFOKNMECNJ);
			this.curEvent = (SceneMechanics.BPJJMDOODMP)lcpdndehfjk3;
			UTF8Encoding encoding2 = AFFOKNMECNJ.encoding;
			int num6 = AFFOKNMECNJ.ReadInt();
			this.sandboxMusic = num6;
			Action<int, int> action4;
			if (action4 != 0)
			{
			}
		}
	}

	// Token: 0x17000020 RID: 32
	// (get) Token: 0x06000C1E RID: 3102 RVA: 0x00053CF4 File Offset: 0x00051EF4
	// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00053670 File Offset: 0x00051870
	[Token(Token = "0x17000020")]
	public int BNCOEDCDJHG
	{
		[Token(Token = "0x6000C1E")]
		[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
		get
		{
			return this.custardCount;
		}
		[Token(Token = "0x6000C00")]
		[Address(RVA = "0x4F7D70", Offset = "0x4F7170", VA = "0x104F7D70")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x00053694 File Offset: 0x00051894
	[Token(Token = "0x6000C02")]
	[Address(RVA = "0x4F7BF0", Offset = "0x4F6FF0", VA = "0x104F7BF0")]
	public SceneMechanics()
	{
		List<AI> jedpidiampc = new List();
		this.JEDPIDIAMPC = jedpidiampc;
		List<AI> jhojfmogbph = new List();
		this.JHOJFMOGBPH = jhojfmogbph;
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x000536CC File Offset: 0x000518CC
	[Token(Token = "0x6000C03")]
	[Address(RVA = "0x4F4010", Offset = "0x4F3410", VA = "0x104F4010")]
	protected void HBHIIKOMCFA(int DGHLMPAFBJB, int IAJICOFMEGP)
	{
		if (this.gameModeSync == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
		}
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x000536E4 File Offset: 0x000518E4
	[Token(Token = "0x6000C04")]
	[Address(RVA = "0x4F5A20", Offset = "0x4F4E20", VA = "0x104F5A20")]
	protected static void LLLEEKMOPBL(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		string message;
		MonoBehaviour.print(message);
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x00053710 File Offset: 0x00051910
	[Token(Token = "0x6000C05")]
	[Address(RVA = "0x4F40F0", Offset = "0x4F34F0", VA = "0x104F40F0")]
	public void HNOABDJGEHJ([In] MainMechanics.HBGPFEJHCLO JEHJNPJOLCO)
	{
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x00053720 File Offset: 0x00051920
	[Token(Token = "0x6000C06")]
	[Address(RVA = "0x4F31E0", Offset = "0x4F25E0", VA = "0x104F31E0")]
	protected void GEEIECJIDAO(bool KPAFFAKPAML)
	{
		string str;
		MonoBehaviour.print("Console enabled for others: " + str);
		this.OBEAIMAEPDK = KPAFFAKPAML;
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x00053744 File Offset: 0x00051944
	[Token(Token = "0x6000C07")]
	[Address(RVA = "0x4F4590", Offset = "0x4F3990", VA = "0x104F4590")]
	public void IHADOEONLCM([In] int JEHJNPJOLCO)
	{
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000C08")]
	[Address(RVA = "0x1A25D0", Offset = "0x1A19D0", VA = "0x101A25D0")]
	public float HNNJKNMADAJ()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x00053754 File Offset: 0x00051954
	[Token(Token = "0x6000C09")]
	[Address(RVA = "0x4F1550", Offset = "0x4F0950", VA = "0x104F1550")]
	public void AICCEPPMDIA(string EIJENNIHPLI)
	{
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x00053764 File Offset: 0x00051964
	[Token(Token = "0x6000C0A")]
	[Address(RVA = "0x4F22E0", Offset = "0x4F16E0", VA = "0x104F22E0")]
	public void BKIKBCLICJJ(bool KPAFFAKPAML)
	{
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x00053774 File Offset: 0x00051974
	[Token(Token = "0x6000C0B")]
	[Address(RVA = "0x4F6850", Offset = "0x4F5C50", VA = "0x104F6850")]
	protected static void NMCBOCCDEJN(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int characterID = AFFOKNMECNJ.ReadInt();
		Vector3 vector;
		float z = vector.z;
		int num = AFFOKNMECNJ.ReadInt();
		Quaternion identity = Quaternion.identity;
		Transform transform;
		AI component = transform.GetComponent<AI>();
		component.characterID = characterID;
		component.aiType = (AI.IPOIOIDKMMC)((ulong)2L);
		AI.IPOIOIDKMMC aiType = component.aiType;
		component.disableAI = (aiType != AI.IPOIOIDKMMC.NONE);
		int teamIDOverride = num;
		component.canRespawn = false;
		component.teamIDOverride = teamIDOverride;
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x000537F0 File Offset: 0x000519F0
	[Token(Token = "0x6000C0C")]
	[Address(RVA = "0x4F2BC0", Offset = "0x4F1FC0", VA = "0x104F2BC0")]
	protected void EIOBDMGNKGE()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Custard");
		if (array.Length != 0)
		{
			Transform parent = this.mainMechanics.custardsRemainingTemplate.parent.Find("VictoryText").parent;
			Transform transform;
			Text component = transform.GetChild(1).GetComponent<Text>();
			transform.gameObject.name = "ALERT";
			transform.gameObject.SetActive(true);
			GameObject gameObject = transform.gameObject;
		}
		int num = 0;
		int num2 = 0;
		int length = array.Length;
		if (num2 < length)
		{
			if (num >= length)
			{
				throw new IndexOutOfRangeException();
			}
			NetworkServer.Destroy(array);
			num++;
		}
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x00053894 File Offset: 0x00051A94
	[Token(Token = "0x6000C0D")]
	[Address(RVA = "0x1DD360", Offset = "0x1DC760", VA = "0x101DD360")]
	public int DODCBHOBGEB()
	{
		return this.custardCount;
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x000538B8 File Offset: 0x00051AB8
	[Token(Token = "0x6000C0F")]
	[Address(RVA = "0x4F65E0", Offset = "0x4F59E0", VA = "0x104F65E0")]
	protected void NLINFAADCGC()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("RenderType");
		if (array.Length != 0)
		{
			Transform parent = this.mainMechanics.custardsRemainingTemplate.parent.Find("FactoryTempTexture").parent;
			Transform transform;
			Text component = transform.GetChild(0).GetComponent<Text>();
			transform.gameObject.name = "Map";
			transform.gameObject.SetActive(false);
			GameObject gameObject = transform.gameObject;
		}
		int length = array.Length;
		uint num;
		if (num < (uint)length)
		{
			if (num >= (uint)length)
			{
				throw new IndexOutOfRangeException();
			}
			NetworkServer.Destroy(array);
			num += (uint)1;
		}
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x00053958 File Offset: 0x00051B58
	[Token(Token = "0x6000C10")]
	[Address(RVA = "0x4F7070", Offset = "0x4F6470", VA = "0x104F7070")]
	protected static void PPKACBOCONE(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		bool flag = AFFOKNMECNJ.ReadBool();
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x00053994 File Offset: 0x00051B94
	[Token(Token = "0x6000C12")]
	[Address(RVA = "0x4F5940", Offset = "0x4F4D40", VA = "0x104F5940")]
	private IEnumerator LFEILIIPAJA()
	{
		/*
An exception occurred when decompiling this method (06000C12)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator SceneMechanics::LFEILIIPAJA()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(PEJBOPDAMBK::System.IDisposable.Dispose, ldloc:PEJBOPDAMBK(var_0)); 	stfld:int32(PEJBOPDAMBK::<>1__state, ldloc:PEJBOPDAMBK(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](1))); 	stfld:SceneMechanics(PEJBOPDAMBK::<>4__this, ldloc:PEJBOPDAMBK(var_0), ldloc:SceneMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x000539B8 File Offset: 0x00051BB8
	[Token(Token = "0x6000C13")]
	[Address(RVA = "0x4F1D80", Offset = "0x4F1180", VA = "0x104F1D80")]
	private void BHMMCJKBJFC()
	{
		SWNetworkManager component = GameObject.FindWithTag("Command RequestScream called on client.").GetComponent<SWNetworkManager>();
		this.GHEGIIDBECO = component;
		string extraServerData = this.GHEGIIDBECO.LRMTransport.extraServerData;
		char[] array = new char[1];
		if (array.Length > 1)
		{
			char c;
			array[0] = c;
			int length = extraServerData.Split(array).Length;
			if (length > 0)
			{
				if (length > 7)
				{
					string extraServerData2 = this.GHEGIIDBECO.LRMTransport.extraServerData;
					char[] array2 = new char[1];
					if (array2.Length <= 1)
					{
						throw new IndexOutOfRangeException();
					}
					char c2;
					array2[0] = c2;
					string[] array3 = extraServerData2.Split(array2);
				}
				this.CBKGJFDGKGJ = 0f;
				if (length > 7)
				{
					string extraServerData3 = this.GHEGIIDBECO.LRMTransport.extraServerData;
					char[] array4 = new char[1];
					if (array4.Length <= 0)
					{
						throw new IndexOutOfRangeException();
					}
					char c3;
					array4[0] = c3;
					string[] array5 = extraServerData3.Split(array4);
					bool flag;
					if (flag)
					{
					}
				}
				MainMechanics mainMechanics = this.mainMechanics;
				int num = this.custardCount;
				mainMechanics.custardCount = num;
				string extraServerData4 = this.GHEGIIDBECO.LRMTransport.extraServerData;
				char[] array6 = new char[1];
				if (array6.Length <= 0)
				{
					throw new IndexOutOfRangeException();
				}
				char c4;
				array6[0] = c4;
				string[] array7 = extraServerData4.Split(array6);
				bool flag2;
				if (flag2)
				{
				}
			}
			return;
		}
		throw new IndexOutOfRangeException();
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x00053B4C File Offset: 0x00051D4C
	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x4F2450", Offset = "0x4F1850", VA = "0x104F2450")]
	[Command]
	public void ChangeCharacterSandbox(int DGHLMPAFBJB, int IAJICOFMEGP)
	{
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x00053B5C File Offset: 0x00051D5C
	[Token(Token = "0x6000C16")]
	[Address(RVA = "0x4F7190", Offset = "0x4F6590", VA = "0x104F7190")]
	[Command]
	public void RequestActorObject(string EIJENNIHPLI)
	{
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x00053B6C File Offset: 0x00051D6C
	[Token(Token = "0x6000C17")]
	[Address(RVA = "0x4F72A0", Offset = "0x4F66A0", VA = "0x104F72A0", Slot = "6")]
	public override void SerializeSyncVars(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.OJNEPMLECIP();
		CJOBAGJEJOE.WriteULong((ulong)0L);
		CJOBAGJEJOE.WriteInt(0);
		ulong <syncVarDirtyBits>k__BackingField = this.<syncVarDirtyBits>k__BackingField;
		float num = this.timer;
		CJOBAGJEJOE.WriteFloat((float)<syncVarDirtyBits>k__BackingField);
		bool value = this.allowSandboxForOthers;
		CJOBAGJEJOE.WriteBool(value);
		ulong <syncVarDirtyBits>k__BackingField2 = this.<syncVarDirtyBits>k__BackingField;
		CJOBAGJEJOE.WriteInt(0);
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x00053BF4 File Offset: 0x00051DF4
	[Token(Token = "0x6000C18")]
	[Address(RVA = "0x4F1420", Offset = "0x4F0820", VA = "0x104F1420")]
	protected static void AFABIHECFDG(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		int num = AFFOKNMECNJ.ReadInt();
		int num2 = AFFOKNMECNJ.ReadInt();
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x00053C20 File Offset: 0x00051E20
	[Token(Token = "0x6000C19")]
	[Address(RVA = "0x1FDED0", Offset = "0x1FD2D0", VA = "0x101FDED0")]
	public int JOMFHCBJADO()
	{
		return this.sandboxMusic;
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x00053C34 File Offset: 0x00051E34
	[Token(Token = "0x6000C1A")]
	[Address(RVA = "0x4F6C00", Offset = "0x4F6000", VA = "0x104F6C00")]
	protected static void OEKMKJDHMMC(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkConnection <connection>k__BackingField = NetworkClient.<connection>k__BackingField;
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string text = AFFOKNMECNJ.ReadString();
			return;
		}
		Debug.LogError("TargetRPC SendActor called on server.");
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x00053C70 File Offset: 0x00051E70
	[Token(Token = "0x6000C1B")]
	[Address(RVA = "0x4F4840", Offset = "0x4F3C40", VA = "0x104F4840")]
	protected void JMABCNKKHJJ(int LCHIGMLEGPH)
	{
		string message;
		MonoBehaviour.print(message);
		if (this.mainMechanics.gameMode == MainMechanics.HBGPFEJHCLO.SANDBOX)
		{
			this.IHADOEONLCM(LCHIGMLEGPH);
		}
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x00053CA0 File Offset: 0x00051EA0
	[Token(Token = "0x6000C1C")]
	[Address(RVA = "0x4F3F90", Offset = "0x4F3390", VA = "0x104F3F90")]
	protected void HAJGNKDIKIO(int LCHIGMLEGPH)
	{
		string message;
		MonoBehaviour.print(message);
		if (this.mainMechanics.gameMode == MainMechanics.HBGPFEJHCLO.OPEN_WORLD)
		{
			this.IHADOEONLCM(LCHIGMLEGPH);
		}
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00053CD0 File Offset: 0x00051ED0
	[Token(Token = "0x6000C1D")]
	[Address(RVA = "0x4F64B0", Offset = "0x4F58B0", VA = "0x104F64B0")]
	protected void NFADKBLOPCD(bool KPAFFAKPAML)
	{
		string str;
		MonoBehaviour.print("_ColorR" + str);
		this.OBEAIMAEPDK = KPAFFAKPAML;
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x00053D08 File Offset: 0x00051F08
	[Token(Token = "0x6000C1F")]
	[Address(RVA = "0x4F6EB0", Offset = "0x4F62B0", VA = "0x104F6EB0")]
	protected static void PIPADPFFIME(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
		if (NetworkClient.active)
		{
			NetworkConnection <connection>k__BackingField = NetworkClient.<connection>k__BackingField;
			NetworkIdentity networkIdentity = AFFOKNMECNJ.ReadNetworkIdentity();
			string text = AFFOKNMECNJ.ReadString();
			return;
		}
		Debug.LogError("Medium");
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x00053D44 File Offset: 0x00051F44
	[Token(Token = "0x6000C20")]
	[Address(RVA = "0x4F4BC0", Offset = "0x4F3FC0", VA = "0x104F4BC0")]
	private void LADAHONICBA(MainMechanics.HBGPFEJHCLO FHBOMBAPPPG, MainMechanics.HBGPFEJHCLO ALJCKECLOOH)
	{
		MainMechanics mainMechanics2;
		for (;;)
		{
			MainMechanics mainMechanics = this.mainMechanics;
			if (mainMechanics != 0)
			{
				MainMechanics.HBGPFEJHCLO gameMode = this.gameModeSync;
				mainMechanics.gameMode = gameMode;
				mainMechanics2 = this.mainMechanics;
				if (mainMechanics2 != 0)
				{
					break;
				}
			}
		}
		mainMechanics2.ChangeGameMode();
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x00053D7C File Offset: 0x00051F7C
	[Token(Token = "0x6000C21")]
	[Address(RVA = "0x4F5FB0", Offset = "0x4F53B0", VA = "0x104F5FB0")]
	private IEnumerator MJCNLMAFAPP()
	{
		/*
An exception occurred when decompiling this method (06000C21)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator SceneMechanics::MJCNLMAFAPP()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(PEJBOPDAMBK::System.IDisposable.Dispose, ldloc:PEJBOPDAMBK(var_0)); 	stfld:int32(PEJBOPDAMBK::<>1__state, ldloc:PEJBOPDAMBK(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); 	stfld:SceneMechanics(PEJBOPDAMBK::<>4__this, ldloc:PEJBOPDAMBK(var_0), ldloc:SceneMechanics(this)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x00053DA0 File Offset: 0x00051FA0
	[Token(Token = "0x6000C22")]
	[Address(RVA = "0x4F6AB0", Offset = "0x4F5EB0", VA = "0x104F6AB0")]
	private void NOCLKJFLBEG(MainMechanics.HBGPFEJHCLO FHBOMBAPPPG, MainMechanics.HBGPFEJHCLO ALJCKECLOOH)
	{
		MainMechanics mainMechanics2;
		for (;;)
		{
			MainMechanics mainMechanics = this.mainMechanics;
			if (mainMechanics != 0)
			{
				MainMechanics.HBGPFEJHCLO gameMode = this.gameModeSync;
				mainMechanics.gameMode = gameMode;
				mainMechanics2 = this.mainMechanics;
				if (mainMechanics2 != 0)
				{
					break;
				}
			}
		}
		mainMechanics2.BBDMBGCOHHJ();
	}

	// Token: 0x0400025D RID: 605
	[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400025D")]
	[SyncVar]
	public MainMechanics.HBGPFEJHCLO gameModeSync;

	// Token: 0x0400025E RID: 606
	[Cpp2IlInjected.FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400025E")]
	[SyncVar]
	public int custardCount;

	// Token: 0x0400025F RID: 607
	[Cpp2IlInjected.FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400025F")]
	[SyncVar]
	public float timer;

	// Token: 0x04000260 RID: 608
	[Cpp2IlInjected.FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000260")]
	[SyncVar]
	public bool allowSandboxForOthers;

	// Token: 0x04000261 RID: 609
	[Cpp2IlInjected.FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000261")]
	public MainMechanics mainMechanics;

	// Token: 0x04000262 RID: 610
	[Cpp2IlInjected.FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000262")]
	public SandboxUI sandboxUI;

	// Token: 0x04000263 RID: 611
	[Cpp2IlInjected.FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000263")]
	public Transform actorPrefab;

	// Token: 0x04000264 RID: 612
	[Cpp2IlInjected.FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000264")]
	[SyncVar]
	public SceneMechanics.BPJJMDOODMP curEvent;

	// Token: 0x04000265 RID: 613
	[Cpp2IlInjected.FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000265")]
	[SyncVar]
	public int sandboxMusic = (int)((ulong)4294967295L);

	// Token: 0x04000266 RID: 614
	[Cpp2IlInjected.FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000266")]
	private SWNetworkManager GHEGIIDBECO;

	// Token: 0x04000267 RID: 615
	[Cpp2IlInjected.FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000267")]
	private float IPELAEOBHCB;

	// Token: 0x04000268 RID: 616
	[Cpp2IlInjected.FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000268")]
	private int ALGBOFLEPDM;

	// Token: 0x04000269 RID: 617
	[Cpp2IlInjected.FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000269")]
	private AI EMBDDEMDIDH;

	// Token: 0x0400026A RID: 618
	[Cpp2IlInjected.FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400026A")]
	private List<AI> JEDPIDIAMPC;

	// Token: 0x0400026B RID: 619
	[Cpp2IlInjected.FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400026B")]
	private List<AI> JHOJFMOGBPH;

	// Token: 0x0400026C RID: 620
	[Cpp2IlInjected.FieldOffset(Offset = "0x84")]
	[Token(Token = "0x400026C")]
	private bool BNANFFGPACN;

	// Token: 0x02000052 RID: 82
	[Token(Token = "0x2000052")]
	public enum BPJJMDOODMP
	{
		// Token: 0x0400026E RID: 622
		[Token(Token = "0x400026E")]
		NONE,
		// Token: 0x0400026F RID: 623
		[Token(Token = "0x400026F")]
		SLENDYTUBBY,
		// Token: 0x04000270 RID: 624
		[Token(Token = "0x4000270")]
		INVASION,
		// Token: 0x04000271 RID: 625
		[Token(Token = "0x4000271")]
		MILITARY
	}

	// Token: 0x02000053 RID: 83
	[Token(Token = "0x2000053")]
	[CompilerGenerated]
	private sealed class PEJBOPDAMBK : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x06000C23 RID: 3107 RVA: 0x00053DD8 File Offset: 0x00051FD8
		[Token(Token = "0x6000C23")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public PEJBOPDAMBK(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000C24")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00053DF4 File Offset: 0x00051FF4
		[Token(Token = "0x6000C25")]
		[Address(RVA = "0x4E4D40", Offset = "0x4E4140", VA = "0x104E4D40", Slot = "6")]
		private bool MoveNext()
		{
			int num = this.<>1__state;
			SceneMechanics sceneMechanics = this.<>4__this;
			if (num == 0)
			{
				this.<>1__state = (int)((ulong)4294967295L);
				WaitForSeconds waitForSeconds = new WaitForSeconds((float)num);
				this.<>2__current = waitForSeconds;
				this.<>1__state = (int)((ulong)1L);
				return true;
			}
			if (num == 1)
			{
				this.<>1__state = (int)((ulong)4294967295L);
				sceneMechanics.mainMechanics.ExitToMainMenu();
			}
			throw new NullReferenceException();
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x00053E64 File Offset: 0x00052064
		[Token(Token = "0x17000025")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x6000C26")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x00053E78 File Offset: 0x00052078
		[Token(Token = "0x6000C27")]
		[Address(RVA = "0x4E4DE0", Offset = "0x4E41E0", VA = "0x104E4DE0", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (06000C27)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void SceneMechanics/PEJBOPDAMBK::System.Collections.IEnumerator.Reset()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	stloc:NotSupportedException(var_0_05, newobj:NotSupportedException(NotSupportedException::.ctor)); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x00053E8C File Offset: 0x0005208C
		[Token(Token = "0x17000026")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000C28")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x04000272 RID: 626
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000272")]
		private int <>1__state;

		// Token: 0x04000273 RID: 627
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000273")]
		private object <>2__current;

		// Token: 0x04000274 RID: 628
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000274")]
		public SceneMechanics <>4__this;
	}
}
