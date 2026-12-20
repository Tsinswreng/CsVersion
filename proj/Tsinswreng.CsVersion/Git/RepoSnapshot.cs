namespace Tsinswreng.CsVersion.Git;

using Tsinswreng.CsCore;

[Doc($$"""
一個倉庫在某一刻的快照。

*`IsRepo` 與 `Error` 的關係*：`IsRepo` 為 false 表示這裡根本不是倉庫
（沒有 `.git`）；`Error` 非空則表示「本來該是倉庫、但讀取失敗」，
此時其餘欄位可能只填了一部分，`Dirty` 會被保守地標成 true。
""")]
public class RepoSnapshot{

	/// 目錄名（不是完整路徑）。
	public str Name = "";

	/// 完整路徑。
	public str Dir = "";

	/// 這個目錄是否是 git 倉庫。
	public bool IsRepo;

	/// 讀取失敗時的原因；正常為 null。
	public str? Error;

	/// 遠端位址（已去掉 `.git`）；沒有 origin 時為空。
	public str GitUrl = "";

	/// 分支名；分離頭部時為空。
	public str Branch = "";

	/// HEAD 是否處於分離狀態。
	public bool IsDetached;

	/// HEAD 的完整提交雜湊。
	public str Commit = "";

	/// HEAD 的提交時刻（committer time）。
	public str CommittedAt = "";

	/// 指向 HEAD 的標籤；沒有為空。
	public str Tag = "";

	/// 有沒有未提交改動（只看工作區與索引）。
	public bool HasUncommittedChanges;

	/// 未提交改動的檔案數。
	public i32 ChangedFileCount;

	/// 未提交改動的檔案清單；路徑相對倉庫根目錄，狀態為精簡的 Git 狀態碼。
	public IList<RepoChange> Changes = [];

	/// 清單用的完整判定：未提交、未推送、或遠端根本沒有這個分支，任一成立即為 true。
	public bool Dirty;

	/// HEAD 不在 `origin/<Branch>` 上，或根本沒有這個遠端分支。
	public bool Unpushed;

	/// 本地分支有沒有設定上游。
	public bool HasUpstream;

	/// 上游分支名，例如 `origin/master`。
	public str? Upstream;

	/// 領先上游幾個提交。
	public i32 Ahead;

	/// 落後上游幾個提交；沒有上游資訊時為 null。
	public i32? Behind;
}

/// 一項未提交的檔案改動。
public class RepoChange{

	/// 相對倉庫根目錄的路徑，使用 `/` 分隔。
	public str Path = "";

	/// 精簡狀態碼：`M`、`A`、`D`、`R`、`T`、`U`、`??`。
	public str Status = "";
}
