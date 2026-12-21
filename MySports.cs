using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using MediaPortal.Common.Utils;
using MediaPortal.Configuration;
using MediaPortal.Database;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MediaPortal.Util;
using SQLite.NET;

[assembly: AssemblyCopyright("Copyright ¸  2015")]
[assembly: ComVisible(false)]
[assembly: AssemblyProduct("MySportsPlugin")]
[assembly: AssemblyTrademark("")]
[assembly: Guid("88a37bbb-42e8-4775-9e4c-cf9a75024fc5")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyCompany("")]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: CompatibleVersion("1.1.6.27644")]
[assembly: AssemblyTitle("MySportsPlugin")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyVersion("1.0.0.0")]
namespace MySportsPlugin;

public class Calendar : GUIWindow
{
	[SkinControl(50)]
	protected GUIThumbnailPanel CalendarFacade;

	[SkinControl(17)]
	protected GUIListControl EventList;

	[SkinControl(16)]
	protected GUISpinControl YearSpin;

	[SkinControl(15)]
	protected GUISpinControl MonthSpin;

	public static SportsDBAPI api = new SportsDBAPI();

	public int Day = DateTime.Now.Day;

	public int Month = DateTime.Now.Month;

	public int Year = DateTime.Now.Year;

	public string Sport = string.Empty;

	public string League = string.Empty;

	public override int GetID => 87357;

	public override string GetModuleName()
	{
		return "MySports Calendar";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.Calendar.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	protected override void OnPageLoad()
	{
		Sport = "All";
		League = "All";
		Log.Info("[MySports] Calendar filters, Sport={0}, League={1}", new object[2] { Sport, League });
		GUIPropertyManager.SetProperty("#MySports.Calendar.Sports", Sport);
		GUIPropertyManager.SetProperty("#MySports.Calendar.Leagues", League);
		LoadYears();
		LoadMonths();
		LoadCalendar();
		LoadEvents();
		((GUIWindow)this).OnPageLoad();
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		if (controlId == 50 && (int)actionType == 7)
		{
			Day = Convert.ToInt32(CalendarFacade.SelectedListItem.Label);
		}
		if (controlId == 30)
		{
			FilterSports();
		}
		if (controlId == 31)
		{
			FilterLeagues();
		}
		if (controlId == 16)
		{
			OnYearChange(YearSpin.Value);
		}
		if (controlId == 15)
		{
			OnMonthChange(MonthSpin.Value);
		}
		if (controlId == 17)
		{
			SportsDBAPI.Event ev = EventList.SelectedListItem.AlbumInfoTag as SportsDBAPI.Event;
			MySportsPlugin.LevelName = "EventDetails";
			int num = EventDetails.ChooseWindow(ev);
			GUIWindowManager.ActivateWindow(num);
		}
		LoadEvents();
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	public override void OnAction(Action action)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = action.wID;
		_ = 2000;
		((GUIWindow)this).OnAction(action);
	}

	private void LoadEvents()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		EventList.Clear();
		GUIPropertyManager.SetProperty("#MySports.Calendar.Date", new DateTime(Year, Month, Day).ToLongDateString());
		List<SportsDBAPI.Event> list = api.DayEvents($"{Year}-{Month}-{Day}", Sport, League);
		if (list == null)
		{
			return;
		}
		foreach (SportsDBAPI.Event item in list)
		{
			GUIListItem val = new GUIListItem();
			val.Label = item.strLeague;
			val.Label2 = item.strEvent;
			val.IconImage = "MySports\\" + item.strSport + ".png";
			val.AlbumInfoTag = item;
			EventList.Add(val);
		}
	}

	private void LoadCalendar()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		CalendarFacade.Clear();
		for (int i = 1; i <= DateTime.DaysInMonth(Year, Month); i++)
		{
			GUIListItem val = new GUIListItem();
			val.Label = i.ToString();
			if (i == DateTime.Now.Day && Month == DateTime.Now.Month && Year == DateTime.Now.Year)
			{
				val.IconImage = "MySports\\calendar_today.png";
				val.IconImageBig = "MySports\\calendar_today.png";
				val.PinImage = "MySports\\calendar_today.png";
			}
			CalendarFacade.Add(val);
		}
		GUIPropertyManager.SetProperty("#MySports.Calendar.Month", DateTime.Today.ToString("MMMM"));
		GUIPropertyManager.SetProperty("#MySports.Calendar.Year", DateTime.Today.ToString("yyyy"));
	}

	private void LoadYears()
	{
		YearSpin.SetRange(1950, 2050);
		YearSpin.Value = DateTime.Now.Year;
	}

	private void LoadMonths()
	{
		for (int i = 1; i <= 12; i++)
		{
			DateTimeFormatInfo dateTimeFormatInfo = new DateTimeFormatInfo();
			MonthSpin.AddLabel(dateTimeFormatInfo.GetAbbreviatedMonthName(i), i);
		}
		MonthSpin.Value = DateTime.Now.Month - 1;
	}

	private void OnYearChange(int year)
	{
		Year = year;
		LoadCalendar();
	}

	private void OnMonthChange(int month)
	{
		Month = month + 1;
		LoadCalendar();
	}

	private void FilterSports()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val == null)
		{
			return;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Filter by sport");
		val.Add("All");
		foreach (SportsDBAPI.Sport item in api.AllSports())
		{
			GUIListItem val2 = new GUIListItem();
			val2.Label = item.strSport;
			val2.AlbumInfoTag = item;
			val.Add(val2);
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		Sport = val.SelectedLabelText;
		Log.Info("[MySports] Calendar filters, Sport={0}", new object[1] { Sport });
		League = "All";
		GUIPropertyManager.SetProperty("#MySports.Calendar.Sports", Sport);
		GUIPropertyManager.SetProperty("#MySports.Calendar.Leagues", League);
	}

	private void FilterLeagues()
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		if (!string.IsNullOrEmpty(Sport) && Sport != "All")
		{
			GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
			if (val == null)
			{
				return;
			}
			((GUIDialogWindow)val).Reset();
			val.SetHeading("Filter by league");
			val.Add("All");
			List<SportsDBAPI.League> list = api.SearchAllLeaguesBySport(Sport);
			if (list != null)
			{
				foreach (SportsDBAPI.League item in list)
				{
					GUIListItem val2 = new GUIListItem();
					val2.Label = item.strLeague;
					val.Add(val2);
				}
			}
			((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
			League = val.SelectedLabelText;
			Log.Info("[MySports] Calendar filters, Sport={0}, League={1}", new object[2] { Sport, League });
			GUIPropertyManager.SetProperty("#MySports.Calendar.Leagues", League);
		}
		else
		{
			GUIDialogOK val3 = (GUIDialogOK)GUIWindowManager.GetWindow(2002);
			val3.SetHeading("Error");
			val3.SetLine(1, "Select sports first!");
			((GUIDialogWindow)val3).DoModal(GUIWindowManager.ActiveWindow);
		}
	}
}
internal class FileParser
{
	public List<string> Templates
	{
		get
		{
			List<string> list = new List<string>();
			list.Add("(?<League>\\w{3,4})\\s(?<Year>(?:\\d{4}|\\d{2}))\\s?(?<Month>\\d{1,2})\\s?(?<Day>\\d{1,2})\\s(?<Team1Abbr>.{2,3})(\\s?)(vs|VS|@)(\\.?)(\\s?)(?<Team2Abbr>.{2,3})\\s?.*");
			list.Add("(?<League>\\w{3,4})\\s(?<Round>.*)((?<Year>(?:\\d{4}|\\d{2}))\\s(?<Month>\\d{1,2})\\s(?<Day>\\d{1,2})|(?<Year>\\d{4})(?<Month>\\d{2})(?<Day>\\d{2}))\\s(?<Team1Abbr>.{2,3})(\\s?)(vs|VS|@)(\\.?)(\\s?)(?<Team2Abbr>.{2,3})\\s?.*");
			list.Add("(?<League>\\w{3,4})\\s((?<Year>(?:\\d{4}|\\d{2}))\\s(?<Month>\\d{1,2})\\s(?<Day>\\d{1,2})|(?<Year>\\d{4})(?<Month>\\d{2})(?<Day>\\d{2}))\\s?(?<Round>.*)\\s(?<Team1Abbr>.{2,3})(\\s?)(vs|VS|@)(\\.?)(\\s?)(?<Team2Abbr>.{2,3})\\s?.*");
			list.Add("(?<League>.*)\\s(?<Year>(?:\\d{4}|\\d{2}))\\s(?<Month>\\d{1,2})\\s(?<Day>\\d{1,2})\\s(?<Team1>.*)\\s?(vs|VS|@)(\\.?)\\s?(?<Team2>.*)");
			list.Add("(?<League>.*)\\s(?<Day>\\d{1,2})(-|\\s)(?<Month>\\d{1,2})(-|\\s)(?<Year>(?:\\d{4}|\\d{2}))\\s(?<Team1>.*)(vs|VS|@)(\\.?)\\s(?<Team2>.*)");
			list.Add("(?<League>.*)\\s(?<Season>(?:\\d{4}))\\s(?<Team1>.*)(vs|VS|@)(\\.?)\\s(?<Team2>.*)");
			list.Add("(?<League>.*)\\s(?<Season>(?:\\d{4}))\\s(?<Event>.*)");
			list.Add("(?<League>.*)\\s(?:s|S)(?<Season>(?:\\d{4}))\\s{0,1}e(?<Round>\\d*)");
			return list;
		}
	}

	public List<string> Replacements
	{
		get
		{
			List<string> list = new List<string>();
			list.Add("\\s+\\d+(i|p|fps).*");
			list.Add("\\s+(HDTV|PDTV|IPTV|Sat|SAT|WEB|BD|Blu-Ray|DSR|PPV|DVD|TVRip|TV Rip|VHSRip|Bluray|BRRip|HDDVD).*");
			list.Add("\\s+(H.264|x264|x265|h.265|H265|H264|XviD|Xvid|MPEG|VC-1|HEVC).*");
			list.Add("\\s+(REPACK|UNCUT|WS|FS|DL|PROPER|PAL|NTSC|REPACK|RERip)");
			return list;
		}
	}

	public Match MatchFile(string filename)
	{
		string input = filename.Replace('.', ' ').Replace('-', ' ').Replace('_', ' ')
			.Replace("  ", " ")
			.Trim();
		foreach (string replacement in Replacements)
		{
			input = Regex.Replace(input, replacement, "", RegexOptions.IgnoreCase);
		}
		foreach (string template in Templates)
		{
			if (Regex.IsMatch(input, template, RegexOptions.IgnoreCase))
			{
				return Regex.Match(input, template, RegexOptions.IgnoreCase);
			}
		}
		return null;
	}
}
public class LeagueDetails : GUIWindow
{
	[SkinControl(31)]
	protected GUIImage Thumb;

	[SkinControl(32)]
	protected GUITextScrollUpControl Description;

	[SkinControl(30)]
	protected GUIListControl List;

	public static SportsDBAPI api = new SportsDBAPI();

	public SportsDBAPI.League league = new SportsDBAPI.League();

	public string LeagueId = string.Empty;

	public string View = string.Empty;

	public override int GetID => 87354;

	public LeagueDetails()
	{
	}

	public LeagueDetails(string _leagueId)
	{
		LeagueId = _leagueId;
	}

	public override string GetModuleName()
	{
		return "MySports League Details";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.LeagueDetails.xml");
	}

	protected override void OnPageLoad()
	{
		MySportsPlugin.LevelName = "LeagueDetails";
		Log.Info("[MySports] Level=" + MySportsPlugin.LevelName, new object[0]);
		league = api.LookupLeague(Convert.ToInt32(LeagueId));
		if (league != null)
		{
			Description.Label = ((league.strDescriptionEN != null) ? league.strDescriptionEN : "Description unavailable");
			Thumb.FileName = (string.IsNullOrEmpty(league.strBadge) ? "DefaultGenreBig.png" : MySportsPlugin.GetLocalImage(league.strBadge));
			if (string.IsNullOrEmpty(View))
			{
				View = "Results";
			}
			Log.Info("[MySports] LeagueDetails View=" + View, new object[0]);
			switch (View)
			{
			case "Results":
				LoadResults();
				break;
			case "Schedule":
				LoadSchedule();
				break;
			case "Table":
				if (league.strSport == "Soccer")
				{
					LoadTable();
					break;
				}
				View = "Results";
				LoadResults();
				break;
			}
			GUIPropertyManager.SetProperty("#MySports.LeagueDetails.View", View);
			SetSkinProperties(league);
		}
		((GUIWindow)this).OnPageLoad();
	}

	private void LoadSchedule()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Event> list = api.NextLeagueEvents(Convert.ToInt32(LeagueId));
		if (list != null)
		{
			foreach (SportsDBAPI.Event item in list)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.strEvent;
				val.Label2 = item.dateEvent;
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Data Available";
		List.Add(val2);
	}

	private void LoadResults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Event> list = api.LastLeagueEvents(Convert.ToInt32(LeagueId));
		if (list != null)
		{
			foreach (SportsDBAPI.Event item in list)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.strEvent;
				if (!string.IsNullOrEmpty(item.intHomeScore))
				{
					val.Label2 = $"{item.intHomeScore}-{item.intAwayScore}";
				}
				else
				{
					val.Label2 = item.dateEvent;
				}
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Data Available";
		List.Add(val2);
	}

	private void LoadTeams()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Team> list = api.LookupAllTeams(Convert.ToInt32(LeagueId));
		if (list != null)
		{
			foreach (SportsDBAPI.Team item in list)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.strTeam;
				val.IconImage = MySportsPlugin.GetLocalImage(item.strTeamBadge);
				val.IconImageBig = MySportsPlugin.GetLocalImage(item.strTeamBadge);
				val.PinImage = MySportsPlugin.GetLocalImage(item.strTeamBadge);
				val.ThumbnailImage = MySportsPlugin.GetLocalImage(item.strTeamBadge);
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Teams Available";
		List.Add(val2);
	}

	private void LoadTable()
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Season> list = api.SearchSeasonsInALeague(Convert.ToInt32(LeagueId));
		string empty = string.Empty;
		if (list == null || list.Count == 0)
		{
			return;
		}
		empty = list.OrderByDescending((SportsDBAPI.Season s) => Convert.ToInt32(s.strSeason)).FirstOrDefault().strSeason;
		if (league.strSport != "Soccer")
		{
			return;
		}
		List<SportsDBAPI.TableItem> list2 = api.LookupTable(Convert.ToInt32(LeagueId), empty);
		if (list2 != null)
		{
			foreach (SportsDBAPI.TableItem item in list2)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.name;
				val.Label2 = item.played.ToString().PadLeft(6, ' ') + item.win.ToString().PadLeft(6, ' ') + item.draw.ToString().PadLeft(6, ' ') + item.loss.ToString().PadLeft(6, ' ') + item.goalsfor.ToString().PadLeft(6, ' ') + item.goalsagainst.ToString().PadLeft(6, ' ') + item.goalsdifference.ToString().PadLeft(6, ' ') + item.total.ToString().PadLeft(6, ' ');
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Table Available";
		List.Add(val2);
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		ClearSkinProperties();
		if (new_windowId == 87352)
		{
			MySportsPlugin.LevelName = "Leagues";
			MySportsPlugin.CurrentSportName = league.strSport;
		}
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	public override void OnAction(Action action)
	{
		((GUIWindow)this).OnAction(action);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		_ = 10;
		switch (controlId)
		{
		case 33:
			View = "Results";
			LoadResults();
			GUIPropertyManager.SetProperty("#MySports.LeagueDetails.View", View);
			break;
		case 34:
			View = "Schedule";
			LoadSchedule();
			GUIPropertyManager.SetProperty("#MySports.LeagueDetails.View", View);
			break;
		case 35:
			View = "Table";
			LoadTable();
			GUIPropertyManager.SetProperty("#MySports.LeagueDetails.View", View);
			break;
		case 36:
			LoadTable();
			View = "Table";
			GUIPropertyManager.SetProperty("#MySports.LeagueDetails.View", View);
			break;
		}
		if (controlId == 30 && (int)actionType == 7)
		{
			switch (View)
			{
			case "Table":
			{
				SportsDBAPI.TableItem tableItem = List.SelectedListItem.AlbumInfoTag as SportsDBAPI.TableItem;
				SportsDBAPI.Team team = api.LookupTeam(Convert.ToInt32(tableItem.teamid));
				if (team != null)
				{
					MySportsPlugin.LevelName = "TeamDetails";
					TeamDetails teamDetails = (TeamDetails)(object)GUIWindowManager.GetWindow(87355);
					teamDetails.team = team;
					teamDetails.TeamId = team.idTeam;
					GUIWindowManager.ActivateWindow(87355);
				}
				break;
			}
			case "Results":
			case "Schedule":
				if (List.SelectedListItem.AlbumInfoTag is SportsDBAPI.Event ev)
				{
					MySportsPlugin.LevelName = "EventDetails";
					int num = EventDetails.ChooseWindow(ev);
					GUIWindowManager.ActivateWindow(num);
				}
				break;
			}
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	protected override void OnPreviousWindow()
	{
		((GUIWindow)this).OnPreviousWindow();
	}

	protected override void OnShowContextMenu()
	{
		((GUIWindow)this).OnShowContextMenu();
	}

	private void SetSkinProperties(SportsDBAPI.League league)
	{
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Name", league.strLeague);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Formed", league.intFormedYear);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Country", league.strCountry);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Gender", league.strGender);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Website", league.strWebsite);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Twitter", league.strTwitter);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Sport", league.strSport);
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Team", league.strYoutube);
	}

	private void ClearSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Name", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Formed", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Country", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Gender", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Website", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Twitter", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Sport", "");
		GUIPropertyManager.SetProperty("#MySports.LeagueDetails.Team", "");
	}
}
public class EventDetails : GUIWindow
{
	public enum EventType
	{
		TwoTeamGeneral,
		Football,
		MultiTeamGeneral,
		Racing
	}

