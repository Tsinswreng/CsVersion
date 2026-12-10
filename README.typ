#import "@preview/tsinswreng-auto-heading:0.1.0": auto-heading
#let H = auto-heading

#H[版本協議與發版工具的共用庫][

	本庫只放「跟具體產品無關」的那部分：清單長什麼樣、怎麼從 git 讀出一份提交、
	序號怎麼遞增、版本說明放哪、`gh` 的參數怎麼組。

	產品的差異（哪幾個前端專案、哪個目錄、什麼 RID）一律由呼叫方以參數注入，
	庫本身不知道任何產品名。

]

#H[內容][

	#H[Protocol][
		`manifest.json`（產品版本清單）、TswgLib 的重建清單、`release.json` 的 DTO。
		欄位順序即序列化順序；`Tag` 與 `Dirty` 只在有值時出現。

		產品清單與重建清單*是兩份不同的東西*：前者記「這是第幾版」（含 `SemVer` 與 `VerSeq`），
		後者記「用了哪些提交」。不要合併。
	]

	#H[Git][
		`ToolRepoReader.Read` 把一個目錄讀成 `RepoSnapshot`：分支、提交、提交時刻、標籤、
		是否已推送、上游領先落後、工作區是否乾淨（排除 gitlink 與嵌套倉庫）。

		只讀本地已有的引用，不連網；落後是相對上次 fetch 的結果。
	]

	#H[Time][
		ISO 8601 格式：一律帶時區，零時區寫 `Z`；毫秒只在真的有值時才寫。
		git 的提交時刻精確到秒，所以不會出現 `.000`。
	]

	#H[Version][
		`VerSeqRule.MkVerSeq`：序號從 1 起，語義版本變了才加一。
		Android 的 `versionCode` 直接用它，不做換算。
	]

	#H[Release][
		`ToolNotes.Find`：找 `ChangeLog/<序號>-<版本>/<語系>/index.typ`（或 `.md`），
		不規定格式，找到什麼就回什麼。

		`GhArgs.Mk`：只組 `gh release create` 的參數，不執行。執行留給呼叫方，
		這樣同一套流程可以用在腳本、dry-run 與測試。
	]

	#H[Json][
		`ToolJson.Options` 已掛好本庫的源生成解析器，AOT 下可用。
		產品不必把自己的 `AppJsonCtx` 拿來登記這些 DTO。
	]

]

#H[用法][

	#H[產品側讀清單][
		```cs
		var Man = JsonSerializer.Deserialize<DtoManifest>(Text, ToolJson.Options);
		var Ver = Man?.Product?.SemVer ?? "";
		```
	]

	#H[TswgLib 管理腳本][
		`TswgLib.cs` 以 `#:project` 引用本庫，倉庫快照、清單型別、時間格式與 JSON 選項都從這裡拿，
		不再各寫一份。
	]
]
