using System.Text.Json;

namespace ExpenseTrackerMaui.Services;

public class FavouriteService
{
    private const string Key = "favourite_project_ids";

    public List<int> GetFavouriteIds()
    {
        var json = Preferences.Get(Key, "[]");
        return JsonSerializer.Deserialize<List<int>>(json) ?? new List<int>();
    }

    public bool IsFavourite(int projectId)
    {
        return GetFavouriteIds().Contains(projectId);
    }

    public void ToggleFavourite(int projectId)
    {
        var ids = GetFavouriteIds();

        if (ids.Contains(projectId))
            ids.Remove(projectId);
        else
            ids.Add(projectId);

        Preferences.Set(Key, JsonSerializer.Serialize(ids));
    }
}