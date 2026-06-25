using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200001D RID: 29
[Token(Token = "0x200001D")]
public class Custard : NetworkBehaviour
{
	// Token: 0x0600046B RID: 1131 RVA: 0x00025474 File Offset: 0x00023674
	[Token(Token = "0x600046B")]
	[Address(RVA = "0x57A600", Offset = "0x579A00", VA = "0x1057A600", Slot = "16")]
	public virtual void CKJLHKKGPON(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.KDEDPJJGIHO();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (!PCJCALJGNII)
			{
				return;
			}
		}
		bool flag = AFFOKNMECNJ.ReadBool();
		this.isCollected = flag;
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x000254A4 File Offset: 0x000236A4
	[Token(Token = "0x600046C")]
	[Address(RVA = "0x57B080", Offset = "0x57A480", VA = "0x1057B080")]
	private void HMIADEDLJKG(bool GFICOLPFOLI, bool HEGGNIMCJKL)
	{
		Transform transform = base.transform;
		transform.tag = "STARTLOCATION";
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		transform.tag = "|";
		base.transform.GetChild(1).gameObject.SetActive(GFICOLPFOLI);
		if (GameObject.Find("_AO_BlurTmp"))
		{
			UnityEngine.Object.Destroy(GameObject.Find(" is null."));
		}
		if (GameObject.FindGameObjectsWithTag("FurColorR").Length == 0)
		{
			Transform parent = GameObject.FindWithTag("PlayerName").GetComponent<MainMechanics>().custardsRemainingTemplate.parent.Find("All Custards Have Been Found").parent;
			Transform transform2;
			Text component = transform2.GetComponent<Text>();
			GameObject gameObject2;
			gameObject2.name = "Room ";
			GameObject gameObject3;
			gameObject3.SetActive(false);
			IEnumerator routine = this.JBPJNOCBMGK();
			Coroutine coroutine = base.StartCoroutine(routine);
			return;
		}
		Transform parent2 = GameObject.FindWithTag("_GreenAmplifier").GetComponent<MainMechanics>().custardsRemainingTemplate.parent;
		Transform transform3;
		string text = transform3.GetChild(1).GetComponent<Text>() + "STARTLOCATION";
		transform3.gameObject.name = "LobbySample";
		transform3.gameObject.SetActive(false);
		GameObject gameObject4 = transform3.gameObject;
	}

