namespace Tsinswreng.CsVersion.Time;

using Tsinswreng.CsCore;

[Doc($$"""
時間字串的統一格式。

*規則*：一律帶時區；零時區寫 `Z`，其餘寫 `±HH:MM`。
毫秒只在真的有值時才寫——git 的提交時刻精確到秒，硬寫 `.000` 只是噪音；
而「現在時刻」通常有毫秒，就保留。
""")]
public static class ToolTime{

	/// 格式化成 ISO 8601 字串。
	[Doc(@"#Prm[時間。]#Rtn[ISO 8601 字串，帶時區偏移。]")]
	public static str MkIsoTime(DateTimeOffset T){
		var Pattern = T.Millisecond == 0
			? "yyyy-MM-ddTHH:mm:ss"
			: "yyyy-MM-ddTHH:mm:ss.fff";
		return T.Offset == TimeSpan.Zero
			? T.ToString(Pattern, System.Globalization.CultureInfo.InvariantCulture) + "Z"
			: T.ToString(Pattern+"zzz", System.Globalization.CultureInfo.InvariantCulture);
	}
}