	public static string EventId = string.Empty;

	public static SportsDBAPI.Event Event = null;

	public static SportsDBAPI api = new SportsDBAPI();

	public string PrettySeason => ConvertSeason(Event.strSeason);

	public static EventType CurrentType
	{
		get
		{
			if (!string.IsNullOrEmpty(Event.idEvent))
			{
				return GetEventType(Event);
			}
			return EventType.TwoTeamGeneral;
		}
	}

	internal static int ChooseWindow(SportsDBAPI.Event ev)
	{
		if (ev != null)
		{
			Event = ev;
		}
		else
		{
			Event = new SportsDBAPI.Event();
		}
		switch (CurrentType)
		{
		case EventType.TwoTeamGeneral:
		case EventType.Football:
			return 87356;
		case EventType.MultiTeamGeneral:
		case EventType.Racing:
			return 87360;
		default:
			return 87360;
		}
	}

	private static EventType GetEventType(SportsDBAPI.Event Event)
	{
		switch (Event.strSport)
		{
		case "Soccer":
			return EventType.Football;
		case "Basketball":
		case "Baseball":
		case "American Football":
		case "Ice Hockey":
		case "Rugby":
		case "Australian Football":
		case "Cricket":
			return EventType.TwoTeamGeneral;
		case "Motorsport":
			return EventType.Racing;
		case "Golf":
		case "Cycling":
		case "Fighting":
		case "Tennis":
			return EventType.MultiTeamGeneral;
		default:
			return EventType.MultiTeamGeneral;
		}
	}

	public EventDetails()
	{
	}

	public EventDetails(string _eventId)
	{
		EventId = _eventId;
	}

	public override string GetModuleName()
	{
		return "MySports Event Details";
	}

	public static string ConvertSeason(string p)
	{
		string text = p.Substring(0, 2);
		string text2 = p.Substring(2, 2);
		if (Convert.ToInt32(text2) == Convert.ToInt32(text) + 1)
		{
			if (Convert.ToInt32(text2) < 50)
			{
				return $"20{text}-20{text2}";
			}
			return $"19{text}-19{text2}";
		}
		return p;
	}
}
public class EventDetailsTwo : EventDetails
{
	[SkinControl(52)]
	protected GUIImage HomeThumb;

	[SkinControl(53)]
	protected GUIImage AwayThumb;

	[SkinControl(54)]
	protected GUIListControl HomeEvents;

	[SkinControl(55)]
	protected GUIListControl AwayEvents;

	[SkinControl(58)]
	protected GUITextScrollUpControl EventDescription;

	public new string EventId = string.Empty;

	public new static SportsDBAPI api = new SportsDBAPI();

	public new string PrettySeason => ConvertSeason(Event.strSeason);

	public new SportsDBAPI.Event Event => EventDetails.Event;

	public override int GetID => 87356;

	public EventDetailsTwo()
	{
	}

	public EventDetailsTwo(string _eventId)
	{
		EventId = _eventId;
	}

	public override string GetModuleName()
	{
		return "MySports Event Details";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.EventDetails.Two.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	protected override void OnPageLoad()
	{
		ClearSkinProperties();
		SportsDBAPI sportsDBAPI = new SportsDBAPI();
		if (!string.IsNullOrEmpty(Event.strDescriptionEN))
		{
			EventDescription.Label = Event.strDescriptionEN;
		}
		switch (EventDetails.CurrentType)
		{
		case EventType.TwoTeamGeneral:
		case EventType.Football:
			if (!string.IsNullOrEmpty(Event.idHomeTeam))
			{
				LoadEvents();
				string strTeamBadge = sportsDBAPI.LookupTeam(Convert.ToInt32(Event.idHomeTeam)).strTeamBadge;
				string strTeamBadge2 = sportsDBAPI.LookupTeam(Convert.ToInt32(Event.idAwayTeam)).strTeamBadge;
				HomeThumb.FileName = (string.IsNullOrEmpty(strTeamBadge) ? "DefaultGenreBig.png" : MySportsPlugin.GetLocalImage(strTeamBadge));
				AwayThumb.FileName = (string.IsNullOrEmpty(strTeamBadge2) ? "DefaultGenreBig.png" : MySportsPlugin.GetLocalImage(strTeamBadge2));
			}
			break;
		}
		if (!string.IsNullOrEmpty(Event.strFanart))
		{
			MySportsPlugin.SetFanart(Event.strFanart);
		}
		SetSkinProperties();
		((GUIWindow)this).OnPageLoad();
	}

	private void LoadEvents()
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		HomeEvents.Clear();
		AwayEvents.Clear();
		try
		{
			if (EventDetails.CurrentType != EventType.Football || Event.strHomeGoalDetails == null)
			{
				return;
			}
			List<string> list = Event.strHomeGoalDetails.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			List<string> list2 = Event.strHomeYellowCards.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			List<string> list3 = Event.strHomeRedCards.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			List<string> list4 = Event.strAwayGoalDetails.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			List<string> list5 = Event.strAwayYellowCards.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			List<string> list6 = Event.strAwayRedCards.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries).ToList();
			foreach (string item in list)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item;
				val.PinImage = "MySports\\Goal.png";
				val.AlbumInfoTag = item.Split(':').LastOrDefault().Replace("penalty", "")
					.Replace("own", "")
					.Trim();
				HomeEvents.Add(val);
			}
			foreach (string item2 in list2)
			{
				GUIListItem val2 = new GUIListItem();
				val2.Label = item2;
				val2.PinImage = "MySports\\YellowCard.png";
				val2.AlbumInfoTag = item2.Split(':').LastOrDefault().Trim();
				HomeEvents.Add(val2);
			}
			foreach (string item3 in list3)
			{
				GUIListItem val3 = new GUIListItem();
				val3.Label = item3;
				val3.PinImage = "MySports\\RedCard.png";
				val3.AlbumInfoTag = item3.Split(':').LastOrDefault().Trim();
				HomeEvents.Add(val3);
			}
			foreach (string item4 in list4)
			{
				GUIListItem val4 = new GUIListItem();
				val4.Label = item4;
				val4.PinImage = "MySports\\Goal.png";
				val4.AlbumInfoTag = item4.Split(':').LastOrDefault().Replace("penalty", "")
					.Replace("own", "")
					.Trim();
				AwayEvents.Add(val4);
			}
			foreach (string item5 in list5)
			{
				GUIListItem val5 = new GUIListItem();
				val5.Label = item5;
				val5.PinImage = "MySports\\YellowCard.png";
				val5.AlbumInfoTag = item5.Split(':').LastOrDefault().Trim();
				AwayEvents.Add(val5);
			}
			foreach (string item6 in list6)
			{
				GUIListItem val6 = new GUIListItem();
				val6.Label = item6;
				val6.PinImage = "MySports\\RedCard.png";
				val6.AlbumInfoTag = item6.Split(':').LastOrDefault().Trim();
				AwayEvents.Add(val6);
			}
		}
		catch (Exception ex)
		{
			Log.Error("[MySports] Error loading match events", new object[0]);
			Log.Error(ex);
		}
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		ClearSkinProperties();
		MySportsPlugin.SetFanart("");
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		if ((int)actionType == 7)
		{
			string player = string.Empty;
			if (controlId == 54)
			{
				player = HomeEvents.SelectedListItem.AlbumInfoTag as string;
			}
			if (controlId == 55)
			{
				player = AwayEvents.SelectedListItem.AlbumInfoTag as string;
			}
			List<SportsDBAPI.Player> list = api.SearchPlayersByName(player);
			if (list != null && list.Count == 1)
			{
				MySportsPlugin.LevelName = "PlayerDetails";
				PlayerDetails playerDetails = (PlayerDetails)(object)GUIWindowManager.GetWindow(87353);
				SportsDBAPI.Player player2 = list.FirstOrDefault();
				if (player2 != null)
				{
					playerDetails.Id = player2.idPlayer;
					playerDetails.player = player2;
					GUIWindowManager.ActivateWindow(87353);
				}
			}
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	public override void OnAction(Action action)
	{
		((GUIWindow)this).OnAction(action);
	}

	protected override void OnPreviousWindow()
	{
		((GUIWindow)this).OnPreviousWindow();
	}

	protected override void OnShowContextMenu()
	{
		((GUIWindow)this).OnShowContextMenu();
	}

	private new string ConvertSeason(string p)
	{
		string text = p.Substring(0, 2);
		string text2 = p.Substring(2, 2);
		if (Convert.ToInt32(text2) == Convert.ToInt32(text) + 1)
		{
			if (Convert.ToInt32(text2) < 50)
			{
				return $"20{text}-20{text2}";
			}
			return $"19{text}-19{text2}";
		}
		return p;
	}

	private void SetSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Name", Event.strEvent);
		if (EventDetails.CurrentType == EventType.Football || EventDetails.CurrentType == EventType.TwoTeamGeneral)
		{
			GUIPropertyManager.SetProperty("#MySports.EventDetails.HomeTeam", Event.strHomeTeam);
			GUIPropertyManager.SetProperty("#MySports.EventDetails.HomeScore", Event.intHomeScore);
			GUIPropertyManager.SetProperty("#MySports.EventDetails.AwayTeam", Event.strAwayTeam);
			GUIPropertyManager.SetProperty("#MySports.EventDetails.AwayScore", Event.intAwayScore);
		}
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Country", Event.strCountry);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Date", (!string.IsNullOrEmpty(Event.dateEvent)) ? DateTime.ParseExact(Event.dateEvent, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToShortDateString() : "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Time", Event.strTime);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Season", PrettySeason);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.TVStation", Event.strTVStation);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Sport", Event.strSport);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.League", Event.strLeague);
		_ = EventDetails.CurrentType;
		_ = 3;
	}

	private void ClearSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Name", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.HomeTeam", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.HomeScore", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.AwayTeam", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.AwayScore", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Country", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Date", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Time", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Season", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.TVStation", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Sport", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.League", "");
	}
}
public class LiveScores : GUIWindow
{
	[SkinControl(31)]
	protected GUIListControl ScoresList;

	public override int GetID => 87350;

	public override string GetModuleName()
	{
		return "MySports Live Scores";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.LiveScores.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	protected override void OnPageLoad()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		ScoresList.Clear();
		SportsDBAPI sportsDBAPI = new SportsDBAPI();
		List<SportsDBAPI.LiveScoreItem> liveScores = sportsDBAPI.GetLiveScores();
		if (liveScores == null || liveScores.Count == 0)
		{
			GUIDialogNotify val = (GUIDialogNotify)GUIWindowManager.GetWindow(2016);
			if (val != null)
			{
				((GUIDialogWindow)val).Reset();
				((GUIWindow)val).ClearAll();
				val.SetHeading("LiveScores");
				val.SetText("No Live Events!");
				((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
			}
			GUIWindowManager.ShowPreviousWindow();
		}
		else
		{
			foreach (SportsDBAPI.LiveScoreItem item in liveScores)
			{
				GUIListItem val2 = new GUIListItem();
				val2.Label = item.HomeTeam;
				val2.Label2 = item.AwayTeam;
				val2.Label3 = string.Concat(item.HomeGoals, " : ", item.AwayGoals);
				if (!string.IsNullOrEmpty(item.HomeTeam_Id as string))
				{
					SportsDBAPI.Team team = sportsDBAPI.LookupTeam(Convert.ToInt32(item.HomeTeam_Id));
					val2.PinImage = ((team != null && !string.IsNullOrEmpty(team.strTeamBadge)) ? MySportsPlugin.GetLocalImage(team.strTeamBadge) : "");
				}
				if (!string.IsNullOrEmpty(item.AwayTeam_Id as string))
				{
					SportsDBAPI.Team team2 = sportsDBAPI.LookupTeam(Convert.ToInt32(item.AwayTeam_Id));
					val2.IconImage = ((team2 != null && !string.IsNullOrEmpty(team2.strTeamBadge)) ? MySportsPlugin.GetLocalImage(team2.strTeamBadge) : "");
				}
				val2.AlbumInfoTag = item;
				ScoresList.Add(val2);
			}
			((GUIWindow)this).OnPageLoad();
		}
		Log.Info("[MySports] {0} Live events loaded", new object[1] { ScoresList.Count });
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}
}
public class EventFile
{
	public string idEvent { get; set; }

	public string FileName { get; set; }

	public string Path { get; set; }

	public long Added { get; set; }

	public bool Skipped { get; set; }

	public bool Watched { get; set; }

	public Status status { get; set; }

	public List<SportsDBAPI.Event> options { get; set; }

	public Match match { get; set; }
}
public class Importer : GUIWindow
{
	[SkinControl(71)]
	protected GUIListControl LocalFiles;

	[SkinControl(72)]
	protected GUIButtonControl btnAddFolders;

	[SkinControl(73)]
	protected GUIButtonControl btnRemoveFolders;

	private static Importer _instance;

	public static SportsDatabase db = new SportsDatabase();

	public static List<EventFile> eFiles = new List<EventFile>();

	public static SportsDBAPI api = new SportsDBAPI();

	public List<string> folders = db.GetFolders();

	public static BackgroundWorker ImporterWorker = null;

	public override int GetID => 87359;

	public override string GetModuleName()
	{
		return "MySports Importer";
	}

	public override bool Init()
	{
		Log.Info("[MySports] Importer started", new object[0]);
		StartImport();
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.Importer.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	public static Importer Instance()
	{
		return _instance ?? (_instance = new Importer());
	}

	public void StartImport()
	{
		if (GUIWindowManager.ActiveWindow == 87359)
		{
			GUIWaitCursor.Show();
		}
		BackgroundWorker backgroundWorker = new BackgroundWorker();
		backgroundWorker.WorkerSupportsCancellation = true;
		backgroundWorker.WorkerReportsProgress = true;
		ImporterWorker = backgroundWorker;
		ImporterWorker.DoWork += importer_DoWork;
		ImporterWorker.RunWorkerCompleted += importer_RunWorkerCompleted;
		ImporterWorker.RunWorkerAsync();
		ImporterWorker.Dispose();
	}

	private void importer_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		if (GUIWindowManager.ActiveWindow == 87359)
		{
			LoadLocalFiles();
			GUIWaitCursor.Hide();
		}
	}

	private void importer_ReportProgress(object sender, ProgressChangedEventArgs e)
	{
	}

	private void importer_DoWork(object sender, DoWorkEventArgs e)
	{
		ImportAsync();
	}

	private void ImportAsync()
	{
		LoadNewFiles();
		foreach (EventFile eFile in eFiles)
		{
			FileParser fileParser = new FileParser();
			eFile.options = new List<SportsDBAPI.Event>();
			Match match = fileParser.MatchFile(eFile.FileName);
			if (match != null)
			{
				string value = match.Groups["League"].Value;
				string value2 = match.Groups["Season"].Value;
				string value3 = match.Groups["Year"].Value;
				string value4 = match.Groups["Month"].Value;
				string value5 = match.Groups["Day"].Value;
				string value6 = match.Groups["Team1"].Value;
				string value7 = match.Groups["Team2"].Value;
				string value8 = match.Groups["Event"].Value;
				string value9 = match.Groups["Round"].Value;
				if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value5) && !string.IsNullOrEmpty(value6))
				{
					string text = value.Trim() + " " + value3 + "-" + value4 + "-" + value5 + " " + value6.Trim() + " vs " + value7.Trim();
					string text2 = value.Trim() + " " + value3 + "-" + value4 + "-" + value5 + " " + value7.Trim() + " vs " + value6.Trim();
					List<SportsDBAPI.Event> list = ((!string.IsNullOrEmpty(text)) ? api.SearchEventByFileName(text) : new List<SportsDBAPI.Event>());
					if (list != null)
					{
						eFile.options.AddRange(list);
					}
					List<SportsDBAPI.Event> list2 = ((!string.IsNullOrEmpty(text2)) ? api.SearchEventByFileName(text2) : new List<SportsDBAPI.Event>());
					if (list2 != null)
					{
						eFile.options.AddRange(list2);
					}
				}
				if (eFile.options.Count == 1)
				{
					eFile.idEvent = eFile.options.FirstOrDefault().idEvent;
					eFile.status = Status.Approved;
					Log.Info("[MySports Importer] Match found, EventId={0}, FileName={1}", new object[2] { eFile.idEvent, eFile.FileName });
					db.AddEvent(api.LookupEvent(Convert.ToInt32(eFile.idEvent)));
					db.AddFile(eFile);
					continue;
				}
				List<SportsDBAPI.League> leagues = PossibleLeagues(value);
				List<SportsDBAPI.Event> days = api.DayEvents($"{value3}-{value4}-{value5}");
				List<SportsDBAPI.Team> list3 = ((!string.IsNullOrEmpty(match.Groups["Team1"].Value)) ? api.SearchTeamsByName(match.Groups["Team1"].Value) : new List<SportsDBAPI.Team>());
				List<SportsDBAPI.Team> list4 = ((!string.IsNullOrEmpty(match.Groups["Team1Abbr"].Value)) ? api.SearchTeamsByShortName(match.Groups["Team1Abbr"].Value) : new List<SportsDBAPI.Team>());
				if (list3 != null)
				{
					list3.AddRange((list4 != null) ? list4 : new List<SportsDBAPI.Team>());
				}
				else
				{
					list3 = new List<SportsDBAPI.Team>((list4 != null) ? list4 : new List<SportsDBAPI.Team>());
				}
				List<SportsDBAPI.Team> list5 = ((!string.IsNullOrEmpty(match.Groups["Team2"].Value)) ? api.SearchTeamsByName(match.Groups["Team2"].Value) : new List<SportsDBAPI.Team>());
				List<SportsDBAPI.Team> list6 = ((!string.IsNullOrEmpty(match.Groups["Team2Abbr"].Value)) ? api.SearchTeamsByShortName(match.Groups["Team2Abbr"].Value) : new List<SportsDBAPI.Team>());
				if (list5 != null)
				{
					list5.AddRange((list6 != null) ? list6 : new List<SportsDBAPI.Team>());
				}
				else
				{
					list5 = new List<SportsDBAPI.Team>((list6 != null) ? list6 : new List<SportsDBAPI.Team>());
				}
				List<SportsDBAPI.Event> events = ((!string.IsNullOrEmpty(value8)) ? api.SearchEventByName(value8) : new List<SportsDBAPI.Event>());
				List<SportsDBAPI.Event> list7 = ApproveData(leagues, days, list3, list5, events, value2, value9);
				switch (list7.Count)
				{
				case 1:
					eFile.options = list7;
					eFile.idEvent = eFile.options.FirstOrDefault().idEvent;
					eFile.status = Status.Approved;
					Log.Info("[MySports Importer] Match found, EventId={0}, FileName={1}", new object[2] { eFile.idEvent, eFile.FileName });
					db.AddEvent(api.LookupEvent(Convert.ToInt32(eFile.idEvent)));
					db.AddFile(eFile);
					break;
				case 0:
					eFile.status = Status.Error;
					Log.Info("[MySports Importer] Event not found, FileName={0}, Matched properties={1},{2},{3},{4},{5},{6},{7},{8},{9}", new object[10] { eFile.FileName, value, value2, value3, value4, value5, value6, value7, value8, value9 });
					break;
				default:
					eFile.options = list7;
					eFile.status = Status.NeedApprove;
					Log.Info("[MySports Importer] {0} possible matched found, FileName={1}", new object[2]
					{
						eFile.options.Count,
						eFile.FileName
					});
					break;
				}
			}
			else
			{
				Log.Info("[MySports Importer] Match not found, Filename=", new object[1] { eFile.FileName });
			}
		}
	}

