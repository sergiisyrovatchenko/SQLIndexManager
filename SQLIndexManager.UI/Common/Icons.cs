using DevExpress.Utils.Svg;

namespace SQLIndexManager {

  public static class Icons {

    public static readonly SvgImage AutoHide = Svg(nameof(AutoHide));
    public static readonly SvgImage Cancel = Svg(nameof(Cancel));
    public static readonly SvgImage Checkmark = Svg(nameof(Checkmark));
    public static readonly SvgImage CheckmarkGreen = Svg(nameof(CheckmarkGreen));
    public static readonly SvgImage ClearFilter = Svg(nameof(ClearFilter));
    public static readonly SvgImage ClearSort = Svg(nameof(ClearSort));
    public static readonly SvgImage Close = Svg(nameof(Close));
    public static readonly SvgImage CloseAll = Svg(nameof(CloseAll));
    public static readonly SvgImage ColumnChooser = Svg(nameof(ColumnChooser));
    public static readonly SvgImage CompactPlan = Svg(nameof(CompactPlan));
    public static readonly SvgImage Connect = Svg(nameof(Connect));
    public static readonly SvgImage Copy = Svg(nameof(Copy));
    public static readonly SvgImage DatabaseAudit = Svg(nameof(DatabaseAudit));
    public static readonly SvgImage DatabaseGroup = Svg(nameof(DatabaseGroup));
    public static readonly SvgImage Duration = Svg(nameof(Duration));
    public static readonly SvgImage Eraser = Svg(nameof(Eraser));
    public static readonly SvgImage Event = Svg(nameof(Event));
    public static readonly SvgImage Filter = Svg(nameof(Filter));
    public static readonly SvgImage FlagGreen = Svg(nameof(FlagGreen));
    public static readonly SvgImage FlagRed = Svg(nameof(FlagRed));
    public static readonly SvgImage FlagYellow = Svg(nameof(FlagYellow));
    public static readonly SvgImage Flame = Svg(nameof(Flame));
    public static readonly SvgImage GitHub = Svg(nameof(GitHub));
    public static readonly SvgImage GoToBottom = Svg(nameof(GoToBottom));
    public static readonly SvgImage HideColumn = Svg(nameof(HideColumn));
    public static readonly SvgImage Indexes = Svg(nameof(Indexes));
    public static readonly SvgImage Key = Svg(nameof(Key));
    public static readonly SvgImage LinkedIn = Svg(nameof(LinkedIn));
    public static readonly SvgImage Lock = Svg(nameof(Lock));
    public static readonly SvgImage Overview = Svg(nameof(Overview));
    public static readonly SvgImage PauseOutline = Svg(nameof(PauseOutline));
    public static readonly SvgImage Reads = Svg(nameof(Reads));
    public static readonly SvgImage Refresh = Svg(nameof(Refresh));
    public static readonly SvgImage ResetLayout = Svg(nameof(ResetLayout));
    public static readonly SvgImage RunOutline = Svg(nameof(RunOutline));
    public static readonly SvgImage Save = Svg(nameof(Save));
    public static readonly SvgImage Script = Svg(nameof(Script));
    public static readonly SvgImage Server = Svg(nameof(Server));
    public static readonly SvgImage Settings = Svg(nameof(Settings));
    public static readonly SvgImage SortAscending = Svg(nameof(SortAscending));
    public static readonly SvgImage SortDescending = Svg(nameof(SortDescending));
    public static readonly SvgImage StatementText = Svg(nameof(StatementText));
    public static readonly SvgImage Stats = Svg(nameof(Stats));
    public static readonly SvgImage StatusInvalidOutline = Svg(nameof(StatusInvalidOutline));
    public static readonly SvgImage StepForward = Svg(nameof(StepForward));
    public static readonly SvgImage StopOutline = Svg(nameof(StopOutline));
    public static readonly SvgImage Swap = Svg(nameof(Swap));
    public static readonly SvgImage Table = Svg(nameof(Table));
    public static readonly SvgImage TextBlock = Svg(nameof(TextBlock));
    public static readonly SvgImage ThreeColumns = Svg(nameof(ThreeColumns));
    public static readonly SvgImage ThreeRows = Svg(nameof(ThreeRows));
    public static readonly SvgImage UpdateAvailable = Svg(nameof(UpdateAvailable));
    public static readonly SvgImage Version = Svg(nameof(Version));

    public static SvgImage Icon(this IndexOp op) {
      switch (op) {
        case IndexOp.UPDATE_STATISTICS_SAMPLE:
        case IndexOp.UPDATE_STATISTICS_RESAMPLE:
        case IndexOp.UPDATE_STATISTICS_FULL:
          return Stats;
        case IndexOp.TRUNCATE_TABLE:
          return Eraser;
        case IndexOp.DISABLE_INDEX:
          return Close;
        case IndexOp.DROP_INDEX:
        case IndexOp.DROP_TABLE:
          return Cancel;
        case IndexOp.NO_ACTION:
        case IndexOp.IGNORE:
        case IndexOp.SKIP:
          return StepForward;
        default:
          return Indexes;
      }
    }

    public static SvgImage Icon(this FixStatus status) {
      switch (status) {
        case FixStatus.Waiting: return Duration;
        case FixStatus.Running: return RunOutline;
        case FixStatus.Done:    return CheckmarkGreen;
        case FixStatus.Stopped: return StopOutline;
        case FixStatus.Failed:  return StatusInvalidOutline;
        default:                return null;
      }
    }

    private static SvgImage Svg(string name) => SvgImage.FromResources($"SQLIndexManager.Images.{name}.svg", typeof(Icons).Assembly);

  }

}
