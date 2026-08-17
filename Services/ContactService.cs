using System.Net.Http.Json;
using ContactsEditor.Models;

namespace ContactsEditor.Services;

/// <summary>
/// Loads the initial contact list once from wwwroot/data/contacts.json and
/// keeps the working copy in memory for the lifetime of the app session.
/// Registered as a singleton so state survives navigation between pages.
/// </summary>
public class ContactService
{
    private readonly HttpClient _http;
    private List<Contact>? _contacts;

    public ContactService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Contact>> GetContactsAsync()
    {
        _contacts ??= await _http.GetFromJsonAsync<List<Contact>>("data/contacts.json") ?? new List<Contact>();
        return _contacts;
    }
}