	public void LoadNewFiles()
	{
		int num = 0;
		List<EventFile> allFiles = db.GetAllFiles();
		foreach (string videoExtension in Utils.VideoExtensions)
		{
			foreach (string folder in folders)
			{
				string[] files = Directory.GetFiles(folder, "*" + videoExtension, SearchOption.AllDirectories);
				foreach (string fileName in files)
				{
					string name = new FileInfo(fileName).Name;
					if (!allFiles.Select((EventFile f) => f.FileName).Contains(name))
					{
						EventFile eventFile = new EventFile();
						eventFile.Added = DateTime.Now.Ticks;
						eventFile.Path = folder;
						eventFile.FileName = name;
						eFiles.Add(eventFile);
						num++;
					}
				}
			}
		}
		Log.Info("[MySports Importer] found {0} new files", new object[1] { num });
		GUIPropertyManager.SetProperty("#MySports.Importer.NewFiles", num.ToString());
	}

	protected override void OnPageLoad()
	{
		GUIPropertyManager.SetProperty("#MySports.Importer.Name", "");
		LoadLocalFiles();
		((GUIWindow)this).OnPageLoad();
	}

	private void LoadLocalFiles()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		LocalFiles.Clear();
		foreach (EventFile ef in eFiles)
		{
			GUIListItem val = new GUIListItem();
			val.Label = ef.FileName;
			switch (ef.status)
			{
			case Status.Error:
				val.IconImage = "MySports\\mysports_error.png";
				val.Label2 = "No matches";
				break;
			case Status.Processing:
				val.IconImage = "MySports\\mysports_processing.png";
				break;
			case Status.NeedApprove:
				val.IconImage = "MySports\\mysports_needinput.png";
				val.Label2 = "Select possible matches";
				break;
			case Status.Approved:
			{
				val.IconImage = "MySports\\mysports_done.png";
				SportsDBAPI.Event @event = db.GetAllEvents().FirstOrDefault((SportsDBAPI.Event f) => f.idEvent == ef.idEvent);
				val.Label2 = @event.strLeague + "|" + @event.dateEvent + "|" + @event.strEvent;
				break;
			}
			}
			val.AlbumInfoTag = ef;
			val.MusicTag = ef.match;
			val.TVTag = ef.options;
			val.OnItemSelected += new ItemSelectedHandler(item_OnItemSelected);
			LocalFiles.Add(val);
		}
	}

	private void item_OnItemSelected(GUIListItem item, GUIControl parent)
	{
		if (item == null)
		{
			return;
		}
		EventFile eventFile = item.AlbumInfoTag as EventFile;
		if (!string.IsNullOrEmpty(eventFile.idEvent))
		{
			SportsDBAPI.Event eventById = db.GetEventById(eventFile.idEvent);
			string strFanart = eventById.strFanart;
			if (!string.IsNullOrEmpty(strFanart))
			{
				MySportsPlugin.SetFanart(strFanart);
			}
			else
			{
				SportsDBAPI.League league = api.LookupLeague(Convert.ToInt32(eventById.idLeague));
				if (league != null)
				{
					string[] files = new string[4] { league.strFanart1, league.strFanart2, league.strFanart3, league.strFanart4 };
					MySportsPlugin.SetFanart(files, 4);
				}
			}
		}
		GUIPropertyManager.SetProperty("#MySports.Importer.Name", item.Label);
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	protected override void OnShowContextMenu()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val == null)
		{
			return;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select Action");
		if (LocalFiles.SelectedListItem != null)
		{
			val.Add("Skip");
			if (!string.IsNullOrEmpty((LocalFiles.SelectedListItem.AlbumInfoTag as EventFile).idEvent))
			{
				val.Add("Clear Matched Event");
			}
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		if (val.SelectedLabelText == "Skip")
		{
			EventFile eventFile = LocalFiles.SelectedListItem.AlbumInfoTag as EventFile;
			eventFile.Skipped = true;
			Log.Info("[MySports Importer] File Skipped, FileName={0}", new object[1] { eventFile.FileName });
			db.AddFile(eventFile);
		}
		if (val.SelectedLabelText == "Clear Matched Event")
		{
			EventFile ef = LocalFiles.SelectedListItem.AlbumInfoTag as EventFile;
			db.RemoveFile(ef);
			Log.Info("[MySports Importer] Matched event removed, FileName={0}", new object[1] { ef.FileName });
			eFiles.Find((EventFile e) => e.FileName == ef.FileName).idEvent = "";
			eFiles.Find((EventFile e) => e.FileName == ef.FileName).status = Status.Error;
		}
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected O, but got Unknown
		if (controlId == 72)
		{
			OnAddFolder("");
		}
		if (controlId == 73)
		{
			OnRemoveFolder();
		}
		if (controlId == 71 && (int)actionType == 7)
		{
			EventFile eventFile = LocalFiles.SelectedListItem.AlbumInfoTag as EventFile;
			_ = LocalFiles.SelectedListItem.MusicTag;
			List<SportsDBAPI.Event> options = eventFile.options;
			if (!string.IsNullOrEmpty(eventFile.idEvent))
			{
				int num = EventDetails.ChooseWindow(api.LookupEvent(Convert.ToInt32(eventFile.idEvent)));
				GUIWindowManager.ActivateWindow(num);
			}
			if (options.Count > 1)
			{
				GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
				if (val == null)
				{
					return;
				}
				((GUIDialogWindow)val).Reset();
				val.SetHeading("Possible matches");
				foreach (SportsDBAPI.Event item in options)
				{
					GUIListItem val2 = new GUIListItem();
					val2.Label = item.strEvent;
					val2.AlbumInfoTag = item;
					val.Add(val2);
				}
				((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
				string selectedEvent = val.SelectedLabelText;
				if (!string.IsNullOrEmpty(selectedEvent))
				{
					SportsDBAPI.Event @event = options.FirstOrDefault((SportsDBAPI.Event e) => e.strEvent == selectedEvent);
					eventFile.idEvent = @event.idEvent;
					db.AddEvent(@event);
					db.AddFile(eventFile);
					Log.Info("[MySports Importer] Selected proper match from possibilities, EventId={0}, FileName={1}", new object[2] { eventFile.idEvent, eventFile.FileName });
					LocalFiles.SelectedListItem.IconImage = "MySports\\mysports_done.png";
					item_OnItemSelected(LocalFiles.SelectedListItem, (GUIControl)(object)LocalFiles);
				}
			}
			else
			{
				FullLookup();
			}
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	private void OnRemoveFolder()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val == null)
		{
			return;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select Folder to remove");
		foreach (string folder in folders)
		{
			val.Add(folder);
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		string selectedfolder = val.SelectedLabelText;
		if (!string.IsNullOrEmpty(selectedfolder))
		{
			db.RemoveFolder(selectedfolder);
			Log.Info("[MySports Importer] Import folder removed, Folder={0}", new object[1] { selectedfolder });
			folders.RemoveAll((string f) => f == selectedfolder);
			eFiles.RemoveAll((EventFile e) => e.Path == selectedfolder);
			LoadLocalFiles();
		}
	}

	private void OnAddFolder(string CurrentFolder)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		GUIDialogSelect val = (GUIDialogSelect)GUIWindowManager.GetWindow(2000);
		if (val == null)
		{
			return;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select Folder to add");
		val.EnableButton(true);
		val.SetButtonLabel("OK");
		if (string.IsNullOrEmpty(CurrentFolder))
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			DriveInfo[] array = drives;
			foreach (DriveInfo driveInfo in array)
			{
				val.Add(driveInfo.Name);
			}
		}
		else
		{
			string[] directories = Directory.GetDirectories(CurrentFolder);
			string[] array2 = directories;
			foreach (string text in array2)
			{
				val.Add(text);
			}
		}
		val.MarkSelectedItemOnButton = true;
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		if (((GUIDialogWindow)val).SelectedLabel != -1 || val.IsButtonPressed)
		{
			string selectedLabelText = val.SelectedLabelText;
			if (val.IsButtonPressed)
			{
				folders.Add(val.SelectedItemLabelTextNoFocus);
				Log.Info("[MySports Importer] Import folder added, Folder={0}", new object[1] { val.SelectedItemLabelTextNoFocus });
				db.AddFolder(val.SelectedItemLabelTextNoFocus);
				StartImport();
			}
			else if (!string.IsNullOrEmpty(selectedLabelText))
			{
				OnAddFolder(selectedLabelText);
			}
		}
	}

	private void FullLookup()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		if (LocalFiles.SelectedListItem == null)
		{
			return;
		}
		_ = LocalFiles.SelectedListItemIndex;
		GUIListItem selectedListItem = LocalFiles.SelectedListItem;
		selectedListItem.Label2 = string.Empty;
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val == null)
		{
			return;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select Sport");
		foreach (SportsDBAPI.Sport item in api.AllSports())
		{
			GUIListItem val2 = new GUIListItem();
			val2.Label = item.strSport;
			val2.AlbumInfoTag = item;
			val.Add(val2);
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		string selectedLabelText = val.SelectedLabelText;
		string.IsNullOrEmpty(selectedLabelText);
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select League");
		List<SportsDBAPI.League> list = api.SearchAllLeaguesBySport(selectedLabelText);
		if (list != null)
		{
			foreach (SportsDBAPI.League item2 in list)
			{
				GUIListItem val3 = new GUIListItem();
				val3.Label = item2.strLeague;
				val3.AlbumInfoTag = item2;
				val.Add(val3);
			}
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		string selectedLabelText2 = val.SelectedLabelText;
		SportsDBAPI.League league = list[val.SelectedId - 1];
		if (string.IsNullOrEmpty(selectedLabelText2))
		{
			return;
		}
		selectedListItem.Label2 += selectedLabelText2;
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select Season");
		List<SportsDBAPI.Season> list2 = api.SearchSeasonsInALeague(Convert.ToInt32(league.idLeague));
		if (list2 == null)
		{
			return;
		}
		foreach (SportsDBAPI.Season item3 in list2)
		{
			GUIListItem val4 = new GUIListItem();
			val4.Label = item3.strSeason;
			val4.Label2 = "Season " + EventDetails.ConvertSeason(item3.strSeason);
			val4.AlbumInfoTag = item3;
			val.Add(val4);
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		string selectedLabelText3 = val.SelectedLabelText;
		if (!string.IsNullOrEmpty(selectedLabelText3))
		{
			selectedListItem.Label2 = selectedListItem.Label2 + "|" + selectedLabelText3;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select Event");
		List<SportsDBAPI.Event> list3 = api.SeasonEvents(Convert.ToInt32(league.idLeague), selectedLabelText3);
		if (list3 == null)
		{
			return;
		}
		foreach (SportsDBAPI.Event item4 in list3)
		{
			GUIListItem val5 = new GUIListItem();
			val5.Label = item4.strEvent;
			val5.Label2 = item4.dateEvent;
			val5.AlbumInfoTag = item4;
			val.Add(val5);
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		string selectedLabelText4 = val.SelectedLabelText;
		SportsDBAPI.Event @event = ((val.SelectedId < 1) ? null : list3[val.SelectedId - 1]);
		if (!string.IsNullOrEmpty(selectedLabelText4) && @event != null)
		{
			string label = selectedListItem.Label2;
			selectedListItem.Label2 = label + " | " + @event.dateEvent + " | " + selectedLabelText4;
			EventFile eventFile = selectedListItem.AlbumInfoTag as EventFile;
			eventFile.idEvent = @event.idEvent;
			eventFile.status = Status.Approved;
			Log.Info("[MySports Importer] Selected event after full lookup, EventId={0}, FileName={1}", new object[2] { eventFile.idEvent, eventFile.FileName });
			db.AddEvent(@event);
			db.AddFile(eventFile);
			selectedListItem.IconImage = "MySports\\mysports_done.png";
			item_OnItemSelected(selectedListItem, (GUIControl)(object)LocalFiles);
		}
	}

	private List<SportsDBAPI.League> PossibleLeagues(string league)
	{
		List<SportsDBAPI.League> list = api.AllLeagues();
		List<SportsDBAPI.League> list2 = new List<SportsDBAPI.League>();
		IEnumerable<SportsDBAPI.League> collection = list.Where((SportsDBAPI.League l) => l.strLeague.Contains(league));
		foreach (SportsDBAPI.League item in list)
		{
			if (!string.IsNullOrEmpty(item.strLeagueAlternate) && item.strLeagueAlternate.Contains(league))
			{
				list2.Add(item);
			}
		}
		list2.AddRange(collection);
		return list2;
	}

	private List<SportsDBAPI.Event> ApproveData(List<SportsDBAPI.League> leagues, List<SportsDBAPI.Event> days, List<SportsDBAPI.Team> team1, List<SportsDBAPI.Team> team2, List<SportsDBAPI.Event> events, string season, string round)
	{
		int num = ((leagues != null) ? leagues.Count() : 0);
		int num2 = days?.Count() ?? 0;
		int num3 = team1?.Count() ?? 0;
		int num4 = team2?.Count() ?? 0;
		int num5 = events?.Count() ?? 0;
		int num6 = ((!string.IsNullOrEmpty(season)) ? Convert.ToInt32(season) : 0);
		int num7 = ((!string.IsNullOrEmpty(round)) ? Convert.ToInt32(round) : 0);
		Log.Info("[MySports Importer] Approving data lc={0},dc={1},t1c={2},t2c={3},ec={4}", new object[5] { num, num2, num3, num4, num5 });
		List<SportsDBAPI.Event> list = new List<SportsDBAPI.Event>();
		if (num > 0 && num2 > 0 && ((num3 > 0 && num4 > 0) || (num3 > 0 && num4 == 0) || (num3 == 0 && num4 > 0)))
		{
			foreach (SportsDBAPI.League i in leagues)
			{
				Func<SportsDBAPI.Event, bool> predicate = (SportsDBAPI.Event d) => d.idLeague == i.idLeague;
				IEnumerable<SportsDBAPI.Event> source = days.Where(predicate);
				foreach (SportsDBAPI.Team t3 in team1)
				{
					Func<SportsDBAPI.Event, bool> predicate2 = (SportsDBAPI.Event t) => t.idHomeTeam == t3.idTeam;
					list.AddRange(source.Where(predicate2));
					list.AddRange(source.Where((SportsDBAPI.Event t) => t.idAwayTeam == t3.idTeam));
				}
				foreach (SportsDBAPI.Team t4 in team2)
				{
					Func<SportsDBAPI.Event, bool> predicate3 = (SportsDBAPI.Event t) => t.idHomeTeam == t4.idTeam;
					IEnumerable<SportsDBAPI.Event> first = source.Where(predicate3);
					IEnumerable<SportsDBAPI.Event> second = source.Where((SportsDBAPI.Event t) => t.idAwayTeam == t4.idTeam);
					IEnumerable<string> source2 = list.Select((SportsDBAPI.Event e) => e.idEvent);
					foreach (SportsDBAPI.Event item in first.Concat(second))
					{
						if (!source2.Contains(item.idEvent))
						{
							list.Add(item);
						}
					}
				}
			}
		}
		if (num == 0 && num2 > 0 && ((num3 > 0 && num4 > 0) || (num3 > 0 && num4 == 0) || (num3 == 0 && num4 > 0)))
		{
			foreach (SportsDBAPI.Team t2 in team1)
			{
				Func<SportsDBAPI.Event, bool> predicate4 = (SportsDBAPI.Event t) => t.idHomeTeam == t2.idTeam;
				list.AddRange(days.Where(predicate4));
				list.AddRange(days.Where((SportsDBAPI.Event t) => t.idAwayTeam == t2.idTeam));
			}
		}
		if (num > 0 && num2 == 0 && ((num3 > 0 && num4 > 0) || (num3 > 0 && num4 == 0) || (num3 == 0 && num4 > 0)))
		{
			IEnumerable<SportsDBAPI.Team> enumerable = from t in team1.Union(team2)
				where leagues.Select((SportsDBAPI.League l) => l.idLeague).Contains(t.idLeague)
				select t;
			foreach (SportsDBAPI.Team item2 in enumerable)
			{
				foreach (SportsDBAPI.Team item3 in enumerable)
				{
					if (!item2.idTeam.Equals(item3.idTeam))
					{
						List<SportsDBAPI.Event> list2 = api.SearchEventByName(item2.strTeam + "_vs_" + item3.strTeam);
						if (list2 != null)
						{
							list.AddRange(list2);
						}
					}
				}
			}
			_ = from t in enumerable
				join l in leagues on t.idLeague equals l.idLeague
				select new
				{
					league = l,
					team = t
				};
		}
		if (num > 0 && num2 > 0 && num3 == 0 && num4 == 0)
		{
			list.AddRange(days.Where((SportsDBAPI.Event d) => leagues.Select((SportsDBAPI.League l) => l.idLeague).Contains(d.idLeague)));
		}
		if (num == 0 && num2 == 0 && num3 > 0 && num4 > 0)
		{
			IEnumerable<SportsDBAPI.Team> enumerable2 = team1.Union(team2);
			foreach (SportsDBAPI.Team item4 in enumerable2)
			{
				foreach (SportsDBAPI.Team item5 in enumerable2)
				{
					if (!item4.idTeam.Equals(item5.idTeam))
					{
						List<SportsDBAPI.Event> list3 = api.SearchEventByName(item4.strTeam + "_vs_" + item5.strTeam);
						if (list3 != null)
						{
							list.AddRange(list3);
						}
					}
				}
			}
		}
		if (num > 0 && num7 > 0 && num6 > 0)
		{
			foreach (SportsDBAPI.League league in leagues)
			{
				List<SportsDBAPI.Event> list4 = api.RoundEvents(Convert.ToInt32(league.idLeague), num7, num6.ToString());
				if (list4 != null)
				{
					list.AddRange(list4);
				}
			}
		}
		return list;
	}
}
public class LocalEvents : GUIWindow
{
	[SkinControl(61)]
	protected GUIListControl LocalEventsList;

	public static SportsDatabase db = new SportsDatabase();

	public static SportsDBAPI api = new SportsDBAPI();

	public static Dictionary<EventFile, SportsDBAPI.Event> AllEvents = new Dictionary<EventFile, SportsDBAPI.Event>();

	public override int GetID => 87358;

	public override string GetModuleName()
	{
		return "MySports Local Events";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.LocalEvents.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	protected override void OnPageLoad()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		db.InitDB();
		AllEvents = GetMetadata();
		foreach (KeyValuePair<EventFile, SportsDBAPI.Event> allEvent in AllEvents)
		{
			GUIListItem val = new GUIListItem();
			val.Label = allEvent.Value.strEvent;
			val.AlbumInfoTag = allEvent.Value;
			val.MusicTag = allEvent.Key;
			val.IsPlayed = allEvent.Key.Watched;
			val.PinImage = (allEvent.Key.Watched ? "Logos\\Watched.png" : "Logos\\Watched_no.png");
			val.OnItemSelected += new ItemSelectedHandler(i_OnItemSelected);
			LocalEventsList.Add(val);
		}
		i_OnItemSelected(LocalEventsList.SelectedListItem, (GUIControl)(object)LocalEventsList);
		((GUIWindow)this).OnPageLoad();
	}

	private void i_OnItemSelected(GUIListItem item, GUIControl parent)
	{
		if (item == null)
		{
			return;
		}
		UpdateProperties(item);
		SportsDBAPI.Event @event = item.AlbumInfoTag as SportsDBAPI.Event;
		string strFanart = @event.strFanart;
		if (!string.IsNullOrEmpty(strFanart))
		{
			MySportsPlugin.SetFanart(strFanart);
			return;
		}
		SportsDBAPI.League league = api.LookupLeague(Convert.ToInt32(@event.idLeague));
		if (league != null)
		{
			string[] files = new string[4] { league.strFanart1, league.strFanart2, league.strFanart3, league.strFanart4 };
			MySportsPlugin.SetFanart(files, 4);
		}
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		if (controlId == 61)
		{
			if ((int)actionType != 7)
			{
				if ((int)actionType == 11)
				{
					SportsDBAPI.Event @event = LocalEventsList.SelectedListItem.AlbumInfoTag as SportsDBAPI.Event;
					if (!string.IsNullOrEmpty(@event.idEvent))
					{
						int num = EventDetails.ChooseWindow(@event);
						GUIWindowManager.ActivateWindow(num);
					}
				}
			}
			else
			{
				EventFile file = LocalEventsList.SelectedListItem.MusicTag as EventFile;
				PlayFile(file);
			}
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	private void PlayFile(EventFile file)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (ValidateExtension(file.FileName))
		{
			g_Player.PlayBackStarted += new StartedHandler(OnPlaybackStarted);
			g_Player.PlayBackEnded += new EndedHandler(OnPlayBackEnded);
			g_Player.PlayBackStopped += new StoppedHandler(OnPlayBackStopped);
			Log.Info("[MySports] PLaying local file, Filename={0}, Path={1}", new object[2] { file.FileName, file.Path });
			g_Player.Play(Path.Combine(file.Path, file.FileName));
			if (Utils.VideoExtensions.Contains(GetExtension(file.FileName)))
			{
				g_Player.ShowFullScreenWindow();
			}
		}
	}

	protected override void OnShowContextMenu()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		if (LocalEventsList.SelectedListItem == null)
		{
			return;
		}
		SportsDBAPI.Event ev = LocalEventsList.SelectedListItem.AlbumInfoTag as SportsDBAPI.Event;
		EventFile eventFile = LocalEventsList.SelectedListItem.MusicTag as EventFile;
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val != null)
		{
			((GUIDialogWindow)val).Reset();
			val.SetHeading("Select Action");
			val.Add("Play");
			val.Add("Event Details");
			val.Add("Send to Importer");
			((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
			switch (val.SelectedLabelText)
			{
			case "Play":
				PlayFile(eventFile);
				break;
			case "Event Details":
			{
				int num = EventDetails.ChooseWindow(ev);
				GUIWindowManager.ActivateWindow(num);
				break;
			}
			case "Send to Importer":
			{
				db.RemoveFile(eventFile);
				Log.Info("[MySports] Sending file back to Importer, Filename={0}", new object[1] { eventFile.FileName });
				Importer importer = (Importer)(object)GUIWindowManager.GetWindow(87359);
				importer.StartImport();
				GUIWindowManager.ActivateWindow(87359);
				break;
			}
			}
		}
	}

	private void OnPlaybackStarted(MediaType type, string filename)
	{
		Thread.Sleep(2000);
		SportsDBAPI.Event @event = LocalEventsList.SelectedListItem.AlbumInfoTag as SportsDBAPI.Event;
		GUIPropertyManager.SetProperty("#Play.Current.Title", (!string.IsNullOrEmpty(@event.strEvent)) ? @event.strEvent : "");
		GUIPropertyManager.SetProperty("#Play.Current.Year", (!string.IsNullOrEmpty(@event.strSeason)) ? @event.strSeason : "");
		GUIPropertyManager.SetProperty("#Play.Current.Genre", (!string.IsNullOrEmpty(@event.strSport)) ? @event.strSport : "");
		GUIPropertyManager.SetProperty("#Play.Current.Thumb", (!string.IsNullOrEmpty(@event.strThumb)) ? MySportsPlugin.GetLocalImage(@event.strThumb) : "");
		GUIPropertyManager.SetProperty("#Play.Current.Plot", (!string.IsNullOrEmpty(@event.strDescriptionEN)) ? @event.strDescriptionEN : "");
	}

	public override void OnAction(Action action)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = action.wID;
		_ = 93;
		((GUIWindow)this).OnAction(action);
	}

	public Dictionary<EventFile, SportsDBAPI.Event> GetMetadata()
	{
		Dictionary<EventFile, SportsDBAPI.Event> dictionary = new Dictionary<EventFile, SportsDBAPI.Event>();
		foreach (EventFile allFile in db.GetAllFiles())
		{
			if (!allFile.Skipped)
			{
				dictionary.Add(allFile, GetFileMetadata(allFile));
			}
		}
		return dictionary;
	}

	public SportsDBAPI.Event GetFileMetadata(EventFile f)
	{
		return db.GetEventById(f.idEvent);
	}

	private void UpdateProperties(GUIListItem i)
	{
		SportsDBAPI.Event @event = i.AlbumInfoTag as SportsDBAPI.Event;
		EventFile eventFile = i.MusicTag as EventFile;
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.Name", @event.strEvent);
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.Sport", @event.strSport);
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.Country", @event.strCountry);
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.League", @event.strLeague);
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.Date", @event.dateEvent);
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.Time", @event.strTime);
		GUIPropertyManager.SetProperty("#MySports.LocalEvent.FileName", eventFile.FileName);
	}

	public bool ValidateExtension(string filename)
	{
		string extension = GetExtension(filename);
		bool flag = Utils.VideoExtensions.Contains(extension);
		bool result = Utils.AudioExtensions.Contains(extension);
		if (!flag)
		{
			return result;
		}
		return true;
	}

	public string GetExtension(string filename)
	{
		int startIndex = filename.LastIndexOf('.');
		return filename.Substring(startIndex);
	}

	public void OnPlayBackEnded(MediaType type, string filename)
	{
		if (GUIGraphicsContext.IsFullScreenVideo)
		{
			GUIGraphicsContext.IsFullScreenVideo = false;
		}
		GUIPropertyManager.SetProperty("#Play.Current.Title", "");
		GUIPropertyManager.SetProperty("#Play.Current.Year", "");
		GUIPropertyManager.SetProperty("#Play.Current.Genre", "");
		GUIPropertyManager.SetProperty("#Play.Current.Thumb", "");
		GUIPropertyManager.SetProperty("#Play.Current.Plot", "");
		string file = Utils.GetFileNameWithExtension(filename);
		EventFile key = AllEvents.FirstOrDefault((KeyValuePair<EventFile, SportsDBAPI.Event> e) => e.Key.FileName == file).Key;
		if (key != null)
		{
			key.Watched = true;
			Log.Info("[MySports] Finished pLaying local file, Filename={0}", new object[1] { filename });
			db.ChangedWatched(key, watched: true);
		}
	}

	public void OnPlayBackStopped(MediaType type, int timeMovieStopped, string filename)
	{
		if (GUIGraphicsContext.IsFullScreenVideo)
		{
			GUIGraphicsContext.IsFullScreenVideo = false;
		}
		GUIPropertyManager.SetProperty("#Play.Current.Title", "");
		GUIPropertyManager.SetProperty("#Play.Current.Year", "");
		GUIPropertyManager.SetProperty("#Play.Current.Genre", "");
		GUIPropertyManager.SetProperty("#Play.Current.Thumb", "");
		GUIPropertyManager.SetProperty("#Play.Current.Plot", "");
		Log.Info("[MySports] Stopped pLaying local file, Filename={0}", new object[1] { filename });
	}
}
public class PlayerDetails : GUIWindow
{
	[SkinControl(13)]
	protected GUIImage Thumb;

	[SkinControl(14)]
	protected GUITextScrollUpControl Description;

	[SkinControl(15)]
	protected GUIButtonControl Results;

	[SkinControl(16)]
	protected GUIButtonControl Schedules;

	[SkinControl(17)]
	protected GUIButtonControl Table;

	[SkinControl(18)]
	protected GUIListControl EventsList;

	public static SportsDBAPI api = new SportsDBAPI();

	public SportsDBAPI.Player player = new SportsDBAPI.Player();

	public string Id = string.Empty;

	public string View = string.Empty;

	public static BackgroundWorker playerLoader = null;

	public override int GetID => 87353;

	public PlayerDetails()
	{
	}

	public PlayerDetails(string _playerId)
	{
		Id = _playerId;
	}

	public override string GetModuleName()
	{
		return "MySports Player Details";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.PlayerDetails.xml");
	}

	protected override void OnPageLoad()
	{
		EventsList.Clear();
		ClearSkinProperties();
		MySportsPlugin.LevelName = "PlayerDetails";
		if (string.IsNullOrEmpty(View))
		{
			View = "Results";
		}
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.View", View);
		BackgroundWorker backgroundWorker = new BackgroundWorker();
		backgroundWorker.WorkerSupportsCancellation = true;
		backgroundWorker.WorkerReportsProgress = true;
		playerLoader = backgroundWorker;
		playerLoader.DoWork += playerLoader_DoWork;
		playerLoader.RunWorkerCompleted += playerLoader_RunWorkerCompleted;
		playerLoader.RunWorkerAsync();
		playerLoader.Dispose();
		((GUIWindow)this).OnPageLoad();
	}

	private void playerLoader_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
	}

	private void playerLoader_DoWork(object sender, DoWorkEventArgs e)
	{
		PageLoadAsync();
	}

	private void PageLoadAsync()
	{
		player = api.LookupPlayer(Convert.ToInt32(Id));
		if (player == null)
		{
			return;
		}
		Description.Label = ((player.strDescriptionEN != null) ? player.strDescriptionEN : "Description unavailable");
		SetSkinProperties(player);
		switch (View)
		{
		case "Results":
			LoadResults(Convert.ToInt32(player.idTeam));
			break;
		case "Schedule":
			LoadSchedule(Convert.ToInt32(player.idTeam));
			break;
		case "Table":
			if (player.strSport == "Soccer")
			{
				LoadTable(Convert.ToInt32(player.idTeam));
				break;
			}
			View = "Results";
			LoadResults(Convert.ToInt32(player.idTeam));
			break;
		}
		Thumb.FileName = (string.IsNullOrEmpty(player.strThumb) ? "DefaultSportsman.png" : MySportsPlugin.GetLocalImage(player.strThumb));
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		ClearSkinProperties();
		if (new_windowId == 87352)
		{
			MySportsPlugin.LevelName = "Players";
			MySportsPlugin.CurrentTeam = api.LookupTeam(Convert.ToInt32(player.idTeam));
		}
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		if (controlId == 18 && (int)actionType == 7)
		{
			if (View == "Results" || View == "Schedule")
			{
				SportsDBAPI.Event ev = EventsList.SelectedListItem.AlbumInfoTag as SportsDBAPI.Event;
				MySportsPlugin.LevelName = "EventDetails";
				int num = EventDetails.ChooseWindow(ev);
				GUIWindowManager.ActivateWindow(num);
			}
			if (View == "Table" && EventsList.SelectedListItem.AlbumInfoTag is SportsDBAPI.TableItem tableItem)
			{
				SportsDBAPI.Team team = api.LookupTeam(Convert.ToInt32(tableItem.teamid));
				if (team != null)
				{
					MySportsPlugin.LevelName = "TeamDetails";
					TeamDetails teamDetails = (TeamDetails)(object)GUIWindowManager.GetWindow(87355);
					teamDetails.team = team;
					teamDetails.TeamId = team.idTeam;
					GUIWindowManager.ActivateWindow(87355);
				}
			}
		}
		EventsList.Clear();
		switch (controlId)
		{
		case 15:
			LoadResults(Convert.ToInt32(player.idTeam));
			View = "Results";
			break;
		case 16:
			LoadSchedule(Convert.ToInt32(player.idTeam));
			View = "Schedule";
			break;
		case 17:
			LoadTable(Convert.ToInt32(player.idTeam));
			View = "Table";
			break;
		}
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.View", View);
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	private void LoadResults(int teamId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		List<SportsDBAPI.Event> list = api.LastTeamEvents(teamId);
		if (list == null)
		{
			GUIListItem val = new GUIListItem("No recent results!");
			EventsList.Add(val);
			return;
		}
		foreach (SportsDBAPI.Event item in list)
		{
			GUIListItem val2 = new GUIListItem();
			val2.Label = item.strEvent;
			val2.Label2 = $"{item.intHomeScore} - {item.intAwayScore}";
			val2.AlbumInfoTag = item;
			EventsList.Add(val2);
		}
	}

	private void LoadSchedule(int teamId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		List<SportsDBAPI.Event> list = api.NextTeamEvents(teamId);
		if (list == null)
		{
			GUIListItem val = new GUIListItem("No scheduled games!");
			EventsList.Add(val);
			return;
		}
		foreach (SportsDBAPI.Event item in list)
		{
			GUIListItem val2 = new GUIListItem();
			val2.Label = item.strEvent;
			val2.Label2 = item.dateEvent;
			val2.AlbumInfoTag = item;
			EventsList.Add(val2);
		}
	}

	private void LoadTable(int teamId)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		SportsDBAPI.Team team = api.LookupTeam(Convert.ToInt32(player.idTeam));
		if (team == null)
		{
			return;
		}
		List<SportsDBAPI.Season> list = api.SearchSeasonsInALeague(Convert.ToInt32(team.idLeague));
		string empty = string.Empty;
		if (list == null || list.Count == 0)
		{
			return;
		}
		empty = list.OrderByDescending((SportsDBAPI.Season s) => Convert.ToInt32(s.strSeason)).FirstOrDefault().strSeason;
		if (team.strSport != "Soccer")
		{
			return;
		}
		List<SportsDBAPI.TableItem> list2 = api.LookupTable(Convert.ToInt32(team.idLeague), empty);
		if (list2 == null)
		{
			return;
		}
		foreach (SportsDBAPI.TableItem item in list2)
		{
			GUIListItem val = new GUIListItem();
			val.Label = item.name;
			val.Label2 = item.total.ToString();
			val.AlbumInfoTag = item;
			EventsList.Add(val);
		}
	}

	protected override void OnPreviousWindow()
	{
		((GUIWindow)this).OnPreviousWindow();
	}

	private void SetSkinProperties(SportsDBAPI.Player player)
	{
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Name", player.strPlayer);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Born", player.dateBorn);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Country", player.strNationality);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Gender", player.strGender);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Height", player.strHeight);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Weight", player.strWeight);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Sport", player.strSport);
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Team", player.strTeam);
	}

	private void ClearSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Name", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Born", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Country", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Gender", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Height", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Weight", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Sport", "");
		GUIPropertyManager.SetProperty("#MySports.PlayerDetails.Team", "");
	}
}
public class MySportsPlugin : GUIWindow, ISetupForm
{
	public enum View
	{
		Dashboard,
		Directory
	}

	[SkinControl(50)]
	protected GUIThumbnailPanel Facade;

	[SkinControl(18)]
	protected GUIButtonControl ViewsButton;

	[SkinControl(19)]
	protected GUIButtonControl LiveScores;

	public static string LevelName = string.Empty;

	public static View CurrentView = View.Dashboard;

	public static string CurrentSportName = string.Empty;

	public static SportsDBAPI.League CurrentLeague = null;

	public static SportsDBAPI.Team CurrentTeam = null;

	public static SportsDBAPI.Player CurrentPlayer = null;

	public SportsDBAPI api = new SportsDBAPI();

	public SportsDatabase db = new SportsDatabase();

	public static BackgroundWorker loader = null;

	public List<string> AcceptedLevels = new List<string> { "Sports", "Leagues", "Teams", "Players" };

	public override int GetID => GetWindowId();

	public string PluginName()
	{
		return "MySports";
	}

	public string Description()
	{
		return "View sport events inside MediaPortal";
	}

	public string Author()
	{
		return "Edalex";
	}

	public void ShowPlugin()
	{
	}

	public bool CanEnable()
	{
		return true;
	}

	public int GetWindowId()
	{
		return 87352;
	}

	public bool DefaultEnabled()
	{
		return true;
	}

	public bool HasSetup()
	{
		return false;
	}

	public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
	{
		strButtonText = PluginName();
		strButtonImage = string.Empty;
		strButtonImageFocus = string.Empty;
		strPictureImage = "hover_MySports.png";
		return true;
	}

	public override string GetModuleName()
	{
		return PluginName();
	}

	public override bool Init()
	{
		LevelName = "Sports";
		Log.Info("[MySports] Starting plugin", new object[0]);
		Log.Info("[MySports] Level=" + LevelName, new object[0]);
		db.InitDB();
		db.LoadSettings();
		string value = "";
		SportsDatabase.Settings.TryGetValue("View", out value);
		CurrentView = ((!string.IsNullOrEmpty(value)) ? ((View)Enum.Parse(typeof(View), value)) : View.Dashboard);
		if (!Directory.Exists(Config.GetSubFolder((Dir)6, "Sports")))
		{
			Directory.CreateDirectory(Config.GetSubFolder((Dir)6, "Sports"));
		}
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.xml");
	}

	public override void DeInit()
	{
		db.SaveSettings();
	}

	protected override void OnPageLoad()
	{
		if (string.IsNullOrEmpty(LevelName) || !AcceptedLevels.Contains(LevelName))
		{
			LevelName = "Sports";
		}
		Log.Info("[MySports] Level=" + LevelName, new object[0]);
		GUIPropertyManager.SetProperty("#MySports.View", CurrentView.ToString());
		GUIPropertyManager.SetProperty("#MySports.Level", LevelName);
		GUIPropertyManager.SetProperty("#MySports.CurrentItem", "");
		LoadFacade();
		((GUIWindow)this).OnPageLoad();
	}

	protected override void OnPageDestroy(int newWindowId)
	{
		GUIPropertyManager.SetProperty("#MySports.View", "");
		GUIPropertyManager.SetProperty("#MySports.Level", "");
		GUIPropertyManager.SetProperty("#MySports.Current", "");
		((GUIWindow)this).OnPageDestroy(newWindowId);
	}

	private void LoadFacade()
	{
		GUIWaitCursor.Show();
		BackgroundWorker backgroundWorker = new BackgroundWorker();
		backgroundWorker.WorkerSupportsCancellation = true;
		backgroundWorker.WorkerReportsProgress = true;
		loader = backgroundWorker;
		loader.DoWork += loader_DoWork;
		loader.RunWorkerCompleted += loader_RunWorkerCompleted;
		loader.RunWorkerAsync();
		loader.Dispose();
	}

	private void loader_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
	{
		GUIWaitCursor.Hide();
	}

	private void loader_DoWork(object sender, DoWorkEventArgs e)
	{
		LoadFacadeAsync();
	}

	private void LoadFacadeAsync()
	{
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Expected O, but got Unknown
		Facade.Clear();
		List<string> allFavourites = db.GetAllFavourites(LevelName);
		switch (LevelName)
		{
		case "Sports":
		{
			foreach (SportsDBAPI.Sport item in api.AllSports())
			{
				SetFanart("");
				GUIListItem val5 = new GUIListItem();
				val5.Label = item.strSport;
				val5.IconImageBig = GetLocalImage(item.strSportThumb);
				val5.AlbumInfoTag = item;
				val5.MusicTag = allFavourites.Contains(item.strSport);
				val5.TVTag = item.strSport;
				Facade.Add(val5);
			}
			break;
		}
		case "Leagues":
		{
			List<SportsDBAPI.League> list2 = api.SearchAllLeaguesBySport(CurrentSportName);
			GUIPropertyManager.SetProperty("#MySports.CurrentItem", CurrentSportName);
			SetFanart("");
			if (list2 == null)
			{
				GUIListItem val3 = new GUIListItem("No Items!");
				Facade.Add(val3);
				break;
			}
			{
				foreach (SportsDBAPI.League item2 in list2)
				{
					GUIListItem val4 = new GUIListItem();
					val4.Label = item2.strLeague;
					val4.Label2 = item2.strCountry;
					val4.ThumbnailImage = GetLocalImage(item2.strBadge);
					val4.AlbumInfoTag = item2;
					val4.MusicTag = allFavourites.Contains(item2.idLeague);
					val4.TVTag = item2.idLeague;
					Facade.Add(val4);
				}
				break;
			}
		}
		case "Teams":
		{
			List<SportsDBAPI.Team> list3 = api.LookupAllTeams(Convert.ToInt32(CurrentLeague.idLeague));
			GUIPropertyManager.SetProperty("#MySports.CurrentItem", CurrentLeague.strLeague);
			string[] files2 = new string[4] { CurrentLeague.strFanart1, CurrentLeague.strFanart2, CurrentLeague.strFanart3, CurrentLeague.strFanart4 };
			SetFanart(files2, 4);
			if (list3 == null)
			{
				GUIListItem val6 = new GUIListItem("No Items!");
				Facade.Add(val6);
				break;
			}
			{
				foreach (SportsDBAPI.Team item3 in list3)
				{
					GUIListItem val7 = new GUIListItem();
					val7.Label = item3.strTeam;
					val7.Label2 = item3.strStadium;
					val7.IconImageBig = GetLocalImage(item3.strTeamBadge);
					val7.PinImage = GetLocalImage(item3.strTeamBadge);
					val7.AlbumInfoTag = item3;
					val7.MusicTag = allFavourites.Contains(item3.idTeam);
					val7.TVTag = item3.idTeam;
					Facade.Add(val7);
				}
				break;
			}
		}
		case "Players":
		{
			List<SportsDBAPI.Player> list = api.LookupAllPlayers(Convert.ToInt32(CurrentTeam.idTeam));
			GUIPropertyManager.SetProperty("#MySports.CurrentItem", CurrentTeam.strTeam);
			string[] files = new string[4] { CurrentTeam.strTeamFanart1, CurrentTeam.strTeamFanart2, CurrentTeam.strTeamFanart3, CurrentTeam.strTeamFanart4 };
			SetFanart(files, 4);
			if (list == null)
			{
				GUIListItem val = new GUIListItem("No Items!");
				Facade.Add(val);
				break;
			}
			{
				foreach (SportsDBAPI.Player item4 in list)
				{
					GUIListItem val2 = new GUIListItem();
					val2.Label = item4.strPlayer;
					val2.Label2 = item4.strPosition;
					val2.IconImageBig = (string.IsNullOrEmpty(item4.strThumb) ? "DefaultSportsman.png" : GetLocalImage(item4.strThumb));
					val2.PinImage = (string.IsNullOrEmpty(item4.strThumb) ? "DefaultSportsman.png" : GetLocalImage(item4.strThumb + "/preview"));
					val2.AlbumInfoTag = item4;
					val2.MusicTag = allFavourites.Contains(item4.idPlayer);
					val2.TVTag = item4.idPlayer;
					Facade.Add(val2);
				}
				break;
			}
		}
		}
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (loader.IsBusy)
		{
			loader.CancelAsync();
		}
		if (controlId == 18)
		{
			OnSelectView();
		}
		if (controlId == 50 && (int)actionType == 7)
		{
			switch (CurrentView)
			{
			case View.Directory:
				switch (LevelName)
				{
				case "Sports":
					CurrentSportName = Facade.SelectedListItem.Label;
					LevelName = "Leagues";
					break;
				case "Leagues":
					CurrentLeague = Facade.SelectedListItem.AlbumInfoTag as SportsDBAPI.League;
					LevelName = "Teams";
					break;
				case "Teams":
					CurrentTeam = Facade.SelectedListItem.AlbumInfoTag as SportsDBAPI.Team;
					LevelName = "Players";
					break;
				case "Players":
				{
					CurrentPlayer = Facade.SelectedListItem.AlbumInfoTag as SportsDBAPI.Player;
					LevelName = "PlayerDetails";
					PlayerDetails playerDetails = (PlayerDetails)(object)GUIWindowManager.GetWindow(87353);
					playerDetails.Id = CurrentPlayer.idPlayer;
					playerDetails.player = CurrentPlayer;
					GUIWindowManager.ActivateWindow(87353);
					break;
				}
				}
				LoadFacade();
				break;
			case View.Dashboard:
				switch (LevelName)
				{
				case "Sports":
					CurrentSportName = Facade.SelectedListItem.Label;
					LevelName = "Leagues";
					LoadFacade();
					break;
				case "Leagues":
				{
					SportsDBAPI.League league = Facade.SelectedListItem.AlbumInfoTag as SportsDBAPI.League;
					LevelName = "LeagueDetails";
					LeagueDetails leagueDetails = (LeagueDetails)(object)GUIWindowManager.GetWindow(87354);
					leagueDetails.league = league;
					leagueDetails.LeagueId = league.idLeague;
					GUIWindowManager.ActivateWindow(87354);
					break;
				}
				}
				break;
			}
			GUIPropertyManager.SetProperty("#MySports.Level", LevelName);
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	private void OnSelectView()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val == null)
		{
			return;
		}
		((GUIDialogWindow)val).Reset();
		val.SetHeading("Select View");
		foreach (View value in Enum.GetValues(typeof(View)))
		{
			GUIListItem val2 = new GUIListItem();
			val2.Label = value.ToString();
			GUIListItem val3 = val2;
			val.Add(val3);
		}
		((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
		CurrentView = (View)Enum.Parse(typeof(View), val.SelectedLabelText);
		SportsDatabase.Settings["View"] = CurrentView.ToString();
		GUIPropertyManager.SetProperty("#MySports.View", CurrentView.ToString());
		Log.Info("[MySports] View=" + CurrentView, new object[0]);
		LoadFacade();
	}

	public override void OnAction(Action action)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)action.wID == 10)
		{
			switch (LevelName)
			{
			case "Sports":
				((GUIWindow)this).OnAction(action);
				break;
			case "Leagues":
				LevelName = "Sports";
				break;
			case "Teams":
				LevelName = "Leagues";
				break;
			case "Players":
				LevelName = "Teams";
				break;
			}
			GUIPropertyManager.SetProperty("#MySports.Level", LevelName);
			Log.Info("[MySports] Level=" + LevelName, new object[0]);
			LoadFacade();
		}
		else
		{
			((GUIWindow)this).OnAction(action);
		}
	}

	protected override void OnShowContextMenu()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		GUIListItem selectedListItem = Facade.SelectedListItem;
		bool flag = Convert.ToBoolean(selectedListItem.MusicTag);
		GUIDialogMenu val = (GUIDialogMenu)GUIWindowManager.GetWindow(2012);
		if (val != null)
		{
			((GUIDialogWindow)val).Reset();
			val.SetHeading("Menu");
			string text = (flag ? ("Remove from Favourite " + LevelName) : ("Add to Favourite " + LevelName));
			val.Add(text);
			val.Add("Clear Favourite " + LevelName);
			((GUIDialogWindow)val).DoModal(GUIWindowManager.ActiveWindow);
			switch (val.SelectedLabelText.Replace(LevelName, ""))
			{
			case "Add to Favourite ":
				Facade.SelectedListItem.MusicTag = true;
				db.AddFavourite(selectedListItem.TVTag as string, LevelName);
				Log.Info("[MySports] New favourite {0}={1}", new object[2]
				{
					LevelName,
					selectedListItem.TVTag as string
				});
				break;
			case "Remove from Favourite ":
				Facade.SelectedListItem.MusicTag = false;
				db.DeleteFavourite(selectedListItem.TVTag as string, LevelName);
				Log.Info("[MySports] Removed favourite {0}={1}", new object[2]
				{
					LevelName,
					selectedListItem.TVTag as string
				});
				break;
			case "Clear Favourite ":
				Facade.SelectedListItem.MusicTag = false;
				db.ClearFavourite(LevelName);
				Log.Info("[MySports] Cleared favourite {0}", new object[1] { LevelName });
				break;
			}
		}
	}

	public static string GetLocalImage(string RemoteImage)
	{
		string text = Path.Combine(Config.GetSubFolder((Dir)6, "Sports"), Utils.GetFileNameWithExtension(RemoteImage));
		if (!File.Exists(text))
		{
			WebClient webClient = new WebClient();
			try
			{
				webClient.DownloadFile("http://" + RemoteImage.Replace("http://", "").Replace("https://", ""), text);
			}
			catch (Exception ex)
			{
				Log.Error("[MySports] error downloading file" + RemoteImage, new object[0]);
				Log.Error(ex);
			}
		}
		return text;
	}

	public static void SetFanart(string file)
	{
		GUIPropertyManager.SetProperty("#MySports.Fanart", (!string.IsNullOrEmpty(file)) ? GetLocalImage(file) : "");
	}

	public static void SetFanart(string[] files, int count)
	{
		List<string> list = new List<string>();
		int num = 0;
		foreach (string text in files)
		{
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text);
				num++;
			}
		}
		Random random = new Random();
		SetFanart(list[random.Next(0, num - 1)]);
	}
}
public class SportsDashboard : GUIWindow
{
	public override int GetID => 87351;

