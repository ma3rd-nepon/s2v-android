using CommunityToolkit.Mvvm.ComponentModel;
using GUI.Types.Exporter;

namespace S2V.Mobile.ViewModels;

public sealed partial class ExportFormatSettingViewModel : ObservableObject
{
    public ExportFormatSettingViewModel(MobileExportFormatSetting setting, string displayName, string sizeText)
    {
        TypeName = setting.TypeName;
        Count = setting.Count;
        DisplayName = displayName;
        SizeText = sizeText;
        ShowSize = !string.IsNullOrEmpty(sizeText);
        CanSelectFormat = setting.CanSelectFormat;
        FixedFormatText = setting.FixedFormatText;
        DefaultOutputFormat = setting.DefaultOutputFormat;
        Options = setting.Options;

        if (setting.CanSelectFormat && setting.Options.Count > 0)
        {
            SelectedOption = setting.Options.FirstOrDefault(static option => option.OutputFormat is not null)
                ?? setting.Options[0];
        }
    }

    public string TypeName { get; }

    public int Count { get; }

    public string DisplayName { get; }

    public string SizeText { get; }

    public bool ShowSize { get; }

    public bool CanSelectFormat { get; }

    public bool IsFixedFormat => !CanSelectFormat;

    public string FixedFormatText { get; }

    public string DefaultOutputFormat { get; }

    public IReadOnlyList<MobileExportFormatOption> Options { get; }

    [ObservableProperty]
    public partial MobileExportFormatOption? SelectedOption { get; set; }

    public string? SelectedOutputFormat => CanSelectFormat
        ? SelectedOption?.OutputFormat
        : DefaultOutputFormat;
}
