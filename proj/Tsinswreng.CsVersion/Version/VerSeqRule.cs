namespace Tsinswreng.CsVersion.Version;

using Tsinswreng.CsCore;

[Doc($$"""
發布序號的遞增規則。

*為什麼要有序號*：語義版本是給人看的名字，可能跳號、可能改寫法；
而 Android 的 `versionCode` 這類場合要求「必須比上一版大」。故另記一個序號，
只保證單調遞增。

*版本沒變就不動*：同一版重跑命令要得到同一個序號，否則重跑一次建置就像發了一個新版本。
""")]
public static class VerSeqRule{

	/// 算出新序號。
	[Doc(@"#Prm[舊序號；0 表示還沒有（第一次用）。]#Prm[舊版本號。]#Prm[新版本號。]#Rtn[新序號。]")]
	public static i32 MkVerSeq(i32 OldSeq, str OldSemVer, str NewSemVer){
		if(OldSeq <= 0){
			return 1;
		}
		return str.Equals(OldSemVer, NewSemVer, StringComparison.Ordinal)
			? OldSeq
			: OldSeq + 1;
	}
}
