using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ControlBasics;

// casebook:begin notice-data
public sealed record Notice(string Title, string Detail);

public sealed class NoticeListViewModel
{
    private readonly ObservableCollection<Notice> notices =
    [
        new("Build", "Passed"),
        new("Review", "Pending")
    ];

    public ReadOnlyObservableCollection<Notice> Notices { get; }
    public ICommand ApproveReview { get; }

    public NoticeListViewModel()
    {
        Notices = new(notices);
        ApproveReview = new ReviewAction(Approve);
    }

    private void Approve()
    {
        // This demo has two fixed cards. Replace the immutable review record.
        if (notices[1].Detail != "Approved")
            notices[1] = notices[1] with { Detail = "Approved" };
    }

    private sealed class ReviewAction(Action approve) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => approve();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
// casebook:end notice-data
