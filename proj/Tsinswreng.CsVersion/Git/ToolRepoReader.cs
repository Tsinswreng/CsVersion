namespace Tsinswreng.CsVersion.Git;

using LibGit2Sharp;
using Tsinswreng.CsCore;
using Tsinswreng.CsVersion.Time;

[Doc($$"""
把一個目錄讀成 {{nameof(RepoSnapshot)}}。

*只讀本地狀態、不連網*：分支、提交、標籤、上游領先落後，全部取自本地已有的引用。
「落後」是相對上次 fetch 的結果；要精確，呼叫方先自行 fetch。
""")]
public static class ToolRepoReader{

	/// 讀一次快照。
	[Doc(@"#Prm[目錄。]#Prm[是否允許向上尋找倉庫根；false 時要求該目錄自己就是倉庫根。]#Rtn[快照；不是倉庫或讀取失敗時由旗標表達，不拋例外。]")]
	public static RepoSnapshot Read(str Dir, bool AllowDiscover){
		var Info = new RepoSnapshot{
			Name = MkName(Dir),
			Dir = Dir,
		};
		var OpenPath = Dir;
		if(AllowDiscover){
			var Discovered = Repository.Discover(OpenPath);
			if(Discovered == null){
				return Info;
			}
			OpenPath = Discovered;
		}else if(!IsRepoRoot(Dir)){
			return Info;
		}

		// 能走到這裡就代表「這裡應該是個倉庫」；即使打開失敗也記成讀取失敗，
		// 而不是誤報成「不是 git 倉庫」。
		Info.IsRepo = true;
		try{
			using var Repo = new Repository(OpenPath);
			var Head = Repo.Head;
			var Tip = Head.Tip;

			Info.IsDetached = Repo.Info.IsHeadDetached;
			// 分離頭部沒有分支名，清單裡留空；分支名只在有實際分支時才有意義。
			Info.Branch = Info.IsDetached || Tip == null ? "" : Head.FriendlyName;
			Info.Commit = Tip?.Sha ?? "";
			// 用 committer 時間：rebase／cherry-pick 之後 author 時間可能還是原作者的舊時間。
			Info.CommittedAt = Tip == null ? "" : ToolTime.MkIsoTime(Tip.Committer.When);
			var Origin = Repo.Network.Remotes.FirstOrDefault(X => X.Name == "origin");
			Info.GitUrl = NormalizeGitUrl(Origin?.Url ?? "");
			Info.Tag = FindHeadTag(Repo);

			// 未提交改動的判定：索引裡的 gitlink 與工作區中的嵌套倉庫都是別人的倉庫，
			// 父庫不為它們的狀態負責。
			var WorkDir = Repo.Info.WorkingDirectory;
			if(WorkDir != null){
				Info.Changes = ReadChanges(Repo, WorkDir);
				Info.ChangedFileCount = Info.Changes.Count;
				Info.HasUncommittedChanges = Info.ChangedFileCount > 0;
			}

			// Dirty 的判定順序：先看遠端有沒有同名分支，再看 HEAD 是否已包含在
			// 遠端分支裡，最後才看工作區。三條都只讀本地已有的遠端追蹤引用。
			Info.Unpushed = !IsHeadPushed(Repo, Info.Branch, Tip);
			Info.Dirty = ComputeManifestDirty(Repo, Info, Origin, Tip);

			// 上游資訊取自本地的遠端追蹤引用。
			if(!Info.IsDetached && Head.IsTracking && Head.TrackedBranch != null){
				Info.HasUpstream = true;
				Info.Upstream = Head.TrackedBranch.FriendlyName;
				var Details = Head.TrackingDetails;
				Info.Ahead = Details.AheadBy ?? 0;
				Info.Behind = Details.BehindBy;
			}
		}catch(Exception Ex){
			Info.Error = Ex.Message;
			// 讀不出來的倉庫無法保證能靠 GitUrl + Branch + Commit 還原，保守標成 dirty。
			Info.Dirty = true;
		}
		return Info;
	}

	/// 讀取目錄下第一層的 git 倉庫，略過隱藏目錄；結果依目錄名排序。
	/// 用於列出 TswgLib 下各庫倉，呼叫方不必再自行判斷哪個子目錄是倉庫。
	public static IList<RepoSnapshot> ReadChildRepos(str Dir){
		var Ans = new List<RepoSnapshot>();
		if(!Directory.Exists(Dir)){
			return Ans;
		}
		foreach(var Child in Directory.EnumerateDirectories(Dir).OrderBy(X => X, StringComparer.Ordinal)){
			var Name = Path.GetFileName(Child);
			if(Name.StartsWith('.')){
				continue;
			}
			if(!IsRepoRoot(Child)){
				continue;
			}
			Ans.Add(Read(Child, false));
		}
		return Ans;
	}

	/// 這個目錄自己是不是倉庫根（`.git` 可能是目錄，也可能是 worktree 用的檔案）。
	public static bool IsRepoRoot(str Dir){
		return Directory.Exists(Path.Combine(Dir, ".git")) || File.Exists(Path.Combine(Dir, ".git"));
	}

	/// `https://host/owner/repo(.git)` 與 `git@host:owner/repo(.git)` 統一成前者，去掉結尾的 `.git`。
	public static str NormalizeGitUrl(str Url){
		var S = Url.Trim();
		if(S.StartsWith("git@", StringComparison.Ordinal)){
			var Rest = S.Substring(4);
			var Idx = Rest.IndexOf(':');
			if(Idx > 0){
				S = "https://" + Rest.Substring(0, Idx) + "/" + Rest.Substring(Idx+1);
			}
		}
		if(S.EndsWith(".git", StringComparison.OrdinalIgnoreCase)){
			S = S[..^4];
		}
		return S;
	}