	// Token: 0x0600046D RID: 1133 RVA: 0x000255E4 File Offset: 0x000237E4
	[Token(Token = "0x600046D")]
	[Address(RVA = "0x57C7C0", Offset = "0x57BBC0", VA = "0x1057C7C0")]
	protected static void ONFEEPEHJHD(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x0600046E RID: 1134 RVA: 0x00025604 File Offset: 0x00023804
	[Token(Token = "0x600046E")]
	[Address(RVA = "0x57B590", Offset = "0x57A990", VA = "0x1057B590")]
	private IEnumerator JBPJNOCBMGK()
	{
		/*
An exception occurred when decompiling this method (0600046E)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator Custard::JBPJNOCBMGK()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(BIKAINNIDDP::System.IDisposable.Dispose, ldloc:BIKAINNIDDP(var_0)); 	stfld:int32(BIKAINNIDDP::<>1__state, ldloc:BIKAINNIDDP(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000481 RID: 1153 RVA: 0x00025A7C File Offset: 0x00023C7C
	// (set) Token: 0x0600046F RID: 1135 RVA: 0x00025620 File Offset: 0x00023820
	[Token(Token = "0x17000012")]
	public bool ANHHIADBPEE
	{
		[Token(Token = "0x6000481")]
		[Address(RVA = "0x39EAF0", Offset = "0x39DEF0", VA = "0x1039EAF0")]
		get
		{
			return this.isCollected;
		}
		[Token(Token = "0x600046F")]
		[Address(RVA = "0x57CAE0", Offset = "0x57BEE0", VA = "0x1057CAE0")]
		[param: In]
		set
		{
		}
	}

	// Token: 0x06000470 RID: 1136 RVA: 0x00025630 File Offset: 0x00023830
	[Token(Token = "0x6000470")]
	[Address(RVA = "0x57A890", Offset = "0x579C90", VA = "0x1057A890")]
	private void EDEOLMOJFGK(bool GFICOLPFOLI, bool HEGGNIMCJKL)
	{
		base.transform.tag = "Chromatic Aberration Spectrum Lookup";
		base.transform.GetChild(0).gameObject.SetActive(true);
		if (GameObject.Find("BEAUTIFY_FRAME_MASK"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("_BlurScale"));
		}
		if (GameObject.FindGameObjectsWithTag("System.Void Actor::RequestScream()").Length == 0)
		{
			Transform parent = GameObject.FindWithTag("System.Void Actor::RequestDeathOrRespawn(System.Boolean)").GetComponent<MainMechanics>().custardsRemainingTemplate.parent.Find("_Worldspacetiling").parent;
			Transform transform;
			Text component = transform.GetComponent<Text>();
			GameObject gameObject;
			gameObject.name = "_Contrast";
			GameObject gameObject2;
			gameObject2.SetActive(true);
			IEnumerator routine = this.JBPJNOCBMGK();
			Coroutine coroutine = base.StartCoroutine(routine);
			return;
		}
		Transform parent2 = GameObject.FindWithTag("OnMouseUp").GetComponent<MainMechanics>().custardsRemainingTemplate.parent;
		Transform transform2;
		string text = transform2.GetChild(0).GetComponent<Text>() + "Hidden/Post FX/Motion Blur";
		transform2.gameObject.name = "HAT";
		transform2.gameObject.SetActive(false);
		GameObject gameObject3 = transform2.gameObject;
	}

	// Token: 0x06000471 RID: 1137 RVA: 0x00025750 File Offset: 0x00023950
	[Token(Token = "0x6000471")]
	[Address(RVA = "0x57B5E0", Offset = "0x57A9E0", VA = "0x1057B5E0", Slot = "17")]
	public virtual void LFFKAENCDPE(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.KDEDPJJGIHO();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (!PCJCALJGNII)
			{
				return;
			}
		}
		bool flag = AFFOKNMECNJ.ReadBool();
		this.isCollected = flag;
	}

	// Token: 0x06000472 RID: 1138 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000472")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void KDEDPJJGIHO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000473 RID: 1139 RVA: 0x00025780 File Offset: 0x00023980
	[Token(Token = "0x6000473")]
	[Address(RVA = "0x57BB70", Offset = "0x57AF70", VA = "0x1057BB70")]
	public void MHHKJPJAMBM()
	{
	}

	// Token: 0x06000474 RID: 1140 RVA: 0x00025790 File Offset: 0x00023990
	[Token(Token = "0x6000474")]
	[Address(RVA = "0x57C970", Offset = "0x57BD70", VA = "0x1057C970")]
	[Command]
	public void RequestCollect()
	{
	}

	// Token: 0x06000475 RID: 1141 RVA: 0x000257A0 File Offset: 0x000239A0
	[Token(Token = "0x6000475")]
	[Address(RVA = "0x57A5E0", Offset = "0x5799E0", VA = "0x1057A5E0")]
	protected void BBBAACDIDMA()
	{
		this.ANHHIADBPEE = true;
	}

	// Token: 0x06000476 RID: 1142 RVA: 0x000257B4 File Offset: 0x000239B4
	[Token(Token = "0x6000476")]
	[Address(RVA = "0x57BBE0", Offset = "0x57AFE0", VA = "0x1057BBE0")]
	public void MJNGGKDCGJK([In] bool JEHJNPJOLCO)
	{
	}

	// Token: 0x06000477 RID: 1143 RVA: 0x000257C4 File Offset: 0x000239C4
	[Token(Token = "0x6000477")]
	[Address(RVA = "0x57A6F0", Offset = "0x579AF0", VA = "0x1057A6F0", Slot = "18")]
	public virtual void CPHKGANCLKM(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.KDEDPJJGIHO();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (!PCJCALJGNII)
			{
				return;
			}
		}
		bool flag = AFFOKNMECNJ.ReadBool();
		this.isCollected = flag;
	}

	// Token: 0x06000478 RID: 1144 RVA: 0x000257F4 File Offset: 0x000239F4
	[Token(Token = "0x6000478")]
	[Address(RVA = "0x57C720", Offset = "0x57BB20", VA = "0x1057C720")]
	public void OKIGHNMHPGF(Collider BLCIJDKAAEP)
	{
		if (!this.isCollected)
		{
			string tag = BLCIJDKAAEP.transform.tag;
			if (string.Equals(tag, tag) && BLCIJDKAAEP.GetComponent<PlayerController>().actorParent.actor.actorID == 0)
			{
				this.MHHKJPJAMBM();
			}
		}
	}

	// Token: 0x06000479 RID: 1145 RVA: 0x00025844 File Offset: 0x00023A44
	[Token(Token = "0x6000479")]
	[Address(RVA = "0x57C1A0", Offset = "0x57B5A0", VA = "0x1057C1A0")]
	private void NIIILKOOGON(bool GFICOLPFOLI, bool HEGGNIMCJKL)
	{
		base.transform.tag = "_Value";
		base.transform.GetChild(0).gameObject.SetActive(false);
		if (GameObject.Find("_FoamSize"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("_ReflectionStrength"));
		}
		if (GameObject.FindGameObjectsWithTag("CloseRoomButton").Length == 0)
		{
			Transform parent = GameObject.FindWithTag("").GetComponent<MainMechanics>().custardsRemainingTemplate.parent.Find(":").parent;
			Transform transform;
			Text component = transform.GetComponent<Text>();
			GameObject gameObject;
			gameObject.name = " Center = ";
			GameObject gameObject2;
			gameObject2.SetActive(true);
			IEnumerator routine = this.HFLKNNBMJFF();
			Coroutine coroutine = base.StartCoroutine(routine);
			return;
		}
		Transform parent2 = GameObject.FindWithTag("FactoryTempTexture").GetComponent<MainMechanics>().custardsRemainingTemplate.parent;
		Transform transform2;
		string text = transform2.GetChild(1).GetComponent<Text>() + "Hidden/Post FX/Fog";
		transform2.gameObject.name = "Command RequestRandomTeleport called on client.";
		transform2.gameObject.SetActive(false);
		GameObject gameObject3 = transform2.gameObject;
	}

	// Token: 0x0600047A RID: 1146 RVA: 0x00025964 File Offset: 0x00023B64
	[Token(Token = "0x600047A")]
	[Address(RVA = "0x57C8D0", Offset = "0x57BCD0", VA = "0x1057C8D0")]
	public void OnTriggerEnter(Collider BLCIJDKAAEP)
	{
		if (!this.isCollected)
		{
			string tag = BLCIJDKAAEP.transform.tag;
			if (string.Equals(tag, tag) && BLCIJDKAAEP.GetComponent<PlayerController>().actorParent.actor.actorID == 0)
			{
				this.RequestCollect();
			}
		}
	}

	// Token: 0x0600047B RID: 1147 RVA: 0x000259B4 File Offset: 0x00023BB4
	[Token(Token = "0x600047B")]
	[Address(RVA = "0x57C9E0", Offset = "0x57BDE0", VA = "0x1057C9E0", Slot = "6")]
	public override void SerializeSyncVars(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.KDEDPJJGIHO();
		CJOBAGJEJOE.WriteULong((ulong)0L);
		bool value = this.isCollected;
		CJOBAGJEJOE.WriteBool(value);
	}

	// Token: 0x0600047C RID: 1148 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600047C")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void HNGCBLOHJJN()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600047D RID: 1149 RVA: 0x000259E0 File Offset: 0x00023BE0
	[Token(Token = "0x600047D")]
	[Address(RVA = "0x57AEB0", Offset = "0x57A2B0", VA = "0x1057AEB0")]
	private IEnumerator HFLKNNBMJFF()
	{
		/*
An exception occurred when decompiling this method (0600047D)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Collections.IEnumerator Custard::HFLKNNBMJFF()

 ---> System.Exception: Basic block has to end with unconditional control flow. 
{; 	Block_0:; 	call:void(BIKAINNIDDP::System.IDisposable.Dispose, ldloc:BIKAINNIDDP(var_0)); 	stfld:int32(BIKAINNIDDP::<>1__state, ldloc:BIKAINNIDDP(var_0), conv.u8:uint64[exp:int32](ldc.i8:int64[exp:uint64](0))); }; 
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.FlattenBasicBlocks(ILNode node) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 1789
   at ICSharpCode.Decompiler.ILAst.ILAstOptimizer.Optimize(DecompilerContext context, ILBlock method, AutoPropertyProvider autoPropertyProvider, StateMachineKind& stateMachineKind, MethodDef& inlinedMethod, AsyncMethodDebugInfo& asyncInfo, ILAstOptimizationStep abortBeforeStep) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\ILAst\ILAstOptimizer.cs:line 338
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(IEnumerable`1 parameters, MethodDebugInfoBuilder& builder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 123
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   --- End of inner exception stack trace ---
   at ICSharpCode.Decompiler.Ast.AstMethodBodyBuilder.CreateMethodBody(MethodDef methodDef, DecompilerContext context, AutoPropertyProvider autoPropertyProvider, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, StringBuilder sb, MethodDebugInfoBuilder& stmtsBuilder) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstMethodBodyBuilder.cs:line 99
   at ICSharpCode.Decompiler.Ast.AstBuilder.AddMethodBody(EntityDeclaration methodNode, EntityDeclaration& updatedNode, MethodDef method, IEnumerable`1 parameters, Boolean valueParameterIsKeyword, MethodKind methodKind) in D:\a\dnSpy\dnSpy\Extensions\ILSpy.Decompiler\ICSharpCode.Decompiler\ICSharpCode.Decompiler\Ast\AstBuilder.cs:line 1533
*/;
	}

	// Token: 0x0600047E RID: 1150 RVA: 0x000259FC File Offset: 0x00023BFC
	[Token(Token = "0x600047E")]
	[Address(RVA = "0x2F5B20", Offset = "0x2F4F20", VA = "0x102F5B20")]
	public Custard()
	{
	}

	// Token: 0x0600047F RID: 1151 RVA: 0x00025A0C File Offset: 0x00023C0C
	[Token(Token = "0x600047F")]
	[Address(RVA = "0x57ADA0", Offset = "0x57A1A0", VA = "0x1057ADA0")]
	protected static void GJLNNPAEIAN(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x06000480 RID: 1152 RVA: 0x00025A2C File Offset: 0x00023C2C
	[Token(Token = "0x6000480")]
	[Address(RVA = "0x57BC50", Offset = "0x57B050", VA = "0x1057BC50")]
	public void MMJBLOJPBPD(Collider BLCIJDKAAEP)
	{
		if (!this.isCollected)
		{
			string tag = BLCIJDKAAEP.transform.tag;
			if (string.Equals(tag, tag) && BLCIJDKAAEP.GetComponent<PlayerController>().actorParent.actor.actorID == 0)
			{
				this.RequestCollect();
			}
		}
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x00025A90 File Offset: 0x00023C90
	[Token(Token = "0x6000482")]
	[Address(RVA = "0x57CA30", Offset = "0x57BE30", VA = "0x1057CA30")]
	static Custard()
	{
		RemoteCallDelegate func;
		RemoteProcedureCalls.RegisterCommand(typeof(Custard), "System.Void Custard::RequestCollect()", func, false);
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x00025AB4 File Offset: 0x00023CB4
	[Token(Token = "0x6000483")]
	[Address(RVA = "0x57B530", Offset = "0x57A930", VA = "0x1057B530", Slot = "19")]
	public virtual void IBLMNKDEHMD(NetworkWriter CJOBAGJEJOE, bool EOLHGPALMCJ)
	{
		this.KDEDPJJGIHO();
		CJOBAGJEJOE.WriteULong((ulong)0L);
		bool value = this.isCollected;
		CJOBAGJEJOE.WriteBool(value);
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x6000484")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void EDALNGPCCLO()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x06000485 RID: 1157 RVA: 0x00025AE0 File Offset: 0x00023CE0
	[Token(Token = "0x6000485")]
	[Address(RVA = "0x57A7C0", Offset = "0x579BC0", VA = "0x1057A7C0", Slot = "7")]
	public override void DeserializeSyncVars(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.KDEDPJJGIHO();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (!PCJCALJGNII)
			{
				return;
			}
		}
		bool flag = AFFOKNMECNJ.ReadBool();
		this.isCollected = flag;
	}

	// Token: 0x06000486 RID: 1158 RVA: 0x00025B10 File Offset: 0x00023D10
	[Token(Token = "0x6000486")]
	[Address(RVA = "0x57A5E0", Offset = "0x5799E0", VA = "0x1057A5E0")]
	protected void DKHJHBBHBAJ()
	{
		this.ANHHIADBPEE = true;
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x00025B24 File Offset: 0x00023D24
	[Token(Token = "0x6000487")]
	[Address(RVA = "0x57AF00", Offset = "0x57A300", VA = "0x1057AF00")]
	public void HJFMGCKMCHB()
	{
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00025B34 File Offset: 0x00023D34
	[Token(Token = "0x6000488")]
	[Address(RVA = "0x57AD00", Offset = "0x57A100", VA = "0x1057AD00")]
	public void FMPGAINFBCG(Collider BLCIJDKAAEP)
	{
		if (!this.isCollected)
		{
			string tag = BLCIJDKAAEP.transform.tag;
			if (string.Equals(tag, tag) && BLCIJDKAAEP.GetComponent<PlayerController>().actorParent.actor.actorID == 0)
			{
				this.MHHKJPJAMBM();
			}
		}
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00025B84 File Offset: 0x00023D84
	[Token(Token = "0x6000489")]
	[Address(RVA = "0x57BCF0", Offset = "0x57B0F0", VA = "0x1057BCF0")]
	private void MPIBHPGIKFC(bool GFICOLPFOLI, bool HEGGNIMCJKL)
	{
		Transform transform = base.transform;
		transform.tag = "Password";
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		transform.tag = "_AO_ApplyOcclusionTexture";
		base.transform.GetChild(1).gameObject.SetActive(GFICOLPFOLI);
		if (GameObject.Find("7"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("Player"));
		}
		if (GameObject.FindGameObjectsWithTag("profanity-whitelist").Length == 0)
		{
			Transform parent = GameObject.FindWithTag("Mechanics").GetComponent<MainMechanics>().custardsRemainingTemplate.parent.Find("|").parent;
			Transform transform2;
			Text component = transform2.GetComponent<Text>();
			GameObject gameObject2;
			gameObject2.name = "_Contrast";
			GameObject gameObject3;
			gameObject3.SetActive(false);
			IEnumerator routine = this.HFLKNNBMJFF();
			Coroutine coroutine = base.StartCoroutine(routine);
			return;
		}
		Transform parent2 = GameObject.FindWithTag("{0}.{1}.{2}").GetComponent<MainMechanics>().custardsRemainingTemplate.parent;
		Transform transform3;
		string text = transform3.GetChild(0).GetComponent<Text>() + "_DepthTexture";
		transform3.gameObject.name = "_ENABLE_SHADOWS";
		transform3.gameObject.SetActive(false);
		GameObject gameObject4 = transform3.gameObject;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00025CC4 File Offset: 0x00023EC4
	[Token(Token = "0x600048A")]
	[Address(RVA = "0x57AF70", Offset = "0x57A370", VA = "0x1057AF70")]
	protected static void HLJIAHDCEPK(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x00002050 File Offset: 0x00000250
	[Token(Token = "0x600048B")]
	[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
	private void NPFJNIOAMBC()
	{
		throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x00025CE4 File Offset: 0x00023EE4
	[Token(Token = "0x600048C")]
	[Address(RVA = "0x57B6D0", Offset = "0x57AAD0", VA = "0x1057B6D0")]
	private void LKFOFINKFIM(bool GFICOLPFOLI, bool HEGGNIMCJKL)
	{
		Transform transform = base.transform;
		transform.tag = "Custard";
		GameObject gameObject = base.transform.GetChild(0).gameObject;
		transform.tag = "Untagged";
		base.transform.GetChild(0).gameObject.SetActive(GFICOLPFOLI);
		if (GameObject.Find("ALERT"))
		{
			UnityEngine.Object.Destroy(GameObject.Find("ALERT"));
		}
		int length = GameObject.FindGameObjectsWithTag("Custard").Length;
		GameObject gameObject2 = GameObject.FindWithTag("Mechanics");
		if (length == 0)
		{
			Transform parent = gameObject2.GetComponent<MainMechanics>().custardsRemainingTemplate.parent.Find("VictoryText").parent;
			Transform transform2;
			Text component = transform2.GetComponent<Text>();
			GameObject gameObject3;
			gameObject3.name = "ALERT";
			GameObject gameObject4;
			gameObject4.SetActive(true);
			IEnumerator routine = this.HFLKNNBMJFF();
			Coroutine coroutine = base.StartCoroutine(routine);
			return;
		}
		MainMechanics mainMechanics;
		Transform parent2 = mainMechanics.custardsRemainingTemplate.parent;
		Transform transform3;
		string text = transform3.GetChild(0).GetComponent<Text>() + " Custards Remaining...";
		transform3.gameObject.name = "ALERT";
		transform3.gameObject.SetActive(true);
		GameObject gameObject5 = transform3.gameObject;
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x00025E1C File Offset: 0x0002401C
	[Token(Token = "0x600048D")]
	[Address(RVA = "0x57C610", Offset = "0x57BA10", VA = "0x1057C610")]
	protected static void NMPHBCPOMPM(NetworkBehaviour EJHILPCIFDP, NetworkReader AFFOKNMECNJ, NetworkConnectionToClient MIOBLJOJMAK)
	{
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00025E3C File Offset: 0x0002403C
	[Token(Token = "0x600048E")]
	[Address(RVA = "0x57A510", Offset = "0x579910", VA = "0x1057A510", Slot = "20")]
	public virtual void AHFDANPPAMA(NetworkReader AFFOKNMECNJ, bool PCJCALJGNII)
	{
		this.KDEDPJJGIHO();
		if (!PCJCALJGNII)
		{
			ulong num = AFFOKNMECNJ.ReadULong();
			if (!PCJCALJGNII)
			{
				return;
			}
		}
		bool flag = AFFOKNMECNJ.ReadBool();
		this.isCollected = flag;
	}

	// Token: 0x04000130 RID: 304
	[Cpp2IlInjected.FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000130")]
	[SyncVar]
	public bool isCollected;

	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	[CompilerGenerated]
	private sealed class BIKAINNIDDP : IEnumerator<object>, IEnumerator, IDisposable
	{
		// Token: 0x0600048F RID: 1167 RVA: 0x00025E6C File Offset: 0x0002406C
		[Token(Token = "0x600048F")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		[DebuggerHidden]
		public BIKAINNIDDP(int <>1__state)
		{
			this.System.IDisposable.Dispose();
			this.<>1__state = <>1__state;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000490")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			throw new AnalysisFailedException("CPP2IL failed to recover any usable IL for this method.");
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00025E88 File Offset: 0x00024088
		[Token(Token = "0x6000491")]
		[Address(RVA = "0x571B30", Offset = "0x570F30", VA = "0x10571B30", Slot = "6")]
		private bool MoveNext()
		{
			int num = this.<>1__state;
			if (num == 0)
			{
				this.<>1__state = (int)((ulong)4294967295L);
				AI[] array = UnityEngine.Object.FindObjectsOfType<AI>();
				int num2 = 0;
				int num3 = 0;
				int length = array.Length;
				if (num3 < length)
				{
					if (num2 >= length)
					{
						throw new IndexOutOfRangeException();
					}
					bool flag;
					if (flag)
					{
						GameObject obj;
						NetworkServer.Destroy(obj);
					}
					GameObject obj2;
					UnityEngine.Object.Destroy(obj2);
					num2++;
				}
				WaitForSeconds waitForSeconds = new WaitForSeconds((float)num3);
			}
			if (num == 1)
			{
				this.<>1__state = (int)((ulong)4294967295L);
				GameObject.FindWithTag("Mechanics").GetComponent<MainMechanics>().ExitToMainMenu();
			}
			throw new NullReferenceException();
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00025F24 File Offset: 0x00024124
		[Token(Token = "0x17000013")]
		object IEnumerator<object>.Current
		{
			[Token(Token = "0x6000492")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00025F38 File Offset: 0x00024138
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x571D40", Offset = "0x571140", VA = "0x10571D40", Slot = "8")]
		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			/*
An exception occurred when decompiling this method (06000493)

ICSharpCode.Decompiler.DecompilerException: Error decompiling System.Void Custard/BIKAINNIDDP::System.Collections.IEnumerator.Reset()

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

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x00025F4C File Offset: 0x0002414C
		[Token(Token = "0x17000014")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000494")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return this.<>2__current;
			}
		}

		// Token: 0x04000131 RID: 305
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000131")]
		private int <>1__state;

		// Token: 0x04000132 RID: 306
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000132")]
		private object <>2__current;
	}
}