	public override string GetModuleName()
	{
		return "MySports Dashboard";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.SportsDashboard.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	protected override void OnPageLoad()
	{
		((GUIWindow)this).OnPageLoad();
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	public override void OnAction(Action action)
	{
		((GUIWindow)this).OnAction(action);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	protected override void OnShowContextMenu()
	{
		((GUIWindow)this).OnShowContextMenu();
	}
}
public class SportsDatabase
{
	private SQLiteClient _sqlClient = new SQLiteClient(Config.GetFile((Dir)4, "MySports.db3"));

	public static List<SportsDBAPI.Event> AllEvents = new List<SportsDBAPI.Event>();

	public static Dictionary<string, string> Settings = new Dictionary<string, string>();

	public void InitDB()
	{
		try
		{
			DatabaseUtility.SetPragmas(_sqlClient);
		}
		catch (Exception ex)
		{
			Log.Error("[MySports] Sql Setting pragmas error", new object[0]);
			Log.Error(ex);
		}
		string sql = "CREATE TABLE IF NOT EXISTS FavouriteSports (ID CHAR(256), Added BIGINT);";
		Execute(sql);
		string sql2 = "CREATE TABLE IF NOT EXISTS FavouriteLeagues (ID CHAR(256), Added BIGINT);";
		Execute(sql2);
		string sql3 = "CREATE TABLE IF NOT EXISTS FavouriteTeams (ID CHAR(256), Added BIGINT);";
		Execute(sql3);
		string sql4 = "CREATE TABLE IF NOT EXISTS FavouritePlayers (ID CHAR(256), Added BIGINT);";
		Execute(sql4);
		string sql5 = "CREATE TABLE IF NOT EXISTS ImportFolders (Path CHAR(256), Added BIGINT);";
		Execute(sql5);
		string sql6 = "CREATE TABLE IF NOT EXISTS Settings (Key CHAR(256), Value CHAR(256));";
		Execute(sql6);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CREATE TABLE IF NOT EXISTS LocalEvents (");
		PropertyInfo[] properties = typeof(SportsDBAPI.Event).GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			stringBuilder.Append(propertyInfo.Name + " CHAR(256), ");
		}
		string text = stringBuilder.Append(");").ToString().Replace(", )", ")");
		Execute(DatabaseUtility.RemoveInvalidChars(text));
		string sql7 = "CREATE TABLE IF NOT EXISTS EventFiles (idEvent CHAR(256), FileName CHAR(256), Path CHAR(256), Added BIGINT, Skipped CHAR(256), Watched CHAR(256));";
		Execute(sql7);
		if (!DatabaseUtility.TableColumnExists(_sqlClient, "EventFiles", "Path"))
		{
			string sql8 = "ALTER TABLE EventFiles ADD COLUMN Path CHAR(256);";
			Execute(sql8);
		}
	}

	public void CloseDB()
	{
		_sqlClient.Close();
	}

	private SQLiteResultSet Execute(string sql)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		SQLiteResultSet val;
		try
		{
			val = _sqlClient.Execute(sql);
			Log.Debug("[MySports] Executing SQL={0}, RowsCount={1}", new object[2]
			{
				sql,
				val.Rows.Count
			});
		}
		catch (Exception ex)
		{
			Log.Error("[MySports] Sql execution error, Sql={0};", new object[1] { sql });
			Log.Error(ex);
			val = new SQLiteResultSet();
		}
		return val;
	}

	public Dictionary<string, string> LoadSettings()
	{
		Settings.Clear();
		if (DatabaseUtility.TableExists(_sqlClient, "Settings"))
		{
			string sql = "SELECT * FROM Settings;";
			SQLiteResultSet val = Execute(sql);
			foreach (Row row in val.Rows)
			{
				string key = row.fields[(int)val.ColumnIndices["Key"]];
				string value = row.fields[(int)val.ColumnIndices["Value"]];
				Settings.Add(key, value);
			}
		}
		return Settings;
	}

	public void SaveSettings()
	{
		if (!DatabaseUtility.TableExists(_sqlClient, "Settings"))
		{
			return;
		}
		string sql = "DELETE FROM Settings;";
		Execute(sql);
		foreach (KeyValuePair<string, string> setting in Settings)
		{
			string sql2 = $"INSERT INTO Settings(Key, Value) VALUES (\"{setting.Key}\", \"{setting.Value}\");";
			Execute(sql2);
		}
	}

	public void AddFavourite(string id, string item)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "Favourite" + item))
		{
			string sql = $"INSERT INTO Favourite{item} VALUES (\"{id}\", {DateTime.Now.Ticks});";
			Execute(sql);
		}
	}

	public void ClearFavourite(string item)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "Favourite" + item))
		{
			string sql = $"DELETE FROM Favourite{item};";
			Execute(sql);
		}
	}

	public List<string> GetAllFavourites(string item)
	{
		List<string> list = new List<string>();
		if (DatabaseUtility.TableExists(_sqlClient, "Favourite" + item))
		{
			string sql = $"SELECT * FROM Favourite{item};";
			SQLiteResultSet val = Execute(sql);
			foreach (Row row in val.Rows)
			{
				string item2 = row.fields[(int)val.ColumnIndices["ID"]];
				list.Add(item2);
			}
		}
		return list;
	}

	public void DeleteFavourite(string id, string item)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "Favourite" + item))
		{
			string sql = $"DELETE FROM Favourite{item} Where ID =(\"{id}\");";
			Execute(sql);
		}
	}

	public void AddEvent(SportsDBAPI.Event ev)
	{
		if (ev != null && !(from e in GetAllEvents()
			select e.idEvent).ToList().Exists((string f) => f == ev.idEvent))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("INSERT INTO LocalEvents VALUES (");
			stringBuilder.Append("\"" + ev.idEvent + "\", ");
			stringBuilder.Append("\"" + ev.idSoccerXML + "\", ");
			stringBuilder.Append("\"" + ev.strEvent + "\", ");
			stringBuilder.Append("\"" + ev.strFilename + "\", ");
			stringBuilder.Append("\"" + ev.strSport + "\", ");
			stringBuilder.Append("\"" + ev.idLeague + "\", ");
			stringBuilder.Append("\"" + ev.strLeague + "\", ");
			stringBuilder.Append("\"" + ev.strSeason + "\", ");
			stringBuilder.Append("\"" + ((ev.strDescriptionEN != null) ? ev.strDescriptionEN.Replace("\"", "") : "") + "\", ");
			stringBuilder.Append("\"" + ev.strHomeTeam + "\", ");
			stringBuilder.Append("\"" + ev.strAwayTeam + "\", ");
			stringBuilder.Append("\"" + ev.intHomeScore + "\", ");
			stringBuilder.Append("\"" + ev.intRound + "\", ");
			stringBuilder.Append("\"" + ev.intAwayScore + "\", ");
			stringBuilder.Append("\"" + ev.intSpectators + "\", ");
			stringBuilder.Append("\"" + ev.strHomeGoalDetails + "\", ");
			stringBuilder.Append("\"" + ev.strHomeRedCards + "\", ");
			stringBuilder.Append("\"" + ev.strHomeYellowCards + "\", ");
			stringBuilder.Append("\"" + ev.strHomeLineupGoalkeeper + "\", ");
			stringBuilder.Append("\"" + ev.strHomeLineupDefense + "\", ");
			stringBuilder.Append("\"" + ev.strHomeLineupMidfield + "\", ");
			stringBuilder.Append("\"" + ev.strHomeLineupForward + "\", ");
			stringBuilder.Append("\"" + ev.strHomeLineupSubstitutes + "\", ");
			stringBuilder.Append("\"" + ev.strHomeFormation + "\", ");
			stringBuilder.Append("\"" + ev.strAwayRedCards + "\", ");
			stringBuilder.Append("\"" + ev.strAwayYellowCards + "\", ");
			stringBuilder.Append("\"" + ev.strAwayGoalDetails + "\", ");
			stringBuilder.Append("\"" + ev.strAwayLineupGoalkeeper + "\", ");
			stringBuilder.Append("\"" + ev.strAwayLineupDefense + "\", ");
			stringBuilder.Append("\"" + ev.strAwayLineupMidfield + "\", ");
			stringBuilder.Append("\"" + ev.strAwayLineupForward + "\", ");
			stringBuilder.Append("\"" + ev.strAwayLineupSubstitutes + "\", ");
			stringBuilder.Append("\"" + ev.strAwayFormation + "\", ");
			stringBuilder.Append("\"" + ev.intHomeShots + "\", ");
			stringBuilder.Append("\"" + ev.intAwayShots + "\", ");
			stringBuilder.Append("\"" + ev.dateEvent + "\", ");
			stringBuilder.Append("\"" + ev.strDate + "\", ");
			stringBuilder.Append("\"" + ev.strTime + "\", ");
			stringBuilder.Append("\"" + ev.strTVStation + "\", ");
			stringBuilder.Append("\"" + ev.idHomeTeam + "\", ");
			stringBuilder.Append("\"" + ev.idAwayTeam + "\", ");
			stringBuilder.Append("\"" + ev.strResult + "\", ");
			stringBuilder.Append("\"" + ev.strCircuit + "\", ");
			stringBuilder.Append("\"" + ev.strCountry + "\", ");
			stringBuilder.Append("\"" + ev.strCity + "\", ");
			stringBuilder.Append("\"" + ev.strPoster + "\", ");
			stringBuilder.Append("\"" + ev.strFanart + "\", ");
			stringBuilder.Append("\"" + ev.strThumb + "\", ");
			stringBuilder.Append("\"" + ev.strBanner + "\", ");
			stringBuilder.Append("\"" + ev.strMap + "\", ");
			stringBuilder.Append("\"" + ev.strLocked + "\");");
			Execute(stringBuilder.ToString());
		}
	}

	public void RemoveEvent(SportsDBAPI.Event ev)
	{
		string sql = "DELETE FROM LocalEvents WHERE idEvent=" + ev.idEvent + ";";
		Execute(sql);
	}

	public void ClearEvents()
	{
		string sql = "DELETE FROM LocalEvents;";
		Execute(sql);
	}

	public List<SportsDBAPI.Event> GetAllEvents()
	{
		AllEvents.Clear();
		if (DatabaseUtility.TableExists(_sqlClient, "LocalEvents"))
		{
			string sql = "SELECT * FROM LocalEvents;";
			SQLiteResultSet val = Execute(sql);
			foreach (Row row in val.Rows)
			{
				SportsDBAPI.Event @event = new SportsDBAPI.Event();
				PropertyInfo[] properties = typeof(SportsDBAPI.Event).GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					@event.GetType().GetProperty(propertyInfo.Name).SetValue(@event, row.fields[(int)val.ColumnIndices[propertyInfo.Name]], null);
				}
				AllEvents.Add(@event);
			}
		}
		return AllEvents;
	}

	public void CacheEvents()
	{
		foreach (SportsDBAPI.Event allEvent in AllEvents)
		{
			AddEvent(allEvent);
		}
	}

	public List<EventFile> GetAllFiles()
	{
		List<EventFile> list = new List<EventFile>();
		if (DatabaseUtility.TableExists(_sqlClient, "EventFiles"))
		{
			string sql = "SELECT * FROM EventFiles;";
			SQLiteResultSet val = Execute(sql);
			foreach (Row row in val.Rows)
			{
				EventFile eventFile = new EventFile();
				eventFile.idEvent = row.fields[(int)val.ColumnIndices["idEvent"]];
				eventFile.FileName = row.fields[(int)val.ColumnIndices["FileName"]];
				eventFile.Path = row.fields[(int)val.ColumnIndices["Path"]];
				eventFile.Added = Convert.ToInt64(row.fields[(int)val.ColumnIndices["Added"]]);
				eventFile.Skipped = Convert.ToBoolean(Convert.ToInt32(row.fields[(int)val.ColumnIndices["Skipped"]]));
				eventFile.Watched = Convert.ToBoolean(Convert.ToInt32(row.fields[(int)val.ColumnIndices["Watched"]]));
				list.Add(eventFile);
			}
		}
		return list;
	}

	public void UpdateFile(EventFile file)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "EventFiles"))
		{
			string sql = $"UPDATE EventFiles SET idEvent=\"{file.idEvent}\" WHERE FileName=\"{file.FileName}\"";
			Execute(sql);
		}
	}

	public void AddFile(EventFile file)
	{
		if ((from f in GetAllFiles()
			select f.FileName).ToList().Exists((string e) => e == file.FileName))
		{
			UpdateFile(file);
		}
		else if (DatabaseUtility.TableExists(_sqlClient, "EventFiles"))
		{
			string sql = $"INSERT INTO EventFiles(idEvent, FileName, Path, Added, Skipped, Watched)  VALUES (\"{file.idEvent}\", \"{file.FileName}\", \"{file.Path}\",{file.Added}, {Convert.ToInt32(file.Skipped)}, {Convert.ToInt32(file.Watched)});";
			Execute(sql);
		}
	}

	public void ChangedWatched(EventFile file, bool watched)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "EventFiles"))
		{
			string sql = $"UPDATE EventFiles SET Watched={Convert.ToInt32(file.Watched)} WHERE FileName=\"{file.FileName}\";";
			Execute(sql);
		}
	}

	public void AddSkippedFile(EventFile file)
	{
	}

	public void ChangedSkipped(EventFile file, bool skipped)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "EventFiles"))
		{
			string sql = $"UPDATE EventFiles SET Skipped={Convert.ToInt32(file.Skipped)} WHERE FileName=\"{file.FileName}\";";
			Execute(sql);
		}
	}

	public SportsDBAPI.Event GetEventById(string eventId)
	{
		SportsDBAPI.Event @event = new SportsDBAPI.Event();
		if (DatabaseUtility.TableExists(_sqlClient, "LocalEvents"))
		{
			string sql = string.Format("SELECT * FROM LocalEvents WHERE idEvent=" + eventId + ";");
			SQLiteResultSet val = Execute(sql);
			Row val2 = val.Rows.FirstOrDefault();
			if (val2 != null)
			{
				PropertyInfo[] properties = typeof(SportsDBAPI.Event).GetProperties();
				foreach (PropertyInfo propertyInfo in properties)
				{
					@event.GetType().GetProperty(propertyInfo.Name).SetValue(@event, val2.fields[(int)val.ColumnIndices[propertyInfo.Name]], null);
				}
			}
		}
		return @event;
	}

	internal void RemoveFile(EventFile file)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "EventFiles"))
		{
			string sql = $"DELETE FROM EventFiles WHERE FileName=\"{file.FileName}\";";
			Execute(sql);
		}
	}

	public List<string> GetFolders()
	{
		List<string> list = new List<string>();
		if (DatabaseUtility.TableExists(_sqlClient, "ImportFolders"))
		{
			string sql = "SELECT * FROM ImportFolders;";
			SQLiteResultSet val = Execute(sql);
			foreach (Row row in val.Rows)
			{
				list.Add(row.fields[(int)val.ColumnIndices["Path"]]);
			}
		}
		return list;
	}

	internal void RemoveFolder(string selectedfolder)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "ImportFolders"))
		{
			string sql = $"DELETE FROM ImportFolders WHERE Path=\"{selectedfolder}\";";
			Execute(sql);
		}
	}

	internal void AddFolder(string selectedfolder)
	{
		if (DatabaseUtility.TableExists(_sqlClient, "ImportFolders"))
		{
			string sql = $"INSERT INTO ImportFolders VALUES (\"{selectedfolder}\", {DateTime.Now.ToFileTimeUtc()});";
			Execute(sql);
		}
	}
}
public enum Status
{
	Error,
	Processing,
	NeedApprove,
	Approved
}
public class SportsDBAPI
{
	public class SportResponse
	{
		public List<Sport> sports { get; set; }
	}