	/// 取目錄名；容忍結尾的分隔符。
	static str MkName(str Dir){
		var Trimmed = Dir.TrimEnd('/', '\\');
		var Name = Path.GetFileName(Trimmed);
		return string.IsNullOrEmpty(Name) ? Trimmed : Name;
	}

	/// 清單的 Dirty：整體標準是「無法只靠 GitUrl + Branch + Commit 還原當時依賴的狀態」。
	static bool ComputeManifestDirty(Repository Repo, RepoSnapshot Info, Remote? Origin, Commit? Tip){
		// 1. detached 或沒有分支名，無法指出要從哪個遠端分支還原。
		if(Info.IsDetached || Info.Branch == "" || Tip == null){
			return true;
		}
		// 2. 沒有 origin remote，連遠端位址都不完整。
		if(Origin == null){
			return true;
		}
		// 3. 遠端沒有同名分支：本地分支可能只存在這臺機器上。
		if(FindOriginBranch(Repo, Info.Branch)?.Tip == null){
			return true;
		}
		// 4. HEAD 不是遠端分支的祖先，代表有提交沒推上去。
		if(Info.Unpushed){
			return true;
		}
		// 5. 最後才看工作區／索引：未追蹤也算，忽略檔與嵌套倉庫已在 CountChangedFiles 排除。
		return Info.ChangedFileCount > 0;
	}

	/// 找 origin 上的同名遠端分支；沒有就回 null。
	static Branch? FindOriginBranch(Repository Repo, str Branch){
		if(Branch == ""){
			return null;
		}
		return Repo.Branches["origin/"+Branch];
	}

	/// HEAD 是否已經在 `origin/<Branch>` 上（含「HEAD 就是遠端分支」與「HEAD 是它的祖先」）。
	static bool IsHeadPushed(Repository Repo, str Branch, Commit? Tip){
		if(Tip == null){
			return false;
		}
		var RemoteBranch = FindOriginBranch(Repo, Branch);
		if(RemoteBranch?.Tip == null){
			return false;
		}
		var MergeBase = Repo.ObjectDatabase.FindMergeBase(Tip, RemoteBranch.Tip);
		return MergeBase != null && MergeBase.Sha == Tip.Sha;
	}

	/// 未提交改動的檔案清單；排除 gitlink 與嵌套的獨立倉庫。
	/// 保留路徑與精簡狀態，供命令在繼續執行前警告並列出改動。
	static IList<RepoChange> ReadChanges(Repository Repo, str WorkDir){
		var GitLinks = Repo.Index
			.Where(I => I.Mode == Mode.GitLink)
			.Select(I => I.Path.Replace('\\', '/'))
			.ToHashSet(StringComparer.Ordinal);
		var Status = Repo.RetrieveStatus(new StatusOptions{
			IncludeUntracked = true,
			RecurseUntrackedDirs = true,
		});
		var Seen = new HashSet<str>(StringComparer.Ordinal);
		var Ans = new List<RepoChange>();
		foreach(var One in Status){
			if(One.State == FileStatus.Unaltered){
				continue;
			}
			if((One.State & FileStatus.Ignored) != 0){
				continue;
			}
			var Relative = One.FilePath.Replace('\\', '/');
			if(GitLinks.Contains(Relative) || IsNestedRepo(WorkDir, One)){
				continue;
			}
			if(!Seen.Add(Relative)){
				continue;
			}
			Ans.Add(new RepoChange{
				Path = Relative,
				Status = MkChangeStatus(One.State),
			});
		}
		Ans.Sort((A, B) => StringComparer.Ordinal.Compare(A.Path, B.Path));
		return Ans;
	}

	/// 把 LibGit2Sharp 的狀態旗標收斂成單一、供人閱讀的狀態碼。
	static str MkChangeStatus(FileStatus State){
		if((State & FileStatus.Conflicted) != 0){
			return "U";
		}
		if((State & (FileStatus.RenamedInIndex | FileStatus.RenamedInWorkdir)) != 0){
			return "R";
		}
		if((State & (FileStatus.DeletedFromIndex | FileStatus.DeletedFromWorkdir)) != 0){
			return "D";
		}
		if((State & (FileStatus.TypeChangeInIndex | FileStatus.TypeChangeInWorkdir)) != 0){
			return "T";
		}
		if((State & FileStatus.NewInIndex) != 0){
			return "A";
		}
		if((State & FileStatus.NewInWorkdir) != 0){
			return "??";
		}
		if((State & (FileStatus.ModifiedInIndex | FileStatus.ModifiedInWorkdir)) != 0){
			return "M";
		}
		if((State & FileStatus.Unreadable) != 0){
			return "?";
		}
		return "?";
	}

	/// 判斷一條未跟蹤記錄是否就是某個獨立倉庫的根目錄。
	static bool IsNestedRepo(str WorkDir, StatusEntry Entry){
		if((Entry.State & FileStatus.NewInWorkdir) == 0){
			return false;
		}
		var Dir = Path.Combine(WorkDir, Entry.FilePath);
		return Directory.Exists(Dir)
			&& (Directory.Exists(Path.Combine(Dir, ".git")) || File.Exists(Path.Combine(Dir, ".git")));
	}

	/// HEAD 上的標籤；多個標籤指向同一提交時按名稱排序取第一個，讓輸出可重現。
	static str FindHeadTag(Repository Repo){
		var Sha = Repo.Head.Tip?.Sha;
		if(Sha == null){
			return "";
		}
		var Tag = Repo.Tags
			.Where(X => X.PeeledTarget?.Sha == Sha)
			.OrderBy(X => X.FriendlyName, StringComparer.Ordinal)
			.FirstOrDefault();
		return Tag?.FriendlyName ?? "";
	}
}
