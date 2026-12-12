namespace ControlBasics;

// casebook:begin notice-data
public sealed record Notice(string Title, string Detail);

public sealed class NoticeListViewModel
{
    public Notice[] Notices { get; } =
    [
        new("Build", "Passed"),
        new("Review", "Pending")
    ];
}
// casebook:end notice-data
