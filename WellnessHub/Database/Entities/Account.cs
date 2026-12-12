namespace WellnessHub.Database.Entities;

/// <summary>
/// Contul de autentificare. Un cont poate avea mai multe profiluri (familie, sala etc.),
/// exact ca in aplicatia Java unde existau mai multe profiluri selectabile.
/// </summary>
public class Account
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public string DisplayName { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Profile> Profiles { get; set; } = [];
}
