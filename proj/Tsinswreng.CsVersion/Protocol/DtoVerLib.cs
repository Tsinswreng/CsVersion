namespace Tsinswreng.CsVersion.Protocol;

using System.Text.Json.Serialization;
using Tsinswreng.CsCore;

[Doc($$"""
TswgLib 重建清單裡一個庫的條目。

*它回答什麼*：重建時要把這個庫切到哪個提交。故只記提交相關的東西，
不記版本號——版本是產品的事，記在產品自己的清單裡。
""")]
public class DtoVerLib{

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

	/// 這個庫裡對外可引用的套件名（一個庫可能有多個套件）。
	public List<str> Packages{get;set;} = [];
}
