using System.ComponentModel;
using System.Text.RegularExpressions;

namespace ControlBasics;

public sealed class InspectionCodeViewModel : INotifyPropertyChanged
{
    private string? draft;
    public string? AcceptedCode { get; private set; }

    // casebook:begin code-state
    public string? Draft
    {
        get => draft;
        set
        {
            if (draft == value)
                return;
            draft = value;
            Notify(nameof(Draft));
        }
    }

    public void Apply()
    {
        // Unfilled optional mask positions are not part of the stored code.
        var code = Draft?.TrimEnd('_', ' ') ?? "";
        if (!Regex.IsMatch(code, @"\A[0-9]{2}-[0-9]{2,3}\z")
            || code.StartsWith("00-", System.StringComparison.Ordinal))
            return;

        AcceptedCode = code;
        Notify(nameof(AcceptedCode));
    }
    // casebook:end code-state

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Notify(string name) => PropertyChanged?.Invoke(this, new(name));
}
