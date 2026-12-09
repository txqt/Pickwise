using Avalonia;

namespace Pickwise.Services;

/// <summary>
/// UI chrome strings in English and Vietnamese. The League Client's own text
/// (queue names, error messages) is shown as the client provides it.
/// </summary>
public static class Localization
{
    public const string English = "en";
    public const string Vietnamese = "vi";

    private static readonly Dictionary<string, (string En, string Vi)> Strings = new()
    {
        ["AramMayhemHistory"] = ("ARAM Mayhem History", "Lịch sử ARAM Mayhem"),
        ["Accept"] = ("Accept", "Chấp nhận"),
        ["ActiveGame"] = ("Active Game", "Trận đang chơi"),
        ["AddFriend"] = ("Add friend", "Kết bạn"),
        ["ApplySpells"] = ("Apply Spells", "Áp dụng phép"),
        ["Augments"] = ("Augments", "Nâng cấp"),
        ["AvailableChampions"] = ("Available Champions", "Tướng khả dụng"),
        ["Back"] = ("Back", "Quay lại"),
        ["Ban"] = ("Ban", "Cấm"),
        ["Bench"] = ("Bench", "Dự bị"),
        ["CancelSearch"] = ("Cancel Search", "Huỷ tìm trận"),
        ["ChampionPool"] = ("Champion Pool", "Bể tướng"),
        ["ChampionSelect"] = ("Champion Select", "Chọn tướng"),
        ["ChampionTierList"] = ("Champion Tier List", "Xếp hạng tướng"),
        ["CheckForUpdates"] = ("Check for updates", "Kiểm tra cập nhật"),
        ["CheckProfile"] = ("Check profile", "Xem hồ sơ"),
        ["ChooseChampionHint"] = ("Choose a champion, then confirm your action.", "Chọn một tướng, sau đó xác nhận hành động."),
        ["Classic5v5"] = ("Classic 5v5", "Classic 5v5"),
        ["ClassicRules"] = ("Classic rules", "Luật Classic"),
        ["Close"] = ("Close", "Đóng"),
        ["Combat"] = ("Combat", "Giao tranh"),
        ["CreateLobby"] = ("Create Lobby", "Tạo phòng"),
        ["CurrentChampion"] = ("Current Champion", "Tướng hiện tại"),
        ["CurrentLobby"] = ("Current Lobby", "Phòng hiện tại"),
        ["CurrentSummoner"] = ("Current Summoner", "Người triệu hồi hiện tại"),
        ["Decline"] = ("Decline", "Từ chối"),
        ["Details"] = ("Details", "Chi tiết"),
        ["Economy"] = ("Economy", "Kinh tế"),
        ["Enemies"] = ("Enemies", "Đối thủ"),
        ["ExportCsv"] = ("Export CSV", "Xuất CSV"),
        ["Favorite"] = ("Favorite", "Yêu thích"),
        ["FilterChampion"] = ("Filter champion", "Lọc tướng"),
        ["FindMatch"] = ("Find Match", "Tìm trận"),
        ["IconCache"] = ("Icon cache", "Bộ nhớ biểu tượng"),
        ["InQueue"] = ("In queue", "Đang xếp hàng"),
        ["LeaveLobby"] = ("Leave Lobby", "Rời phòng"),
        ["LoadoutHint"] = ("Loadout changes apply only after you click.", "Thay đổi trang bị chỉ áp dụng sau khi bạn bấm."),
        ["Logs"] = ("Logs", "Nhật ký"),
        ["MatchDetail"] = ("Match Detail", "Chi tiết trận"),
        ["MatchHistory"] = ("Match History", "Lịch sử trận"),
        ["ModeSelection"] = ("Mode Selection", "Chọn chế độ"),
        ["NoAramMayhemAugmentSample"] = ("No ARAM Mayhem augment sample", "Chưa có mẫu nâng cấp ARAM Mayhem"),
        ["NoAugmentSample"] = ("No augment sample", "Chưa có mẫu nâng cấp"),
        ["Open"] = ("Open", "Mở"),
        ["OverrideQuickplaySpells"] = ("Override Quickplay spells", "Ghi đè phép Quickplay"),
        ["Pick"] = ("Pick", "Chọn"),
        ["PopularChampions"] = ("Popular Champions", "Tướng phổ biến"),
        ["PopularityOnly"] = ("Popularity only - not a recommendation.", "Chỉ phổ biến - không phải gợi ý."),
        ["QuickBan"] = ("Quick Ban", "Cấm nhanh"),
        ["QuickBans"] = ("Quick Bans", "Danh sách cấm nhanh"),
        ["QuickplaySlots"] = ("Quickplay Slots", "Ô Quickplay"),
        ["Random5v5"] = ("Random 5v5", "5v5 ngẫu nhiên"),
        ["Readiness"] = ("Readiness", "Trạng thái sẵn sàng"),
        ["ReadyCheck"] = ("Ready Check", "Kiểm tra sẵn sàng"),
        ["RespondBeforeTimer"] = ("Respond before the timer expires.", "Phản hồi trước khi hết giờ."),
        ["RunePagesUnavailable"] = ("Rune pages unavailable", "Trang ngọc không khả dụng"),
        ["Runes"] = ("Runes", "Ngọc"),
        ["Save"] = ("Save", "Lưu"),
        ["SearchChampion"] = ("Search champion", "Tìm tướng"),
        ["Selected"] = ("Selected", "Đã chọn"),
        ["Session"] = ("Session", "Phiên chơi"),
        ["Settings"] = ("Settings", "Cài đặt"),
        ["Spell1"] = ("Spell 1", "Phép 1"),
        ["Spell2"] = ("Spell 2", "Phép 2"),
        ["Spells"] = ("Spells", "Phép"),
        ["StartWithWindows"] = ("Start with Windows", "Khởi động cùng Windows"),
        ["Stats"] = ("Stats", "Thống kê"),
        ["Summoner"] = ("Summoner", "Người triệu hồi"),
        ["Teammates"] = ("Teammates", "Đồng đội"),
        ["TimeLeft"] = ("Time left", "Thời gian còn lại"),
        ["VsRecentAverage"] = ("Vs your recent average", "So với trung bình gần đây"),
        ["You"] = ("You", "Bạn"),
        ["LatestMatchHint"] = ("Your latest match is at the top of Match History below.", "Trận gần nhất nằm ở đầu Lịch sử trận bên dưới."),
        ["Language"] = ("Language", "Ngôn ngữ"),
        ["ShowPickwise"] = ("Show Pickwise", "Mở Pickwise"),
        ["AcceptReadyCheck"] = ("Accept Ready Check (Ctrl+Shift+A)", "Chấp nhận kiểm tra sẵn sàng (Ctrl+Shift+A)"),
        ["DeclineReadyCheck"] = ("Decline Ready Check", "Từ chối kiểm tra sẵn sàng"),
        ["Exit"] = ("Exit", "Thoát")
    };

    public static IReadOnlyCollection<string> Keys => Strings.Keys;

    public static string Normalize(string? language) =>
        string.Equals(language, Vietnamese, StringComparison.OrdinalIgnoreCase) ? Vietnamese : English;

    public static string Translate(string key, string? language = null)
    {
        if (!Strings.TryGetValue(key, out var entry))
        {
            return key;
        }

        return Normalize(language) == Vietnamese ? entry.Vi : entry.En;
    }

    public static void Apply(Application application, string? language)
    {
        foreach (var key in Strings.Keys)
        {
            application.Resources[$"Str_{key}"] = Translate(key, language);
        }
    }
}