	public class Sport
	{
		public string idSport { get; set; }

		public string strSport { get; set; }

		public string strSportThumb { get; set; }

		public string strSportDescription { get; set; }
	}

	public class LiveScore
	{
		public LiveScoreBasic teams { get; set; }
	}

	public class LiveScoreBasic
	{
		public List<LiveScoreItem> Match { get; set; }
	}

	public class TeamsResponse
	{
		public List<Team> teams { get; set; }
	}

	public class PlayersResponse
	{
		public List<Player> player { get; set; }
	}

	public class EventResponse
	{
		public List<Event> @event { get; set; }
	}

	public class LeagueResponse
	{
		public List<League> countrys { get; set; }
	}

	public class SeasonResponse
	{
		public List<Season> seasons { get; set; }
	}

	public class LeagueLookup
	{
		public List<League> leagues { get; set; }
	}

	public class PlayerLookup
	{
		public List<Player> players { get; set; }
	}

	public class EventLookup
	{
		public List<Event> events { get; set; }
	}

	public class ResultsLookup
	{
		public List<Event> results { get; set; }
	}

	public class Table
	{
		public List<TableItem> table { get; set; }
	}

	public class Season
	{
		public string strSeason { get; set; }
	}

	public class League
	{
		public string idLeague { get; set; }

