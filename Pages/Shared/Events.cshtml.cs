using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebTheMasseysEvents.Models;
using WebTheMasseysEvents.Services;

namespace WebTheMasseysEvents.Pages;

public class EventsModel : PageModel
{
    private readonly EventStore _store;
    private readonly IWebHostEnvironment _environment;

    public EventsModel(EventStore store, IWebHostEnvironment environment)
    {
        _store = store;
        _environment = environment;
    }

    public IReadOnlyList<EventItem> Events { get; private set; }
        = Array.Empty<EventItem>();

    public string StartPictureUrl { get; private set; }
        = "/Photos/Memories.jpg";

    public string StartPictureAlt { get; private set; }
        = "Family photo";

    public string StartPictureDescription { get; private set; }
        = "";

    public void OnGet()
    {
        Events = _store.GetAll()
            .OrderByDescending(e => e.Date)
            .ToList();

        LoadStartPicture();
    }

    private void LoadStartPicture()
    {
        var path = Path.Combine(
            _environment.WebRootPath,
            "EventsStartPicture.md");

        if (!System.IO.File.Exists(path))
            return;

        var markdown = System.IO.File.ReadAllText(path).Trim();

        var match = Regex.Match(
            markdown,
            @"\A!\[(?<alt>[^\]\r\n]*)\]\((?<url>[^\r\n]+)\)[ \t]*(?:\r?\n|$)");

        if (!match.Success)
            return;

        var url = match.Groups["url"].Value.Trim();

        var isLocal = url.StartsWith("/") &&
                      !url.StartsWith("//") &&
                      !url.Contains('\\');

        var isWeb = Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
                    (uri.Scheme == Uri.UriSchemeHttp ||
                     uri.Scheme == Uri.UriSchemeHttps);

        if (!isLocal && !isWeb)
            return;

        StartPictureUrl = url;
        StartPictureAlt = match.Groups["alt"].Value;

        StartPictureDescription = markdown
            .Substring(match.Length)
            .Trim();
    }
}