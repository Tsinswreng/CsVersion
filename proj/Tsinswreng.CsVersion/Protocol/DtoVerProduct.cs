namespace Tsinswreng.CsVersion.Protocol;

using System.Text.Json.Serialization;
using Tsinswreng.CsCore;

[Doc($$"""
TswgLib 重建清單裡產品倉的那一段。

*與 {{nameof(DtoManifestProduct)}} 的差別*：這裡多了 `Dir`（包內目錄名），
少了版本號；語義版本在產品自己的清單裡，兩份分開放、不合併。
""")]
public class DtoVerProduct{

	/// 產品目錄名；解開源碼包後就是這一層。
	public str Dir{get;set;} = "";

	/// 遠端位址（已去掉結尾的 `.git`）。
	public str GitUrl{get;set;} = "";

	/// 分支名；分離頭部時為空。
	public str Branch{get;set;} = "";

	/// 完整提交雜湊。
	public str Commit{get;set;} = "";

	/// 該提交的提交時刻。
	public str CommittedAt{get;set;} = "";

	/// 指向該提交的標籤；沒有就不寫。
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public str? Tag{get;set;}

	/// 是否無法只靠提交還原。
	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public bool Dirty{get;set;}
}