		public string idSoccerXML { get; set; }

		public string strSport { get; set; }

		public string strLeague { get; set; }

		public string strLeagueAlternate { get; set; }

		public string intFormedYear { get; set; }

		public string dateFirstEvent { get; set; }

		public string strGender { get; set; }

		public string strCountry { get; set; }

		public string strWebsite { get; set; }

		public string strFacebook { get; set; }

		public string strTwitter { get; set; }

		public string strYoutube { get; set; }

		public string strRSS { get; set; }

		public string strDescriptionEN { get; set; }

		public string strDescriptionDE { get; set; }

		public string strDescriptionFR { get; set; }

		public string strDescriptionIT { get; set; }

		public string strDescriptionCN { get; set; }

		public string strDescriptionJP { get; set; }

		public string strDescriptionRU { get; set; }

		public string strDescriptionES { get; set; }

		public string strDescriptionPT { get; set; }

		public string strDescriptionSE { get; set; }

		public string strDescriptionNL { get; set; }

		public string strDescriptionHU { get; set; }

		public string strDescriptionNO { get; set; }

		public string strDescriptionPL { get; set; }

		public string strFanart1 { get; set; }

		public string strFanart2 { get; set; }

		public string strFanart3 { get; set; }

		public string strFanart4 { get; set; }

		public string strBanner { get; set; }

		public string strBadge { get; set; }

		public string strLogo { get; set; }

		public string strPoster { get; set; }

		public string strTrophy { get; set; }

		public string strNaming { get; set; }

		public string strLocked { get; set; }
	}

	public class Team
	{
		public string idTeam { get; set; }

		public string idSoccerXML { get; set; }

		public string intLoved { get; set; }

		public string strTeam { get; set; }

		public string strTeamShort { get; set; }

		public string strAlternate { get; set; }

		public string intFormedYear { get; set; }

		public string strSport { get; set; }

		public string strLeague { get; set; }

		public string idLeague { get; set; }

		public string strDivision { get; set; }

		public string strManager { get; set; }

		public string strStadium { get; set; }

		public string strKeywords { get; set; }

		public string strRSS { get; set; }

		public string strStadiumThumb { get; set; }

		public string strStadiumDescription { get; set; }

		public string strStadiumLocation { get; set; }

		public string intStadiumCapacity { get; set; }

		public string strWebsite { get; set; }

		public string strFacebook { get; set; }

		public string strTwitter { get; set; }

		public string strInstagram { get; set; }

		public string strDescriptionEN { get; set; }

		public string strDescriptionDE { get; set; }

		public string strDescriptionFR { get; set; }

		public string strDescriptionCN { get; set; }

		public string strDescriptionIT { get; set; }

		public string strDescriptionJP { get; set; }

		public string strDescriptionRU { get; set; }

		public string strDescriptionES { get; set; }

		public string strDescriptionPT { get; set; }

		public string strDescriptionSE { get; set; }

		public string strDescriptionNL { get; set; }

		public string strDescriptionHU { get; set; }

		public string strDescriptionNO { get; set; }

		public string strDescriptionIL { get; set; }

		public string strDescriptionPL { get; set; }

		public string strGender { get; set; }

		public string strCountry { get; set; }

		public string strTeamBadge { get; set; }

		public string strTeamJersey { get; set; }

		public string strTeamLogo { get; set; }

		public string strTeamFanart1 { get; set; }

		public string strTeamFanart2 { get; set; }

		public string strTeamFanart3 { get; set; }

		public string strTeamFanart4 { get; set; }

		public string strTeamBanner { get; set; }

		public string strYoutube { get; set; }

		public string strLocked { get; set; }
	}

	public class Player
	{
		public string idPlayer { get; set; }

		public string idTeam { get; set; }

		public string idSoccerXML { get; set; }

		public string idPlayerManager { get; set; }

		public string strNationality { get; set; }

		public string strPlayer { get; set; }

		public string strTeam { get; set; }

		public string strSport { get; set; }

		public string intSoccerXMLTeamID { get; set; }

		public string dateBorn { get; set; }

		public string dateSigned { get; set; }

		public string strSigning { get; set; }

		public string strWage { get; set; }

		public string strBirthLocation { get; set; }

		public string strDescriptionEN { get; set; }

		public string strDescriptionDE { get; set; }

		public string strDescriptionFR { get; set; }

		public string strDescriptionCN { get; set; }

		public string strDescriptionIT { get; set; }

		public string strDescriptionJP { get; set; }

		public string strDescriptionRU { get; set; }

		public string strDescriptionES { get; set; }

		public string strDescriptionPT { get; set; }

		public string strDescriptionSE { get; set; }

		public string strDescriptionNL { get; set; }

		public string strDescriptionHU { get; set; }

		public string strDescriptionNO { get; set; }

		public string strDescriptionIL { get; set; }

		public string strDescriptionPL { get; set; }

		public string strGender { get; set; }

		public string strPosition { get; set; }

		public string strCollege { get; set; }

		public string strFacebook { get; set; }

		public string strWebsite { get; set; }

		public string strTwitter { get; set; }

		public string strInstagram { get; set; }

		public string strYoutube { get; set; }

		public string strHeight { get; set; }

		public string strWeight { get; set; }

		public string intLoved { get; set; }

		public string strThumb { get; set; }

		public string strCutout { get; set; }

		public string strFanart1 { get; set; }

		public string strFanart2 { get; set; }

		public string strFanart3 { get; set; }

		public string strFanart4 { get; set; }

		public string strLocked { get; set; }
	}

	public class Event
	{
		public string idEvent { get; set; }

		public string idSoccerXML { get; set; }

		public string strEvent { get; set; }

		public string strFilename { get; set; }

		public string strSport { get; set; }

		public string idLeague { get; set; }

		public string strLeague { get; set; }

		public string strSeason { get; set; }

		public string strDescriptionEN { get; set; }

		public string strHomeTeam { get; set; }

		public string strAwayTeam { get; set; }

		public string intHomeScore { get; set; }

		public string intRound { get; set; }

		public string intAwayScore { get; set; }

		public string intSpectators { get; set; }

		public string strHomeGoalDetails { get; set; }

		public string strHomeRedCards { get; set; }

		public string strHomeYellowCards { get; set; }

		public string strHomeLineupGoalkeeper { get; set; }

		public string strHomeLineupDefense { get; set; }

		public string strHomeLineupMidfield { get; set; }

		public string strHomeLineupForward { get; set; }

		public string strHomeLineupSubstitutes { get; set; }

		public string strHomeFormation { get; set; }

		public string strAwayRedCards { get; set; }

		public string strAwayYellowCards { get; set; }

		public string strAwayGoalDetails { get; set; }

		public string strAwayLineupGoalkeeper { get; set; }

		public string strAwayLineupDefense { get; set; }

		public string strAwayLineupMidfield { get; set; }

		public string strAwayLineupForward { get; set; }

		public string strAwayLineupSubstitutes { get; set; }

		public string strAwayFormation { get; set; }

		public string intHomeShots { get; set; }

		public string intAwayShots { get; set; }

		public string dateEvent { get; set; }

		public string strDate { get; set; }

		public string strTime { get; set; }

		public string strTVStation { get; set; }

		public string idHomeTeam { get; set; }

		public string idAwayTeam { get; set; }

		public string strResult { get; set; }

		public string strCircuit { get; set; }

		public string strCountry { get; set; }

		public string strCity { get; set; }

		public string strPoster { get; set; }

		public string strFanart { get; set; }

		public string strThumb { get; set; }

		public string strBanner { get; set; }

		public string strMap { get; set; }

		public string strLocked { get; set; }
	}

	public class TableItem
	{
		public string name { get; set; }

		public string teamid { get; set; }

		public int played { get; set; }

		public int goalsfor { get; set; }

		public int goalsagainst { get; set; }

		public int goalsdifference { get; set; }

		public int win { get; set; }

		public int draw { get; set; }

		public int loss { get; set; }

		public int total { get; set; }
	}

	public class LiveScoreItem
	{
		public string Date { get; set; }

		public string League { get; set; }

		public string Round { get; set; }

		public object Spectators { get; set; }

		public string HomeTeam { get; set; }

		public object HomeTeam_Id { get; set; }

		public string AwayTeam { get; set; }

		public object AwayTeam_Id { get; set; }

		public string Time { get; set; }

		public object HomeGoals { get; set; }

		public object AwayGoals { get; set; }

		public object HomeGoalDetails { get; set; }

		public object AwayGoalDetails { get; set; }

		public object HomeLineupGoalkeeper { get; set; }

		public object AwayLineupGoalkeeper { get; set; }

		public object HomeLineupDefense { get; set; }

		public object AwayLineupDefense { get; set; }

		public object HomeLineupMidfield { get; set; }

		public object AwayLineupMidfield { get; set; }

		public object HomeLineupForward { get; set; }

		public object AwayLineupForward { get; set; }

		public object HomeLineupSubstitutes { get; set; }

		public object AwayLineupSubstitutes { get; set; }

		public object HomeLineupCoach { get; set; }

		public object AwayLineupCoach { get; set; }

		public object HomeSubDetails { get; set; }

		public object AwaySubDetails { get; set; }

		public object HomeTeamFormation { get; set; }

		public object AwayTeamFormation { get; set; }

		public object Location { get; set; }

		public object Stadium { get; set; }

		public object HomeTeamYellowCardDetails { get; set; }

		public object AwayTeamYellowCardDetails { get; set; }

		public object HomeTeamRedCardDetails { get; set; }

		public object AwayTeamRedCardDetails { get; set; }
	}

	public const string ApiUrl = "http://www.thesportsdb.com/api/v1/json/6975629326195/";

	private JavaScriptSerializer js = new JavaScriptSerializer();

	private List<Sport> allSports = new List<Sport>();

	private List<League> allLeagues = new List<League>();

	public string GetData(string url)
	{
		try
		{
			WebClient webClient = new WebClient();
			webClient.Encoding = Encoding.UTF8;
			string text = webClient.DownloadString("http://www.thesportsdb.com/api/v1/json/6975629326195/" + url);
			if (text.Length < 20 || text.IndexOf("<") > 0)
			{
				Log.Debug("[MySports] {0} result is : {1}", new object[2] { url, text });
			}
			return text;
		}
		catch (Exception ex)
		{
			Log.Error("[MySports] {0} Error downloading from url=", new object[1] { url });
			Log.Error(ex);
			return string.Empty;
		}
	}

	public List<Sport> AllSports()
	{
		if (allSports.Count == 0)
		{
			string data = GetData("all_sports.php");
			Log.Debug("[MySports] all_sports.php", new object[0]);
			if (string.IsNullOrEmpty(data))
			{
				return new List<Sport>();
			}
			allSports = js.Deserialize<SportResponse>(data).sports;
		}
		return allSports;
	}

	public List<League> AllLeagues()
	{
		if (allLeagues.Count == 0)
		{
			string data = GetData("all_leagues.php");
			Log.Debug("[MySports] all_leagues.php", new object[0]);
			if (string.IsNullOrEmpty(data))
			{
				return new List<League>();
			}
			allLeagues = js.Deserialize<LeagueLookup>(data).leagues;
		}
		return allLeagues;
	}

	public List<Team> SearchTeamsByName(string team)
	{
		string data = GetData("searchteams.php?t=" + team);
		Log.Debug("[MySports] searchteams.php?t={0}", new object[1] { team });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Team>();
		}
		return js.Deserialize<TeamsResponse>(data).teams;
	}

	public List<Team> SearchTeamsByShortName(string team)
	{
		string data = GetData("searchteams.php?sname=" + team);
		Log.Debug("[MySports] searchteams.php?sname={0}", new object[1] { team });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Team>();
		}
		return js.Deserialize<TeamsResponse>(data).teams;
	}

	public List<Player> SearchPlayersByName(string player)
	{
		string data = GetData("searchplayers.php?p=" + Uri.EscapeUriString(player));
		Log.Debug("[MySports] searchplayers.php?p={0} ", new object[1] { player });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Player>();
		}
		return js.Deserialize<PlayersResponse>(data).player;
	}

	public List<Player> SearchPlayersByTeam(string team)
	{
		string data = GetData("searchplayers.php?t=" + team);
		Log.Debug("[MySports] searchplayers.php?t={0}", new object[1] { team });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Player>();
		}
		return js.Deserialize<PlayersResponse>(data).player;
	}

	public List<Player> SearchPlayersByTeamAndName(string team, string player)
	{
		string data = GetData("searchplayers.php?t=" + team + "&p=" + player);
		Log.Debug("[MySports] searchplayers.php?t={0}&p={1}", new object[2] { team, player });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Player>();
		}
		return js.Deserialize<PlayersResponse>(data).player;
	}

	public List<Event> SearchEventByName(string name)
	{
		string data = GetData("searchevents.php?e=" + name);
		Log.Debug("[MySports] searchevents.php?e={0)", new object[1] { name });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventResponse>(data).@event;
	}

	public List<Event> SearchEventByNameAndSeason(string name, string season)
	{
		string data = GetData("searchevents.php?e=" + name + "&s=" + season);
		Log.Debug("[MySports] searchevents.php?e={0}&s={1}", new object[2] { name, season });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventResponse>(data).@event;
	}

	public List<Event> SearchEventByFileName(string filename)
	{
		string data = GetData("searchfilename.php?e=" + filename);
		Log.Debug("[MySports] searchfilename.php?e={0}", new object[1] { filename });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventResponse>(data).@event;
	}

	public List<League> SearchAllLeaguesByCountry(string country)
	{
		string data = GetData("search_all_leagues.php?c=" + country);
		Log.Debug("[MySports] search_all_leagues.php?c={0}", new object[1] { country });
		if (string.IsNullOrEmpty(data))
		{
			return new List<League>();
		}
		return js.Deserialize<LeagueResponse>(data).countrys;
	}

	public List<League> SearchAllLeaguesByCountryAndSport(string country, string sport)
	{
		string data = GetData("search_all_leagues.php?c=" + country + "&s=" + sport);
		Log.Debug("[MySports] search_all_leagues.php?c={0}&s={1}", new object[2] { country, sport });
		if (string.IsNullOrEmpty(data))
		{
			return new List<League>();
		}
		return js.Deserialize<LeagueResponse>(data).countrys;
	}

	public List<League> SearchAllLeaguesBySport(string sport)
	{
		string data = GetData("search_all_leagues.php?s=" + sport);
		Log.Debug("[MySports] search_all_leagues.php?s={0}", new object[1] { sport });
		if (string.IsNullOrEmpty(data))
		{
			return new List<League>();
		}
		return js.Deserialize<LeagueResponse>(data).countrys;
	}

	public List<Team> SearchTeamsInLeague(string league)
	{
		string data = GetData("search_all_teams.php?l=" + league);
		Log.Debug("[MySports] search_all_teams.php?l={0}", new object[1] { league });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Team>();
		}
		return js.Deserialize<TeamsResponse>(data).teams;
	}

	public List<Team> SearchTeamsInSportByCountry(string sport, string country)
	{
		string data = GetData("search_all_teams.php?s=" + sport + "&c=" + country);
		Log.Debug("[MySports] search_all_teams.php?s={0}&c={1}", new object[2] { sport, country });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Team>();
		}
		return js.Deserialize<TeamsResponse>(data).teams;
	}

	public List<Season> SearchSeasonsInALeague(int leagueId)
	{
		string data = GetData("search_all_seasons.php?id=" + leagueId);
		Log.Debug("[MySports] search_all_seasons.php?id={0}", new object[1] { leagueId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Season>();
		}
		return js.Deserialize<SeasonResponse>(data).seasons;
	}

	public League LookupLeague(int leagueId)
	{
		string data = GetData("lookupleague.php?id=" + leagueId);
		Log.Debug("[MySports] lookupleague.php?id={0}", new object[1] { leagueId });
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		return js.Deserialize<LeagueLookup>(data).leagues[0];
	}

	public Team LookupTeam(int teamId)
	{
		string data = GetData("lookupteam.php?id=" + teamId);
		Log.Debug("[MySports] lookupteam.php?id={0}", new object[1] { teamId });
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		return js.Deserialize<TeamsResponse>(data).teams[0];
	}

	public Player LookupPlayer(int playerId)
	{
		string data = GetData("lookupplayer.php?id=" + playerId);
		Log.Debug("[MySports] lookupplayer.php?id={0}", new object[1] { playerId });
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		return js.Deserialize<PlayerLookup>(data).players[0];
	}

	public Event LookupEvent(int eventId)
	{
		string data = GetData("lookupevent.php?id=" + eventId);
		Log.Debug("[MySports] lookupevent.php?id={0}", new object[1] { eventId });
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		return js.Deserialize<EventLookup>(data).events[0];
	}

	public List<Team> LookupAllTeams(int leagueId)
	{
		string data = GetData("lookup_all_teams.php?id=" + leagueId);
		Log.Debug("[MySports] lookup_all_teams.php?id={0}", new object[1] { leagueId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Team>();
		}
		return js.Deserialize<TeamsResponse>(data).teams;
	}

	public List<Player> LookupAllPlayers(int teamId)
	{
		string data = GetData("lookup_all_players.php?id=" + teamId);
		Log.Debug("[MySports] lookup_all_players.php?id={0}", new object[1] { teamId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Player>();
		}
		return js.Deserialize<PlayersResponse>(data).player;
	}

	public List<TableItem> LookupTable(int leagueId, string season)
	{
		string data = GetData("lookuptable.php?l=" + leagueId + "&s=" + season);
		Log.Debug("[MySports] lookuptable.php?l={0}&s={1}", new object[2] { leagueId, season });
		if (string.IsNullOrEmpty(data))
		{
			return new List<TableItem>();
		}
		return js.Deserialize<Table>(data).table;
	}

	public List<Event> NextTeamEvents(int teamId)
	{
		string data = GetData("eventsnext.php?id=" + teamId);
		Log.Debug("[MySports] eventsnext.php?id={0}", new object[1] { teamId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<Event> NextLeagueEvents(int leagueId)
	{
		string data = GetData("eventsnextleague.php?id=" + leagueId);
		Log.Debug("[MySports] eventsnextleague.php?id={0}", new object[1] { leagueId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<Event> NextLeagueByRoundEvents(int leagueId, int round)
	{
		string data = GetData("eventsnextleague.php?id=" + leagueId + "&r=" + round);
		Log.Debug("[MySports] eventsnextleague.php?id={0}&r={1}", new object[2] { leagueId, round });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<Event> LastTeamEvents(int teamId)
	{
		string data = GetData("eventslast.php?id=" + teamId);
		Log.Debug("[MySports] eventslast.php?id={0}", new object[1] { teamId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<ResultsLookup>(data).results;
	}

	public List<Event> LastLeagueEvents(int leagueId)
	{
		string data = GetData("eventspastleague.php?id=" + leagueId);
		Log.Debug("[MySports] eventspastleague.php?id={0}", new object[1] { leagueId });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<Event> DayEvents(string strDate)
	{
		return DayEvents(strDate, "", "");
	}

	public List<Event> DayEvents(string strDate, string sportname, string leaguename)
	{
		string text = "d=" + strDate;
		text = ((!string.IsNullOrEmpty(sportname) && sportname.ToLower() != "all") ? (text + "&s=" + sportname) : text);
		text = ((!string.IsNullOrEmpty(leaguename) && leaguename.ToLower() != "all") ? (text + "&l=" + leaguename) : text);
		string data = GetData("eventsday.php?" + text);
		Log.Debug("[MySports] eventsday.php?{0}", new object[1] { text });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<Event> RoundEvents(int leagueId, int round, string season)
	{
		string data = GetData("eventsround.php?id=" + leagueId + "&r=" + round + "&s=" + season);
		Log.Debug("[MySports] eventsround.php?id={0}&r={1}&s={2}", new object[3] { leagueId, round, season });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<Event> SeasonEvents(int leagueId, string season)
	{
		string data = GetData("eventsseason.php?id=" + leagueId + "&s=" + season);
		Log.Debug("[MySports] eventsseason.php?id={0}&s={1}", new object[2] { leagueId, season });
		if (string.IsNullOrEmpty(data))
		{
			return new List<Event>();
		}
		return js.Deserialize<EventLookup>(data).events;
	}

	public List<LiveScoreItem> GetLiveScores()
	{
		string data = GetData("latestsoccer.php");
		Log.Debug("[MySports] latestsoccer.php", new object[0]);
		if (string.IsNullOrEmpty(data))
		{
			return new List<LiveScoreItem>();
		}
		return js.Deserialize<LiveScore>(data).teams.Match;
	}
}
public class TeamDetails : GUIWindow
{
	[SkinControl(41)]
	protected GUIImage Thumb;

	[SkinControl(42)]
	protected GUITextScrollUpControl Description;

	[SkinControl(40)]
	protected GUIListControl List;

	public static SportsDBAPI api = new SportsDBAPI();

	public SportsDBAPI.Team team = new SportsDBAPI.Team();

	public string TeamId = string.Empty;

	public string View = string.Empty;

	public override int GetID => 87355;

	public TeamDetails()
	{
	}

	public TeamDetails(string _teamId)
	{
		TeamId = _teamId;
	}

	public override string GetModuleName()
	{
		return "MySports Team Details";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.TeamDetails.xml");
	}

	protected override void OnPageLoad()
	{
		MySportsPlugin.LevelName = "TeamDetails";
		if (string.IsNullOrEmpty(View))
		{
			View = "Results";
		}
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.View", View);
		List.Clear();
		Description.Label = ((team.strDescriptionEN != null) ? team.strDescriptionEN : "Description unavailable");
		Thumb.FileName = (string.IsNullOrEmpty(team.strTeamBadge) ? "DefaultGenreBig.png" : MySportsPlugin.GetLocalImage(team.strTeamBadge));
		switch (View)
		{
		case "Results":
			LoadResults();
			break;
		case "Schedule":
			LoadSchedule();
			break;
		case "Table":
			if (team.strSport == "Soccer")
			{
				LoadTable();
				break;
			}
			View = "Results";
			LoadResults();
			break;
		}
		SetSkinProperties();
		((GUIWindow)this).OnPageLoad();
	}

	private void LoadSchedule()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Event> list = api.NextTeamEvents(Convert.ToInt32(TeamId));
		if (list != null)
		{
			foreach (SportsDBAPI.Event item in list)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.strEvent;
				val.Label2 = item.dateEvent;
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Data Available";
		List.Add(val2);
	}

	private void LoadResults()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Event> list = api.LastTeamEvents(Convert.ToInt32(TeamId));
		if (list != null)
		{
			foreach (SportsDBAPI.Event item in list)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.strEvent;
				if (!string.IsNullOrEmpty(item.intHomeScore))
				{
					val.Label2 = $"{item.intHomeScore}-{item.intAwayScore}";
				}
				else
				{
					val.Label2 = item.dateEvent;
				}
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Data Available";
		List.Add(val2);
	}

	private void LoadTable()
	{
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		List.Clear();
		List<SportsDBAPI.Season> list = api.SearchSeasonsInALeague(Convert.ToInt32(team.idLeague));
		string empty = string.Empty;
		if (list == null || list.Count == 0)
		{
			return;
		}
		empty = list.OrderByDescending((SportsDBAPI.Season s) => Convert.ToInt32(s.strSeason)).FirstOrDefault().strSeason;
		if (team.strSport != "Soccer")
		{
			return;
		}
		List<SportsDBAPI.TableItem> list2 = api.LookupTable(Convert.ToInt32(team.idLeague), empty);
		if (list2 != null)
		{
			foreach (SportsDBAPI.TableItem item in list2)
			{
				GUIListItem val = new GUIListItem();
				val.Label = item.name;
				val.Label2 = item.played.ToString().PadLeft(6, ' ') + item.win.ToString().PadLeft(6, ' ') + item.draw.ToString().PadLeft(6, ' ') + item.loss.ToString().PadLeft(6, ' ') + item.goalsfor.ToString().PadLeft(6, ' ') + item.goalsagainst.ToString().PadLeft(6, ' ') + item.goalsdifference.ToString().PadLeft(6, ' ') + item.total.ToString().PadLeft(6, ' ');
				val.AlbumInfoTag = item;
				List.Add(val);
			}
			return;
		}
		GUIListItem val2 = new GUIListItem();
		val2.Label = "No Table Available";
		List.Add(val2);
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		ClearSkinProperties();
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	public override void OnAction(Action action)
	{
		((GUIWindow)this).OnAction(action);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Invalid comparison between Unknown and I4
		switch (controlId)
		{
		case 43:
			View = "Results";
			LoadResults();
			GUIPropertyManager.SetProperty("#MySports.TeamDetails.View", View);
			break;
		case 44:
			View = "Schedule";
			LoadSchedule();
			GUIPropertyManager.SetProperty("#MySports.TeamDetails.View", View);
			break;
		case 45:
			View = "Table";
			LoadTable();
			GUIPropertyManager.SetProperty("#MySports.TeamDetails.View", View);
			break;
		case 36:
			View = "Table";
			LoadTable();
			GUIPropertyManager.SetProperty("#MySports.TeamDetails.View", View);
			break;
		}
		if (controlId == 40 && (int)actionType == 7)
		{
			switch (View)
			{
			case "Results":
			case "Schedule":
				if (List.SelectedListItem.AlbumInfoTag is SportsDBAPI.Event ev)
				{
					MySportsPlugin.LevelName = "EventDetails";
					int num = EventDetails.ChooseWindow(ev);
					GUIWindowManager.ActivateWindow(num);
				}
				break;
			case "Table":
			{
				SportsDBAPI.TableItem tableItem = List.SelectedListItem.AlbumInfoTag as SportsDBAPI.TableItem;
				SportsDBAPI.Team team = api.LookupTeam(Convert.ToInt32(tableItem.teamid));
				if (team != null)
				{
					TeamDetails teamDetails = (TeamDetails)(object)GUIWindowManager.GetWindow(87355);
					teamDetails.team = team;
					teamDetails.TeamId = team.idTeam;
					GUIWindowManager.ActivateWindow(87355);
				}
				break;
			}
			case "Players":
			{
				SportsDBAPI.Player player = List.SelectedListItem.AlbumInfoTag as SportsDBAPI.Player;
				MySportsPlugin.LevelName = "PlayerDetails";
				PlayerDetails playerDetails = (PlayerDetails)(object)GUIWindowManager.GetWindow(87353);
				playerDetails.Id = player.idPlayer;
				playerDetails.player = player;
				GUIWindowManager.ActivateWindow(87353);
				break;
			}
			}
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	protected override void OnPreviousWindow()
	{
		switch (MySportsPlugin.CurrentView)
		{
		}
		((GUIWindow)this).OnPreviousWindow();
	}

	protected override void OnShowContextMenu()
	{
		((GUIWindow)this).OnShowContextMenu();
	}

	private void SetSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Name", team.strTeam);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Formed", team.intFormedYear);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Country", team.strCountry);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Gender", team.strGender);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Website", team.strWebsite);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Manager", team.strManager);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Sport", team.strSport);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.League", team.strLeague);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.stadiumCapacity", team.intStadiumCapacity);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.AlternateTitles", team.strAlternate);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Division", team.strDivision);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Facebook", team.strFacebook);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Instagram", team.strInstagram);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Keywords", team.strKeywords);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Stadium", team.strStadium);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.StadiumDescription", team.strStadiumDescription);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.StadiumLocation", team.strStadiumLocation);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Twitter", team.strTwitter);
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Youtube", team.strYoutube);
	}

	private void ClearSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Name", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Formed", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Country", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Gender", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Website", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Manager", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Sport", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.League", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.stadiumCapacity", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.AlternateTitles", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Division", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Facebook", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Instagram", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Keywords", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Stadium", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.StadiumDescription", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.StadiumLocation", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Twitter", "");
		GUIPropertyManager.SetProperty("#MySports.TeamDetails.Youtube", "");
	}
}
public class EventDetailsMulti : EventDetails
{
	[SkinControl(81)]
	protected GUIImage EventMap;

	[SkinControl(82)]
	protected GUIImage EventThumb;

	[SkinControl(83)]
	protected GUITextScrollUpControl EventDescription;

	[SkinControl(84)]
	protected GUIListControl EventResults;

	[SkinControl(85)]
	protected GUIButtonControl EnableResults;

	[SkinControl(86)]
	protected GUIButtonControl EnableMap;

	public new string EventId = string.Empty;

	public new static SportsDBAPI api = new SportsDBAPI();

	public new string PrettySeason => ConvertSeason(Event.strSeason);

	public new SportsDBAPI.Event Event => EventDetails.Event;

	public override int GetID => 87360;

	public EventDetailsMulti()
	{
	}

	public EventDetailsMulti(string _eventId)
	{
		EventId = _eventId;
	}

	public override string GetModuleName()
	{
		return "MySports Event Details";
	}

	public override bool Init()
	{
		return ((GUIWindow)this).Load(GUIGraphicsContext.Skin + "\\MySports.EventDetails.Multi.xml");
	}

	public override void DeInit()
	{
		((GUIWindow)this).DeInit();
	}

	protected override void OnPageLoad()
	{
		ClearSkinProperties();
		SportsDBAPI sportsDBAPI = new SportsDBAPI();
		if (!string.IsNullOrEmpty(Event.strDescriptionEN))
		{
			EventDescription.Label = Event.strDescriptionEN;
		}
		if (!string.IsNullOrEmpty(Event.strThumb))
		{
			EventThumb.FileName = MySportsPlugin.GetLocalImage(Event.strThumb);
		}
		else
		{
			string strSportThumb = sportsDBAPI.AllSports().FirstOrDefault((SportsDBAPI.Sport s) => s.strSport == Event.strSport).strSportThumb;
			EventThumb.FileName = ((!string.IsNullOrEmpty(strSportThumb)) ? MySportsPlugin.GetLocalImage(strSportThumb) : "");
		}
		switch (EventDetails.CurrentType)
		{
		case EventType.Racing:
			if (!string.IsNullOrEmpty(Event.strMap))
			{
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Map", MySportsPlugin.GetLocalImage(Event.strMap));
			}
			if (!string.IsNullOrEmpty(Event.strResult))
			{
				LoadResults(Event.strResult);
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Result", Event.strResult);
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Map", "");
			}
			break;
		}
		if (!string.IsNullOrEmpty(Event.strFanart))
		{
			MySportsPlugin.SetFanart(Event.strFanart);
		}
		SetSkinProperties();
		((GUIWindow)this).OnPageLoad();
	}

	private void LoadResults(string raw)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		EventResults.Clear();
		List<SportsDBAPI.Team> list = api.LookupAllTeams(Convert.ToInt32(Event.idLeague));
		if (list == null || EventDetails.CurrentType != EventType.Racing)
		{
			return;
		}
		try
		{
			string[] array = raw.Split(new string[2] { "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string[] parts = text.Split(new string[1] { "\t" }, StringSplitOptions.RemoveEmptyEntries);
				int type = parts.Count();
				GUIListItem val = new GUIListItem();
				SportsDBAPI.Team team = list.FirstOrDefault((SportsDBAPI.Team t) => t.strTeam == ((type == 6) ? parts[2] : parts[3]));
				val.Label = GetDriver((type == 6) ? parts[1] : parts[2]);
				val.Label3 = parts[0];
				val.Label2 = ((type == 6) ? parts[4] : parts[5]);
				val.PinImage = ((team != null) ? ((!string.IsNullOrEmpty(team.strTeamBadge)) ? MySportsPlugin.GetLocalImage(team.strTeamBadge) : "") : "");
				val.AlbumInfoTag = val.Label;
				EventResults.Add(val);
			}
		}
		catch (Exception ex)
		{
			Log.Error("[MySports] Error parsing results, EventId={0}", new object[1] { Event.idEvent });
			Log.Error(ex);
		}
	}

	private string GetDriver(string raw)
	{
		string text = raw.Replace(" jr.", "").Replace(" Jr.", "").Replace(" jr", "")
			.Replace(" Jr", "");
		string[] array = text.Split(new string[1] { " " }, StringSplitOptions.RemoveEmptyEntries);
		int startIndex = array.Count() - 2;
		return string.Join(" ", array, startIndex, 2);
	}

	protected override void OnPageDestroy(int new_windowId)
	{
		ClearSkinProperties();
		MySportsPlugin.SetFanart("");
		((GUIWindow)this).OnPageDestroy(new_windowId);
	}

	protected override void OnClicked(int controlId, GUIControl control, ActionType actionType)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		switch (controlId)
		{
		case 85:
			if (!string.IsNullOrEmpty(Event.strResult))
			{
				LoadResults(Event.strResult);
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Result", Event.strResult);
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Map", "");
			}
			break;
		case 86:
			if (!string.IsNullOrEmpty(Event.strMap))
			{
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Map", MySportsPlugin.GetLocalImage(Event.strMap));
				GUIPropertyManager.SetProperty("#MySports.EventDetails.Result", "");
			}
			break;
		case 84:
		{
			if ((int)actionType != 7)
			{
				break;
			}
			string player = EventResults.SelectedListItem.AlbumInfoTag as string;
			List<SportsDBAPI.Player> list = api.SearchPlayersByName(player);
			if (list != null && list.Count == 1)
			{
				MySportsPlugin.LevelName = "PlayerDetails";
				PlayerDetails playerDetails = (PlayerDetails)(object)GUIWindowManager.GetWindow(87353);
				SportsDBAPI.Player player2 = list.FirstOrDefault();
				if (player2 != null)
				{
					playerDetails.Id = player2.idPlayer;
					playerDetails.player = player2;
					GUIWindowManager.ActivateWindow(87353);
				}
			}
			break;
		}
		}
		((GUIWindow)this).OnClicked(controlId, control, actionType);
	}

	public override void OnAction(Action action)
	{
		((GUIWindow)this).OnAction(action);
	}

	protected override void OnPreviousWindow()
	{
		((GUIWindow)this).OnPreviousWindow();
	}

	protected override void OnShowContextMenu()
	{
		((GUIWindow)this).OnShowContextMenu();
	}

	private new string ConvertSeason(string p)
	{
		string text = p.Substring(0, 2);
		string text2 = p.Substring(2, 2);
		if (Convert.ToInt32(text2) == Convert.ToInt32(text) + 1)
		{
			if (Convert.ToInt32(text2) < 50)
			{
				return $"20{text}-20{text2}";
			}
			return $"19{text}-19{text2}";
		}
		return p;
	}

	private void SetSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Name", Event.strEvent);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Country", Event.strCountry);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Date", (!string.IsNullOrEmpty(Event.dateEvent)) ? DateTime.ParseExact(Event.dateEvent, "yyyy-MM-dd", CultureInfo.InvariantCulture).ToShortDateString() : "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Time", Event.strTime);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Season", PrettySeason);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.TVStation", Event.strTVStation);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Sport", Event.strSport);
		GUIPropertyManager.SetProperty("#MySports.EventDetails.League", Event.strLeague);
		_ = EventDetails.CurrentType;
		_ = 3;
	}

	private void ClearSkinProperties()
	{
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Name", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.HomeTeam", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.HomeScore", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.AwayTeam", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.AwayScore", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Country", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Date", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Time", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Season", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.TVStation", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Sport", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.League", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Result", "");
		GUIPropertyManager.SetProperty("#MySports.EventDetails.Map", "");
	}
}
You are not using the latest version of the tool, please update.
Latest version is '11.3.0.10298' (yours is '8.2.0.7535-95108c96')
